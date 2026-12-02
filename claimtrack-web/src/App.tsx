import { useState } from "react";
import { ClaimForm } from "./ClaimForm";
import { ClaimList } from "./ClaimList";

export default function App() {
  const [refreshKey, setRefreshKey] = useState(0);
  return (
    <main>
      <h1>ClaimTrack SK</h1>
      <ClaimForm onCreated={() => setRefreshKey(k => k + 1)} />
      <ClaimList refreshKey={refreshKey} />
    </main>
  );
}