using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public static class BattleCardGameHelper
{
	public static List<BattleGrid> m_grids;

	private static List<GridDecalData> m_decalDataList;

	private static bool m_needSkipActorActive;

	private static event Func<Grid2D, bool> EventOnCanDragCardOrRefinerSkill;

	public static void Clear()
	{
		m_grids = null;
		m_decalDataList = null;
		m_needSkipActorActive = false;
		EventOnCanDragCardOrRefinerSkill = null;
	}

	public static void StartSouShenBattleHappening(BattleType _1, int _1, ConfigDataDialogueInfo _1 = null, Action _1 = null)
	{
		Action realStartAction = () =>
		{
			if (CommonUITask.Instance == null)
			{
				if (_1 != null)
				{
					_1();
				}
			}
			else if (IsCardGame(_1))
			{
				if (GameStaticVar.gamePlayer._0024ozD() > 0)
				{
					Singleton<HappeningManager>.Instance.StartBattleHappening(_1, _1);
				}
				else
				{
					SouShenCardGroupSelectUITask.StartUITask(null, ENSouShenCardGroupSelectSourceType.Battle, (int num) =>
					{
						OnSelectCardGroupEnd(num, _1, _1, null, _1);
					});
				}
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(_1, _1);
			}
		};
		if (_1 != null)
		{
			DialogUITask.StartDialogUITask(_1.ID, DialogCallType.Normal, delegate
			{
				realStartAction();
			});
		}
		else
		{
			realStartAction();
		}
	}

	private static void OnSelectCardGroupEnd(int _1, BattleType _1, int _1, ConfigDataDialogueInfo _1 = null, Action _1 = null)
	{
		Debug.Log($"OnSelectCardGroupEnd cardGroupId:{_1}");
		if (_1 <= 0)
		{
			_1?.Invoke();
			return;
		}
		SouShenSelectCardGroupNetTask netTask = new SouShenSelectCardGroupNetTask(_1);
		netTask.Send(delegate
		{
			if (netTask.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(_1, _1, _1);
			}
		});
	}

	public static bool IsCardGame()
	{
		return IsCardGame(BattleStaticVar.battleType);
	}

	public static bool IsCardGame(BattleType _1)
	{
		if (_1 != BattleType.BattleType_SouShenMonsterRefiner && _1 != BattleType.BattleType_SouShenBoss && _1 != BattleType.BattleType_SouShenPVPFast && _1 != BattleType.BattleType_XiyouStory && _1 != BattleType.BattleType_XiyouStoryBoss)
		{
			return _1 == BattleType.BattleType_XiyouBoss;
		}
		return true;
	}

	public static int CardGameTotalBattleManaLimit()
	{
		return ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost;
	}

	public static int CardGameCurrentManaLimit()
	{
		return BattleStaticVar.mainBattle._0024arC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static int CardGameCurrentCostLeft()
	{
		return BattleStaticVar.mainBattle._0024ArC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static int CardGameDeckLeftCardNum()
	{
		return BattleStaticVar.mainBattle._0024ZQC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static BattleActorSouShenMonsterRefiner GetPlayerRefiner()
	{
		return BattleStaticVar.mainBattle._0024BqC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static string PlayerRefinerSkillIcon()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return string.Empty;
		}
		return playerRefiner._0024bHA().SepllIcon;
	}

	public static int PlayerRefinerSkillCost()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return 0;
		}
		return playerRefiner._0024BHA();
	}

	public static string PlayerRefinerImage()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return string.Empty;
		}
		return UIUtility.GetPlayerHeadIconImageName(playerRefiner._0024EI().ID, playerRefiner._0024ReC());
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.GetTouch(0).position;
	}

	public static List<BattleGrid> GetTargetGridCanEffectGrids(BattleCardInstanceInfo _1, Grid2D _1)
	{
		if (m_grids == null)
		{
			m_grids = new List<BattleGrid>();
		}
		m_grids.Clear();
		if (Grid2D._0024ZEb(_1, Grid2D.Null))
		{
			return m_grids;
		}
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = _1.X,
			Y = _1.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = _1.X + 1,
			Y = _1.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = _1.X,
			Y = _1.Y + 1
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = _1.X - 1,
			Y = _1.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = _1.X,
			Y = _1.Y - 1
		}, 0));
		return m_grids;
	}

	public static List<GridDecalData> GetDragCardGridDecal(ControllerId _1, int _1, Grid2D _1, Grid2D _1)
	{
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024YQC(_1, _1);
		if (battleSouShenCard == null)
		{
			return null;
		}
		if (battleSouShenCard._0024oLA() == SouShenCardType.SouShenCardType_Spell)
		{
			return GetDragSpellCardGridDecal(_1, _1, _1);
		}
		return GetDragCharCardGridDecal(_1, _1, _1);
	}

	public static List<GridDecalData> GetDragCharCardGridDecal(ControllerId _1, int _1, Grid2D _1)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		if (!BattleStaticVar.mainBattle._0024RuC(_1, _1, out var _, out var _3))
		{
			return m_decalDataList;
		}
		foreach (Grid2D item in _3)
		{
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = item,
				m_gridDecalType = BattleGridDecalType.Skill
			});
		}
		for (int num = m_decalDataList.Count - 1; num >= 0; num--)
		{
			if (Grid2D._0024ZEb(m_decalDataList.get_Item(num).m_grid2D, _1))
			{
				m_decalDataList.RemoveAt(num);
			}
		}
		if (Grid2D._0024afb(_1, Grid2D.Null))
		{
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = _1,
				m_gridDecalType = (_3.Contains(_1) ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
		}
		return m_decalDataList;
	}

	public static List<GridDecalData> GetDragSpellCardGridDecal(ControllerId _1, int _1, Grid2D _1)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024YQC(_1, _1);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ((battleSouShenCard != null) ? ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024MLA()) : null);
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.UseCardSelectCond || !GetSkillGridDecalListByEffect(_1, configDataSouShenSpellCardInfo.CardEffects, m_decalDataList))
		{
			m_decalDataList.Clear();
			BattleGrid[,] array = BattleStaticVar.mainBattle._0024gYC();
			foreach (BattleGrid battleGrid in array)
			{
				m_decalDataList.Add(new GridDecalData
				{
					m_grid2D = battleGrid._0024dH(),
					m_gridDecalType = BattleGridDecalType.Skill
				});
			}
		}
		if (Grid2D._0024afb(_1, Grid2D.Null) && BattleStaticVar.mainBattle._0024RuC(_1, _1, out var _, out var _3))
		{
			bool flag = _3.Contains(_1);
			RemoveGridFromDecalDataList(_1);
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = _1,
				m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
			if (TryGetSpellCardNormalSkillObj(_1, battleSouShenCard._0024MLA(), out var _4))
			{
				foreach (BattleGridInfo4Attack item in GetSpellCardFinalRangeRegion(_4, _1))
				{
					RemoveGridFromDecalDataList(item.m_battleGrid._0024dH());
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = item.m_battleGrid._0024dH(),
						m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
					});
				}
			}
		}
		return m_decalDataList;
	}

	private static List<BattleGridInfo4Attack> GetSpellCardFinalRangeRegion(ActorSkillBase _1, Grid2D _1)
	{
		BattleGrid battleGrid = Singleton<BattleManager>.Instance.mainBattle._0024xwA(_1);
		return _1._0024KoC(battleGrid);
	}

	public static List<GridDecalData> GetDragRefinerSkillGridDecal(ControllerId _1, Grid2D _1)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024BqC(_1)?._0024bHA();
		if (configDataSouShenMonsterRefinerInfo == null || !GetSkillGridDecalListByEffect(_1, configDataSouShenMonsterRefinerInfo.SpellEffects, m_decalDataList))
		{
			m_decalDataList.Clear();
			BattleGrid[,] array = BattleStaticVar.mainBattle._0024gYC();
			foreach (BattleGrid battleGrid in array)
			{
				m_decalDataList.Add(new GridDecalData
				{
					m_grid2D = battleGrid._0024dH(),
					m_gridDecalType = BattleGridDecalType.Skill
				});
			}
		}
		if (Grid2D._0024afb(_1, Grid2D.Null) && BattleStaticVar.mainBattle._0024tuC(_1, out var _, out var _3))
		{
			bool flag = _3.Contains(_1);
			RemoveGridFromDecalDataList(_1);
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = _1,
				m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
			ActorSkillBase actorSkillBase = GetPlayerRefiner()._0024gHA();
			if (actorSkillBase != null)
			{
				foreach (BattleGridInfo4Attack item in GetSpellCardFinalRangeRegion(actorSkillBase, _1))
				{
					RemoveGridFromDecalDataList(item.m_battleGrid._0024dH());
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = item.m_battleGrid._0024dH(),
						m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
					});
				}
			}
		}
		return m_decalDataList;
	}

	public static bool GetSkillGridDecalListByEffect(ControllerId _1, IEnumerable<int> _1, List<GridDecalData> _1)
	{
		if (_1 == null)
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return false;
		}
		foreach (int item in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
			if (actorSkillBase != null)
			{
				foreach (BattleGridInfo4Select item2 in actorSkillBase._0024MOC(battleActorSouShenMonsterRefiner._0024WbC()))
				{
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = new Grid2D(item2.m_battleGrid._0024YZc(), item2.m_battleGrid._0024zZc()),
						m_gridDecalType = BattleGridDecalType.Skill
					});
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public static void ShowCardTargetGridEffect(ControllerId _1, int _1)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024RuC(_1, _1, out var _, out var _3))
		{
			return;
		}
		BattleCardInstanceInfo currentDragCard = BattleStaticVar.CurrentDragCard;
		if (currentDragCard != null && currentDragCard.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			GridEffectType gridEffectType = ((currentDragCard.SpellCardConfig != null) ? GetGridEffectTypeFromEffectList(currentDragCard.SpellCardConfig.CardEffects) : GridEffectType.SkillCureRange);
			foreach (Grid2D item in _3)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, gridEffectType);
			}
		}
		else
		{
			foreach (Grid2D item2 in _3)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item2, GridEffectType.SkillCureRange);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static void ShowSpellCardTargetGridEffectForSecondTarget(ControllerId _1, int _1, Grid2D _1)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024suC(_1, _1, _1, out var _, out var _3))
		{
			return;
		}
		if (BattleStaticVar.mainBattle._0024YQC(_1, _1)._0024oLA() == SouShenCardType.SouShenCardType_Spell)
		{
			foreach (Grid2D item in _3)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, GridEffectType.Attackable);
			}
		}
		else
		{
			foreach (Grid2D item2 in _3)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item2, GridEffectType.SkillCureRange);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static void ShowRefinerSkillTargetGridEffect(ControllerId _1)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024tuC(_1, out var _, out var _3))
		{
			return;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024BqC(_1)?._0024bHA();
		GridEffectType gridEffectType = ((configDataSouShenMonsterRefinerInfo != null) ? GetGridEffectTypeFromEffectList(configDataSouShenMonsterRefinerInfo.SpellEffects) : GridEffectType.SkillCureRange);
		foreach (Grid2D item in _3)
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, gridEffectType);
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static GridEffectType GetGridEffectTypeFromEffectList(IEnumerable<int> _1)
	{
		GridEffectType result = GridEffectType.SkillCureRange;
		foreach (int item in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p);
			if (configDataSkillInfo != null)
			{
				switch (configDataSkillInfo.SkillEffectType)
				{
				case SkillEffectType.SkillEffectType_Damage:
				case SkillEffectType.SkillEffectType_BounceDamage:
					result = GridEffectType.SkillHurtRange;
					break;
				case SkillEffectType.SkillEffectType_Heal:
				case SkillEffectType.SkillEffectType_BounceHeal:
					result = GridEffectType.SkillCureRange;
					break;
				case SkillEffectType.SkillEffectType_ExtraMove:
				case SkillEffectType.SkillEffectType_ExtraMoveHeal:
				case SkillEffectType.SkillEffectType_ExtraMoveDamage:
					result = GridEffectType.SkillMoveRange;
					break;
				case SkillEffectType.SkillEffectType_DirDamage:
					result = GridEffectType.SkillDirHurtRange;
					break;
				}
			}
			break;
		}
		return result;
	}

	private static void RemoveGridFromDecalDataList(Grid2D _1)
	{
		if (m_decalDataList == null)
		{
			return;
		}
		for (int num = m_decalDataList.Count - 1; num >= 0; num--)
		{
			if (Grid2D._0024ZEb(m_decalDataList.get_Item(num).m_grid2D, _1))
			{
				m_decalDataList.RemoveAt(num);
				break;
			}
		}
	}

	public static bool IsSingleTargetCard(ControllerId _1, int _1)
	{
		return BattleStaticVar.mainBattle._0024vuC(_1, _1) == 1;
	}

	public static bool IsSingleTargetRefinerSkill(ControllerId _1)
	{
		return BattleStaticVar.mainBattle._0024VuC(_1) == 1;
	}

	public static BattleSouShenHandItemRootUI GetHandCardItemUIByCardId(int _1)
	{
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("battleUiTask==null");
			return null;
		}
		return uITask.GetHandCardItemUIByCardId(_1);
	}

	public static BattleSouShenHandItemRootUI GetHandCardItemUIByIndex(int _1)
	{
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("battleUiTask==null");
			return null;
		}
		return uITask.GetHandCardItemUIByIndex(_1);
	}

	public static BattleSouShenRefinerSKillItemUI GetRefinerSkillItemUI()
	{
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("battleUiTask==null");
			return null;
		}
		return uITask.GetRefinerSkillItemUI();
	}

	public static bool IsNeedSkipActorActive()
	{
		return m_needSkipActorActive;
	}

	public static void SetSkipNextActorActiveProcess(bool _1)
	{
		m_needSkipActorActive = _1;
	}

	public static bool PlayerHasCanMoveActorsInSouShen()
	{
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024NqC())
		{
			if (item._0024yfC() == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId && !item._0024qeC() && item._0024LbC())
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanPlayCardOrRefinerSkill()
	{
		int num = CardGameCurrentCostLeft();
		foreach (BattleSouShenCard item in BattleStaticVar.mainBattle._0024XQC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId))
		{
			if (BattleStaticVar.mainBattle._0024frC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, item) <= num)
			{
				return true;
			}
		}
		if (BattleStaticVar.mainBattle._0024BqC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)._0024zhA(out var _))
		{
			return true;
		}
		return false;
	}

	public static bool HasCanDoActionsInSouShen()
	{
		bool flag = PlayerHasCanMoveActorsInSouShen();
		bool flag2 = CanPlayCardOrRefinerSkill();
		return flag | flag2;
	}

	public static bool TryGetSpellCardNormalSkillObj(ControllerId _1, int _1, out ActorSkillBase _1)
	{
		_1 = null;
		int _2 = 0;
		if (!IsNormalSkillSpellCard(_1, out _2))
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024BqC(_1);
		_1 = battleActorSouShenMonsterRefiner._0024gdC(_2);
		return _1 != null;
	}

	public static List<GridDecalData> GetSouShenCardSkillTargetDecal(ControllerId _1, Grid2D _1, Grid2D _1)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		m_decalDataList.Add(new GridDecalData
		{
			m_grid2D = _1,
			m_gridDecalType = BattleGridDecalType.GreenGrid
		});
		m_decalDataList.Add(new GridDecalData
		{
			m_grid2D = _1,
			m_gridDecalType = BattleGridDecalType.GreenGrid
		});
		return m_decalDataList;
	}

	public static bool IsNormalSkillSpellCard(int _1, out int _1)
	{
		_1 = 0;
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return false;
		}
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			int num = SouShenHelper._0024vLb(cardEffect);
			if (num > 0)
			{
				_1 = num;
				return true;
			}
		}
		return false;
	}

	public static bool IsMaskEnable(this BattleCardUIMask _1, BattleCardUIMask _1)
	{
		return (_1 & _1) == _1;
	}

	public static void ProcessWhenWithdrawEnd()
	{
		if (IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
			BattleUITask.GetUITask().RefreshAllHandCardData();
		}
	}

	public static void SetEventOnCanDragCardOrRefinerSkill(Func<Grid2D, bool> _1)
	{
		EventOnCanDragCardOrRefinerSkill = _1;
	}

	public static bool CanDragCardOrRefinerSkill(Grid2D _1)
	{
		if (EventOnCanDragCardOrRefinerSkill != null)
		{
			return EventOnCanDragCardOrRefinerSkill(_1);
		}
		return true;
	}

	public static bool IsSouShenMonsterWithEffect(BattleActorChar _1, out ConfigDataSouShenMonsterCardInfo _1)
	{
		BattleActorSouShenMonster battleActorSouShenMonster = _1 as BattleActorSouShenMonster;
		_1 = null;
		if (battleActorSouShenMonster == null)
		{
			return false;
		}
		try
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = battleActorSouShenMonster._0024VhA()._0024nLA();
			_1 = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(configDataSouShenCardInfo.ID);
			return !string.IsNullOrEmpty(_1.CardEffectDesc);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}
}
