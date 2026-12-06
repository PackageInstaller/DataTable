using System;
using System.Text.RegularExpressions;

namespace Google.Protobuf;

internal static class FrameworkPortability : Object
{
	internal static readonly RegexOptions CompiledRegexWhereAvailable = (RegexOptions)(Enum.IsDefined(typeof(RegexOptions), (object)8) ? 8 : 0);

	static FrameworkPortability()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
