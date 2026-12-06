using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.WorldModule;
using UnityEngine;

namespace GameLogic.UI;

public class UI_LevelResult_pageLose : MonoBehaviour
{
	private static readonly int _NUMBER_FAIL_GOTO_TIP = 4;

	private static readonly int _TRAIT_COUNT = 3;

	public UILabel uiLabel_hitNum;

	public UILabel uiLabel_timeNum;

	public UILabel uiLabel_attack;

	public UILabel uiLabel_hp;

	public GameObject[] arrObj_traits = new GameObject[_TRAIT_COUNT];

	public UILabel[] arrLabel_traits = new UILabel[_TRAIT_COUNT];

	public UI2DSprite[] arrSprite_traits = new UI2DSprite[_TRAIT_COUNT];

	public GameObject uiObj_retryBtn;

	public FailGotoTip[] uiScript_failTip = new FailGotoTip[_NUMBER_FAIL_GOTO_TIP];

	public void CB_again()
	{
		MonoSingleton<DungeonSwitchMgr>.Get().LevelAgain();
	}

	public void CB_quit()
	{
		MonoSingleton<DungeonSwitchMgr>.Get().QuitLevel();
	}

	public void RefreshData(DungeonContext in_context)
	{
		setScoreShow(in_context);
		uiObj_retryBtn.SetActive(value: true);
		string[] array = in_context.DungeonGameData.failGoto.Split('|');
		for (int i = 0; i < uiScript_failTip.Length; i++)
		{
			if (i < array.Length && !string.IsNullOrEmpty(array[i]))
			{
				uiScript_failTip[i].gameObject.SetActive(value: true);
				uiScript_failTip[i].Init(array[i]);
			}
			else
			{
				uiScript_failTip[i].gameObject.SetActive(value: false);
			}
		}
	}

	private void setScoreShow(DungeonContext in_context)
	{
		if (Singleton<DataHub>.Get().GetData<GameData_Dungeon>(in_context.DungeonId) != null)
		{
			_ = in_context.MasterCombo;
			int masterBeHit = in_context.MasterBeHit;
			int dungeonPassTime = in_context.DungeonPassTime;
			UILabel uILabel = uiLabel_hitNum;
			string in_formatStr = "{0}";
			int num = masterBeHit;
			IncreaseNumber increaseNumber = uILabel.gameObject.SafeAddComponent<IncreaseNumber>();
			if (increaseNumber != null)
			{
				increaseNumber.SetNumber(uILabel, in_formatStr, 0L, num, null, 1.6f);
			}
			uILabel = uiLabel_timeNum;
			in_formatStr = "{0}";
			num = dungeonPassTime;
			increaseNumber = uILabel.gameObject.SafeAddComponent<IncreaseNumber>();
			if (increaseNumber != null)
			{
				increaseNumber.SetTime(uILabel, in_formatStr, 0, num, null, 1.6f);
			}
		}
	}
}
