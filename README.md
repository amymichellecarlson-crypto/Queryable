# Queryable Solution

This repository contains the `Queryable` solution, a .NET Framework project targeting version 4.8. The solution is designed to be built and run using Visual Studio 2017 or later.

The overall purpose of this application is to make data readily available to non-coders. 

Author: Amy Carlson  
Create Date: 06/29/2023  

## Description

The SSOT form allows users to query prod-edap-ws-ae.DL_Specialty.SSOT_Drug_List which contains drug attributes. Users can select fields needes as well as filters. The results can then be exported to CSV. 
Documentation of this view is found at J:\Public\Queryable\SSOT documents\SSOT View Documentation.docx.

The Flex Access form allows users to run reports with preset criteria by clicking a button for each report. By default reports are run for the current month, but the user can change the month if necessary.

The Admin form allows admins to add, remove, update user access. User data is stored in an excel file, but may be transitioned to a GCP table in the future.

The Admin Log form allows admins to review errors that users may be experiencing. The errors are written to a text file and then displayed within the application.

## Solution Structure

The solution consists of the following project:

- **Queryable**: The main project of the solution.

## Prerequisites

- Visual Studio 2017 or later
- .NET Framework 4.8

## Building the Solution

To build the solution, follow these steps:

1. Open the solution file `Queryable.sln` in Visual Studio.
2. Select the desired build configuration (`Debug` or `Release`).
3. Build the solution by selecting `Build > Build Solution` from the menu or by pressing `Ctrl+Shift+B`.

## Running the Solution

To run the solution, follow these steps:

1. Open the solution file `Queryable.sln` in Visual Studio.
2. Set the `Queryable` project as the startup project.
3. Run the solution by selecting `Debug > Start Debugging` from the menu or by pressing `F5`.

## Publishing the Solution

The solution is configured to publish to a network location. To publish the solution, follow these steps:

1. Open the solution file `Queryable.sln` in Visual Studio.
2. Right-click the `Queryable` project and select `Publish`.
3. Follow the prompts to publish the project.

## Continuous Integration

This repository includes a GitHub Actions workflow for continuous integration. The workflow is defined in `.github/workflows/dotnet-desktop.yml`. The workflow performs the following tasks:

- Checks out the repository.
- Installs .NET Core.
- Sets up MSBuild.
- Executes unit tests.
- Restores the application.
- Creates the app package.
- Uploads build artifacts.
