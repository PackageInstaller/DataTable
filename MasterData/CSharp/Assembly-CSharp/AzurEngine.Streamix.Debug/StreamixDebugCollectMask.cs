using System;

namespace AzurEngine.Streamix.Debug;

[Flags]
internal enum StreamixDebugCollectMask : uint
{
	None = 0u,
	HubStatus = 1u,
	Funnel = 2u,
	DiagnosticTracked = 4u,
	TracerVis = 8u,
	ModuleVis = 0x800u
}
