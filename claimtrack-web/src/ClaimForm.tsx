import { useState, type FormEvent } from "react";
import { createClaim } from "./api";

export function ClaimForm({ onCreated }: { onCreated: () => void }) {
  const [plateNumber, setPlate] = useState("");
  const [incidentDate, setDate] = useState("");
  const [location, setLocation] = useState("");
  const [description, setDescription] = useState("");
  const [error, setError] = useState("");

  async function handleSubmit(e: FormEvent) {
    e.preventDefault();
    if (!plateNumber || !incidentDate || !location || !description) {
      setError("Please fill in every field.");
      return;
    }
    try {
      await createClaim({ plateNumber, incidentDate, location, description });
      setPlate(""); setDate(""); setLocation(""); setDescription(""); setError("");
      onCreated();
    } catch (err) {
      setError((err as Error).message);
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <h2>File a claim</h2>
      <label>Plate number <input value={plateNumber} onChange={e => setPlate(e.target.value)} /></label>
      <label>Date of collision <input type="date" value={incidentDate} onChange={e => setDate(e.target.value)} /></label>
      <label>Location <input value={location} onChange={e => setLocation(e.target.value)} /></label>
      <label>What happened <textarea value={description} onChange={e => setDescription(e.target.value)} /></label>
      {error && <p role="alert">{error}</p>}
      <button type="submit">Submit claim</button>
    </form>
  );
}