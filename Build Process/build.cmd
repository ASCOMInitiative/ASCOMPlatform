@echo With command line options - Start time: %time%
@msbuild buildplatform.msbuild  /consoleLoggerParameters:ErrorsOnly;Summary /logger:MSBuildLogger.TimestampLogger,C:\TimeStampLogger\MSBuildLogger.dll
@echo End time: %time%