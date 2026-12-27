---
uid: Version_7.1.4
title: ASCOM Platform 7.1 Update 4
tocTitle: Version 7.1 Update 4
# linkText: Optional Text to Use For Links
# keywords: keyword, term 1, term 2, "term, with comma"
# alt-uid: optional-alternate-id
# summary: Optional summary abstract
---
In line with previous Platform installers, Platform 7.1 Update 4 is a cumulative release that contains all enhancements and fixes from previous 
Platform releases and service packs. The Platform environment pre-requisites are listed 
here <link xlink:href="7d9253c2-fdfd-4c0d-8225-a96bddb49731#PreReqs70">Platform Prerequisites</link>.

## Changes in 7.1 Update 4 - For Everyone
* DeviceHub - Slaved dome movement accuracy is improved by eliminating an extra dome slew that happened
after the scope arrived at the target. Fix provided by le-bleu-jester: https://ascomtalk.groups.io/g/Help/topic/121453109?msg=49197#msg49197
* JustaHub
  * The Chooser dialogue now opens off-centre from the client's Chooser window, so that it is easier to distinguish between the two windows.
  * The Chooser dialogue background colour now matches the JustaHub background colour.
  * The Setup form now opens off-centre from the client's Setup window, and includes protection from opening off-screen.
* Dynamic clients now:
  * Attempt to re-discover the target device's IP address when it changes. This requires the UniqueID to remain the same despite the IP address change.
  * Run as 64bit processes on 64bit OSs to provide increased headroom for large images.
* The installer MSI file is now code-signed.

## Issues Fixed in 7.1 Update 4 - For Everyone
* Profile - Fixed a registry handle leak that could result in handle / memory exhaustion and application / driver failure.
Thanks to Tom Kotsiopoulos for reporting this issue: https://ascomtalk.groups.io/g/Developer/topic/122924227?msg=10232#msg10232 

## Changes in 7.1 Update 4 - For Developers
* None.

## Issues Fixed in 7.1 Update 4 - For Developers
* The Telescope AbortSlew text now matches that used in the master API definition document.
* Added missing PropertyNotImplementedException in AlignmentMode help.
* Corrected PropertyNotImplementedException to MethodNotImplementedException in PulseGuide help.

## Breaking Changes (For Developers) in Platform 7.1 Update 4
* None.

## Changes in the previous update
See this link for changes and fixes in <link xlink:href="Version_7.1.3">Platform 7.1 Update 3</link>.