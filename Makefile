.PHONY: run test build clean up down

APP_PROJECT = PaymentMediator/PaymentMediator.csproj
TEST_PROJECT = PaymentMediator.Tests/PaymentMediator.Tests.csproj

run:
	@echo "Running the application..."
	@dotnet run --project $(APP_PROJECT)

test:
	@echo "Running tests..."
	@dotnet run --project $(TEST_PROJECT)

build:
	@echo "Building projects..."
	@dotnet build

clean:
	@echo "Cleaning projects..."
	@dotnet clean

debug:
	@echo "Starting debug environment with hot-reload..."
	@docker-compose -f docker-compose.debug.yml up --build

logs-debug:
	@echo "Tailing logs from the debug container..."
	@docker-compose -f docker-compose.debug.yml logs -f --tail=100

up:
	@echo "Starting docker containers..."
	@docker-compose up -d --build

down:
	@echo "Stopping docker containers..."
	@docker-compose down
