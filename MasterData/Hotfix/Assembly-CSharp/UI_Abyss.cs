using System;
using System.Collections.Generic;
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
using HttpProto;
using Unity.Mathematics;
using UnityEngine;

public class UI_Abyss : UIBase
{
	public UILabel label_time;

	[Header("当前小组")]
	public UILabel label_groupInfo;

	[Header("段位信息")]
	public UILabel label_rank;

	public UITexture texture_rank;

	public ParticleSystemRenderer particle_flag;

	public UILabel label_score;

	[Header("排名")]
	public UILabel label_topInfo;

	[Header("环境信息")]
	public UILabel label_effect;

	[Header("底部按钮")]
	public Transform trans_ready;

	public Transform trans_enterBtn;

	public Transform trans_rewardRed;

	public GameObject[] uiObj_effects_bot;

	public GameObject[] uiObj_effects_top;

	public GameObject uiObj_detail;

	[Header("印记")]
	public UINode_abyssStamp uiNode_stampInst;

	public UIGrid uiGrid_stamp;

	private Ctrl_Abyss ctrl_Abyss;

	private Ctrl_AbyssArea ctrl_AbyssArea;

	public override void Init()
	{
		base.Init();
		ctrl_Abyss = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Abyss>();
		ctrl_AbyssArea = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Abyss_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Abyss_RefreshTop>(CallBack_RefreshTop);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshAbyssRed);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Abyss_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Abyss_RefreshTop>(CallBack_RefreshTop);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_Abyss_RewardRed>(CallBack_RefreshAbyssRed);
	}

	public override void RequestData()
	{
		base.RequestData();
		CallBack_RefreshTop(-1);
		ctrl_Abyss.RequestData();
		RefreshAbyssSeasonTime();
		RefreshAbyssEffect();
		RefreshBottomBtn();
		RefreshAbyssHelp();
		RefreshStampInfo();
		CallBack_RefreshAbyssRed();
	}

	public override void BackRefreshUI()
	{
		base.BackRefreshUI();
		RefreshAbyssSeasonTime();
		RefreshStampInfo();
	}

	public override void OpenAnimCompleted()
	{
		base.OpenAnimCompleted();
		PlayAnim("UI_Abyss_Loop", 1);
	}

	private void RefreshAbyssSeasonTime()
	{
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			DateTime dateTime = GLMisc.ParseTimeFormStr(abyssSeasonData.EndTime);
			DateTime dateTime2 = GLMisc.ParseTimeFormStr(abyssSeasonData.StartTime);
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			ClearOnceDelayFunc();
			if (serverTime_dt < dateTime2)
			{
				TimeSpan remainTime = dateTime2 - serverTime_dt;
				GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText15", GLMisc.ParseTimeStrDHM(remainTime)));
				float y = (float)remainTime.TotalSeconds;
				DelayInvokeOnce(math.max(1f, y), (float pass, float delta) =>
				{
					TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
					TimeSpan timeSpan2 = remainTime - timeSpan;
					GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText15", GLMisc.ParseTimeStrDHM(timeSpan2)));
				}, () =>
				{
					GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText14"));
				});
			}
			else
			{
				TimeSpan endTime = dateTime - serverTime_dt;
				GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(endTime)));
				float y2 = (float)endTime.TotalSeconds;
				DelayInvokeOnce(math.max(1f, y2), (float pass, float delta) =>
				{
					TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
					TimeSpan timeSpan2 = endTime - timeSpan;
					GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(timeSpan2)));
				}, () =>
				{
					GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText14"));
				});
			}
		}
		else
		{
			GLMisc.SetText(label_time, "");
		}
	}

	private void CallBack_RefreshPanel(ProtoData_Abyss_season current, List<ProtoData_Abyss_groupPlayerInfo> playerInfos, int myRanking)
	{
		if (current != null)
		{
			GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(current.rank);
			bool active = true;
			if (data == null)
			{
				data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(1);
				active = false;
			}
			int abyssRankScore = Singleton<AbyssManager>.Get().GetAbyssRankScore(current.rank);
			RefreshSelfRankInfo(data, active, abyssRankScore, playerInfos);
		}
	}

	private void CallBack_RefreshTop(int top)
	{
		if (top > 0)
		{
			GLMisc.SetText(label_topInfo, top.ToString());
		}
		else
		{
			GLMisc.SetText(label_topInfo, "--");
		}
	}

	private void RefreshStampInfo()
	{
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			string[] array = abyssSeasonData.OpenTags.Split('|');
			List<int> list = new List<int>();
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result))
				{
					list.Add(result);
				}
			}
			List<(GameData_AbyssStamp, bool)> list2 = new List<(GameData_AbyssStamp, bool)>();
			List<GameData_AbyssStamp> list3 = new List<GameData_AbyssStamp>();
			List<ProtoData_Item> itemOfType = Singleton<PlayerManager>.Get().Master.PackageSubSystem.GetItemOfType(701);
			for (int j = 0; j < itemOfType.Count; j++)
			{
				GameData_AbyssStamp abyssStampByCItemId = DataMisc.GetAbyssStampByCItemId(itemOfType.get_Item(j).cItemId);
				if (abyssStampByCItemId != null)
				{
					list3.Add(abyssStampByCItemId);
				}
			}
			for (int k = 0; k < list.Count; k++)
			{
				int num = list.get_Item(k);
				bool flag = false;
				for (int num2 = list3.Count - 1; num2 >= 0; num2--)
				{
					if (list3.get_Item(num2).tag == num)
					{
						flag = true;
						list2.Add((list3.get_Item(num2), true));
						break;
					}
				}
				if (!flag)
				{
					List<GameData_AbyssStamp> abyssStampByTag = DataMisc.GetAbyssStampByTag(num);
					if (abyssStampByTag.Count > 0)
					{
						list2.Add((abyssStampByTag.get_Item(0), false));
					}
				}
			}
			if (list2.Count > 0)
			{
				Misc.ClearAllChildren(uiGrid_stamp.gameObject.transform);
				GLMisc.SetActive(uiGrid_stamp.gameObject, in_enable: true);
				for (int l = 0; l < list2.Count; l++)
				{
					GLMisc.Clone(uiNode_stampInst.transform, uiGrid_stamp.gameObject.transform).GetComponent<UINode_abyssStamp>().RefreshData(list2.get_Item(l).Item1, list2.get_Item(l).Item2);
				}
				uiGrid_stamp.Reposition();
			}
			else
			{
				GLMisc.SetActive(uiGrid_stamp.gameObject, in_enable: false);
			}
		}
		else
		{
			GLMisc.SetActive(uiGrid_stamp.gameObject, in_enable: false);
		}
	}

	private void RefreshGroupInfo(List<ProtoData_Abyss_groupPlayerInfo> playerInfos, bool active)
	{
		if ((playerInfos != null) & active)
		{
			GLMisc.SetText(label_groupInfo, GLMisc.StringText("UI_Abyss_playerCount", playerInfos.Count.ToString()));
		}
		else
		{
			GLMisc.SetText(label_groupInfo, "--");
		}
	}

	private void RefreshSelfRankInfo(GameData_AbyssRank abyssRank, bool active, int score, List<ProtoData_Abyss_groupPlayerInfo> playerInfos)
	{
		SetRankName(abyssRank, active);
		GLMisc.SetUITexture(texture_rank, GLMisc.LoadUITexture(abyssRank.Icon, "Abyss"));
		GLMisc.SetTextureGray(texture_rank.gameObject, !active);
		particle_flag.material.mainTexture = GLMisc.LoadUITexture("Flag" + abyssRank.ID, "Abyss");
		GLMisc.SetActive(particle_flag.gameObject, active);
		GLMisc.SetText(label_score, score.ToString());
		RefreshGroupInfo(playerInfos, active);
	}

	private void SetRankName(GameData_AbyssRank abyssRank, bool active)
	{
		GLMisc.SetText(label_rank, active ? abyssRank.Name : GLMisc.StringText("UI_Abyss_NoRank"));
		GLMisc.SetAbyssLabelEffectColor(label_rank, abyssRank.ID);
		GLMisc.SetActive(uiObj_effects_bot, in_enable: false);
		if (active)
		{
			for (int i = 0; i < uiObj_effects_bot.Length; i++)
			{
				if (abyssRank.ID == i + 2)
				{
					GLMisc.SetActive(uiObj_effects_bot[i], in_enable: true);
				}
			}
		}
		GLMisc.SetActive(uiObj_effects_top, in_enable: false);
		if (!active)
		{
			return;
		}
		for (int j = 0; j < uiObj_effects_top.Length; j++)
		{
			if (abyssRank.ID == j + 2)
			{
				GLMisc.SetActive(uiObj_effects_top[j], in_enable: true);
			}
		}
	}

	private void RefreshBottomBtn()
	{
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			DateTime serverTime_dt = Misc.GetServerTime_dt();
			DateTime value = GLMisc.ParseTimeFormStr(abyssSeasonData.EndTime);
			DateTime value2 = GLMisc.ParseTimeFormStr(abyssSeasonData.StartTime);
			if (serverTime_dt.CompareTo(value2) > 0 && serverTime_dt.CompareTo(value) < 0)
			{
				GLMisc.SetActive(trans_enterBtn, in_enable: true);
				GLMisc.SetActive(trans_ready, in_enable: false);
				return;
			}
		}
		GLMisc.SetActive(trans_enterBtn, in_enable: false);
		GLMisc.SetActive(trans_ready, in_enable: true);
	}

	private void RefreshAbyssEffect()
	{
		if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
		{
			GLMisc.SetText(label_effect, GLMisc.StringText("UI_AbyssText13", Singleton<AbyssManager>.Get().AbyssSeasonData.EffectName));
		}
		else
		{
			GLMisc.SetText(label_effect, "");
		}
	}

	private void RefreshAbyssHelp()
	{
		List<GameData_Help> pageHelp = DataMisc.GetPageHelp(PrefabName);
		GLMisc.SetActive(uiObj_detail, pageHelp != null);
	}

	public void CB_ClickEffectViewBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_AbyssEffect });
		GameData_AbyssSeason abyssSeasonData = Singleton<AbyssManager>.Get().AbyssSeasonData;
		if (abyssSeasonData != null)
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(abyssSeasonData.EffectName, abyssSeasonData.EffectDesc);
		}
		else
		{
			Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssEnvPop_RefreshData>()?.Invoke(string.Empty, string.Empty);
		}
	}

	private void CallBack_RefreshAbyssRed()
	{
		bool active = Singleton<RedManager>.Get().CheckHaveAbyssRewardCanGet();
		GLMisc.SetRedPoint(trans_rewardRed, active, 60, 60);
	}

	public void CB_ClickWhyNone()
	{
		CommonUI.ShowConfirmTips(Localization.Get("UI_Abyss_NoStampReseason"), Localization.Get("UI_Abyss_Stamp"), null, clickSpace: false);
	}

	public void CB_ClickViewBtn()
	{
		ctrl_Abyss.RP_ShowView();
	}

	public void CB_ClickGotoChallengeBtn()
	{
		ctrl_AbyssArea.RP_EnterAbyssArea(1);
	}

	public void CB_ClickRankBtn()
	{
		ctrl_Abyss.RP_ShowTopTank();
	}

	public void CB_ClickShopBtn()
	{
		HelperGotoUI.Go(3 + ";2;2");
	}

	public void CB_ClickRewardBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssBounsReward });
	}

	public void CB_ShowSettleRewardBtn()
	{
		Singleton<AbyssManager>.Get().OpenAbyssSettleRewardPanel();
	}

	public void CB_CheckDetail()
	{
		CommonUI.ShowPageHelp(DataMisc.GetPageHelp(PrefabName));
	}

	public void CB_OpenStampPackage()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssStamp });
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
