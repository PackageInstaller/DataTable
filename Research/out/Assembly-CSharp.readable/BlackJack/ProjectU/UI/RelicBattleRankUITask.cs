using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUITask(string p1) : CommonActivityRankUITask(p1)
{
	private RelicBattleRankUIController m_relicRankCtrl;

	private Dictionary<int, List<RelicBattleCompletedInfo>> m_charRecords = new Dictionary<int, List<RelicBattleCompletedInfo>>();

	private Dictionary<int, List<RelicBattleCompletedInfo>> m_skillRecords = new Dictionary<int, List<RelicBattleCompletedInfo>>();

	private Dictionary<int, List<RelicBattleCompletedInfo>> m_totalRecords = new Dictionary<int, List<RelicBattleCompletedInfo>>();

	private readonly LayerDesc[] m_layerDescArr = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "RelicBattleRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LingQiZhanPrefab_ABS/LingQiRankUIPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_layerControllDesaArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "RelicBattleRankUILayer",
			m_attachPath = "./",
			m_ctrlName = "RelicBattleRankUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.RelicBattleRankUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArr;

	protected override UIControllerDesc[] UICtrlDescArray => m_layerControllDesaArray;

	public static void StartTask(UIIntent p1, RankingListType p2 = RankingListType.RankingListType_RelicBattleTotalDamage, Action<bool> p3 = null, Action<bool> p4 = null)
	{
		if (!RelicBattleMainUtil.IsFuncOpen(p1: true))
		{
			p4?.Invoke(obj: false);
			p3?.Invoke(obj: false);
			return;
		}
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		List<RankingListType> p5 = new List<RankingListType>
		{
			RankingListType.RankingListType_RelicBattleTotalDamage,
			RankingListType.RankingListType_RelicBattleCharDamage,
			RankingListType.RankingListType_RelicBattleSkillDamage
		};
		List<int> p6 = new List<int> { curEntryId, curEntryId, curEntryId };
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(RelicBattleRankUITask).Name);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingListType, p5);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingParam, p6);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListType, p2);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListParam, curEntryId);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, p3, p3: true, p4);
	}

	public static RelicBattleCompletedInfo GetCompleteInfo(string p1, List<RelicBattleCompletedInfo> p2)
	{
		if (p2 == null)
		{
			return null;
		}
		foreach (RelicBattleCompletedInfo item in p2)
		{
			if (item.UserId == p1)
			{
				return item;
			}
		}
		return null;
	}

	public static string GetSeasonStr(int p1)
	{
		return string.Format(StringTableId.StringTableId_RelicBattleSeasonTip.GetString(), UIUtility.GetChineseNumbers(p1));
	}

	public static string GetSeasonNameStr(int p1)
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(p1);
		int num = configDataRelicBattleEntryInfo?.RelicIds.get_Item(configDataRelicBattleEntryInfo.RelicIds.Count - 1) ?? 0;
		if (num == 0)
		{
			return string.Empty;
		}
		return ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(num).Name;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_relicRankCtrl = m_uiCtrlArray[0] as RelicBattleRankUIController;
		m_relicRankCtrl.EventOnDetailBtnClick = OnDetailBtnClick;
		m_relicRankCtrl.EventOnSeasonBtnClick = OnSeasonBtnClick;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	public override void PrepareForStartOrResume(UIIntent p1, Action<bool> p2)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			List<RankingListType> classParam = uIIntentCustom.GetClassParam<List<RankingListType>>(CommonActivityRankUITask.ParamKey_RankingListType);
			List<int> classParam2 = uIIntentCustom.GetClassParam<List<int>>(CommonActivityRankUITask.ParamKey_RankingParam);
			RankingListType rankingListType = uIIntentCustom.GetStructParam<RankingListType>(CommonActivityRankUITask.ParamKey_SelectedRankingListType);
			if (!classParam.Contains(rankingListType))
			{
				rankingListType = classParam.GetValueSafely(0, RankingListType.RankingListType_None);
			}
			int p3 = ((classParam2 != null && classParam2.Count >= classParam.IndexOf(rankingListType)) ? classParam2.get_Item(classParam.IndexOf(rankingListType)) : 0);
			SendGetRankingInfoReq(rankingListType, p3, p2);
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_relicRankCtrl.UpdateTabToggle(m_rankingListType, m_rankingParam, m_rankingListTypeList, m_paramList);
		}
		m_relicRankCtrl.UpdateRelicRank(m_rankingListType, m_rankingParam, m_rankingListInfo, GetBattleRecord(m_rankingListType, m_rankingParam));
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_relicRankCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	protected override void OnTabToggleClick(RankingListType p1, int p2)
	{
		if (m_rankingListType != p1)
		{
			m_rankingListType = p1;
			SendGetRankingInfoReq(m_rankingListType, m_rankingParam, (bool flag) =>
			{
				StartUpdatePipeLine();
			});
		}
	}

	private void OnSeasonBtnClick(int p1)
	{
		if (m_rankingParam != p1)
		{
			m_rankingParam = p1;
			SendGetRankingInfoReq(m_rankingListType, m_rankingParam, (bool flag) =>
			{
				StartUpdatePipeLine();
			});
		}
	}

	private void SendGetRankingInfoReq(RankingListType p1, int p2, Action<bool> p3)
	{
		RankingListInfo rankingListInfo = null;
		string p4 = RankingListHelper._0024Elb(p1, p2);
		rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p4);
		if (rankingListInfo == null)
		{
			ClearBattleRecord(p1, p2);
		}
		CommonActivityRankUITask.SendRankingListReq(p1, p2, (bool flag) =>
		{
			if (!flag)
			{
				if (p3 != null)
				{
					p3(obj: false);
				}
			}
			else
			{
				GetRankRelicBattleRecord(p1, p2, p3);
			}
		});
	}

	private void GetRankRelicBattleRecord(RankingListType p1, int p2, Action<bool> p3 = null)
	{
		string p4 = RankingListHelper._0024Elb(p1, p2);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024NaD(p4);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			if (p3 != null)
			{
				p3(obj: true);
			}
			return;
		}
		string singleUserId = string.Empty;
		List<string> list = new List<string>();
		if (p1 == RankingListType.RankingListType_RelicBattleTotalDamage || GetBattleRecord(p1, p2) != null)
		{
			singleUserId = GameStaticVar.gamePlayer._0024qkD();
			list.Add(singleUserId);
		}
		else
		{
			foreach (RankingListPlayerInfo player in rankingListInfo.PlayerList)
			{
				if (player.UserSummary != null)
				{
					list.Add(player.UserSummary.UserId);
				}
			}
			list.Add(GameStaticVar.gamePlayer._0024qkD());
		}
		int completeType = ((p1 == RankingListType.RankingListType_RelicBattleTotalDamage) ? 1 : ((p1 == RankingListType.RankingListType_RelicBattleCharDamage) ? 2 : 3));
		int userIdistCount = list.Count;
		RelicBattleRecordGetNetTask relicBattleRecordGetNetTask = new RelicBattleRecordGetNetTask(list, p2, 2, completeType, p5: false);
		relicBattleRecordGetNetTask.EventOnStop += (Task task) =>
		{
			RelicBattleRecordGetNetTask relicBattleRecordGetNetTask2 = task as RelicBattleRecordGetNetTask;
			if (relicBattleRecordGetNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(relicBattleRecordGetNetTask2.Result);
				if (p3 != null)
				{
					p3(obj: false);
				}
			}
			else
			{
				List<RelicBattleCompletedInfo> list2 = ((p1 == RankingListType.RankingListType_RelicBattleSkillDamage) ? relicBattleRecordGetNetTask2.SkillDamageCompInfos : ((p1 == RankingListType.RankingListType_RelicBattleCharDamage) ? relicBattleRecordGetNetTask2.CharDamageCompInfos : relicBattleRecordGetNetTask2.TotalDamageCompInfos));
				Debug.Log($"RelicBattleRankUITask record getrecord {p1},{p2},{completeType},{list2.Count},{userIdistCount},{singleUserId})");
				if (string.IsNullOrEmpty(singleUserId))
				{
					SetBattleRecord(p1, p2, list2);
				}
				else
				{
					RelicBattleCompletedInfo p5 = ((list2 != null && list2.Count > 0) ? list2.get_Item(0) : null);
					SetBattleRecordofSingle(p1, p2, singleUserId, p5);
				}
				if (p3 != null)
				{
					p3(obj: true);
				}
			}
		};
		relicBattleRecordGetNetTask.Start();
	}

	private void GetTotalRelicBattleRecord(string p1, int p2, Action<bool> p3 = null)
	{
		RankingListType rankType = RankingListType.RankingListType_RelicBattleTotalDamage;
		if (GetBattleRecord(rankType, p2, p1) != null)
		{
			if (p3 != null)
			{
				p3(obj: true);
			}
			return;
		}
		RelicBattleRecordGetNetTask relicBattleRecordGetNetTask = new RelicBattleRecordGetNetTask(new List<string> { p1 }, p2, 2, 1, p5: false);
		relicBattleRecordGetNetTask.EventOnStop += (Task task) =>
		{
			RelicBattleRecordGetNetTask relicBattleRecordGetNetTask2 = task as RelicBattleRecordGetNetTask;
			if (relicBattleRecordGetNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(relicBattleRecordGetNetTask2.Result);
				if (p3 != null)
				{
					p3(obj: false);
				}
			}
			else
			{
				Debug.Log($"RelicBattleRankUITask record getSingle {rankType},{p2},{p1},{relicBattleRecordGetNetTask2.TotalDamageCompInfos.Count})");
				if (relicBattleRecordGetNetTask2.TotalDamageCompInfos.Count > 0)
				{
					SetBattleRecordofSingle(RankingListType.RankingListType_RelicBattleTotalDamage, p2, p1, relicBattleRecordGetNetTask2.TotalDamageCompInfos.get_Item(0));
				}
				if (p3 != null)
				{
					p3(obj: true);
				}
			}
		};
		relicBattleRecordGetNetTask.Start();
	}

	private void ClearBattleRecord(RankingListType p1, int p2)
	{
		Debug.Log($"RelicBattleRankUITask record clearRecord {p1},{p2})");
		SetBattleRecord(p1, p2, null);
	}

	private List<RelicBattleCompletedInfo> GetBattleRecord(RankingListType p1, int p2)
	{
		List<RelicBattleCompletedInfo> value = null;
		if (p1 == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			m_totalRecords.TryGetValue(p2, out value);
		}
		if (p1 == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			m_charRecords.TryGetValue(p2, out value);
		}
		if (p1 == RankingListType.RankingListType_RelicBattleSkillDamage)
		{
			m_skillRecords.TryGetValue(p2, out value);
		}
		return value;
	}

	private RelicBattleCompletedInfo GetBattleRecord(RankingListType p1, int p2, string p3)
	{
		List<RelicBattleCompletedInfo> battleRecord = GetBattleRecord(p1, p2);
		if (battleRecord != null)
		{
			foreach (RelicBattleCompletedInfo item in battleRecord)
			{
				if (item.UserId == p3)
				{
					return item;
				}
			}
		}
		Debug.Log($"RelicBattleRankUITask record get {p1},{p2},{p3} not found");
		return null;
	}

	private void SetBattleRecord(RankingListType p1, int p2, List<RelicBattleCompletedInfo> p3)
	{
		if (p1 == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			m_totalRecords.set_Item(p2, p3);
		}
		if (p1 == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			m_charRecords.set_Item(p2, p3);
		}
		if (p1 == RankingListType.RankingListType_RelicBattleSkillDamage)
		{
			m_skillRecords.set_Item(p2, p3);
		}
	}

	private void SetBattleRecordofSingle(RankingListType p1, int p2, string p3, RelicBattleCompletedInfo p4)
	{
		if (p4 == null)
		{
			return;
		}
		List<RelicBattleCompletedInfo> list = GetBattleRecord(p1, p2);
		RelicBattleCompletedInfo battleRecord = GetBattleRecord(p1, p2, p3);
		if (list == null)
		{
			list = new List<RelicBattleCompletedInfo>();
			SetBattleRecord(p1, p2, list);
		}
		if (list == null)
		{
			return;
		}
		int num = 0;
		while (num++ < 3)
		{
			if (battleRecord != null)
			{
				list.Remove(battleRecord);
			}
			battleRecord = GetBattleRecord(p1, p2, p3);
		}
		list.Add(p4);
	}

	private void OnDetailBtnClick(string p1)
	{
		if (m_rankingListType == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			GetTotalRelicBattleRecord(p1, m_rankingParam, (bool flag) =>
			{
				m_relicRankCtrl.ShowDetailTip(m_rankingListType, m_rankingParam, GetBattleRecord(m_rankingListType, m_rankingParam, p1));
			});
		}
		else
		{
			m_relicRankCtrl.ShowDetailTip(m_rankingListType, m_rankingParam, GetBattleRecord(m_rankingListType, m_rankingParam, p1));
		}
	}
}
