import { useState } from "react";
import "./index.css";
import BookingPanel from "./BookingPanel";

function App() {
  const [user, setUser] = useState("");

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");

  const [date, setDate] = useState("");
  const [slots, setSlots] = useState([]);

  const [loadingSlots, setLoadingSlots] = useState(false);
  const [loadingBooking, setLoadingBooking] = useState(false);

  const API = "http://localhost:5108/api";

  const loadSlots = async () => {
  if (!date) return alert("Seleziona data");

  setLoadingSlots(true);

  try {
    const res = await fetch(`${API}/bookings/slots?date=${date}`);
    const data = await res.json();
    setSlots(data);
  } finally {
    setLoadingSlots(false);
  }
};

 const book = async (time) => {
  if (loadingBooking) return;

  setLoadingBooking(true);

  try {
    const res = await fetch(`${API}/bookings`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({
        email: user,
        date,
        startTime: time
      })
    });

    const text = await res.text();
    alert(text);

    loadSlots();
  } finally {
    setLoadingBooking(false);
  }
};

  const login = async () => {
    const res = await fetch(`${API}/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password })
    });

    if (!res.ok) return alert("Login fallito");

    setUser(email);
  };

  const register = async () => {
    const res = await fetch(`${API}/auth/register`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password })
    });

    const text = await res.text();
    alert(text);
  };

  return (
    <div className="page">
      <div className="container">

        <h2 className="title">Booking App</h2>

        {!user && (
          <div className="card">
            <h3>Login</h3>

            <input
              className="input"
              placeholder="Email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
            />

            <input
              className="input"
              placeholder="Password"
              type="password"
              value={password}
              onChange={(e) => setPassword(e.target.value)}
            />

            <button className="btn-blue" onClick={login}>
              Login
            </button>

            <button className="btn-green" onClick={register}>
              Register
            </button>
          </div>
        )}

        {user && (
          <BookingPanel
            user={user}
            setUser={setUser}
            date={date}
            setDate={setDate}
            slots={slots}
            loadingSlots={loadingSlots}
            loadingBooking={loadingBooking}
            loadSlots={loadSlots}
            book={book}
          />
        )}

      </div>
    </div>
  );
}

export default App;