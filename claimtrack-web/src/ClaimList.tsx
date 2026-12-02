import { useEffect, useState } from "react";
import { changeStatus, getClaims, type Claim, type ClaimStatus } from "./api";

const nextSteps: Record<ClaimStatus, ClaimStatus[]> = {
  Submitted: ["UnderReview"],
  UnderReview: ["Approved", "Denied"],
  Approved: [],
  Denied: [],
};

export function ClaimList({ refreshKey }: { refreshKey: number }) {
  const [claims, setClaims] = useState<Claim[]>([]);
  const [filter, setFilter] = useState<ClaimStatus | "">("");
  const [version, setVersion] = useState(0);
  const [error, setError] = useState("");

  useEffect(() => {
    getClaims(filter || undefined)
      .then(setClaims)
      .catch(err => setError(err.message));
  }, [filter, refreshKey, version]);

  async function move(id: number, status: ClaimStatus) {
    try {
      await changeStatus(id, status, "adjuster.krish");
      setVersion(v => v + 1);
    } catch (err) {
      setError((err as Error).message);
    }
  }

  return (
    <section>
      <h2>Claims</h2>
      <label>Status{" "}
        <select value={filter} onChange={e => setFilter(e.target.value as ClaimStatus | "")}>
          <option value="">All</option>
          <option value="Submitted">Submitted</option>
          <option value="UnderReview">Under review</option>
          <option value="Approved">Approved</option>
          <option value="Denied">Denied</option>
        </select>
      </label>
      {error && <p role="alert">{error}</p>}
      <table>
        <thead>
          <tr><th>#</th><th>Plate</th><th>Date</th><th>Location</th><th>Status</th><th>Actions</th></tr>
        </thead>
        <tbody>
          {claims.map(c => (
            <tr key={c.id}>
              <td>{c.id}</td><td>{c.plateNumber}</td><td>{c.incidentDate}</td>
              <td>{c.location}</td><td>{c.status}</td>
              <td>{nextSteps[c.status].map(s => (
                <button key={s} onClick={() => move(c.id, s)}>{s}</button>
              ))}</td>
            </tr>
          ))}
        </tbody>
      </table>
    </section>
  );
}