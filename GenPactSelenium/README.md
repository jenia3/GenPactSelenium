# Wikipedia Automation Project

## Technologies
- C#
- Selenium
- MSTest
- MediaWiki API


## Tasks
- Compare unique word count between UI and API for the "Debugging features" section
- Validate that Microsoft development tools technology names are links
- Change Color (beta) to Dark and validate dark mode


## Generate HTML Report
- Using built-in .NET test HTML logger

```bash
dotnet test --logger "html;LogFileName=TestReport.html"
```

## Report location:
- TestResults/TestReport.html