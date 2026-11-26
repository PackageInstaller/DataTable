using System.Collections.Generic;

namespace Azur.Gameplay.PlayerModule;

public class MyPlayerDefine
{
	public const string PLAYER_URL_HEARHEAD_IMG = "head1";

	public const string PLAYER_URL_HALFBODY_IMG = "head2";

	public const string PLAYER_URL_BATTLEHEAD_IMG = "head3";

	public const string PLAYER_URL_HALFSHEAD_IMG = "head4";

	public const string PLAYER_URL_CIRCLEHEAD_IMG = "head5";

	public const string PLAYER_URL_PAINT_IMG = "head6";

	public const string PLAYER_URL_BODY_IMG = "head7";

	public const string PLAYER_URL_PRESET_IMG = "presetHead";

	public static Dictionary<EPlayerModType, string> AnimLayerType = new Dictionary<EPlayerModType, string>
	{
		{
			EPlayerModType.Cloth,
			"cloth"
		},
		{
			EPlayerModType.Hair,
			"hair"
		}
	};
}
