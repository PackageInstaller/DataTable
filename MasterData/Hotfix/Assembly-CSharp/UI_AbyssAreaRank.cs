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
using UnityEngine;

public class UI_AbyssAreaRank : UIBase
{
	public UILabel label_title;

	public GameObject uiObj_rankEmpty;

	public GameObject uiObj_groupInfo;

	public UILabel label_group;

	public NewCommonLoopScrollList loopScrollList;

	public DEffect_Toggle dEffect_Toggle;

	private List<ProtoData_Abyss_groupPlayerInfo> _abyssPlayerInfoList = new List<ProtoData_Abyss_groupPlayerInfo>();

	private List<ProtoData_Boss_UserRank> _bossPlayerInfoList = new List<ProtoData_Boss_UserRank>();

	private Ctrl_AbyssAreaRank ctrl_AbyssAreaRank;

	private Ctrl_ActivityBoss ctrl_actBoss;

	private Ctrl_ActivityBossSup ctrl_actBossSup;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssAreaRank_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssAreaRank_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssAreaRank_RefreshTitle>(CallBack_RefreshTitle);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityBossRank_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_ActivityBossRank_RefreshTitle>(CallBack_RefreshTitle);
		GLMisc.SetActive(uiObj_rankEmpty, in_enable: false);
		ctrl_AbyssAreaRank = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssAreaRank>();
		ctrl_actBoss = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityBoss>();
		ctrl_actBossSup = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityBossSup>();
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssAreaRank_RefreshData>(CallBack_RefreshData);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssAreaRank_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssAreaRank_RefreshTitle>(CallBack_RefreshTitle);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityBossRank_RefreshList>(CallBack_RefreshList);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_ActivityBossRank_RefreshTitle>(CallBack_RefreshTitle);
	}

	private void CallBack_RefreshData(EnumRankType rankType)
	{
		switch (rankType)
		{
		case EnumRankType.Abyss:
			GLMisc.SetActive(dEffect_Toggle.gameObject, in_enable: true);
			GLMisc.SetActive(uiObj_groupInfo.gameObject, in_enable: true);
			loopScrollList.refreshFunc = RefreshAbyssRankItem;
			ctrl_AbyssAreaRank.RequestData();
			RefreshAbyssSeasonGroup();
			break;
		case EnumRankType.ActivityBoss:
			GLMisc.SetActive(dEffect_Toggle.gameObject, in_enable: false);
			GLMisc.SetActive(uiObj_groupInfo.gameObject, in_enable: false);
			loopScrollList.refreshFunc = RefreshBossRankItem;
			ctrl_actBoss.RP_RequestRankData();
			break;
		case EnumRankType.ActivityBossSup:
			GLMisc.SetActive(dEffect_Toggle.gameObject, in_enable: false);
			GLMisc.SetActive(uiObj_groupInfo.gameObject, in_enable: false);
			loopScrollList.refreshFunc = RefreshBossRankItem;
			ctrl_actBossSup.RP_RequestRankData();
			break;
		}
	}

	private void CallBack_RefreshList(List<ProtoData_Abyss_groupPlayerInfo> playerDataList)
	{
		if (playerDataList == null || playerDataList.Count == 0)
		{
			GLMisc.SetActive(uiObj_rankEmpty, in_enable: true);
			_abyssPlayerInfoList.Clear();
			loopScrollList.RefreshList(0);
		}
		else
		{
			GLMisc.SetActive(uiObj_rankEmpty, in_enable: false);
			_abyssPlayerInfoList = playerDataList;
			loopScrollList.RefreshList(_abyssPlayerInfoList.Count);
		}
	}

	private void CallBack_RefreshList(List<ProtoData_Boss_UserRank> playerDataList)
	{
		if (playerDataList == null || playerDataList.Count == 0)
		{
			GLMisc.SetActive(uiObj_rankEmpty, in_enable: true);
			_bossPlayerInfoList.Clear();
			loopScrollList.RefreshList(0);
		}
		else
		{
			GLMisc.SetActive(uiObj_rankEmpty, in_enable: false);
			_bossPlayerInfoList = playerDataList;
			loopScrollList.RefreshList(_bossPlayerInfoList.Count);
		}
	}

	private void CallBack_RefreshTitle(GameData_AbyssStage abyssStageData)
	{
		if (abyssStageData != null)
		{
			GLMisc.SetText(label_title, GLMisc.StringText("UI_AbyssMapText" + abyssStageData.ChapterId) + "·" + GLMisc.StringText("UI_AbyssAreaText" + abyssStageData.Area));
		}
	}

	private void CallBack_RefreshTitle(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			GLMisc.SetText(label_title, GLMisc.StringText(dungeonData.name.Replace('|', ':')));
		}
		else
		{
			GLMisc.SetText(label_title, string.Empty);
		}
	}

	private void RefreshAbyssSeasonGroup()
	{
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo != null)
		{
			VecInt2 abyssLevelRange = Singleton<AbyssManager>.Get().GetAbyssLevelRange();
			GameData_AbyssRank data = Singleton<DataHub>.Get().GetData<GameData_AbyssRank>(abyssSeasonInfo.rank);
			if (data != null)
			{
				if (abyssLevelRange.y == 1)
				{
					GLMisc.SetText(label_group, GLMisc.StringText("UI_AbyssText9", abyssLevelRange.x.ToString(), data.Name));
				}
				else
				{
					GLMisc.SetText(label_group, GLMisc.StringText("UI_AbyssText10", abyssLevelRange.x.ToString(), (abyssLevelRange.y - 1).ToString(), data.Name));
				}
			}
		}
		else
		{
			GLMisc.SetText(label_group, "");
		}
	}

	private void RefreshAbyssRankItem(int dataIndex, Transform transform)
	{
		if (dataIndex < _abyssPlayerInfoList.Count)
		{
			ProtoData_Abyss_groupPlayerInfo protoData_Abyss_groupPlayerInfo = _abyssPlayerInfoList.get_Item(dataIndex);
			AbyssAreaRankItem component = transform.GetComponent<AbyssAreaRankItem>();
			if (component != null)
			{
				component.RefreshData(protoData_Abyss_groupPlayerInfo, dataIndex + 1);
				component.RefreshSelf(protoData_Abyss_groupPlayerInfo.user_id == Singleton<PlayerManager>.Get().Master.UserID);
			}
		}
	}

	private void RefreshBossRankItem(int dataIndex, Transform transform)
	{
		if (dataIndex < _bossPlayerInfoList.Count)
		{
			ProtoData_Boss_UserRank protoData_Boss_UserRank = _bossPlayerInfoList.get_Item(dataIndex);
			AbyssAreaRankItem component = transform.GetComponent<AbyssAreaRankItem>();
			if (component != null)
			{
				component.RefreshData(protoData_Boss_UserRank, dataIndex + 1);
				component.RefreshSelf(protoData_Boss_UserRank.userId == Singleton<PlayerManager>.Get().Master.UserID);
			}
		}
	}

	public void CB_ClickGroupRankBtn()
	{
		dEffect_Toggle.SwitchTo(0, () =>
		{
			ctrl_AbyssAreaRank.RP_SwitchPage(0);
		});
	}

	public void CB_ClickServerRankBtn()
	{
		dEffect_Toggle.SwitchTo(1, () =>
		{
			ctrl_AbyssAreaRank.RP_SwitchPage(1);
		});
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
