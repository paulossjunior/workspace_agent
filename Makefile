.PHONY: backend-up backend-down backend-logs backend-test

backend-up:
	@echo "Starting Backend..."
	cd services/backend && docker compose up -d --build

backend-down:
	@echo "Stopping Backend..."
	cd services/backend && docker compose down

backend-logs:
	@echo "Backend Logs..."
	cd services/backend && docker compose logs -f

backend-test:
	@echo "Running Backend Tests..."
	cd services/backend && dotnet test
