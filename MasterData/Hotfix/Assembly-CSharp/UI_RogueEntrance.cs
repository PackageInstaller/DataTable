using System.Collections.Generic;
using System.Text;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class UI_RogueEntrance : UIBase
{
	private static readonly string RANK_ENTRANCE_BG = "AreaEntrance";

	private static readonly string ROGUE_PATH = "Rogue";

	private static readonly string ROGUE_RANK_NAME = "RANK ";

	[Header("背景")]
	public UITexture uiTexture_bg;

	[Header("boss名称")]
	public UILabel uiLabel_boss;

	[Header("关卡节点")]
	public UINode_diff uiNode_diff;

	[Header("关卡列表")]
	public UIGrid uiGrid_addtoM;

	public UIGrid uiGrid_addtoL;

	[Header("关卡信息")]
	public UILabel uiLabel_title;

	public UILabel uiLabel_score;

	public UI2DSprite[] arrSprite_rank = new UI2DSprite[4];

	public UIGrid uiGrid_rewardFirst;

	public UIGrid uiGrid_rewardExtra;

	public UIGrid uiGrid_rewardCustom;

	public UILabel uiLabel_restTime;

	[Header("未解锁")]
	public Transform uiTrans_lockNode;

	public Transform uiTrans_btnStart;

	public UILabel uiLabel_lock;

	[Header("推荐")]
	public Transform uiTrans_suggestNode;

	public UILabel uiLabel_suggest;

	[Header("引导关卡隐藏")]
	public GameObject uiObj_rewardCustom;

	public GameObject uiObj_line;

	public GameObject uiObj_extraDrop;

	public GameObject uiObj_actCoin;

	public Component_Coin compCoin;

	private Ctrl_Rogue _ctrl_rogue;

	private List<UINode_diff> _listNode_diff = new List<UINode_diff>();

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_InitDungeonData>(CallBack_InitDungeonData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshRogueInfo>(CallBack_RefreshRogueInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Rogue_RefreshDungeonExtraDrop>(CallBack_RefreshExtraDrop);
		GLMisc.SetActive(uiNode_diff.gameObject, in_enable: false);
		(bool drop, int actId) tuple = Singleton<ActivityCharacterManager>.Get().IsExtraDrop();
		bool item = tuple.drop;
		int item2 = tuple.actId;
		GameData_Item actCoin = Singleton<ActivityCharacterManager>.Get().GetActCoin(item2);
		if ((actCoin != null) & item)
		{
			compCoin.SetItemId(actCoin.ID);
			GLMisc.SetActive(uiObj_actCoin, in_enable: true);
		}
		else
		{
			GLMisc.SetActive(uiObj_actCoin, in_enable: false);
		}
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_Rogue_EntranceTitle", PrefabName);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_InitDungeonData>(CallBack_InitDungeonData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshRogueInfo>(CallBack_RefreshRogueInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshRestTime>(CallBack_RefreshRestTime);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Rogue_RefreshDungeonExtraDrop>(CallBack_RefreshExtraDrop);
		ClearDiffNode();
		_listNode_diff = null;
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		SetAnimState("enable", val: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		_ctrl_rogue.RP_InitDungeonData();
	}

	public void CB_ClickEnterRogue()
	{
		SetAnimState("enable", val: false);
		DelayInvoke(0.5f, () =>
		{
			_ctrl_rogue.RP_EnterEntrance();
		});
	}

	public void SelectDiff(GameData_Rogue rogueData)
	{
		_ctrl_rogue.RP_SelectDifficult(rogueData);
	}

	private void CallBack_RefreshRestTime(long tick)
	{
		GLMisc.SetText(uiLabel_restTime, GLMisc.GetRemainDay(tick / 1000));
	}

	private void CallBack_RefreshExtraDrop(bool isExtra)
	{
		GLMisc.SetActive(uiObj_extraDrop, isExtra);
	}

	private void CallBack_InitDungeonData(int rank, List<GameData_Rogue> rogueDatas)
	{
		if (rogueDatas == null)
		{
			return;
		}
		ClearDiffNode();
		for (int i = 0; i < rogueDatas.Count; i++)
		{
			UINode_diff uINode_diff = Object.Instantiate(uiNode_diff);
			uINode_diff.RefreshInfo(rogueDatas.get_Item(i), this);
			GLMisc.SetActive(uINode_diff.gameObject, in_enable: true);
			_listNode_diff.Add(uINode_diff);
		}
		if (_listNode_diff.Count <= 5)
		{
			for (int j = 0; j < rogueDatas.Count; j++)
			{
				_listNode_diff.get_Item(j).transform.parent = uiGrid_addtoM.transform;
				_listNode_diff.get_Item(j).transform.localScale = Vector3.one;
				Misc.SetLayer(_listNode_diff.get_Item(j).gameObject, uiGrid_addtoM.gameObject.layer);
			}
			uiGrid_addtoM.Reposition();
		}
		else
		{
			for (int k = 0; k < rogueDatas.Count; k++)
			{
				_listNode_diff.get_Item(k).transform.parent = uiGrid_addtoL.transform;
				_listNode_diff.get_Item(k).transform.localScale = Vector3.one;
				Misc.SetLayer(_listNode_diff.get_Item(k).gameObject, uiGrid_addtoL.gameObject.layer);
			}
			uiGrid_addtoL.Reposition();
		}
		for (int l = 0; l < arrSprite_rank.Length; l++)
		{
			arrSprite_rank[l].color = CommonColor.GetRougeRankColor(rank);
		}
		uiTexture_bg.mainTexture = GLMisc.LoadUITexture(RANK_ENTRANCE_BG + rank, ROGUE_PATH);
	}

	private void CallBack_RefreshRogueInfo(GameData_Rogue rogueData)
	{
		if (rogueData != null)
		{
			RefreshBossName(rogueData);
			RefreshSelect(rogueData);
			RefreshTitle(rogueData);
			RefreshReward(rogueData);
			RefreshLock(rogueData);
		}
	}

	private void RefreshBossName(GameData_Rogue rogueData)
	{
		if (rogueData == null)
		{
			return;
		}
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(rogueData.BossShow.ToInt());
		if (data != null)
		{
			string[] array = data.alias.Split('|');
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < 10; i++)
			{
				stringBuilder.Append(array[0]);
				stringBuilder.Append(" ");
			}
			uiLabel_boss.text = stringBuilder.ToString();
		}
	}

	private void RefreshSelect(GameData_Rogue rogueData)
	{
		if (rogueData != null)
		{
			for (int i = 0; i < _listNode_diff.Count; i++)
			{
				_listNode_diff.get_Item(i).RefreshSelect(rogueData.Difficulty);
			}
		}
	}

	private void RefreshTitle(GameData_Rogue rogueData)
	{
		if (rogueData != null)
		{
			GLMisc.SetText(uiLabel_title, ROGUE_RANK_NAME + rogueData.Area);
			GLMisc.SetText(uiLabel_score, rogueData.Score.ToString());
		}
	}

	private void RefreshReward(GameData_Rogue rogueData)
	{
		GLMisc.HideAllChild(uiGrid_rewardFirst.gameObject.transform);
		GLMisc.ReleaseChildItems(uiGrid_rewardFirst.gameObject.transform);
		bool gained = ((rogueData.RewardState != 0) ? Singleton<RogueManager>.Get().CheckRogueDiffClear(rogueData.Area, rogueData.Difficulty - 1) : Singleton<RogueManager>.Get().CheckRogueDiffClear(rogueData.Area, rogueData.Difficulty));
		List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(rogueData.Items);
		for (int i = 0; i < list.Count; i++)
		{
			int x = list.get_Item(i).x;
			GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(x);
			if (data != null)
			{
				UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiGrid_rewardFirst.gameObject.transform);
				uIComponent.RefreshData(data, list.get_Item(i).y, () =>
				{
					CommonUI.ShowCommonItemTips(data);
				});
				uIComponent.RefreshFirst(isFirstType: true);
				uIComponent.RefreshGained(gained);
			}
		}
		uiGrid_rewardFirst.Reposition();
		GLMisc.HideAllChild(uiGrid_rewardExtra.gameObject.transform);
		GLMisc.ReleaseChildItems(uiGrid_rewardExtra.gameObject.transform);
		List<VecInt2> list2 = GLMisc.ParseMultiVec2FromStr_noCache(rogueData.ExtrItems);
		if (Singleton<ActivityCharacterManager>.Get().IsExtraDrop().drop)
		{
			for (int num = 0; num < list2.Count; num++)
			{
				int x2 = list2.get_Item(num).x;
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(x2);
				if (data2 != null)
				{
					UIComponent_RewardItem uIComponent2 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiGrid_rewardExtra.gameObject.transform);
					uIComponent2.RefreshData(data2, -1, () =>
					{
						CommonUI.ShowCommonItemTips(data2);
					});
					uIComponent2.RefreshExtra(isExtra: true);
				}
			}
		}
		List<int> list3 = rogueData.ExtrDrop.ParseIntFromStr_noCache();
		for (int num2 = 0; num2 < list3.Count; num2++)
		{
			int id = list3.get_Item(num2);
			GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(id);
			if (data3 != null)
			{
				UIComponent_RewardItem uIComponent3 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiGrid_rewardExtra.gameObject.transform);
				uIComponent3.RefreshData(data3, -1, () =>
				{
					CommonUI.ShowCommonItemTips(data3);
				});
				uIComponent3.RefreshFirst(isFirstType: false);
			}
		}
		uiGrid_rewardExtra.Reposition();
		if (rogueData.Special == 0)
		{
			GLMisc.SetActive(uiObj_rewardCustom, in_enable: true);
			GLMisc.SetActive(uiObj_line, in_enable: true);
			GLMisc.HideAllChild(uiGrid_rewardCustom.gameObject.transform);
			GLMisc.ReleaseChildItems(uiGrid_rewardCustom.gameObject.transform);
			List<VecInt2> list4 = GLMisc.ParseMultiVec2FromStr_noCache(rogueData.BadgeDrop);
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				int x3 = list4.get_Item(num3).x;
				if (x3 == 4006)
				{
					continue;
				}
				GameData_Item data4 = Singleton<DataHub>.Get().GetData<GameData_Item>(x3);
				if (data4 != null)
				{
					UIComponent_RewardItem uIComponent4 = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiGrid_rewardCustom.gameObject.transform);
					uIComponent4.RefreshData(data4, -1, () =>
					{
						CommonUI.ShowCommonItemTips(data4);
					});
					uIComponent4.RefreshFirst(isFirstType: false);
				}
			}
			uiGrid_rewardCustom.Reposition();
		}
		else
		{
			GLMisc.SetActive(uiObj_rewardCustom, in_enable: false);
			GLMisc.SetActive(uiObj_line, in_enable: false);
		}
	}

	private void RefreshLock(GameData_Rogue dataRogue)
	{
		if (dataRogue == null)
		{
			return;
		}
		if (Singleton<RogueManager>.Get().CheckRogueDiffUnlock(dataRogue))
		{
			GLMisc.SetActive(uiTrans_btnStart, in_enable: true);
			GLMisc.SetActive(uiTrans_lockNode, in_enable: false);
			GLMisc.SetActive(uiTrans_suggestNode, in_enable: true);
			GLMisc.SetText(uiLabel_suggest, GLMisc.StringText("UI_RogueChallengeDetail__level") + dataRogue.SuggestLevel);
			return;
		}
		GLMisc.SetActive(uiTrans_btnStart, in_enable: false);
		GLMisc.SetActive(uiTrans_lockNode, in_enable: true);
		GLMisc.SetActive(uiTrans_suggestNode, in_enable: false);
		bool flag = Singleton<PlayerManager>.Get().Master.Level < dataRogue.unlockLevel;
		bool flag2 = CheckRoguePreDiffUnlock(dataRogue);
		if (flag & flag2)
		{
			string[] array = dataRogue.preCondition.Split('|');
			if (array.Length >= 2)
			{
				int.TryParse(array[0], out var _);
				int.TryParse(array[1], out var result2);
				if (result2 == 0)
				{
					GLMisc.SetText(uiLabel_lock, GLMisc.StringText("UI_RogueTeachLock1", array[0], dataRogue.unlockLevel.ToString()));
				}
				else
				{
					GLMisc.SetText(uiLabel_lock, GLMisc.StringText("UI_DailyBossText5", array[0], array[1], dataRogue.unlockLevel.ToString()));
				}
			}
		}
		else if (flag && !flag2)
		{
			GLMisc.SetText(uiLabel_lock, GLMisc.StringText("UI_DailyBossText4", dataRogue.unlockLevel.ToString()));
		}
		else
		{
			if (!(!flag & flag2))
			{
				return;
			}
			string[] array2 = dataRogue.preCondition.Split('|');
			if (array2.Length >= 2)
			{
				int.TryParse(array2[0], out var _);
				int.TryParse(array2[1], out var result4);
				if (result4 == 0)
				{
					GLMisc.SetText(uiLabel_lock, GLMisc.StringText("UI_RogueTeachLock2", array2[0]));
				}
				else
				{
					GLMisc.SetText(uiLabel_lock, GLMisc.StringText("UI_DailyBossText8", array2[0], array2[1]));
				}
			}
		}
	}

	private bool CheckRoguePreDiffUnlock(GameData_Rogue dataRogue)
	{
		if (!string.IsNullOrEmpty(dataRogue.preCondition))
		{
			string[] array = dataRogue.preCondition.Split('|');
			if (array.Length >= 2)
			{
				int.TryParse(array[0], out var result);
				int.TryParse(array[1], out var result2);
				return !Singleton<RogueManager>.Get().CheckRogueDiffClear(result, result2);
			}
		}
		return true;
	}

	private void ClearDiffNode()
	{
		if (_listNode_diff != null)
		{
			for (int i = 0; i < _listNode_diff.Count; i++)
			{
				Object.Destroy(_listNode_diff.get_Item(i).gameObject);
			}
			_listNode_diff.Clear();
		}
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
