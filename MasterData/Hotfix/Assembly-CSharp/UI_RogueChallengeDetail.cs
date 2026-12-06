using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RogueChallengeDetail : UIBase
{
	public static readonly int MAX_TEAM_MEMBER = 3;

	private static readonly int _MAX_ELEMENT_TYPE_PER = 3;

	private static readonly string BOSS_TEXTURE_PATH = "Rogue/boss";

	private static readonly string ENEMY_ELEMENT = "element";

	[Header("\ufffd\ufffd\ufffd\ufffd")]
	public UILabel uiLabel_name;

	public UILabel uiLabel_diff;

	public UILabel uiLabel_diffTitle;

	public UILabel uiLabel_recLevel;

	public GameObject[] uiArrObj_recommandElement = new GameObject[_MAX_ELEMENT_TYPE_PER];

	public UI2DSprite[] uiArrSprite_recommandElement = new UI2DSprite[_MAX_ELEMENT_TYPE_PER];

	[Header("\ufffd\ufffd\ufffd\ufffd")]
	public GameObject uiObj_bossNode;

	public UITexture uiTexture_bossIcon;

	[Header("\ufffd\ufffd\ufffd\ufffd")]
	public GameObject uiObj_enemyNode;

	public UICtrl_enemyList uiCtrl_enemyList;

	[Header("\ufffd\ufffd\ufffd\ufffd")]
	public UIComponent_buddy[] uiArrScript_buddy = new UIComponent_buddy[MAX_TEAM_MEMBER];

	public UIComponent_buddy uiScript_assist;

	public GameObject[] arrObj_empty = new GameObject[MAX_TEAM_MEMBER];

	[Header("弱点提示")]
	public GameObject uiObj_tip;

	private Ctrl_RogueEntrance _ctrl;

	private Ctrl_Rogue _ctrl_rogue;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEntrance_RefreshDungeonInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEntrance_RefreshBossInfo>(CallBack_RefreshBossInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEntrance_RefreshEnemyInfo>(CallBack_RefreshEnemyInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueEntrance_RefreshTeamInfo>(CallBakc_RefreshTeamInfo);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RogueEntrance>();
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl.RP_RequestData();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RogueChallengeDetail__team", PrefabName);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEntrance_RefreshDungeonInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEntrance_RefreshBossInfo>(CallBack_RefreshBossInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEntrance_RefreshEnemyInfo>(CallBack_RefreshEnemyInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueEntrance_RefreshTeamInfo>(CallBakc_RefreshTeamInfo);
	}

	public void CB_SetTeam()
	{
		_ctrl.RP_SetTeam();
	}

	public void CB_GoFight()
	{
		_ctrl_rogue.RP_EnterRogue();
	}

	public void CB_BossInfo()
	{
		_ctrl.RP_CheckBossInfo();
	}

	private void CallBack_RefreshInfo(GameData_Rogue rogueData)
	{
		if (rogueData == null)
		{
			return;
		}
		uiLabel_name.text = rogueData.Name;
		if (rogueData.Difficulty == 0)
		{
			uiLabel_diff.text = "01";
			uiLabel_diffTitle.text = GLMisc.StringText("Prefab_AutoExportText530");
		}
		else
		{
			uiLabel_diff.text = rogueData.Difficulty.ToString("00");
			uiLabel_diffTitle.text = GLMisc.StringText("Prefab_AutoExportText530");
		}
		uiLabel_recLevel.text = rogueData.SuggestLevel.ToString();
		List<int> dungeonWeak = rogueData.DungeonWeak;
		for (int i = 0; i < _MAX_ELEMENT_TYPE_PER; i++)
		{
			if (dungeonWeak != null && i < dungeonWeak.Count)
			{
				uiArrSprite_recommandElement[i].sprite2D = MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite(ENEMY_ELEMENT + dungeonWeak.get_Item(i));
				uiArrSprite_recommandElement[i].color = CommonColor.GetElementColor(dungeonWeak.get_Item(i));
				GLMisc.SetActive(uiArrObj_recommandElement[i], in_enable: true);
			}
			else
			{
				GLMisc.SetActive(uiArrObj_recommandElement[i], in_enable: false);
			}
		}
	}

	private void CallBack_RefreshBossInfo(GameData_DungeonEnemy bossData)
	{
		if (bossData != null)
		{
			uiTexture_bossIcon.mainTexture = GLMisc.LoadUITexture(bossData.icon, BOSS_TEXTURE_PATH);
		}
	}

	private void CallBack_RefreshEnemyInfo(List<GameData_DungeonEnemy> listEnemyData)
	{
		if (listEnemyData != null)
		{
			uiCtrl_enemyList.RefreshData(listEnemyData, (GameData_DungeonEnemy data) =>
			{
				_ctrl.RP_CheckEnemyInfo(data);
			});
			uiCtrl_enemyList.RefreshSelect(-1);
		}
	}

	private void CallBakc_RefreshTeamInfo(List<CompTeammateData> listCompTeam, CompTeammateData assist, bool reach, bool adapted)
	{
		adapted = true;
		if (listCompTeam != null)
		{
			for (int i = 0; i < MAX_TEAM_MEMBER; i++)
			{
				if (i < listCompTeam.Count && listCompTeam.get_Item(i).Valid())
				{
					GLMisc.SetActive(uiArrScript_buddy[i].gameObject, in_enable: true);
					GLMisc.SetActive(arrObj_empty[i], in_enable: false);
					uiArrScript_buddy[i].RefreshData(listCompTeam.get_Item(i).buddy);
					uiArrScript_buddy[i].RefreshSelect(select: false);
				}
				else
				{
					GLMisc.SetActive(uiArrScript_buddy[i].gameObject, in_enable: false);
					GLMisc.SetActive(arrObj_empty[i], in_enable: true);
				}
			}
		}
		else
		{
			for (int j = 0; j < MAX_TEAM_MEMBER; j++)
			{
				GLMisc.SetActive(uiArrScript_buddy[j].gameObject, in_enable: false);
				GLMisc.SetActive(arrObj_empty[j], in_enable: true);
			}
		}
		if (assist.Valid())
		{
			GLMisc.SetActive(uiScript_assist.gameObject, in_enable: true);
			uiScript_assist.RefreshData(assist.buddy);
			uiScript_assist.RefreshSelect(select: false);
		}
		else
		{
			GLMisc.SetActive(uiScript_assist.gameObject, in_enable: false);
		}
		if (reach)
		{
			uiLabel_recLevel.color = CommonColor.C_D0FF95;
		}
		else
		{
			uiLabel_recLevel.color = CommonColor.C_FF0000;
		}
		GLMisc.SetActive(uiObj_tip, !adapted);
	}
}
