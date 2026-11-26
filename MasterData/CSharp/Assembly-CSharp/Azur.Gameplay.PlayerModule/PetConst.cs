using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

public class PetConst
{
	public static class PetSystemVoiceType
	{
		public const string CaptureSuccess = "Captured";

		public const string CaptureFail = "CaptureFail";

		public const string PropertyDetail = "Greeting";

		public const string Upgrade = "Upgrade";

		public const string Evolve = "Evolve";

		public const string IntoTeam = "IntoTeam";

		public const string IntoWheel = "IntoWheel";

		public const string IntoRide = "IntoRide";

		public const string Touched = "Touch";

		public const string Sleep = "Sleep";

		public const string Hungry = "Hungry";

		public const string Idle = "Idle";
	}

	public static Dictionary<int, int> PetCatchLensItemIds = new Dictionary<int, int>
	{
		{ 1, 1800001 },
		{ 2, 1800002 },
		{ 3, 1800003 }
	};
}
