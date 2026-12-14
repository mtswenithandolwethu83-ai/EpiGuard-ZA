# EpiGuard ZA

A family-based support system for people living with epilepsy and the relatives who look after them.

**Status: in development.** Requirements and design are complete. Technical tests on real phones come next, then the first release.

## The problem

Family members often cannot tell whether someone with epilepsy is safe when they are alone, or whether help is needed. Medication, episode and health records are usually scattered or not recorded at all, which makes appointments harder.

## The idea

EpiGuard ZA puts the person in control. She decides what is shared, with whom, and can pause or withdraw it at any time.

- **Trusted Circle:** invite family members and set what each one can see.
- **Consent-based location sharing:** the latest available location, always shown with the time it was last updated.
- **Activity-based check-ins:** schedules for different situations. If a check-in is missed, the server reminds her and then alerts the family. This runs on the server, so a flat or switched-off phone still triggers an alert.
- **Emergency SOS:** one action sends an alert with the latest location.
- **Medication reminders and history.**
- **Episode diary** and **health reports** that can be exported as a PDF for appointments.
- **Family web dashboard** that shows each member only what they have been permitted to see.

Later releases add manual vital signs entry, SMS fallback, AI-assisted summaries of records and smartwatch integration.

## Important limits

EpiGuard ZA does not diagnose epilepsy, predict seizures or guarantee seizure detection. It does not replace medical professionals or emergency services. Location and alerts depend on the phone's battery, signal and settings, and the absence of an alert must never be read as a sign that someone is safe.

## Technology

| Part | Technology |
| --- | --- |
| Mobile app | .NET MAUI and C# (Android first) |
| Backend | ASP.NET Core Web API |
| Database | Microsoft SQL Server |
| Family dashboard | Web application |
| Real-time updates | SignalR |
| Notifications | Firebase Cloud Messaging |

## Documentation

| Document | What it covers |
| --- | --- |
| [Software Requirements Specification](docs/EpiGuard_ZA_SRS.pdf) | Background, 90 functional and 30 non-functional requirements, roles and permissions, 22 use cases, data model, risks and 18 acceptance tests |
| [Technical spike plan](docs/Technical_Spike_Plan.pdf) | Three tests of background location, push alerts and server-side missed check-ins, with pass conditions |

## Roadmap

1. **Technical spikes:** test the three riskiest parts on real phones.
2. **Release 1:** accounts, Trusted Circle and consent, location sharing, check-ins with escalation, SOS, medication, episode diary, family dashboard, PDF report, audit log.
3. **Release 1.1:** vital signs entry, SMS fallback, real-time dashboard, witness notes.
4. **Release 2:** AI summaries and smartwatch integration, after a privacy assessment.

## Privacy

The system handles health and location information, which is special personal information under South Africa's Protection of Personal Information Act (POPIA). Consent, access control, encryption and an audit log are built into the requirements from the start. This repository contains no real personal data.

## Author

Thandolwethu, BCom Information Systems, University of Fort Hare.

Contact: add your email or LinkedIn link here.
