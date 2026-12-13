using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Scene;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.UtilityTools;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class BattleResultUITask : UITask
{
	private class ControllerInfo<T> : ControllerInfo where T : UIControllerBase
	{
		public T ctrl => ctrlBase as T;
	}

	private class ControllerInfo
	{
		public bool needAddToSequence = true;

		public UIControllerBase ctrlBase;

		public LayerDesc layerDesc;

		public UIControllerDesc ctrlDesc;

		public IBattleResultProcess process => ctrlBase as IBattleResultProcess;
	}

	private ControllerInfo<BattleWinUIController> m_winCtrlInfo = new ControllerInfo<BattleWinUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleWinUILayer",
			m_layerResPath = ConstDefine.m_battleWinResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleWinUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleWinUIController"),
			m_ctrlName = "BattleWinUIController"
		}
	};

	private ControllerInfo<BattleFailedUIController> m_failedCtrlInfo = new ControllerInfo<BattleFailedUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleFailedUILayer",
			m_layerResPath = ConstDefine.m_battleFailedResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleFailedUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleFailedUIController"),
			m_ctrlName = "BattleFailedUIController"
		}
	};

	private ControllerInfo<BattleResultExpUIController> m_expCtrlInfo = new ControllerInfo<BattleResultExpUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultExpUILayer",
			m_layerResPath = ConstDefine.m_battleResultExpResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultExpUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultExpUIController"),
			m_ctrlName = "BattleResultExpUIController"
		}
	};

	private ControllerInfo<BattleResultCardLotteryUIController> m_cardRewardCtrlInfo = new ControllerInfo<BattleResultCardLotteryUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultCardRewardUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodLotteryUIPrefab.prefab",
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultCardRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultCardLotteryUIController"),
			m_ctrlName = "BattleResultCardLotteryUIController"
		}
	};

	private ControllerInfo<BattleResultRewardUIController> m_rewardCtrlInfo = new ControllerInfo<BattleResultRewardUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultRewardUILayer",
			m_layerResPath = ConstDefine.m_battleResultRewardResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultRewardUIController"),
			m_ctrlName = "BattleResultRewardUIController"
		}
	};

	private ControllerInfo<AchievementUIController> m_achieveCtrlInfo = new ControllerInfo<AchievementUIController>
	{
		needAddToSequence = false,
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultAchievementUILayer",
			m_layerResPath = ConstDefine.m_achievementResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AchievementUIController"),
			m_ctrlName = "AchievementUIController"
		}
	};

	private ControllerInfo<CrosswordAchievementUIController> m_crosswordAchieveCtrlInfo = new ControllerInfo<CrosswordAchievementUIController>
	{
		needAddToSequence = false,
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultCrosswordAchievementUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/TianZiPrefab_ABS/XunZiAchievenmentUIPrefab.prefab",
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultCrosswordAchievementUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CrosswordAchievementUIController"),
			m_ctrlName = "CrosswordAchievementUIController"
		}
	};

	private ControllerInfo<ArenaSweepResultUIController> m_arenaCtrlInfo = new ControllerInfo<ArenaSweepResultUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "ArenaResultUILayer",
			m_layerResPath = ConstDefine.m_arenaResultResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "ArenaResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.ArenaSweepResultUIController"),
			m_ctrlName = "ArenaSweepResultUIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaDrawUIController> m_peakArenaDrawCtrlInfo = new ControllerInfo<BattleResultPeakArenaDrawUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaDrawResultUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultDrawResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaDrawResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaDrawUIController"),
			m_ctrlName = "BattleResultPeakArenaDrawUIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaBo3UIController> m_peakArenaBo3CtrlInfo = new ControllerInfo<BattleResultPeakArenaBo3UIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaBo3ResultUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultBo3ResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBo3ResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaBo3UIController"),
			m_ctrlName = "BattleResultPeakArenaBo3UIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaBo3WatchUIController> m_peakArenaBo3WatchCtrlInfo = new ControllerInfo<BattleResultPeakArenaBo3WatchUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaBo3WatchResultUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultBo3WatchResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaBo3WatchResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaBo3WatchUIController"),
			m_ctrlName = "BattleResultPeakArenaBo3WatchUIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaRewardUIController> m_peakArenaRewardCtrlInfo = new ControllerInfo<BattleResultPeakArenaRewardUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaDrawRewardUILayer",
			m_layerResPath = ConstDefine.m_peakArenaResultRewardResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaDrawRewardUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaRewardUIController"),
			m_ctrlName = "BattleResultPeakArenaRewardUIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaFinalWinUIController> m_peakArenaFinalWinCtrlInfo = new ControllerInfo<BattleResultPeakArenaFinalWinUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaFinalWin",
			m_layerResPath = ConstDefine.m_peakArenaResultFinalWinResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaFinalWin",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaFinalWinUIController"),
			m_ctrlName = "BattleResultPeakArenaFinalWinUIController"
		}
	};

	private ControllerInfo<BattleResultPeakArenaFinalEndUIController> m_peakArenaFinalEndCtrlInfo = new ControllerInfo<BattleResultPeakArenaFinalEndUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "PeakArenaFinalEnd",
			m_layerResPath = ConstDefine.m_peakArenaResultFinalEndResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "PeakArenaFinalEnd",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultPeakArenaFinalEndUIController"),
			m_ctrlName = "BattleResultPeakArenaFinalEndUIController"
		}
	};

	private ControllerInfo<SimpleResultUIController> m_simpleResultCtrlInfo = new ControllerInfo<SimpleResultUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "SimpleResultUILayer",
			m_layerResPath = ConstDefine.m_simpleResultResPath,
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "SimpleResultUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SimpleResultUIController"),
			m_ctrlName = "SimpleResultUIController"
		}
	};

	private ControllerInfo<BattleResultSBSectUIController> m_sbSectUIController = new ControllerInfo<BattleResultSBSectUIController>
	{
		layerDesc = new LayerDesc
		{
			m_layerName = "BattleResultSBSectUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/BattleresultsUIPrefab.prefab",
			m_isUILayer = true
		},
		ctrlDesc = new UIControllerDesc
		{
			m_attachLayerName = "BattleResultSBSectUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleResultSBSectUIController"),
			m_ctrlName = "BattleResultSBSectUIController"
		}
	};

	private LayerDesc[] m_layerDescArray;

	private UIControllerDesc[] m_uiCtrlDescArray;

	private List<ControllerInfo> m_ctrlInfoList = new List<ControllerInfo>();

	private BattleResultDataCollection m_collection;

	private Action m_actionOnEnd;

	private BattleResultBase m_battleResult;

	private int m_showCharId;

	private BattleResultProcessSequence m_sequence = new BattleResultProcessSequence();

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static UITaskBase Show(BattleResultDataCollection _1, Action _1, BattleResultBase _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleResultUITask).Name);
		uIIntentCustom.SetParam("Collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		uIIntentCustom.SetParam("battleResult", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static UITaskBase Show(BattleResultDataCollection _1, Action _1, Action<bool> _1, BattleResultBase _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom(typeof(BattleResultUITask).Name);
		uIIntentCustom.SetParam("Collection", _1);
		uIIntentCustom.SetParam("actionOnEnd", _1);
		uIIntentCustom.SetParam("battleResult", _1);
		return UIManager.Instance.StartUITask(uIIntentCustom, _1: false, _1: false, null, _1);
	}

	public BattleResultUITask(string _1)
		: base(_1)
	{
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		AnalyzeIntent(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	private void AnalyzeIntent(UIIntentCustom _1)
	{
		m_collection = _1.GetClassParam<BattleResultDataCollection>("Collection");
		m_actionOnEnd = _1.GetClassParam<Action>("actionOnEnd");
		m_battleResult = _1.GetClassParam<BattleResultBase>("battleResult");
		CollectProgressUIControllers();
		List<LayerDesc> list = new List<LayerDesc>();
		List<UIControllerDesc> list2 = new List<UIControllerDesc>();
		for (int i = 0; i < m_ctrlInfoList.Count; i++)
		{
			ControllerInfo controllerInfo = m_ctrlInfoList.get_Item(i);
			list.Add(controllerInfo.layerDesc);
			list2.Add(controllerInfo.ctrlDesc);
		}
		m_layerDescArray = list.ToArray();
		m_uiCtrlDescArray = list2.ToArray();
		InitlizeBeforeManagerStartIt();
	}

	private void CollectProgressUIControllers()
	{
		if (m_collection.battleType == BattleType.BattleType_SouShenPVPFast && m_collection.commonReport != null)
		{
			m_ctrlInfoList.Add(m_simpleResultCtrlInfo);
			return;
		}
		if (m_collection.battleType == BattleType.BattleType_SelfBuildSect)
		{
			if (m_collection.commonReport != null)
			{
				m_ctrlInfoList.Add(m_simpleResultCtrlInfo);
				return;
			}
			if (m_collection.isWin)
			{
				m_ctrlInfoList.Add(m_winCtrlInfo);
			}
			else
			{
				m_ctrlInfoList.Add(m_failedCtrlInfo);
			}
			m_ctrlInfoList.Add(m_sbSectUIController);
			return;
		}
		if ((m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld || m_collection.battleType == BattleType.BattleType_FastMatchingArena) && m_collection.isDraw)
		{
			m_ctrlInfoList.Add(m_peakArenaDrawCtrlInfo);
		}
		if (m_collection.battleType == BattleType.BattleType_ArenaBattle || (m_collection.battleType == BattleType.BattleType_PeakArena && m_collection.battleMode._0024Ieb()) || (m_collection.battleType == BattleType.BattleType_PeakArenaPlus && m_collection.battleMode._0024Ieb()) || (m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld && m_collection.battleMode._0024Ieb()) || m_collection.battleType == BattleType.BattleType_PeakArenaLobby || m_collection.arenaReport != null || m_collection.peakArenaReport != null)
		{
			m_ctrlInfoList.Add(m_simpleResultCtrlInfo);
			return;
		}
		if (m_collection.isWin)
		{
			List<BattleResultDataCollection.ActorResultInfo> actorInfoList = m_collection.actorInfoList;
			if (m_collection.friendAidRewardInfo != null)
			{
				int friendCharId = m_collection.friendAidRewardInfo.CharId;
				actorInfoList.Remove((BattleResultDataCollection.ActorResultInfo actorResultInfo) => actorResultInfo.id == friendCharId);
			}
			if (actorInfoList.Count > 0)
			{
				m_showCharId = actorInfoList.get_Item(UnityEngine.Random.Range(0, actorInfoList.Count)).id;
			}
			else
			{
				m_showCharId = 100100000;
			}
			if (!BattleStaticVar.isSpectator && !m_collection.needSkipWinProcess)
			{
				m_ctrlInfoList.Add(m_winCtrlInfo);
			}
			if (m_collection.needSkipExceptWinLose)
			{
				return;
			}
			if (m_collection.battleType == BattleType.BattleType_ArenaAttack)
			{
				m_ctrlInfoList.Add(m_arenaCtrlInfo);
			}
			else if (m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld)
			{
				if (!m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors.IsNullOrEmpty())
				{
					return;
				}
				if (m_collection.peakArenaResultFeatureData.isPeakArenaBo3)
				{
					if (BattleStaticVar.isSpectator)
					{
						m_ctrlInfoList.Add(m_peakArenaBo3WatchCtrlInfo);
						return;
					}
					m_ctrlInfoList.Add(m_peakArenaBo3CtrlInfo);
					if (m_collection.peakArenaResultFeatureData.isFinalPeakArenaBo3)
					{
						m_ctrlInfoList.Add(m_peakArenaFinalWinCtrlInfo);
					}
				}
				else
				{
					m_ctrlInfoList.Add(m_peakArenaRewardCtrlInfo);
				}
			}
			else
			{
				if (m_collection.battleType == BattleType.BattleType_FastMatchingArena || m_collection.battleType == BattleType.BattleType_FengShen)
				{
					return;
				}
				if (m_collection.battleType == BattleType.BattleType_Crossword)
				{
					m_ctrlInfoList.Add(m_expCtrlInfo);
					m_ctrlInfoList.Add(m_rewardCtrlInfo);
					m_ctrlInfoList.Add(m_crosswordAchieveCtrlInfo);
				}
				else if (m_collection.battleType == BattleType.BattleType_GDTribulation)
				{
					if (m_collection.needShowOldRegionResult)
					{
						m_ctrlInfoList.Add(m_expCtrlInfo);
					}
					m_ctrlInfoList.Add(m_rewardCtrlInfo);
					m_ctrlInfoList.Add(m_achieveCtrlInfo);
				}
				else if (m_collection.battleType == BattleType.BattleType_SixXuanXu)
				{
					if (IsSixXuanXuChallengeResult(m_collection))
					{
						m_ctrlInfoList.Add(m_rewardCtrlInfo);
						m_ctrlInfoList.Add(m_expCtrlInfo);
						m_ctrlInfoList.Add(m_achieveCtrlInfo);
						return;
					}
					m_ctrlInfoList.Add(m_expCtrlInfo);
					if (HasCardReward(m_collection))
					{
						m_ctrlInfoList.Add(m_cardRewardCtrlInfo);
					}
					m_ctrlInfoList.Add(m_rewardCtrlInfo);
					m_ctrlInfoList.Add(m_achieveCtrlInfo);
				}
				else
				{
					m_ctrlInfoList.Add(m_expCtrlInfo);
					if (HasCardReward(m_collection))
					{
						m_ctrlInfoList.Add(m_cardRewardCtrlInfo);
					}
					m_ctrlInfoList.Add(m_rewardCtrlInfo);
					m_ctrlInfoList.Add(m_achieveCtrlInfo);
				}
			}
			return;
		}
		if (!BattleStaticVar.isSpectator)
		{
			m_ctrlInfoList.Add(m_failedCtrlInfo);
		}
		if (m_collection.needSkipExceptWinLose)
		{
			return;
		}
		if (m_collection.battleType == BattleType.BattleType_ArenaAttack)
		{
			m_ctrlInfoList.Add(m_arenaCtrlInfo);
		}
		else if (m_collection.battleType == BattleType.BattleType_PeakArena || m_collection.battleType == BattleType.BattleType_PeakArenaPlus || m_collection.battleType == BattleType.BattleType_PeakArenaOldWorld)
		{
			if (!m_collection.peakArenaResultFeatureData.peakArenaTeamDisplayActors.IsNullOrEmpty())
			{
				return;
			}
			if (m_collection.peakArenaResultFeatureData.isPeakArenaBo3)
			{
				if (BattleStaticVar.isSpectator)
				{
					m_ctrlInfoList.Add(m_peakArenaBo3WatchCtrlInfo);
					return;
				}
				m_ctrlInfoList.Add(m_peakArenaBo3CtrlInfo);
				if (m_collection.peakArenaResultFeatureData.isFinalPeakArenaBo3)
				{
					m_ctrlInfoList.Add(m_peakArenaFinalEndCtrlInfo);
				}
			}
			else
			{
				m_ctrlInfoList.Add(m_peakArenaRewardCtrlInfo);
			}
		}
		else if (m_collection.battleType != BattleType.BattleType_FastMatchingArena)
		{
			if (m_collection.battleType == BattleType.BattleType_GuildBattlePveHero || m_collection.battleType == BattleType.BattleType_GuildBattlePveMonster || m_collection.battleType == BattleType.BattleType_GuildBattleAttack)
			{
				m_ctrlInfoList.Add(m_rewardCtrlInfo);
			}
			else if (m_collection.battleType == BattleType.BattleType_CliqueChallengeChallenge || m_collection.battleType == BattleType.BattleType_CliqueChallengeNormal)
			{
				m_ctrlInfoList.Add(m_rewardCtrlInfo);
			}
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 100);
		for (int i = 1; i < m_ctrlInfoList.Count; i++)
		{
			UIUtility.SetLayerProperty(m_layerArray[i], 100);
		}
	}

	private bool HasCardReward(BattleResultDataCollection _1)
	{
		List<BagItem> list = new List<BagItem>();
		list.AddRange(_1.normalRewardList);
		list.AddRange(_1.dailyRewardList);
		list.AddRange(_1.teamRewardList);
		list.AddRange(_1.achieveRewardList);
		list.AddRange(_1.buddhaHighRewardList);
		list.AddRange(_1.treasureRewardList);
		list.AddRange(_1.newbeeRewardList);
		foreach (BagItem item in list)
		{
			if (item.m_type == ItemType.ItemType_SouShenOriginalCard)
			{
				return true;
			}
		}
		return false;
	}

	private bool IsSixXuanXuChallengeResult(BattleResultDataCollection _1)
	{
		if (_1 == null || _1.battleType != BattleType.BattleType_SixXuanXu)
		{
			return false;
		}
		if (_1.GetIntParam("sixXuanXuIsChallengeLevel", out var _2))
		{
			return _2 > 0;
		}
		return false;
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return true;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		List<string> list = new List<string>();
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024ahD(m_showCharId);
		if (staticActor != null)
		{
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(m_showCharId);
			if (configDataCharacterInfo != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo = configDataCharacterInfo.GetCharacterShowInfo(staticActor._0024ReC());
				if (characterShowInfo != null)
				{
					CollectSprite(list, characterShowInfo.Spine);
				}
			}
		}
		for (int i = 0; i < m_collection.actorInfoList.Count; i++)
		{
			int id = m_collection.actorInfoList.get_Item(i).id;
			staticActor = GameStaticVar.gamePlayer._0024ahD(id);
			if (staticActor == null)
			{
				continue;
			}
			ConfigDataCharacterInfo configDataCharacterInfo2 = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(id);
			if (configDataCharacterInfo2 != null)
			{
				ConfigDataCharacterShowInfo characterShowInfo2 = configDataCharacterInfo2.GetCharacterShowInfo(staticActor._0024ReC());
				if (characterShowInfo2 != null)
				{
					CollectSprite(list, characterShowInfo2.Head);
				}
			}
		}
		return list;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		for (int i = 0; i < m_ctrlInfoList.Count; i++)
		{
			m_ctrlInfoList.get_Item(i).ctrlBase = m_uiCtrlArray[i];
			if (m_ctrlInfoList.get_Item(i).needAddToSequence)
			{
				m_sequence.AddProcess(m_ctrlInfoList.get_Item(i).process);
			}
		}
		if (m_expCtrlInfo.ctrl != null)
		{
			IAchievementUIController achievementUIController = null;
			if (m_achieveCtrlInfo.ctrl != null)
			{
				achievementUIController = m_achieveCtrlInfo.ctrl;
			}
			else if (m_crosswordAchieveCtrlInfo.ctrl != null)
			{
				achievementUIController = m_crosswordAchieveCtrlInfo.ctrl;
			}
			m_expCtrlInfo.ctrl.InitSubUICtrl(achievementUIController);
		}
		if (m_failedCtrlInfo.ctrl != null)
		{
			m_failedCtrlInfo.ctrl.actionOnAgainBtnClicked = OnFailedAgainBtnClicked;
			m_failedCtrlInfo.ctrl.actionOnCharCultivationClick = HandleReturn;
		}
		if (m_simpleResultCtrlInfo.ctrl != null)
		{
			m_simpleResultCtrlInfo.ctrl.actionOnAgainBtnClicked = OnSimpleAgainBtnClicked;
		}
		if (m_rewardCtrlInfo.ctrl != null)
		{
			m_rewardCtrlInfo.ctrl.actionOnAgainBtnClicked = OnContinueBtnClicked;
		}
		if (m_peakArenaBo3CtrlInfo.ctrl != null)
		{
			m_peakArenaBo3CtrlInfo.ctrl.actionOnConfirmBtnClicked = OnBo3ConfirmBtnClicked;
		}
		if (m_peakArenaBo3WatchCtrlInfo.ctrl != null)
		{
			m_peakArenaBo3WatchCtrlInfo.ctrl.actionOnConfirmBtnClicked = OnBo3WatchConfirmBtnClicked;
		}
		if (m_arenaCtrlInfo.ctrl != null)
		{
			m_arenaCtrlInfo.ctrl.actionOnCloseBtnClicked = OnArenaCloseBtnClicked;
		}
		m_sequence.actionOnEnd = OnSequenceEnd;
		for (int j = 1; j < m_ctrlInfoList.Count; j++)
		{
			m_ctrlInfoList.get_Item(j).ctrlBase.SetActiveSafely(_1: false);
			SceneManager.Instance.PushLayer(m_layerArray[j]);
		}
	}

	private void OnFailedAgainBtnClicked()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		Singleton<BattleManager>.Instance.SendRetry((bool flag) =>
		{
			if (flag)
			{
				if (m_failedCtrlInfo.ctrl != null)
				{
					m_failedCtrlInfo.ctrl.PlayClose(HandleRetry);
				}
			}
			else
			{
				m_failedCtrlInfo.ctrl.ResetClickState();
			}
		}, m_battleResult);
	}

	private void OnContinueBtnClicked()
	{
		if (!Singleton<BattleManager>.HasInstance)
		{
			return;
		}
		Singleton<BattleManager>.Instance.SendRetry((bool flag) =>
		{
			if (flag)
			{
				if (Singleton<BattleManager>.HasInstance && m_rewardCtrlInfo.ctrl != null)
				{
					m_rewardCtrlInfo.ctrl.PlayClose(HandleRetry);
				}
			}
			else
			{
				m_rewardCtrlInfo.ctrl.ResetState();
			}
		}, m_battleResult);
	}

	private void OnBo3ConfirmBtnClicked()
	{
		if (m_collection.peakArenaResultFeatureData.isFinalPeakArenaBo3)
		{
			if (m_peakArenaBo3CtrlInfo.ctrl != null)
			{
				m_peakArenaBo3CtrlInfo.ctrl.PlayClose();
			}
			return;
		}
		PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask = new PeakArenaKOReadyReqNetTask();
		peakArenaKOReadyReqNetTask.EventOnStop += (Task task) =>
		{
			PeakArenaKOReadyReqNetTask peakArenaKOReadyReqNetTask2 = task as PeakArenaKOReadyReqNetTask;
			if (peakArenaKOReadyReqNetTask2.Result == 0)
			{
				if (m_peakArenaBo3CtrlInfo.ctrl != null)
				{
					m_peakArenaBo3CtrlInfo.ctrl.StartCountDown();
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(peakArenaKOReadyReqNetTask2.Result);
				if (m_peakArenaBo3CtrlInfo.ctrl != null)
				{
					m_peakArenaBo3CtrlInfo.ctrl.ResetState();
				}
			}
		};
		peakArenaKOReadyReqNetTask.Start();
	}

	private void OnBo3WatchConfirmBtnClicked()
	{
		if (m_peakArenaBo3WatchCtrlInfo.ctrl != null)
		{
			m_peakArenaBo3WatchCtrlInfo.ctrl.PlayClose();
		}
	}

	private void OnArenaCloseBtnClicked()
	{
		if (m_arenaCtrlInfo.ctrl != null)
		{
			m_arenaCtrlInfo.ctrl.PlayCloseAndEnd();
		}
	}

	private void OnSimpleAgainBtnClicked()
	{
		Stop();
		Singleton<BattleWithdrawManager>.Instance.StartWithdraw();
		Singleton<BattleWithdrawManager>.Instance.ResetStep(_1: false);
		Singleton<BattleWithdrawManager>.Instance.EndWithdraw();
	}

	private void OnSequenceEnd(IBattleResultProcess _1)
	{
		HandleReturn();
	}

	private void HandleRetry()
	{
		Action action = () =>
		{
			Stop();
			if (Singleton<BattleManager>.HasInstance)
			{
				MonoSingleton<BattleSceneCameraManager>.Instance.ResetCameraToDefault();
				Singleton<BattleManager>.Instance.RestartBattle(_1: true);
			}
		};
		LoadingUITask.StartLoadingUITask(LoadingType.Black, action);
	}

	private void HandleReturn()
	{
		if (m_actionOnEnd != null)
		{
			m_actionOnEnd();
		}
	}

	protected override void UpdateView()
	{
		if (m_expCtrlInfo.ctrl != null)
		{
			m_expCtrlInfo.ctrl.UpdateView(m_collection, m_showCharId);
		}
		if (m_cardRewardCtrlInfo.ctrl != null)
		{
			m_cardRewardCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_rewardCtrlInfo.ctrl != null)
		{
			m_rewardCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_failedCtrlInfo.ctrl != null)
		{
			m_failedCtrlInfo.ctrl.Show(m_collection);
		}
		if (m_arenaCtrlInfo.ctrl != null)
		{
			m_arenaCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaDrawCtrlInfo.ctrl != null)
		{
			m_peakArenaDrawCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaBo3CtrlInfo.ctrl != null)
		{
			m_peakArenaBo3CtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaBo3WatchCtrlInfo.ctrl != null)
		{
			m_peakArenaBo3WatchCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaFinalEndCtrlInfo.ctrl != null)
		{
			m_peakArenaFinalEndCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaFinalWinCtrlInfo.ctrl != null)
		{
			m_peakArenaFinalWinCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_peakArenaRewardCtrlInfo.ctrl != null)
		{
			m_peakArenaRewardCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_simpleResultCtrlInfo.ctrl != null)
		{
			m_simpleResultCtrlInfo.ctrl.UpdateView(m_collection);
		}
		if (m_sbSectUIController.ctrl != null)
		{
			m_sbSectUIController.ctrl.UpdateView(m_collection);
		}
		m_sequence.StartProcess();
	}
}
