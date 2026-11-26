using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class ChallengeConst
{
	public enum EChallengeStartPageType
	{
		[InspectorName("321Start")]
		StartThreeTwoOne,
		[InspectorName("只有Start")]
		StartOnly,
		[InspectorName("321Start_Q版")]
		StartThreeTwoOne_Q,
		[InspectorName("乌咪拍照_定制")]
		PhotoOfWumi
	}

	public static string ChallengeTargetModule = "ChallengeTargetModule";

	public static string TimeLimitModule = "TimeLimitModule";

	public static string ChallengeTargetModuleAnimIn = "anim_challenge_chanllengeContent_in";

	public static string ChallengeTargetModuleAnimOut = "anim_challenge_chanllengeContent_out";

	public static string ItemCompleteAnim = "anim_challenge_chanllengeContent_cell_complete";

	public static string ItemFailAnim = "anim_challenge_chanllengeContent_cell_fail";

	public static string ItemRefreshAnim = "anim_challenge_chanllengeContent_cell_refresh";

	public static string MainItemCompleteAnim = "anim_challenge_chanllengeContent_cell_main_complete";

	public static string MainItemRefreshAnim = "anim_challenge_chanllengeContent_cell_main_refresh";

	public static string ClockStartAnimOut = "anim_challenge_start_out";

	public static string ClockRunningAnimOut = "anim_challenge_running_out";

	public static string StartTips = "challeng_target_start_tips";

	public static string ChallengeSettleSucIn = "anim_challenge_success_in";

	public static string ChallengeSettleSucOut = "anim_challenge_success_out";

	public static string ChallengeSettleFailIn = "anim_challenge_failure_in";

	public static string ChallengeSettleFailOut = "anim_challenge_failure_out";

	public static string ChallengeStartAnim = "anim_petbattle_countdown";

	public static string ChallengeStartAudio_1 = "Play_SFX_System_MountChallenge_Begin";

	public static string ChallengeStartAudio_2 = "Play_SFX_System_HUD_General_Start";

	public static string ChallengeStartAudio_3 = "Play_SFX_System_MountChallenge_Start";

	public static string ChallengeTargetSwitchAudio = "Play_SFX_System_UI_Mission_Obj_Change";

	public const string ChallengeWinAudio_Playable = "Play_SFX_System_MountChallenge_Win";

	public const string ChallengeWinAudio_Dungeon = "Play_SFX_System_Dungeon_Info_Win";

	public const string ChallengeLoseAudio_Playable = "Play_SFX_System_MountChallenge_Loose";

	public const string ChallengeLoseAudio_Dungeon = "Play_SFX_System_Dungeon_Info_Loose";

	public static string ResetTitle = "notice_challenge_again_title";

	public static string ResetContext = "notice_challenge_again";

	public static string AutoBattle = "AutoBattle";
}
