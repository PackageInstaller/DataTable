using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Client;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SoulAbyssRankUITask(string _1) : UITask(_1)
{
	protected enum PipeLineStateMaskType
	{
		ChangeToggle
	}

	public static string ParamKey_RankingType = "RankingType";

	public static string ParamKey_RankingParam = "RankingParam";

	public static string ParamKey_ModeName = "ModeName";

	protected SoulAbyssRankUIController m_mainCtrl;

	protected int m_index;

	protected int m_levelId;

	protected RankingListType m_rankingListType = RankingListType.RankingListType_AbysslChallengeDamage;

	protected RankingListInfo m_rankingListInfo;

	protected List<int> m_rankKeyList = new List<int>();

	protected Dictionary<int, List<RankingListType>> m_rankInfoDic = new Dictionary<int, List<RankingListType>>();

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SoulAbyssRankUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/LinkagePrefab/AybssOfSoul_ABS/AbyssOfSoulRankUIPrefabNew.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SoulAbyssRankUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SoulAbyssRankUIController"),
			m_ctrlName = "SoulAbyssRankUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1, Action<bool> _1 = null, Action<bool> _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(SoulAbyssRankUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_RankingType, GetNewRankType());
		uIIntentReturnable.SetParam(ParamKey_RankingParam, _1);
		UIManager.Instance.StartUITaskWithPrepare(uIIntentReturnable, _1, _1: true, _1);
	}

	public static RankingListType GetNewRankType()
	{
		if (ConfigDataAbysslChallengeInfo.Default.RankLS.Count == 0)
		{
			return RankingListType.RankingListType_None;
		}
		return ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(ConfigDataAbysslChallengeInfo.Default.RankLS.get_Item(ConfigDataAbysslChallengeInfo.Default.RankLS.Count - 1))?.NewRankType ?? RankingListType.RankingListType_AbysslChallengeDamage;
	}

	public override void PrepareForStartOrResume(UIIntent _1, Action<bool> _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			RankingListType structParam = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingType);
			int structParam2 = uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam);
			if (_1 != null)
			{
				CommonActivityRankUITask.SendRankingListReq(structParam, structParam2, _1);
			}
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnBackBtnClick -= OnRankLayerReturn;
			m_mainCtrl.ActionOnRankLevelChange -= OnRankLevelChange;
			m_mainCtrl.ActionOnQueryLevelPassInfo -= OnQueryCompletedInfo;
			m_mainCtrl.ActionOnPassHeroIconClick -= OnPassHeroIconClick;
			m_mainCtrl.ActionOnPlayerItemClick -= OnRankItemPlayerImgBtnClick;
			m_mainCtrl.ActionOnRankTabClick -= OnRankTabClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as SoulAbyssRankUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnBackBtnClick += OnRankLayerReturn;
			m_mainCtrl.ActionOnRankLevelChange += OnRankLevelChange;
			m_mainCtrl.ActionOnQueryLevelPassInfo += OnQueryCompletedInfo;
			m_mainCtrl.ActionOnPassHeroIconClick += OnPassHeroIconClick;
			m_mainCtrl.ActionOnPlayerItemClick += OnRankItemPlayerImgBtnClick;
			m_mainCtrl.ActionOnRankTabClick += OnRankTabClick;
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_rankKeyList.Clear();
			m_rankInfoDic.Clear();
			IAbysslChallengeLevel[] array = (from abysslChallengeLevel2 in GameStaticVar.gamePlayer._0024sFD<IAbysslChallengeLevel>()
				where abysslChallengeLevel2._0024yLE() == AbysslChallengeType.AbysslChallengeType_Normal
				select abysslChallengeLevel2).ToArray();
			foreach (IAbysslChallengeLevel abysslChallengeLevel in array)
			{
				m_rankKeyList.Add(abysslChallengeLevel._0024YLE());
				m_rankInfoDic.set_Item(abysslChallengeLevel._0024YLE(), new List<RankingListType>());
				for (int num2 = ConfigDataAbysslChallengeInfo.Default.RankLS.Count - 1; num2 >= 0; num2--)
				{
					int num3 = ConfigDataAbysslChallengeInfo.Default.RankLS.get_Item(num2);
					ConfigDataAbysslChallengeRankInfo configDataAbysslChallengeRankInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeRankInfo(num3);
					m_rankInfoDic.get_Item(abysslChallengeLevel._0024YLE()).Add(configDataAbysslChallengeRankInfo.NewRankType);
				}
			}
			m_index = 0;
			if (m_rankKeyList.Contains(m_levelId))
			{
				m_index = m_rankKeyList.IndexOf(m_levelId);
			}
			else
			{
				m_levelId = m_rankKeyList.get_Item(0);
				m_rankingListType = m_rankInfoDic.get_Item(m_levelId).get_Item(0);
			}
		}
		string text = RankingListHelper._0024Ykb(m_rankingListType, m_levelId);
		m_rankingListInfo = GameStaticVar.gamePlayer._0024Lzd(text);
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.BuildToggles(m_rankKeyList);
		}
		m_mainCtrl.RefreshModeTab(m_rankingListType, m_rankInfoDic.get_Item(m_levelId));
		m_mainCtrl.ShowRankingList(m_rankingListInfo, m_rankingListType, m_index);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.ShowView();
		}
	}

	private void OnRankTabClick(RankingListType _1)
	{
		if (m_rankingListType != _1)
		{
			m_rankingListType = _1;
			RefreshPanel();
		}
	}

	private void OnRankLayerReturn()
	{
		m_mainCtrl.Close(() =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnRankLevelChange(int _1)
	{
		if (m_index != _1)
		{
			m_index = _1;
			m_levelId = m_rankKeyList.get_Item(m_index);
			m_rankingListType = m_rankInfoDic.get_Item(m_levelId).get_Item(0);
			RefreshPanel();
		}
	}

	private void OnQueryCompletedInfo(RankingListPlayerInfo _1)
	{
		if (_1 == null)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			return;
		}
		if (_1.Score == 0)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			return;
		}
		if (m_rankingListType != RankingListType.RankingListType_AbysslChallengeNewHard)
		{
			bool isOldRank = m_rankInfoDic.get_Item(m_levelId).IndexOf(m_rankingListType) != 0;
			AbyssChallengeCompletedInfoQueryNetTask queryNetTask = new AbyssChallengeCompletedInfoQueryNetTask(_1.UserSummary.UserId, m_levelId, isOldRank);
			queryNetTask.EventOnStop += delegate
			{
				if (queryNetTask.Result != 0)
				{
					TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
				}
				else
				{
					int rankIndex = SoulAbyssNewHardUtil.GetRankIndex(m_rankingListType);
					if (isOldRank && !queryNetTask.CompletedInfo.OldCompletedCharSimpleInfos.ContainsKey(rankIndex))
					{
						TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
					}
					else
					{
						List<CharSimpleInfo> list = (isOldRank ? queryNetTask.CompletedInfo.OldCompletedCharSimpleInfos.get_Item(rankIndex) : queryNetTask.CompletedInfo.CompletedCharSimpleInfos);
						List<PlayerTeamBattleFormationInfo.ReInforceItem> list2 = null;
						if (isOldRank)
						{
							queryNetTask.CompletedInfo.OldReInforceSkills.TryGetValue(rankIndex, out var _);
						}
						else
						{
							list2 = queryNetTask.CompletedInfo.ReInforceSkills;
						}
						m_mainCtrl.ShowCompletedLevelInfo(list, list2);
					}
				}
			};
			queryNetTask.Start();
			return;
		}
		AbyssChallengeNewHardCompletedInfoQueryNetTask queryNetTask2 = new AbyssChallengeNewHardCompletedInfoQueryNetTask(_1.UserSummary.UserId, m_levelId);
		queryNetTask2.EventOnStop += delegate
		{
			if (queryNetTask2.Result != 0)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_AbyssChallengeCompletedInfoQueryNullTip);
			}
			else
			{
				m_mainCtrl.ShowCompletedLevelInfo(queryNetTask2.CompletedInfo);
			}
		};
		queryNetTask2.Start();
	}

	private void OnPassHeroIconClick(string _1, int _1)
	{
		CharacterSinlgeDetailUITask.ShowCharacterSingleDetailInfo(_1, _1);
	}

	private void OnRankItemPlayerImgBtnClick(int _1)
	{
		UserSummary playerSummaryInfo = RankingListUIUtil.GetPlayerSummaryInfo(m_rankingListType, _1, m_levelId);
		if (playerSummaryInfo == null)
		{
			Debug.LogError($"SoulAbyssRankUIController {RankingListType.RankingListType_AbysslChallengeDamage} PlayerClick userSummary Error index={_1}");
		}
		else
		{
			if (playerSummaryInfo.UserId == GameStaticVar.gamePlayer._0024ojD())
			{
				return;
			}
			PlayerSimpleInfoUITask.ShowPlayerSimpleInfoWithNet(playerSummaryInfo.UserId, Vector3.zero, PostionType.Left, m_currIntent, PlayerSimpleInfoUITask.PlayerSimpleInfoFromType.Friend, () =>
			{
				if (UIManager.Instance.FindUITaskWithName(typeof(PlayerSimpleInfoUITask).Name) is PlayerSimpleInfoUITask playerSimpleInfoUITask)
				{
					playerSimpleInfoUITask.EventOnClose += PlayerSimpleInfoUITask_OnClose;
					playerSimpleInfoUITask.EventOnBusinessCard += PlayerSimpleInfoUITask_GetBusinessCard;
				}
			});
		}
	}

	private void PlayerSimpleInfoUITask_OnClose(PlayerSimpleInfoUITask _1)
	{
		if (_1 != null)
		{
			_1.EventOnClose -= PlayerSimpleInfoUITask_OnClose;
			_1.EventOnBusinessCard -= PlayerSimpleInfoUITask_GetBusinessCard;
		}
	}

	private void PlayerSimpleInfoUITask_GetBusinessCard(PlayerSimpleInfoUITask _1, UserSummary _1)
	{
		PlayerCardUITask.GetBussinessCardAndStartUITask(m_currIntent, _1.UserId);
	}

	private void RefreshPanel()
	{
		CommonActivityRankUITask.SendRankingListReq(m_rankingListType, m_levelId, (bool flag) =>
		{
			if (flag)
			{
				StartUpdatePipeLine();
			}
		});
	}

	private static List<SoulAbyssGroupInfo> GetOpenedGroupInfos()
	{
		Singleton<UnchartedManager>.Instance.UpdateState(GameFunctionType.GameFunctionType_AbysslChallenge);
		IEnumerable<SoulAbyssGroupInfo> enumerable = Singleton<UnchartedManager>.Instance.GetGroupList(GameFunctionType.GameFunctionType_AbysslChallenge).Cast<SoulAbyssGroupInfo>();
		List<SoulAbyssGroupInfo> list = new List<SoulAbyssGroupInfo>();
		foreach (SoulAbyssGroupInfo item in enumerable)
		{
			if (item.isOpened)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_levelId = uIIntentCustom.GetStructParam<int>(ParamKey_RankingParam);
			m_rankingListType = uIIntentCustom.GetStructParam<RankingListType>(ParamKey_RankingType);
			string classParam = uIIntentCustom.GetClassParam<string>(ParamKey_ModeName);
			if (classParam != null)
			{
				m_currMode = classParam;
			}
			uIIntentCustom.SetParam(ParamKey_ModeName, null);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}

	protected bool IsPipelineStateMaskNeedUpdate(PipeLineStateMaskType _1)
	{
		return m_currPipeLineCtx.IsNeedUpdate((int)_1);
	}

	protected void EnablePipelineStateMask(PipeLineStateMaskType _1)
	{
		GetPipeLineCtx().AddUpdateMask((int)_1);
	}
}
