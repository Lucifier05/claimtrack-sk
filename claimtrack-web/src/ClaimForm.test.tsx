import { test, expect } from "vitest";
import { render, screen, fireEvent } from "@testing-library/react";
import { ClaimForm } from "./ClaimForm";

test("shows an error when the form is empty", () => {
  render(<ClaimForm onCreated={() => {}} />);
  fireEvent.click(screen.getByRole("button", { name: "Submit claim" }));
  expect(screen.getByRole("alert").textContent).toBe("Please fill in every field.");
});