// const API = import.meta.env.VITE_API_URL;
const API = import.meta.env.VITE_API_URL ?? "http://localhost:5129";
export type ClaimStatus = "Submitted" | "UnderReview" | "Approved" | "Denied";

export interface Claim {
  id: number;
  plateNumber: string;
  incidentDate: string;
  location: string;
  description: string;
  status: ClaimStatus;
  createdAt: string;
}

export type NewClaim = Pick<Claim, "plateNumber" | "incidentDate" | "location" | "description">;

export async function getClaims(status?: ClaimStatus): Promise<Claim[]> {
  const url = status ? `${API}/claims?status=${status}` : `${API}/claims`;
  const res = await fetch(url);
  if (!res.ok) throw new Error(`Could not load claims (${res.status})`);
  return res.json();
}

export async function createClaim(claim: NewClaim): Promise<Claim> {
  const res = await fetch(`${API}/claims`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify(claim),
  });
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}

export async function changeStatus(id: number, status: ClaimStatus, changedBy: string): Promise<Claim> {
  const res = await fetch(`${API}/claims/${id}/status`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: JSON.stringify({ status, changedBy }),
  });
  if (!res.ok) throw new Error(await res.text());
  return res.json();
}