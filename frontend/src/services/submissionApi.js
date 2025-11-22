const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'https://localhost:5001';

async function handleResponse(response) {
  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || 'Request failed');
  }
  return response.json();
}

export async function fetchSubmissions(formId) {
  const response = await fetch(`${API_BASE_URL}/api/forms/${formId}/submissions`);
  return handleResponse(response);
}

export async function fetchForms() {
  const response = await fetch(`${API_BASE_URL}/api/forms`);
  return handleResponse(response);
}

export async function createSubmission(formId, payload) {
  const response = await fetch(`${API_BASE_URL}/api/forms/${formId}/submissions`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  });

  return handleResponse(response);
}
