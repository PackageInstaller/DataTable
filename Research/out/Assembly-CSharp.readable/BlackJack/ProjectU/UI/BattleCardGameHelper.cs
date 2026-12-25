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

	public static void StartSouShenBattleHappening(BattleType p1, int p2, ConfigDataDialogueInfo p3 = null, Action p4 = null)
	{
		Action realStartAction = () =>
		{
			if (CommonUITask.Instance == null)
			{
				if (p4 != null)
				{
					p4();
				}
			}
			else if (IsCardGame(p1))
			{
				if (GameStaticVar.gamePlayer._0024UFe() > 0)
				{
					Singleton<HappeningManager>.Instance.StartBattleHappening(p1, p2);
				}
				else
				{
					SouShenCardGroupSelectUITask.StartUITask(null, ENSouShenCardGroupSelectSourceType.Battle, (int p5) =>
					{
						OnSelectCardGroupEnd(p5, p1, p2, null, p4);
					});
				}
			}
			else
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(p1, p2);
			}
		};
		if (p3 != null)
		{
			DialogUITask.StartDialogUITask(p3.ID, DialogCallType.Normal, (int num) =>
			{
				realStartAction();
			});
		}
		else
		{
			realStartAction();
		}
	}

	private static void OnSelectCardGroupEnd(int p1, BattleType p2, int p3, ConfigDataDialogueInfo p4 = null, Action p5 = null)
	{
		Debug.Log($"OnSelectCardGroupEnd cardGroupId:{p1}");
		if (p1 <= 0)
		{
			p5?.Invoke();
			return;
		}
		SouShenSelectCardGroupNetTask netTask = new SouShenSelectCardGroupNetTask(p1);
		netTask.Send((SouShenSelectCardGroupNetTask souShenSelectCardGroupNetTask) =>
		{
			if (netTask.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(p2, p3, p4);
			}
		});
	}

	public static bool IsCardGame()
	{
		return IsCardGame(BattleStaticVar.battleType);
	}

	public static bool IsCardGame(BattleType p1)
	{
		if (p1 != BattleType.BattleType_SouShenMonsterRefiner && p1 != BattleType.BattleType_SouShenBoss && p1 != BattleType.BattleType_SouShenPVPFast && p1 != BattleType.BattleType_XiyouStory && p1 != BattleType.BattleType_XiyouStoryBoss)
		{
			return p1 == BattleType.BattleType_XiyouBoss;
		}
		return true;
	}

	public static int CardGameTotalBattleManaLimit()
	{
		return ConfigDataSouShenCardGameRuleInfo.Instance.MaxCost;
	}

	public static int CardGameCurrentManaLimit()
	{
		return BattleStaticVar.mainBattle._0024dWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static int CardGameCurrentCostLeft()
	{
		return BattleStaticVar.mainBattle._0024DWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static int CardGameDeckLeftCardNum()
	{
		return BattleStaticVar.mainBattle._0024CWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static BattleActorSouShenMonsterRefiner GetPlayerRefiner()
	{
		return BattleStaticVar.mainBattle._0024EVC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId);
	}

	public static string PlayerRefinerSkillIcon()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return string.Empty;
		}
		return playerRefiner._0024MHA().SepllIcon;
	}

	public static int PlayerRefinerSkillCost()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return 0;
		}
		return playerRefiner._0024nHA();
	}

	public static string PlayerRefinerImage()
	{
		BattleActorSouShenMonsterRefiner playerRefiner = GetPlayerRefiner();
		if (playerRefiner == null)
		{
			Debug.LogError("refiner==null");
			return string.Empty;
		}
		return UIUtility.GetPlayerHeadIconImageName(playerRefiner._0024EI().ID, playerRefiner._0024JJC());
	}

	public static Vector3 GetCurrentTouchPosition()
	{
		return Input.mousePosition;
	}

	public static List<BattleGrid> GetTargetGridCanEffectGrids(BattleCardInstanceInfo p1, Grid2D p2)
	{
		if (m_grids == null)
		{
			m_grids = new List<BattleGrid>();
		}
		m_grids.Clear();
		if (Grid2D._0024hFb(p2, Grid2D.Null))
		{
			return m_grids;
		}
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = p2.X,
			Y = p2.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = p2.X + 1,
			Y = p2.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = p2.X,
			Y = p2.Y + 1
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = p2.X - 1,
			Y = p2.Y
		}, 0));
		m_grids.Add(new BattleGrid(new BattleGridInfo
		{
			X = p2.X,
			Y = p2.Y - 1
		}, 0));
		return m_grids;
	}

	public static List<GridDecalData> GetDragCardGridDecal(ControllerId p1, int p2, Grid2D p3, Grid2D p4)
	{
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(p1, p2);
		if (battleSouShenCard == null)
		{
			return null;
		}
		if (battleSouShenCard._0024ImA() == SouShenCardType.SouShenCardType_Spell)
		{
			return GetDragSpellCardGridDecal(p1, p2, p3);
		}
		return GetDragCharCardGridDecal(p1, p2, p3);
	}

	public static List<GridDecalData> GetDragCharCardGridDecal(ControllerId p1, int p2, Grid2D p3)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		if (!BattleStaticVar.mainBattle._0024UZC(p1, p2, out var _, out var p5))
		{
			return m_decalDataList;
		}
		foreach (Grid2D item in p5)
		{
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = item,
				m_gridDecalType = BattleGridDecalType.Skill
			});
		}
		for (int num = m_decalDataList.Count - 1; num >= 0; num--)
		{
			if (Grid2D._0024hFb(m_decalDataList.get_Item(num).m_grid2D, p3))
			{
				m_decalDataList.RemoveAt(num);
			}
		}
		if (Grid2D._0024HFb(p3, Grid2D.Null))
		{
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = p3,
				m_gridDecalType = (p5.Contains(p3) ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
		}
		return m_decalDataList;
	}

	public static List<GridDecalData> GetDragSpellCardGridDecal(ControllerId p1, int p2, Grid2D p3)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		BattleSouShenCard battleSouShenCard = BattleStaticVar.mainBattle._0024BWC(p1, p2);
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ((battleSouShenCard != null) ? ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024hmA()) : null);
		if (configDataSouShenSpellCardInfo == null || configDataSouShenSpellCardInfo.UseCardSelectCond || !GetSkillGridDecalListByEffect(p1, configDataSouShenSpellCardInfo.CardEffects, m_decalDataList))
		{
			m_decalDataList.Clear();
			BattleGrid[,] array = BattleStaticVar.mainBattle._0024ked();
			foreach (BattleGrid battleGrid in array)
			{
				m_decalDataList.Add(new GridDecalData
				{
					m_grid2D = battleGrid._0024DH(),
					m_gridDecalType = BattleGridDecalType.Skill
				});
			}
		}
		if (Grid2D._0024HFb(p3, Grid2D.Null) && BattleStaticVar.mainBattle._0024UZC(p1, p2, out var _, out var p5))
		{
			bool flag = p5.Contains(p3);
			RemoveGridFromDecalDataList(p3);
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = p3,
				m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
			if (TryGetSpellCardNormalSkillObj(p1, battleSouShenCard._0024hmA(), out var p6))
			{
				foreach (BattleGridInfo4Attack item in GetSpellCardFinalRangeRegion(p6, p3))
				{
					RemoveGridFromDecalDataList(item.m_battleGrid._0024DH());
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = item.m_battleGrid._0024DH(),
						m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
					});
				}
			}
		}
		return m_decalDataList;
	}

	private static List<BattleGridInfo4Attack> GetSpellCardFinalRangeRegion(ActorSkillBase p1, Grid2D p2)
	{
		BattleGrid p3 = Singleton<BattleManager>.Instance.mainBattle._0024SWA(p2);
		return p1._0024gTC(p3);
	}

	public static List<GridDecalData> GetDragRefinerSkillGridDecal(ControllerId p1, Grid2D p2)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024EVC(p1)?._0024MHA();
		if (configDataSouShenMonsterRefinerInfo == null || !GetSkillGridDecalListByEffect(p1, configDataSouShenMonsterRefinerInfo.SpellEffects, m_decalDataList))
		{
			m_decalDataList.Clear();
			BattleGrid[,] array = BattleStaticVar.mainBattle._0024ked();
			foreach (BattleGrid battleGrid in array)
			{
				m_decalDataList.Add(new GridDecalData
				{
					m_grid2D = battleGrid._0024DH(),
					m_gridDecalType = BattleGridDecalType.Skill
				});
			}
		}
		if (Grid2D._0024HFb(p2, Grid2D.Null) && BattleStaticVar.mainBattle._0024wZC(p1, out var _, out var p4))
		{
			bool flag = p4.Contains(p2);
			RemoveGridFromDecalDataList(p2);
			m_decalDataList.Add(new GridDecalData
			{
				m_grid2D = p2,
				m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
			});
			ActorSkillBase actorSkillBase = GetPlayerRefiner()._0024RHA();
			if (actorSkillBase != null)
			{
				foreach (BattleGridInfo4Attack item in GetSpellCardFinalRangeRegion(actorSkillBase, p2))
				{
					RemoveGridFromDecalDataList(item.m_battleGrid._0024DH());
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = item.m_battleGrid._0024DH(),
						m_gridDecalType = (flag ? BattleGridDecalType.GreenGrid : BattleGridDecalType.RedGrid)
					});
				}
			}
		}
		return m_decalDataList;
	}

	public static bool GetSkillGridDecalListByEffect(ControllerId p1, IEnumerable<int> p2, List<GridDecalData> p3)
	{
		if (p3 == null)
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return false;
		}
		foreach (int item in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p4 = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p4);
			if (actorSkillBase != null)
			{
				foreach (BattleGridInfo4Select item2 in actorSkillBase._0024juC(battleActorSouShenMonsterRefiner._0024oGC()))
				{
					m_decalDataList.Add(new GridDecalData
					{
						m_grid2D = new Grid2D(item2.m_battleGrid._0024PfC(), item2.m_battleGrid._0024qfC()),
						m_gridDecalType = BattleGridDecalType.Skill
					});
				}
				return true;
			}
			return false;
		}
		return false;
	}

	public static void ShowCardTargetGridEffect(ControllerId p1, int p2)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024UZC(p1, p2, out var _, out var p4))
		{
			return;
		}
		BattleCardInstanceInfo currentDragCard = BattleStaticVar.CurrentDragCard;
		if (currentDragCard != null && currentDragCard.CardType == SouShenCardType.SouShenCardType_Spell)
		{
			GridEffectType p5 = ((currentDragCard.SpellCardConfig != null) ? GetGridEffectTypeFromEffectList(currentDragCard.SpellCardConfig.CardEffects) : GridEffectType.SkillCureRange);
			foreach (Grid2D item in p4)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, p5);
			}
		}
		else
		{
			foreach (Grid2D item2 in p4)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item2, GridEffectType.SkillCureRange);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static void ShowSpellCardTargetGridEffectForSecondTarget(ControllerId p1, int p2, Grid2D p3)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024vZC(p1, p2, p3, out var _, out var p5))
		{
			return;
		}
		if (BattleStaticVar.mainBattle._0024BWC(p1, p2)._0024ImA() == SouShenCardType.SouShenCardType_Spell)
		{
			foreach (Grid2D item in p5)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, GridEffectType.Attackable);
			}
		}
		else
		{
			foreach (Grid2D item2 in p5)
			{
				Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item2, GridEffectType.SkillCureRange);
			}
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static void ShowRefinerSkillTargetGridEffect(ControllerId p1)
	{
		Singleton<BattleSceneGridManager>.Instance.RemoveAllGridAllEfx();
		if (!BattleStaticVar.mainBattle._0024wZC(p1, out var _, out var p3))
		{
			return;
		}
		ConfigDataSouShenMonsterRefinerInfo configDataSouShenMonsterRefinerInfo = BattleStaticVar.mainBattle._0024EVC(p1)?._0024MHA();
		GridEffectType p4 = ((configDataSouShenMonsterRefinerInfo != null) ? GetGridEffectTypeFromEffectList(configDataSouShenMonsterRefinerInfo.SpellEffects) : GridEffectType.SkillCureRange);
		foreach (Grid2D item in p3)
		{
			Singleton<BattleSceneGridManager>.Instance.AddGirdSomeEfx(item, p4);
		}
		Singleton<BattleSceneGridManager>.Instance.RefreshGridEfx2Scene();
	}

	public static GridEffectType GetGridEffectTypeFromEffectList(IEnumerable<int> p1)
	{
		GridEffectType result = GridEffectType.SkillCureRange;
		foreach (int item in p1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p2 = configDataSouShenEffectInfo.P1;
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p2);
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

	private static void RemoveGridFromDecalDataList(Grid2D p1)
	{
		if (m_decalDataList == null)
		{
			return;
		}
		for (int num = m_decalDataList.Count - 1; num >= 0; num--)
		{
			if (Grid2D._0024hFb(m_decalDataList.get_Item(num).m_grid2D, p1))
			{
				m_decalDataList.RemoveAt(num);
				break;
			}
		}
	}

	public static bool IsSingleTargetCard(ControllerId p1, int p2)
	{
		return BattleStaticVar.mainBattle._0024yZC(p1, p2) == 1;
	}

	public static bool IsSingleTargetRefinerSkill(ControllerId p1)
	{
		return BattleStaticVar.mainBattle._0024YZC(p1) == 1;
	}

	public static BattleSouShenHandItemRootUI GetHandCardItemUIByCardId(int p1)
	{
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("battleUiTask==null");
			return null;
		}
		return uITask.GetHandCardItemUIByCardId(p1);
	}

	public static BattleSouShenHandItemRootUI GetHandCardItemUIByIndex(int p1)
	{
		BattleUITask uITask = BattleUITask.GetUITask();
		if (uITask == null)
		{
			Debug.LogError("battleUiTask==null");
			return null;
		}
		return uITask.GetHandCardItemUIByIndex(p1);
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

	public static void SetSkipNextActorActiveProcess(bool p1)
	{
		m_needSkipActorActive = p1;
	}

	public static bool PlayerHasCanMoveActorsInSouShen()
	{
		foreach (BattleActorChar item in BattleStaticVar.mainBattle._0024QVC())
		{
			if (item._0024sKC() == Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId && !item._0024HJC() && item._0024dGC())
			{
				return true;
			}
		}
		return false;
	}

	public static bool CanPlayCardOrRefinerSkill()
	{
		int num = CardGameCurrentCostLeft();
		foreach (BattleSouShenCard item in BattleStaticVar.mainBattle._0024AWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId))
		{
			if (BattleStaticVar.mainBattle._0024iWC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId, item) <= num)
			{
				return true;
			}
		}
		if (BattleStaticVar.mainBattle._0024EVC(Singleton<SouShenBattleClientManager>.Instance.ActiveHandCardControllerId)._0024KHA(out var _))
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

	public static bool TryGetSpellCardNormalSkillObj(ControllerId p1, int p2, out ActorSkillBase p3)
	{
		p3 = null;
		int p4 = 0;
		if (!IsNormalSkillSpellCard(p2, out p4))
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = BattleStaticVar.mainBattle._0024EVC(p1);
		p3 = battleActorSouShenMonsterRefiner._0024XiC(p4);
		return p3 != null;
	}

	public static List<GridDecalData> GetSouShenCardSkillTargetDecal(ControllerId p1, Grid2D p2, Grid2D p3)
	{
		if (m_decalDataList == null)
		{
			m_decalDataList = new List<GridDecalData>();
		}
		m_decalDataList.Clear();
		m_decalDataList.Add(new GridDecalData
		{
			m_grid2D = p2,
			m_gridDecalType = BattleGridDecalType.GreenGrid
		});
		m_decalDataList.Add(new GridDecalData
		{
			m_grid2D = p3,
			m_gridDecalType = BattleGridDecalType.GreenGrid
		});
		return m_decalDataList;
	}

	public static bool IsNormalSkillSpellCard(int p1, out int p2)
	{
		p2 = 0;
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p1);
		if (configDataSouShenSpellCardInfo == null)
		{
			return false;
		}
		foreach (int cardEffect in configDataSouShenSpellCardInfo.CardEffects)
		{
			int num = SouShenHelper._0024EMb(cardEffect);
			if (num > 0)
			{
				p2 = num;
				return true;
			}
		}
		return false;
	}

	public static bool IsMaskEnable(this BattleCardUIMask p1, BattleCardUIMask p2)
	{
		return (p1 & p2) == p2;
	}

	public static void ProcessWhenWithdrawEnd()
	{
		if (IsCardGame())
		{
			Singleton<SouShenBattleClientManager>.Instance.InitHandCardData();
			BattleUITask.GetUITask().RefreshAllHandCardData();
		}
	}

	public static void SetEventOnCanDragCardOrRefinerSkill(Func<Grid2D, bool> p1)
	{
		EventOnCanDragCardOrRefinerSkill = p1;
	}

	public static bool CanDragCardOrRefinerSkill(Grid2D p1)
	{
		if (EventOnCanDragCardOrRefinerSkill != null)
		{
			return EventOnCanDragCardOrRefinerSkill(p1);
		}
		return true;
	}

	public static bool IsSouShenMonsterWithEffect(BattleActorChar p1, out ConfigDataSouShenMonsterCardInfo p2)
	{
		BattleActorSouShenMonster battleActorSouShenMonster = p1 as BattleActorSouShenMonster;
		p2 = null;
		if (battleActorSouShenMonster == null)
		{
			return false;
		}
		try
		{
			ConfigDataSouShenCardInfo configDataSouShenCardInfo = battleActorSouShenMonster._0024hHA()._0024HmA();
			p2 = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(configDataSouShenCardInfo.ID);
			return !string.IsNullOrEmpty(p2.CardEffectDesc);
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
			return false;
		}
	}
}
