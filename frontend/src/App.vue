<script setup>
import { onMounted, ref } from 'vue';
import SubmissionForm from './components/SubmissionForm.vue';
import SubmissionList from './components/SubmissionList.vue';
import { createSubmission, fetchForms, fetchSubmissions } from './services/submissionApi';

const FORM_ID = 'contact';
const apiBase = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5001';

const submissions = ref([]);
const forms = ref([]);
const loading = ref(false);
const submitting = ref(false);
const banner = ref({ type: '', message: '' });
const formRef = ref(null);

const clearBanner = () => (banner.value = { type: '', message: '' });

const loadSubmissions = async () => {
  loading.value = true;
  clearBanner();
  try {
    const formSummaries = await fetchForms();
    forms.value = formSummaries;

    const results = await Promise.all(
      formSummaries.map(async (form) => {
        const entries = await fetchSubmissions(form.formId);
        return entries.map((entry) => ({ ...entry, formLabel: form.formId }));
      }),
    );

    submissions.value = results
      .flat()
      .sort((a, b) => new Date(b.createdAtUtc) - new Date(a.createdAtUtc));
  } catch (error) {
    banner.value = { type: 'error', message: error?.message || 'Failed to load submissions.' };
  } finally {
    loading.value = false;
  }
};

const handleSubmit = async (payload) => {
  submitting.value = true;
  clearBanner();
  try {
    await createSubmission(FORM_ID, payload);
    banner.value = { type: 'success', message: 'Submission saved successfully.' };
    await loadSubmissions();
    formRef.value?.resetForm();
  } catch (error) {
    banner.value = { type: 'error', message: error?.message || 'Could not submit form.' };
  } finally {
    submitting.value = false;
  }
};

onMounted(() => {
  loadSubmissions();
});
</script>

<template>
  <main>
    <header class="hero">
      <div>
        <p class="eyebrow">Vue 3 + ASP.NET Core</p>
        <h1>
          Schema-less form submissions
          <span class="accent">with live list + search</span>
        </h1>
        <p class="muted">
          The frontend uses Vue 3; the backend keeps JSON untouched. Submit data from a mixed-field form, then review
          stored payloads with instant filtering.
        </p>
        <div class="hero__actions">
          <button class="ghost" type="button" @click="loadSubmissions" :disabled="loading">
            Refresh list
          </button>
          <span class="muted connection">API base: {{ apiBase }}</span>
        </div>
      </div>
    </header>

    <section class="layout">
      <div class="left">
        <SubmissionForm ref="formRef" :submitting="submitting" @submit="handleSubmit" />
        <div v-if="banner.message" class="banner" :class="banner.type">
          {{ banner.message }}
        </div>
      </div>
      <div class="right">
        <SubmissionList :items="submissions" :loading="loading" />
        <div class="panel" v-if="forms.length">
          <p class="eyebrow">Forms</p>
          <h3>All forms hitting the backend</h3>
          <div class="chip-row">
            <span v-for="form in forms" :key="form.formId" class="chip stats">
              <strong>{{ form.formId }}</strong>
              <span class="muted">{{ form.submissionCount }} submissions</span>
            </span>
          </div>
        </div>
      </div>
    </section>
  </main>
</template>
