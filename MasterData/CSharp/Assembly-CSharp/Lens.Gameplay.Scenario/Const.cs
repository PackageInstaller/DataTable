using Cysharp.Text;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Scenario;

public class Const
{
	public const int Activity_Type = 60;

	public const int Activity_Xiaoyu = 60001;

	public const int Activity_Qiandai = 60002;

	public const int Int_Float_Scale = 10000;

	public const int Hero_Player_ID = 1;

	public const int Base_Success_Prob = 500;

	public const int Event_Option_Virtural = 3;

	public const string Audio_SFX_Open = "Play_SFX_System_UI_Cul_101010_Open";

	public const string Audio_SFX_Back = "Play_SFX_System_UI_Cul_101010_Back";

	public const string Audio_SFX_Memory_Hover = "Play_SFX_System_UI_Cul_104001_Hover_Butterfly";

	public const string Audio_SFX_Memory_Light = "Play_SFX_System_UI_Cul_104001_Memory_Light";

	public const string Audio_SFX_Cultivation_Unlock_101010 = "Play_SFX_System_UI_Cul_101010_Cul_Unlock";

	public const string Audio_SFX_Cultivation_Unlock_104001 = "Play_SFX_System_UI_Cul_104001_Friend_Unlock";

	public const string Audio_SFX_Cultivation_Window = "Play_SFX_System_UI_Cul_101010_Cul_Window";

	public const string Audio_SFX_Cultivation_Level_Up = "Play_SFX_System_UI_Cul_104001_Friend_Levelup";

	public const string Audio_SFX_Training_End_Show = "Play_SFX_System_UI_Cul_101010_Training_End_Show";

	public const string Audio_SFX_Training_End_Unlock = "Play_SFX_System_UI_Cul_101010_Training_End_Unlock";

	public const string Audio_SFX_Training_Skill_Unlock = "Play_SFX_System_UI_Cul_101010_Training_Skill_Unlock";

	public const string Audio_SFX_Training_SidePanel_Open = "Play_SFX_System_UI_Cul_101010_Training_SidePanel_Open";

	public const string Audio_SFX_Training_SidePanel_Close = "Play_SFX_System_UI_Cul_101010_Training_SidePanel_Close";

	public const string Audio_SFX_Training_Fail = "Play_SFX_System_UI_Cul_101010_Training_Fail";

	public const string Audio_SFX_Training_Success = "Play_SFX_System_UI_Cul_101010_Training_Success";

	public const string Audio_SFX_Training_Ability_Upgrade = "Play_SFX_System_UI_Cul_101010_Training_Ability_Upgrade";

	public const string Audio_SFX_Training_Tips = "Play_SFX_System_UI_Cul_101010_Training_Iips";

	public const string Audio_SFX_Training_Clear_Switch = "Play_SFX_System_UI_Cul_101010_Training_Clear_Switch";

	public const string Audio_SFX_Training_Attribute_Upgrade = "Play_SFX_System_UI_Cul_101010_Training_Attribute_Upgrade";

	public const string Audio_SFX_Journey_Open = "Play_SFX_System_UI_Cul_101010_Journey_Open";

	public const string Audio_SFX_Journey_Adventure_Open = "Play_SFX_System_UI_Cul_101010_Journey_Adventure_Open";

	public const string Audio_SFX_Journey_Adventure_Close = "Play_SFX_System_UI_Cul_101010_Journey_Adventure_Close";

	public const string Audio_SFX_Journey_Dialog_Next = "Play_SFX_System_UI_Cul_101010_Journey_Dialogue_Next";

	public const string Audio_SFX_Journey_Difficulty_Check = "Play_SFX_System_UI_Cul_101010_Journey_Difficulty_Check";

	public const string Audio_SFX_Training_Adventure_Success = "Play_SFX_System_UI_Cul_101010_Training_Adventure_Success";

	public const string Audio_SFX_Training_Adventure_Fail = "Play_SFX_System_UI_Cul_101010_Training_Adventure_Fail";

	public const string Audio_SFX_YuanQi_Right = "Play_SFX_System_UI_Cul_101010_YuanQi_Right";

	public const string Audio_SFX_YuanQi_Left = "Play_SFX_System_UI_Cul_101010_YuanQi_Left";

	public const string Audio_SFX_Play_Battle_Result = "Play_SFX_System_HUD_PamiAdventure_Results_Pt";

	public const string Audio_SFX_Stop_Battle_Result = "Stop_SFX_System_HUD_PamiAdventure_Results_Pt";

	public const string Audio_SFX_Battle_Star_Show = "Play_SFX_System_UI_EnTrust_Settlement_Achievement";

	public const string Audio_SFX_Journey_Bond_Success = "Play_SFX_System_UI_Cul_101010_Journey_Bond_Success";

	public const string Audio_SFX_Training_Buff = "Play_SFX_System_UI_Cul_101010_Training_Buff";

	public const string Audio_SFX_Tip_Train_Level_Up = "Play_SFX_System_UI_Cul_104001_Buff_Left_Big";

	public const string Audio_SFX_Tip_Talent_Get = "Play_SFX_System_UI_Cul_104001_Buff_Left_Small";

	public const string Audio_SFX_Tip_Mood_up = "Play_SFX_System_UI_Cul_104001_Mood_Improve";

	public const string Stamina_Color_Low = "#FF6464";

	public const string Stamina_Color_Medium = "#FF9465";

	public const string Stamina_Color_High = "#D0EF86";

	public const float Stamina_Percentage_Medium = 0.35f;

	public const float Stamina_Percentage_High = 0.45f;

	public const string RegisterKey_ExcultivationUnlock = "{0}_Scenario_Excultivation_Unlock_{1}_{2}";

	public const string RegisterKey_SkillUnlock = "{0}_Scenario_Skill_Unlock_{1}";

	public const string RegisterKey_EndingUnlock = "{0}_Scenario_Ending_Unlock_{1}_{2}";

	public const string RegisterKey_TrueEndingViewed = "{0}_Scenario_TrueEndingViewed_{1}";

	public static string GetRegisterKey_TrueEndingViewed(int activityId)
	{
		return ZString.Format("{0}_Scenario_TrueEndingViewed_{1}", AzurWorld.playerMgr.myPlayerId, activityId);
	}
}
