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

public class UI_AbyssTopRank : UIBase
{
	public GameObject btn_rank;

	[Header("上期信息")]
	public GameObject uiObj_time;

	public GameObject uiObj_rankRewardBtn;

	public NewCommonLoopScrollList loopScrollList;

	public UILabel label_time;

	public GameObject uiObj_group;

	public UILabel label_group;

	public AbyssRankItem abyssTopRankItem_self;

	public AbyssTop3RankItem[] abyssTopRankItem_top3 = new AbyssTop3RankItem[3];

	public DEffect_Toggle dEffect_toggleRank;

	private List<ProtoData_Abyss_groupPlayerInfo> _playerInfoList = new List<ProtoData_Abyss_groupPlayerInfo>();

	private Ctrl_Abyss ctrl_Abyss;

	private bool _isLast;

	private bool _total;

	public override void Init()
	{
		base.Init();
		ctrl_Abyss = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Abyss>();
		loopScrollList.refreshFunc = RefreshPlayerInfoItem;
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssTopRank_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssTopRank_RefreshSelf>(RefreshSelf);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssTopRank_ShowLast>(RefreshLast);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssTopRank_RefreshTop>(RefreshTop);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssTopRank_RefreshPanel>(RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssTopRank_RefreshSelf>(RefreshSelf);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssTopRank_ShowLast>(RefreshLast);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssTopRank_RefreshTop>(RefreshTop);
		GameTimer.ClearOnce("UI_AbyssTopRank_RefreshAbyssTime", ignoreAction: true);
	}

	public override void RequestData()
	{
		base.RequestData();
		int num = 0;
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			num = abyssSeasonInfo.rank;
		}
		if (num > 0)
		{
			GLMisc.SetActive(btn_rank, in_enable: true);
			dEffect_toggleRank.SwitchTo(0, null, noSlideAnim: true);
			_total = false;
			RefreshAbyssSeasonTime();
			RefreshAbyssSeasonGroup();
			ctrl_Abyss.RP_RequestAreaRankData();
		}
		else
		{
			GLMisc.SetActive(btn_rank, in_enable: false);
			dEffect_toggleRank.SwitchTo(1, null, noSlideAnim: true);
			_total = true;
			RefreshAbyssSeasonTime();
			RefreshAbyssSeasonGroup();
			ctrl_Abyss.RP_RequestTotalRankData();
		}
	}

	private void RefreshAbyssSeasonTime()
	{
		if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
		{
			TimeSpan endTime = Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime();
			GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(endTime)));
			float y = (float)endTime.TotalSeconds;
			GameTimer.ClearOnce("UI_AbyssTopRank_RefreshAbyssTime", ignoreAction: true);
			GameTimer.CreateOnce("UI_AbyssTopRank_RefreshAbyssTime", math.max(1f, y), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(timeSpan2)));
			}, () =>
			{
				GLMisc.SetText(label_time, GLMisc.StringText("CS_AutoExportText_1011"));
			});
		}
		else
		{
			GLMisc.SetText(label_time, "");
		}
	}

	private void RefreshAbyssSeasonGroup()
	{
		if (_total)
		{
			GLMisc.SetActive(uiObj_group, in_enable: false);
			return;
		}
		GLMisc.SetActive(uiObj_group, in_enable: true);
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(abyssSeasonInfo.rank);
			if (data != null)
			{
				GLMisc.SetText(label_group, GLMisc.StringText("UI_AbyssText9", data.Name));
			}
			else
			{
				GLMisc.SetText(label_group, GLMisc.StringText("UI_AbyssText9", "--"));
			}
		}
		else
		{
			GLMisc.SetText(label_group, GLMisc.StringText("UI_AbyssText9", "--"));
		}
	}

	private void RefreshPanel(List<ProtoData_Abyss_groupPlayerInfo> playerDataList)
	{
		_playerInfoList.Clear();
		for (int i = 0; i < playerDataList.Count; i++)
		{
			_playerInfoList.Add(playerDataList.get_Item(i));
		}
		loopScrollList.RefreshList(_playerInfoList.Count);
	}

	private void RefreshPlayerInfoItem(int dataIndex, Transform transform)
	{
		if (dataIndex < _playerInfoList.Count)
		{
			ProtoData_Abyss_groupPlayerInfo protoData_Abyss_groupPlayerInfo = _playerInfoList.get_Item(dataIndex);
			AbyssRankItem component = transform.GetComponent<AbyssRankItem>();
			if (!(component == null))
			{
				component.RefreshData(protoData_Abyss_groupPlayerInfo, dataIndex + 4, _total);
				component.RefreshSelfPos(protoData_Abyss_groupPlayerInfo.user_id == Singleton<PlayerManager>.Get().Master.UserID);
				component.SetLookBtnActive(!_isLast);
			}
		}
	}

	private void RefreshSelf(ProtoData_Abyss_groupPlayerInfo selfInfo, bool isInTop, int ranking)
	{
		if (isInTop)
		{
			abyssTopRankItem_self.RefreshData(selfInfo, ranking, _total);
			return;
		}
		abyssTopRankItem_self.RefreshData(selfInfo, ranking, _total);
		abyssTopRankItem_self.RefreshSelfRank(isInTop, ranking);
	}

	private void RefreshTop(List<ProtoData_Abyss_groupPlayerInfo> playerDataList)
	{
		if (playerDataList == null)
		{
			return;
		}
		for (int i = 0; i < abyssTopRankItem_top3.Length; i++)
		{
			if (i < playerDataList.Count)
			{
				abyssTopRankItem_top3[i].RefreshData(playerDataList.get_Item(i), _total);
			}
			else
			{
				abyssTopRankItem_top3[i].RefreshData(null, _total);
			}
		}
	}

	private void RefreshLast(bool isLast)
	{
		_isLast = isLast;
		if (isLast)
		{
			GLMisc.SetActive(uiObj_time, in_enable: false);
			GLMisc.SetActive(uiObj_rankRewardBtn, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_time, in_enable: true);
			GLMisc.SetActive(uiObj_rankRewardBtn, in_enable: true);
		}
	}

	public void CB_ToggleAreaRank()
	{
		dEffect_toggleRank.SwitchTo(0, () =>
		{
			_total = false;
			RefreshAbyssSeasonGroup();
			ctrl_Abyss.RP_RequestAreaRankData();
		});
	}

	public void CB_ToggleTotalRank()
	{
		dEffect_toggleRank.SwitchTo(1, () =>
		{
			_total = true;
			RefreshAbyssSeasonGroup();
			ctrl_Abyss.RP_RequestTotalRankData();
		});
	}

	public void CB_ClickRankRewardBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_AbyssBounsReward });
		Singleton<SignalManager>.Get().Find<Signal_Flush_AbyssBounsReward_SwitchPage>()?.Invoke(AbyssRankRewardType.RankReward);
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
