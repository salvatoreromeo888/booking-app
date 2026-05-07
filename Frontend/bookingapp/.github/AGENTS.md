# Agent Instructions for BookingApp Frontend

This project is a React 19 + Vite single-page booking application with Italian localization for managing reservations.

## Build and Run Commands
- Use `npm run dev` to start the development server with hot reload.
- Use `npm run build` to create an optimized production build.
- Use `npm run lint` to check code quality with ESLint.
- Use `npm run preview` to test the production build locally.

## Architecture Overview
- **Single Component**: All logic resides in `App.jsx` (login, registration, date selection, slot booking).
- **Backend Integration**: API calls to `http://localhost:5108` (configure as `VITE_BACKEND_URL` environment variable).
- **No Routing**: Single-page application without navigation.
- **State Management**: Basic useState hooks for user, date, and slots.

## Project Conventions
- **Language**: Italian text embedded directly in JSX components.
- **Styling**: Inline styles using CSS variables defined in `index.css` for dark/light themes.
- **Form Handling**: Direct DOM access with `document.getElementById()` instead of controlled components.
- **Error Handling**: Browser `alert()` for user feedback.
- **Slot States**: Green buttons for available slots, red for booked/disabled.

## Common Pitfalls
- **CORS Errors**: Ensure backend server allows requests from `http://localhost:5173` (Vite default port).
- **Hardcoded URLs**: Replace `http://localhost:5108` with environment variables for different environments.
- **No Validation**: Add frontend checks for email format, password strength, and date inputs.
- **Auth Persistence**: Implement localStorage for user sessions to survive page refreshes.
- **Loading States**: Add indicators during API calls to improve UX.

## Key Files and Patterns
- [src/App.jsx](src/App.jsx): Exemplifies fetch API usage, event handling, and conditional rendering.
- [src/index.css](src/index.css): CSS variables for theming and responsive design.
- [vite.config.js](vite.config.js): Minimal Vite configuration with React plugin.

For general setup and dependencies, refer to [README.md](README.md).</content>
<parameter name="filePath">c:\Users\salva\Desktop\BookingApp\Frontend\bookingapp\.github\AGENTS.md