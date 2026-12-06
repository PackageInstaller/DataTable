using System;

namespace behaviac;

[Flags]
public enum EActionResult
{
	EAR_none = 0,
	EAR_success = 1,
	EAR_failure = 2,
	EAR_all = EAR_success | EAR_failure
}
