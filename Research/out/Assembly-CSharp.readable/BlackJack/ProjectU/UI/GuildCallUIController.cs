using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GuildCallUIController : UIControllerBase
{
	public UIItemList<GuildCallMissionItemUIController> mMissionLst = new UIItemList<GuildCallMissionItemUIController>();

	public List<GuildCallAccRwdItemUIController> mAccItemLst = new List<GuildCallAccRwdItemUIController>();

	[AutoBind("./ListScrollView/Viewport/Content/ListItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goMissionItem;

	[AutoBind("./ListScrollView/Viewport/Content/", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goMissionRoot;

	[AutoBind("./LeftGroup/1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem1;

	[AutoBind("./LeftGroup/2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem2;

	[AutoBind("./LeftGroup/3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem3;

	[AutoBind("./LeftGroup/4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem4;

	[AutoBind("./LeftGroup/5", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem5;

	[AutoBind("./LeftGroup/6", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goAccItem6;

	[AutoBind("./DownGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtCurValue;

	[AutoBind("./DownGroup/TimeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtActivityTime;

	[AutoBind("./BarGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtTimeRemain;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mMissionLst.Create(m_goMissionRoot, m_goMissionRoot.transform, m_goMissionItem, 10);
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem1));
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem2));
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem3));
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem4));
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem5));
		mAccItemLst.Add(GameObjectUtility.AddControllerToGameObject<GuildCallAccRwdItemUIController>(m_goAccItem6));
	}

	public static bool HasRewardToGet(ILBOperationalActivityBase p1)
	{
		if (!(p1 is ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase))
		{
			return false;
		}
		ProjectUPlayerContext projectUPlayerContext = GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		ConfigDataGuildConveneInfo cfg = iLBGuildConveneOperationalActivityBase._0024zJe();
		IEnumerable<ILBGamePlayerProcessingMissionBase> source = projectUPlayerContext.GamePlayer._0024nyD(MissionType.MissionType_GuildConvene);
		int i = 0;
		while (i < cfg.Missions.Count)
		{
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = source.FirstOrDefault((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2) => iLBGamePlayerProcessingMissionBase2._0024Hje() == cfg.Missions.get_Item(i));
			if (iLBGamePlayerProcessingMissionBase != null && iLBGamePlayerProcessingMissionBase._0024ije())
			{
				return true;
			}
			int num = i + 1;
			i = num;
		}
		int num2 = 0;
		IGuild guild = projectUPlayerContext.GamePlayer._0024oyd();
		if (guild != null)
		{
			num2 = guild._0024zCC(p1._0024Eke());
		}
		for (int num3 = 0; num3 < cfg.ContributionRewardInfos.Count; num3++)
		{
			if (!iLBGuildConveneOperationalActivityBase._0024yJe(num3))
			{
				int contribution = cfg.ContributionRewardInfos.get_Item(num3).Contribution;
				if (num2 >= contribution)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void UpdateView(ILBOperationalActivityBase p1)
	{
		mMissionLst.ClearItem();
		if (!(p1 is ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase))
		{
			return;
		}
		ConfigDataGuildConveneInfo cfg = iLBGuildConveneOperationalActivityBase._0024zJe();
		IEnumerable<ILBGamePlayerProcessingMissionBase> source = PlayerContext.GamePlayer._0024nyD(MissionType.MissionType_GuildConvene);
		int i = 0;
		while (i < cfg.Missions.Count)
		{
			GuildCallMissionItemUIController guildCallMissionItemUIController = mMissionLst.CreateItem();
			ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase = source.FirstOrDefault((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase2) => iLBGamePlayerProcessingMissionBase2._0024Hje() == cfg.Missions.get_Item(i));
			if (iLBGamePlayerProcessingMissionBase != null)
			{
				guildCallMissionItemUIController.ShowProcessingTask(iLBGamePlayerProcessingMissionBase, OnGoToMission);
			}
			else
			{
				guildCallMissionItemUIController.ShowFinishTask(cfg.Missions.get_Item(i));
			}
			int num = i + 1;
			i = num;
		}
		UpdateAccReward(p1);
		UpdateGuildInfo(iLBGuildConveneOperationalActivityBase._0024Eke());
		UpdateTimer(p1);
	}

	public void UpdateTimer(ILBOperationalActivityBase p1)
	{
		m_txtActivityTime.text = OperateActivityUIUtil.GetTimeStr(p1);
		if (p1._0024hke() <= PlayerContext.GetCurrServerTime())
		{
			m_txtTimeRemain.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_UnchartedActivityEnded);
			return;
		}
		TimeSpan p2 = p1._0024hke() - PlayerContext.GetCurrServerTime();
		m_txtTimeRemain.text = UIUtility.TimeSpanToString(p2);
	}

	public void UpdateGuildInfo(ulong p1)
	{
		IGuild guild = PlayerContext.GamePlayer._0024oyd();
		if (guild != null)
		{
			m_txtCurValue.text = guild._0024zCC(p1).ToString();
		}
		else
		{
			m_txtCurValue.text = "0";
		}
	}

	public void UpdateAccReward(ILBOperationalActivityBase p1)
	{
		if (!(p1 is ILBGuildConveneOperationalActivityBase iLBGuildConveneOperationalActivityBase))
		{
			return;
		}
		int num = 0;
		IGuild guild = PlayerContext.GamePlayer._0024oyd();
		if (guild != null)
		{
			num = guild._0024zCC(p1._0024Eke());
		}
		for (int i = 0; i < mAccItemLst.Count; i++)
		{
			if (i < iLBGuildConveneOperationalActivityBase._0024zJe().ContributionRewardInfos.Count)
			{
				ConfigDataGuildConveneInfo configDataGuildConveneInfo = iLBGuildConveneOperationalActivityBase._0024zJe();
				CommonLogicUtil.ConvertDropIdToBagItemBase(configDataGuildConveneInfo.ContributionRewardInfos.get_Item(i).DropId, out var p2);
				int contribution = configDataGuildConveneInfo.ContributionRewardInfos.get_Item(i).Contribution;
				BagItem p3 = ((p2.Count > 0) ? p2.get_Item(0) : null);
				int p4 = ((i < configDataGuildConveneInfo.ContributionDayShow.Count) ? configDataGuildConveneInfo.ContributionDayShow.get_Item(i) : 0);
				if (iLBGuildConveneOperationalActivityBase._0024yJe(i))
				{
					mAccItemLst.get_Item(i).ShowItemInfo(p3, 2, i, p4, contribution);
				}
				else if (num >= contribution)
				{
					mAccItemLst.get_Item(i).ShowItemInfo(p3, 1, i, p4, contribution);
				}
				else
				{
					mAccItemLst.get_Item(i).ShowItemInfo(p3, 0, i, p4, contribution);
				}
			}
		}
	}

	public void UpdateMissionState(ILBGamePlayerProcessingMissionBase p1)
	{
		for (int i = 0; i < mMissionLst.m_ItemList.Count; i++)
		{
			if (mMissionLst.m_ItemList.get_Item(i).m_curMission != null && mMissionLst.m_ItemList.get_Item(i).m_curMission.ID == p1._0024Hje())
			{
				mMissionLst.m_ItemList.get_Item(i).ShowFinishTask(p1._0024Hje());
			}
		}
	}

	public bool OnGoToMission(MissionCompleteCondInfo p1)
	{
		WindowJump.JumpToMission(p1, null);
		return true;
	}

	public void OnGetTaskRwd(int p1)
	{
		new GuildCallGetTaskRwdNetTask(p1).Start();
	}
}
