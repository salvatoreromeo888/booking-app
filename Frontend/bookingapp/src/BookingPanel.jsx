function BookingPanel({
  user,
  setUser,
  date,
  setDate,
  slots,
  loadingSlots,
  loadingBooking,
  loadSlots,
  book
}) {
  return (
    <>
      <div className="card">
        <div className="row">
          <span>Utente: {user}</span>
          <button className="btn-logout" onClick={() => setUser("")}>Logout</button>
        </div>

        <input
          type="date"
          value={date}
          onChange={(e) => setDate(e.target.value)}
          className="input"
        />

        <button className="btn-blue" onClick={loadSlots} disabled={loadingSlots}>
          {loadingSlots ? "Caricamento..." : "Prenota"}
        </button>
      </div>

      <div className="grid">
        {slots.map((s) => (
          <button
            key={s.value}
            disabled={!s.available || loadingBooking}
            onClick={() => book(s.value)}
            className={`slot ${s.available ? "slot-green" : "slot-red"}`}
          >
            {loadingBooking ? "..." : s.time}
          </button>
        ))}
      </div>
    </>
  );
}

export default BookingPanel;
