Feature: Appointment booking
  In order to reserve an eye examination
  As a customer of OpticsShop
  I want to book an appointment for a valid date and time

  Scenario: Successfully booking an appointment
    Given the user is authenticated
    And today's date is 2026-03-28
    When the user books an appointment for 2026-04-06 at 11:00
    Then the appointment booking should be successful

  Scenario: Booking fails when user is not authenticated
    Given the user is not authenticated
    And today's date is 2026-03-28
    When the user books an appointment for 2026-04-06 at 11:00
    Then the appointment booking should fail with message "User must be authenticated"

  Scenario: Booking fails when the date is in the past
    Given the user is authenticated
    And today's date is 2026-03-28
    When the user books an appointment for 2026-03-20 at 11:00
    Then the appointment booking should fail with message "Appointment date cannot be in the past"

  Scenario: Booking fails when the appointment is on weekend
    Given the user is authenticated
    And today's date is 2026-03-28
    When the user books an appointment for 2026-04-05 at 11:00
    Then the appointment booking should fail with message "Appointments cannot be booked on weekends"

  Scenario: Booking fails when the time is outside working hours
    Given the user is authenticated
    And today's date is 2026-03-28
    When the user books an appointment for 2026-04-06 at 09:00
    Then the appointment booking should fail with message "Appointment time is outside working hours"