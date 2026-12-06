using System.Collections.Generic;
using Framework.Helper;
using GameLogic.Controller;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class PageDungeonResult_Failure_BuddyPlay : MonoBehaviour
{
	public static readonly int CHARACTER_INTENSITY_COUNT = 3;

	[Header("Animator")]
	public Animator anim;

	[Header("失败特效")]
	public GameObject uiObj_effect;

	private Ctrl_DungeonResult _ctrl_result;

	public void Init()
	{
		_ctrl_result = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DungeonResult>();
		GLMisc.SetActive(uiObj_effect, in_enable: false);
		GLMisc.SetActive(gameObject, in_enable: true);
		anim.SetBool("Show", value: true);
	}

	public void Anim_ShowTitle()
	{
		anim.SetBool("ShowTitle", value: true);
		GLMisc.SetActive(uiObj_effect, in_enable: true);
	}

	public void CB_Retry()
	{
		_ctrl_result.RP_Retry();
	}

	public void CB_Quit()
	{
		_ctrl_result.RP_QuitLevel();
	}

	public void CB_CheckStatistics()
	{
		List<DCombater> list = new List<DCombater>();
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam != null && manualCombatTeam.Members != null)
		{
			for (int i = 0; i < manualCombatTeam.Members.Count; i++)
			{
				list.Add(manualCombatTeam.Members.get_Item(i).combater);
			}
		}
		CommonUI.ShowStatistics(list);
	}
}
