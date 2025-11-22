<script setup>
import { reactive, toRefs, computed, defineExpose } from 'vue';

const props = defineProps({
  submitting: {
    type: Boolean,
    default: false,
  },
});

const emit = defineEmits(['submit']);

const form = reactive({
  fullName: '',
  email: '',
  topic: '',
  preferredDate: '',
  priority: '',
  consent: false,
  message: '',
});

const errors = reactive({
  fullName: '',
  email: '',
  topic: '',
  preferredDate: '',
  priority: '',
  consent: '',
  message: '',
});

const priorities = [
  { value: 'normal', label: 'Normal' },
  { value: 'urgent', label: 'Urgent' },
];

const topics = ['General question', 'Partnership', 'Support', 'Billing'];

const today = computed(() => new Date().toISOString().split('T')[0]);

const validate = () => {
  let isValid = true;
  Object.keys(errors).forEach((key) => (errors[key] = ''));

  if (!form.fullName.trim()) {
    errors.fullName = 'Name is required.';
    isValid = false;
  }

  if (!form.email.trim()) {
    errors.email = 'Email is required.';
    isValid = false;
  } else if (!/^[^@\s]+@[^@\s]+\.[^@\s]+$/.test(form.email)) {
    errors.email = 'Enter a valid email.';
    isValid = false;
  }

  if (!form.topic) {
    errors.topic = 'Pick a topic.';
    isValid = false;
  }

  if (!form.preferredDate) {
    errors.preferredDate = 'Choose a date.';
    isValid = false;
  } else if (form.preferredDate < today.value) {
    errors.preferredDate = 'Date cannot be in the past.';
    isValid = false;
  }

  if (!form.priority) {
    errors.priority = 'Select a priority.';
    isValid = false;
  }

  if (!form.consent) {
    errors.consent = 'We need permission to contact you.';
    isValid = false;
  }

  if (!form.message.trim() || form.message.trim().length < 20) {
    errors.message = 'Tell us more (at least 20 characters).';
    isValid = false;
  }

  return isValid;
};

const resetForm = () => {
  form.fullName = '';
  form.email = '';
  form.topic = '';
  form.preferredDate = '';
  form.priority = '';
  form.consent = false;
  form.message = '';
  Object.keys(errors).forEach((key) => (errors[key] = ''));
};

defineExpose({ resetForm });

const handleSubmit = () => {
  if (!validate() || props.submitting) {
    return;
  }

  emit('submit', {
    fullName: form.fullName.trim(),
    email: form.email.trim(),
    topic: form.topic,
    preferredDate: form.preferredDate,
    priority: form.priority,
    consent: form.consent,
    message: form.message.trim(),
  });
};
</script>

<template>
  <form class="panel form-panel" @submit.prevent="handleSubmit" novalidate>
    <div class="panel__header">
      <p class="eyebrow">Contact form</p>
      <h2>Send us the details</h2>
      <p class="muted">
        Five-field mix: text, dropdown, date, radio, and checkbox plus a message. All data ships to the
        schema-less API.
      </p>
    </div>

    <div class="field-grid">
      <label class="field">
        <span>Full name *</span>
        <input v-model="form.fullName" type="text" placeholder="Ada Lovelace" />
        <small v-if="errors.fullName" class="error">{{ errors.fullName }}</small>
      </label>

      <label class="field">
        <span>Email *</span>
        <input v-model="form.email" type="email" placeholder="ada@example.com" />
        <small v-if="errors.email" class="error">{{ errors.email }}</small>
      </label>
    </div>

    <div class="field-grid">
      <label class="field">
        <span>Topic *</span>
        <select v-model="form.topic">
          <option value="">Pick one</option>
          <option v-for="topic in topics" :key="topic" :value="topic">{{ topic }}</option>
        </select>
        <small v-if="errors.topic" class="error">{{ errors.topic }}</small>
      </label>

      <label class="field">
        <span>Preferred date *</span>
        <input v-model="form.preferredDate" type="date" :min="today" />
        <small v-if="errors.preferredDate" class="error">{{ errors.preferredDate }}</small>
      </label>
    </div>

    <fieldset class="field">
      <span>Priority *</span>
      <div class="inline-options">
        <label v-for="option in priorities" :key="option.value" class="chip">
          <input v-model="form.priority" type="radio" name="priority" :value="option.value" />
          <span>{{ option.label }}</span>
        </label>
      </div>
      <small v-if="errors.priority" class="error">{{ errors.priority }}</small>
    </fieldset>

    <label class="field">
      <span>Message *</span>
      <textarea
        v-model="form.message"
        rows="4"
        placeholder="Share the context, goals, or the problem to solve"
      ></textarea>
      <small v-if="errors.message" class="error">{{ errors.message }}</small>
    </label>

    <label class="field checkbox">
      <input v-model="form.consent" type="checkbox" />
      <div>
        <span>I agree to be contacted *</span>
        <small v-if="errors.consent" class="error">{{ errors.consent }}</small>
      </div>
    </label>

    <button class="primary" type="submit" :disabled="submitting">
      <span v-if="submitting">Submitting…</span>
      <span v-else>Submit to API</span>
    </button>
  </form>
</template>
