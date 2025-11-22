<script setup>
import { computed, ref } from 'vue';

const props = defineProps({
  items: {
    type: Array,
    default: () => [],
  },
  loading: {
    type: Boolean,
    default: false,
  },
});

const search = ref('');

const filtered = computed(() => {
  if (!search.value.trim()) {
    return props.items;
  }

  const needle = search.value.toLowerCase();
  return props.items.filter((item) => {
    const payloadText = JSON.stringify(item.payload || {}).toLowerCase();
    return (
      item.formId?.toLowerCase().includes(needle) ||
      payloadText.includes(needle) ||
      item.id?.toLowerCase().includes(needle) ||
      item.formLabel?.toLowerCase().includes(needle)
    );
  });
});

const formatDate = (value) =>
  value ? new Date(value).toLocaleString(undefined, { dateStyle: 'medium', timeStyle: 'short' }) : '—';
</script>

<template>
  <section class="panel list-panel">
    <div class="panel__header">
      <p class="eyebrow">Submissions</p>
      <div class="flex-between">
        <h2>Latest entries</h2>
        <div class="search">
          <input
            v-model="search"
            type="search"
            placeholder="Search by payload, form id, or submission id"
            :disabled="loading"
          />
        </div>
      </div>
    </div>

    <div v-if="loading" class="muted">Loading submissions…</div>
    <div v-else-if="!filtered.length" class="empty">
      <p class="muted">No submissions yet. Be the first!</p>
    </div>
    <div v-else class="list">
      <article v-for="submission in filtered" :key="submission.id" class="card">
        <header>
          <div>
            <p class="eyebrow">{{ submission.formId }}</p>
            <h3>#{{ submission.id.slice(0, 8) }}</h3>
          </div>
          <span class="muted">{{ formatDate(submission.createdAtUtc) }}</span>
        </header>
        <pre>{{ JSON.stringify(submission.payload, null, 2) }}</pre>
      </article>
    </div>
  </section>
</template>
