using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class RelicBattleRankUITask(string _1) : CommonActivityRankUITask(_1)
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

	public static void StartTask(UIIntent _1, RankingListType _1 = RankingListType.RankingListType_RelicBattleTotalDamage, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		if (!RelicBattleMainUtil.IsFuncOpen(_1: true))
		{
			_1?.Invoke(obj: false);
			_1?.Invoke(obj: false);
			return;
		}
		int curEntryId = RelicBattleMainUtil.GetCurEntryId();
		List<RankingListType> list = new List<RankingListType>
		{
			RankingListType.RankingListType_RelicBattleTotalDamage,
			RankingListType.RankingListType_RelicBattleCharDamage,
			RankingListType.RankingListType_RelicBattleSkillDamage
		};
		List<int> list2 = new List<int> { curEntryId, curEntryId, curEntryId };
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(RelicBattleRankUITask).Name);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingListType, list);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_RankingParam, list2);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListType, _1);
		uIIntentReturnable.SetParam(CommonActivityRankUITask.ParamKey_SelectedRankingListParam, curEntryId);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public static RelicBattleCompletedInfo GetCompleteInfo(string _1, List<RelicBattleCompletedInfo> _1)
	{
		if (_1 == null)
		{
			return null;
		}
		foreach (RelicBattleCompletedInfo item in _1)
		{
			if (item.UserId == _1)
			{
				return item;
			}
		}
		return null;
	}

	public static string GetSeasonStr(int _1)
	{
		return string.Format(StringTableId.StringTableId_RelicBattleSeasonTip.GetString(), UIUtility.GetChineseNumbers(_1));
	}

	public static string GetSeasonNameStr(int _1)
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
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

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			List<RankingListType> classParam = uIIntentCustom.GetClassParam<List<RankingListType>>(CommonActivityRankUITask.ParamKey_RankingListType);
			List<int> classParam2 = uIIntentCustom.GetClassParam<List<int>>(CommonActivityRankUITask.ParamKey_RankingParam);
			RankingListType rankingListType = uIIntentCustom.GetStructParam<RankingListType>(CommonActivityRankUITask.ParamKey_SelectedRankingListType);
			if (!classParam.Contains(rankingListType))
			{
				rankingListType = classParam.GetValueSafely(0, RankingListType.RankingListType_None);
			}
			int num = ((classParam2 != null && classParam2.Count >= classParam.IndexOf(rankingListType)) ? classParam2.get_Item(classParam.IndexOf(rankingListType)) : 0);
			SendGetRankingInfoReq(rankingListType, num, _1);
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
			PlayUIProcess(m_relicRankCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	protected override void OnTabToggleClick(RankingListType _1, int _1)
	{
		if (m_rankingListType != _1)
		{
			m_rankingListType = _1;
			SendGetRankingInfoReq(m_rankingListType, m_rankingParam, delegate
			{
				StartUpdatePipeLine();
			});
		}
	}

	private void OnSeasonBtnClick(int _1)
	{
		if (m_rankingParam != _1)
		{
			m_rankingParam = _1;
			SendGetRankingInfoReq(m_rankingListType, m_rankingParam, delegate
			{
				StartUpdatePipeLine();
			});
		}
	}

	private void SendGetRankingInfoReq(RankingListType _1, int _1, Action<bool> _1)
	{
		RankingListInfo rankingListInfo = null;
		string text = RankingListHelper._0024Ykb(_1, _1);
		rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null)
		{
			ClearBattleRecord(_1, _1);
		}
		CommonActivityRankUITask.SendRankingListReq(_1, _1, (bool flag) =>
		{
			if (!flag)
			{
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				GetRankRelicBattleRecord(_1, _1, _1);
			}
		});
	}

	private void GetRankRelicBattleRecord(RankingListType _1, int _1, Action<bool> _1 = null)
	{
		string text = RankingListHelper._0024Ykb(_1, _1);
		RankingListInfo rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
		if (rankingListInfo == null || rankingListInfo.PlayerList == null || rankingListInfo.PlayerList.Count == 0)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		string singleUserId = string.Empty;
		List<string> list = new List<string>();
		if (_1 == RankingListType.RankingListType_RelicBattleTotalDamage || GetBattleRecord(_1, _1) != null)
		{
			singleUserId = GameStaticVar.gamePlayer._0024ojD();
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
			list.Add(GameStaticVar.gamePlayer._0024ojD());
		}
		int completeType = ((_1 == RankingListType.RankingListType_RelicBattleTotalDamage) ? 1 : ((_1 == RankingListType.RankingListType_RelicBattleCharDamage) ? 2 : 3));
		int userIdistCount = list.Count;
		RelicBattleRecordGetNetTask relicBattleRecordGetNetTask = new RelicBattleRecordGetNetTask(list, _1, 2, completeType, _1: false);
		relicBattleRecordGetNetTask.EventOnStop += (Task task) =>
		{
			RelicBattleRecordGetNetTask relicBattleRecordGetNetTask2 = task as RelicBattleRecordGetNetTask;
			if (relicBattleRecordGetNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(relicBattleRecordGetNetTask2.Result);
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				List<RelicBattleCompletedInfo> list2 = ((_1 == RankingListType.RankingListType_RelicBattleSkillDamage) ? relicBattleRecordGetNetTask2.SkillDamageCompInfos : ((_1 == RankingListType.RankingListType_RelicBattleCharDamage) ? relicBattleRecordGetNetTask2.CharDamageCompInfos : relicBattleRecordGetNetTask2.TotalDamageCompInfos));
				Debug.Log($"RelicBattleRankUITask record getrecord {_1},{_1},{completeType},{list2.Count},{userIdistCount},{singleUserId})");
				if (string.IsNullOrEmpty(singleUserId))
				{
					SetBattleRecord(_1, _1, list2);
				}
				else
				{
					RelicBattleCompletedInfo relicBattleCompletedInfo = ((list2 != null && list2.Count > 0) ? list2.get_Item(0) : null);
					SetBattleRecordofSingle(_1, _1, singleUserId, relicBattleCompletedInfo);
				}
				if (_1 != null)
				{
					_1(obj: true);
				}
			}
		};
		relicBattleRecordGetNetTask.Start();
	}

	private void GetTotalRelicBattleRecord(string _1, int _1, Action<bool> _1 = null)
	{
		RankingListType rankType = RankingListType.RankingListType_RelicBattleTotalDamage;
		if (GetBattleRecord(rankType, _1, _1) != null)
		{
			if (_1 != null)
			{
				_1(obj: true);
			}
			return;
		}
		RelicBattleRecordGetNetTask relicBattleRecordGetNetTask = new RelicBattleRecordGetNetTask(new List<string> { _1 }, _1, 2, 1, _1: false);
		relicBattleRecordGetNetTask.EventOnStop += (Task task) =>
		{
			RelicBattleRecordGetNetTask relicBattleRecordGetNetTask2 = task as RelicBattleRecordGetNetTask;
			if (relicBattleRecordGetNetTask2.Result != 0)
			{
				CommonUtility.ShowErrorCodeStringInfo(relicBattleRecordGetNetTask2.Result);
				if (_1 != null)
				{
					_1(obj: false);
				}
			}
			else
			{
				Debug.Log($"RelicBattleRankUITask record getSingle {rankType},{_1},{_1},{relicBattleRecordGetNetTask2.TotalDamageCompInfos.Count})");
				if (relicBattleRecordGetNetTask2.TotalDamageCompInfos.Count > 0)
				{
					SetBattleRecordofSingle(RankingListType.RankingListType_RelicBattleTotalDamage, _1, _1, relicBattleRecordGetNetTask2.TotalDamageCompInfos.get_Item(0));
				}
				if (_1 != null)
				{
					_1(obj: true);
				}
			}
		};
		relicBattleRecordGetNetTask.Start();
	}

	private void ClearBattleRecord(RankingListType _1, int _1)
	{
		Debug.Log($"RelicBattleRankUITask record clearRecord {_1},{_1})");
		SetBattleRecord(_1, _1, null);
	}

	private List<RelicBattleCompletedInfo> GetBattleRecord(RankingListType _1, int _1)
	{
		List<RelicBattleCompletedInfo> value = null;
		if (_1 == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			m_totalRecords.TryGetValue(_1, out value);
		}
		if (_1 == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			m_charRecords.TryGetValue(_1, out value);
		}
		if (_1 == RankingListType.RankingListType_RelicBattleSkillDamage)
		{
			m_skillRecords.TryGetValue(_1, out value);
		}
		return value;
	}

	private RelicBattleCompletedInfo GetBattleRecord(RankingListType _1, int _1, string _1)
	{
		List<RelicBattleCompletedInfo> battleRecord = GetBattleRecord(_1, _1);
		if (battleRecord != null)
		{
			foreach (RelicBattleCompletedInfo item in battleRecord)
			{
				if (item.UserId == _1)
				{
					return item;
				}
			}
		}
		Debug.Log($"RelicBattleRankUITask record get {_1},{_1},{_1} not found");
		return null;
	}

	private void SetBattleRecord(RankingListType _1, int _1, List<RelicBattleCompletedInfo> _1)
	{
		if (_1 == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			m_totalRecords.set_Item(_1, _1);
		}
		if (_1 == RankingListType.RankingListType_RelicBattleCharDamage)
		{
			m_charRecords.set_Item(_1, _1);
		}
		if (_1 == RankingListType.RankingListType_RelicBattleSkillDamage)
		{
			m_skillRecords.set_Item(_1, _1);
		}
	}

	private void SetBattleRecordofSingle(RankingListType _1, int _1, string _1, RelicBattleCompletedInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		List<RelicBattleCompletedInfo> list = GetBattleRecord(_1, _1);
		RelicBattleCompletedInfo battleRecord = GetBattleRecord(_1, _1, _1);
		if (list == null)
		{
			list = new List<RelicBattleCompletedInfo>();
			SetBattleRecord(_1, _1, list);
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
			battleRecord = GetBattleRecord(_1, _1, _1);
		}
		list.Add(_1);
	}

	private void OnDetailBtnClick(string _1)
	{
		if (m_rankingListType == RankingListType.RankingListType_RelicBattleTotalDamage)
		{
			GetTotalRelicBattleRecord(_1, m_rankingParam, delegate
			{
				m_relicRankCtrl.ShowDetailTip(m_rankingListType, m_rankingParam, GetBattleRecord(m_rankingListType, m_rankingParam, _1));
			});
		}
		else
		{
			m_relicRankCtrl.ShowDetailTip(m_rankingListType, m_rankingParam, GetBattleRecord(m_rankingListType, m_rankingParam, _1));
		}
	}
}
