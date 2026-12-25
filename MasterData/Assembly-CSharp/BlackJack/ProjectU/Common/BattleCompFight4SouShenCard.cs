using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4SouShenCard(IBattleCompOwner p1, uint p2) : BattleCompFight4PVP(p1, p2)
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	private IBattleCompSouShenBattleEventPipe _0024vT;

	protected BattleCompFormationSetupSouShenCard m_compCardFormation;

	[CompilerGenerated]
	private Func<ControllerId, BattleSouShenCard, bool> _0024VT;

	private bool _0024wT;

	private readonly Dictionary<ControllerId, Grid2D?> _0024WT = new Dictionary<ControllerId, Grid2D?>();

	public event Func<ControllerId, BattleSouShenCard, bool> InterceptorPlayCard
	{
		[CompilerGenerated]
		add
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024VT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Combine(func2, value);
				func = Interlocked.CompareExchange(ref _0024VT, value2, func2);
			}
			while ((object)func != func2);
		}
		[CompilerGenerated]
		remove
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024VT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Remove(func2, value);
				func = Interlocked.CompareExchange(ref _0024VT, value2, func2);
			}
			while ((object)func != func2);
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compCardGroup = m_owner._0024Ded();
		m_compCardFormation = m_compFormationSetup as BattleCompFormationSetupSouShenCard;
		_0024vT = m_owner._0024eed();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			if (_0024wT)
			{
				if (p1._0024YHA() is BattleActorChar battleActorChar && !battleActorChar._0024HJC())
				{
					if (!battleActorChar._0024RKC(battleActorChar._0024GGC(), out var p2))
					{
						DebugUtility._0024wDb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", p1._0024CiA(), battleActorChar._0024wgC(), p2);
					}
				}
				else
				{
					_0024wT = false;
					_0024FQA(p1);
				}
			}
		}));
		return true;
	}

	public override void _0024JVC()
	{
		base._0024JVC();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase p1) =>
		{
			if (_0024wT)
			{
				if (p1._0024YHA() is BattleActorChar battleActorChar && !battleActorChar._0024HJC())
				{
					if (!battleActorChar._0024RKC(battleActorChar._0024GGC(), out var p2))
					{
						DebugUtility._0024wDb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", p1._0024CiA(), battleActorChar._0024wgC(), p2);
					}
				}
				else
				{
					_0024wT = false;
					_0024FQA(p1);
				}
			}
		}));
	}

	public override void _0024lVC(BattleEvent p1)
	{
		base._0024lVC(p1);
		if (_0024xqA(p1))
		{
			_0024fad(p1);
		}
	}

	private bool _0024xqA(BattleEvent p1)
	{
		BattleEventType battleEventType = p1._0024bzA();
		if ((uint)(battleEventType - 33) <= 2u || (uint)(battleEventType - 38) <= 3u)
		{
			return false;
		}
		return true;
	}

	protected override void _0024SZC(BattleActorChar p1)
	{
		base._0024SZC(p1);
		if (!(p1 is BattleActorSouShenCharacterBase) && p1.Master != null && p1.Master._0024HJC())
		{
			p1._0024UgC(0);
			p1._0024hkC(p1: true);
			p1._0024EAb(p1);
		}
	}

	public override bool _0024tZC(BattleTeamBase p1, int p2, out int p3)
	{
		if (p1 != null)
		{
			int num = 0;
			foreach (BattleActorBase item in p1._0024yHA())
			{
				if (item is BattleActorChar battleActorChar && !battleActorChar._0024HJC() && (battleActorChar._0024fJC() || battleActorChar._0024EJC()))
				{
					num++;
				}
			}
			if (num + p2 > ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCountLimit)
			{
				p3 = 13874;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	public override Grid2D _0024TZC(BattleActorSouShenMonsterRefiner p1, BattleSouShenCard p2, List<Grid2D> p3)
	{
		if (p3 == null || p3.Count == 0)
		{
			return Grid2D.Null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p2._0024hmA());
		if (configDataSouShenSpellCardInfo == null)
		{
			return p3.get_Item(0);
		}
		return _0024uZC(p1, configDataSouShenSpellCardInfo.CardEffects, p3);
	}

	public override Grid2D _0024uZC(BattleActorSouShenMonsterRefiner p1, IEnumerable<int> p2, List<Grid2D> p3)
	{
		if (p3 == null || p3.Count == 0)
		{
			return Grid2D.Null;
		}
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (int item2 in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p4 = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = p1._0024XiC(p4);
			if (actorSkillBase == null)
			{
				continue;
			}
			Grid2D grid2D = Grid2D.Null;
			int num = 0;
			foreach (Grid2D item3 in p3)
			{
				BattleGrid p5 = m_compMap._0024wEC(item3);
				List<BattleGridInfo4Attack> list2 = actorSkillBase._0024gTC(p5);
				int num2 = 0;
				list.Clear();
				foreach (BattleGridInfo4Attack item4 in list2)
				{
					if (item4.m_attackable)
					{
						BattleActorBase item = item4.m_battleGrid._0024tH();
						if (!list.Contains(item))
						{
							list.Add(item);
							num2++;
						}
					}
				}
				if (num2 > num)
				{
					num = num2;
					grid2D = item3;
				}
			}
			p1._0024yiC(p4);
			if (Grid2D._0024HFb(grid2D, Grid2D.Null))
			{
				return grid2D;
			}
		}
		return p3.get_Item(0);
	}

	public override bool _0024UZC(ControllerId p1, int p2, out int p3, out List<Grid2D> p4)
	{
		p4 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		if (battleSouShenCard == null)
		{
			p3 = 13853;
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024LVC(p1);
		if (battleTeamBase == null)
		{
			p3 = 1004;
			return false;
		}
		SouShenSimpleCardInfo souShenSimpleCardInfo = battleSouShenCard._0024KmA();
		switch (souShenSimpleCardInfo._0024mMb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
		{
			int p7 = souShenSimpleCardInfo._0024Ajd();
			p4 = _0024BQA(battleTeamBase, p7);
			p3 = 0;
			return true;
		}
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024hmA());
			if (configDataSouShenSpellCardInfo == null)
			{
				p3 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				bool result = _0024YqA(p1, configDataSouShenSpellCardInfo.CardEffects, out p3, out var p5);
				_0024XqA(p1, configDataSouShenSpellCardInfo, p5, out p4);
				return result;
			}
			p4 = new List<Grid2D>();
			p3 = 0;
			foreach (BattleGrid item in m_compMap._0024yEC())
			{
				if (item != null && _0024kQA(p1, item, configDataSouShenSpellCardInfo))
				{
					BattleActorBase p6 = item._0024tH();
					if (_0024KQA(p1, configDataSouShenSpellCardInfo, p6))
					{
						p4.Add(item._0024DH());
					}
				}
			}
			return true;
		}
		default:
			p3 = 13853;
			p4 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
	}

	private void _0024XqA(ControllerId p1, ConfigDataSouShenSpellCardInfo p2, List<Grid2D> p3, out List<Grid2D> p4)
	{
		if (p2.GridSelectConds.Count == 0 && p2.SelectTargetConds.Count == 0)
		{
			p4 = p3;
			return;
		}
		p4 = new List<Grid2D>();
		foreach (Grid2D item in p3)
		{
			if (_0024yqA(p1, p2, item))
			{
				p4.Add(item);
			}
		}
	}

	private bool _0024yqA(ControllerId p1, ConfigDataSouShenSpellCardInfo p2, Grid2D p3)
	{
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024kQA(p1, battleGrid, p2))
		{
			return false;
		}
		BattleActorBase p4 = battleGrid._0024tH();
		if (!_0024KQA(p1, p2, p4))
		{
			return false;
		}
		return true;
	}

	public override bool _0024vZC(ControllerId p1, int p2, Grid2D p3, out int p4, out List<Grid2D> p5)
	{
		p5 = EnumerableEmptyRefs.EmptyGrid2DList;
		if (Grid2D._0024hFb(p3, Grid2D.Null))
		{
			p4 = 1031;
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		if (battleSouShenCard == null)
		{
			p4 = 13853;
			return false;
		}
		if (m_compActorContainer._0024LVC(p1) == null)
		{
			p4 = 1004;
			return false;
		}
		switch (battleSouShenCard._0024KmA()._0024mMb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			p4 = 1032;
			return false;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024hmA());
			if (configDataSouShenSpellCardInfo == null)
			{
				p4 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024zqA(p1, configDataSouShenSpellCardInfo.CardEffects, p3, out p4, out p5);
			}
			p4 = 3101;
			return false;
		}
		default:
			p4 = 13853;
			p5 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
	}

	private bool _0024YqA(ControllerId p1, IEnumerable<int> p2, out int p3, out List<Grid2D> p4)
	{
		p4 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p3 = 13857;
			return false;
		}
		bool result = false;
		foreach (int item2 in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p5 = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p5);
			if (actorSkillBase == null)
			{
				p3 = 3101;
				return false;
			}
			if (actorSkillBase._0024tCA())
			{
				result = false;
			}
			else
			{
				foreach (BattleGridInfo4Select item3 in actorSkillBase._0024juC(battleActorSouShenMonsterRefiner._0024oGC()))
				{
					if (!item3.m_selectable)
					{
						continue;
					}
					BattleActorChar p6 = item3.m_battleGrid._0024JH();
					if (!_0024dQA(p6))
					{
						Grid2D item = item3.m_battleGrid._0024DH();
						if (p4.Count == 0)
						{
							p4 = new List<Grid2D>();
						}
						if (!p4.Contains(item))
						{
							p4.Add(item);
						}
					}
				}
				result = true;
			}
			battleActorSouShenMonsterRefiner._0024yiC(p5);
		}
		p3 = 0;
		return result;
	}

	private bool _0024zqA(ControllerId p1, IEnumerable<int> p2, Grid2D p3, out int p4, out List<Grid2D> p5)
	{
		p5 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p4 = 13857;
			return false;
		}
		bool result = false;
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			p4 = 1031;
			return false;
		}
		foreach (int item2 in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p6 = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p6);
			if (actorSkillBase == null)
			{
				p4 = 3101;
				return false;
			}
			foreach (BattleGridInfo4Select item3 in actorSkillBase._0024aEA(battleGrid))
			{
				if (item3.m_selectable)
				{
					Grid2D item = item3.m_battleGrid._0024DH();
					if (p5.Count == 0)
					{
						p5 = new List<Grid2D>();
					}
					if (!p5.Contains(item))
					{
						p5.Add(item);
					}
				}
			}
			battleActorSouShenMonsterRefiner._0024yiC(p6);
			result = true;
		}
		p4 = 0;
		return result;
	}

	public override IEnumerable<Grid2D> _0024VZC(ControllerId p1, int p2, Grid2D p3)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		if (battleSouShenCard == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		if (m_compActorContainer._0024LVC(p1) == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		switch (battleSouShenCard._0024KmA()._0024mMb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return new List<Grid2D> { p3 };
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024hmA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return EnumerableEmptyRefs.EmptyGrid2DList;
			}
			return _0024ZqA(p1, configDataSouShenSpellCardInfo.CardEffects, p3);
		}
		default:
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
	}

	private IEnumerable<Grid2D> _0024ZqA(ControllerId p1, IEnumerable<int> p2, Grid2D p3)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		BattleGrid battleGrid = m_compMap._0024wEC(p3);
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		List<Grid2D> list = null;
		foreach (int item2 in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p4 = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p4);
			if (actorSkillBase == null)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item3 in actorSkillBase._0024gTC(battleGrid))
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				Grid2D item = item3.m_battleGrid._0024DH();
				BattleActorChar p5 = item3.m_battleGrid._0024JH();
				if (!_0024dQA(p5) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			battleActorSouShenMonsterRefiner._0024yiC(p4);
			break;
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		return list;
	}

	public override bool _0024wZC(ControllerId p1, out int p2, out List<Grid2D> p3)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p2 = 13857;
			p3 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> p4 = battleActorSouShenMonsterRefiner._0024LHA();
		return _0024YqA(p1, p4, out p2, out p3);
	}

	public override bool _0024WZC(ControllerId p1, Grid2D p2, out int p3, out List<Grid2D> p4)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p3 = 13857;
			p4 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> p5 = battleActorSouShenMonsterRefiner._0024LHA();
		return _0024zqA(p1, p5, p2, out p3, out p4);
	}

	public override IEnumerable<Grid2D> _0024xZC(ControllerId p1, Grid2D p2)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		IEnumerable<int> p3 = battleActorSouShenMonsterRefiner._0024LHA();
		return _0024ZqA(p1, p3, p2);
	}

	public override bool _0024XZC(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p4 = 13857;
			return false;
		}
		BattleTeamBase p5 = m_compActorContainer._0024LVC(p1);
		return _0024CQA(p5, battleActorSouShenMonsterRefiner._0024LHA(), p2, p3, out p4);
	}

	public override int _0024yZC(ControllerId p1, int p2)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		if (battleSouShenCard == null)
		{
			return 0;
		}
		switch (battleSouShenCard._0024KmA()._0024mMb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return 1;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024hmA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return 0;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024aQA(configDataSouShenSpellCardInfo.CardEffects);
			}
			return 1;
		}
		default:
			return 0;
		}
	}

	public override int _0024YZC(ControllerId p1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return 0;
		}
		return _0024aQA(battleActorSouShenMonsterRefiner._0024LHA());
	}

	public override FightCmd _0024zZC(ControllerId p1, BattleActorChar p2)
	{
		FightCmd fightCmd = m_compCardGroup._0024bxC(p1, p2);
		if (fightCmd != null)
		{
			return fightCmd;
		}
		return base._0024zZC(p1, p2);
	}

	private int _0024aQA(IEnumerable<int> p1)
	{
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
				if (SkillFuncTypeHelper._0024REb(configDataSkillInfo.SkillFuncType) || SkillFuncTypeHelper._0024rEb(configDataSkillInfo.SkillFuncType))
				{
					return 2;
				}
				if (configDataSkillInfo.GridSelectFormType == SkillFormType.SkillFormType_SingleGridOrSelf)
				{
					return 0;
				}
				return 1;
			}
		}
		return 0;
	}

	public override bool _0024ZZC(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		DebugUtility._0024VDb("ManualActionCtxMakePlayCard controllerId:{0} cardInstanceId={1} param1={2} param2={3} extraIntParam={4}", p1, p2, p4, p5, p3);
		if (!_0024Aad(p1, p2, p4, p5, out p6))
		{
			DebugUtility._0024WDb("ManualActionCtxMakePlayCard fail err:{0}", p6);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024niA();
		}
		_0024DQA(p1, p2, p3, p4, p5);
		p6 = 0;
		return true;
	}

	public override bool _0024aad(ControllerId p1, int p2, out int p3)
	{
		BattleTeamBase p4 = m_compActorContainer._0024LVC(p1);
		if (!_0024fQA(p4, out p3))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		if (battleSouShenCard == null)
		{
			p3 = 13853;
			return false;
		}
		int num = m_compCardGroup._0024DWC(p1);
		if (m_compCardGroup._0024iWC(p1, battleSouShenCard) > num)
		{
			p3 = 13854;
			return false;
		}
		if (m_compActorContainer._0024EVC(p1) == null)
		{
			p3 = 13857;
			return false;
		}
		if (m_compCardGroup._0024XWC(p1) >= ConfigDataSouShenCardGameRuleInfo.Instance.EachTurnUseCardLimit)
		{
			p3 = 13875;
			return false;
		}
		p3 = 0;
		return true;
	}

	public override bool _0024Aad(ControllerId p1, int p2, Grid2D p3, Grid2D p4, out int p5)
	{
		if (!_0024aad(p1, p2, out p5))
		{
			return false;
		}
		BattleTeamBase p6 = m_compActorContainer._0024LVC(p1);
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024bWC(p1, p2);
		SouShenCardType souShenCardType = battleSouShenCard._0024KmA()._0024mMb();
		bool result = false;
		switch (souShenCardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			result = _0024AQA(p6, battleSouShenCard, p3, out p5);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			result = _0024cQA(p6, battleSouShenCard, p3, p4, out p5);
			break;
		}
		return result;
	}

	private bool _0024AQA(BattleTeamBase p1, BattleSouShenCard p2, Grid2D p3, out int p4)
	{
		int p5 = p2._0024KmA()._0024Ajd();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p5);
		if (configDataCharacterInfo == null)
		{
			p4 = -111;
			return false;
		}
		if (!_0024tZC(p1, 1, out p4))
		{
			return false;
		}
		if (!_0024bQA(p3, configDataCharacterInfo.MoveType, out p4))
		{
			return false;
		}
		if (!m_compCardFormation._0024VNA(p1).Contains(p3))
		{
			p4 = 1014;
			return false;
		}
		p4 = 0;
		return true;
	}

	private bool _0024bQA(Grid2D p1, MoveType p2, out int p3)
	{
		BattleGrid battleGrid = m_compMap._0024wEC(p1);
		if (battleGrid == null)
		{
			p3 = 1014;
			return false;
		}
		if (battleGrid._0024JH() != null)
		{
			p3 = 1014;
			return false;
		}
		if (!battleGrid._0024gH(p2))
		{
			p3 = 1013;
			return false;
		}
		p3 = 0;
		return true;
	}

	private List<Grid2D> _0024BQA(BattleTeamBase p1, int p2)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p2);
		if (configDataCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		List<Grid2D> list = m_compCardFormation._0024VNA(p1);
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (Grid2D item in list)
		{
			if (_0024bQA(item, configDataCharacterInfo.MoveType, out var _))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private bool _0024cQA(BattleTeamBase p1, BattleSouShenCard p2, Grid2D p3, Grid2D p4, out int p5)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(p2._0024hmA());
		if (configDataSouShenSpellCardInfo == null)
		{
			p5 = 3101;
			return false;
		}
		if ((configDataSouShenSpellCardInfo.GridSelectConds.Count > 0 || configDataSouShenSpellCardInfo.SelectTargetConds.Count > 0) && !_0024yqA(p1._0024CiA(), configDataSouShenSpellCardInfo, p3))
		{
			p5 = 1031;
			return false;
		}
		return _0024CQA(p1, configDataSouShenSpellCardInfo.CardEffects, p3, p4, out p5);
	}

	private bool _0024CQA(BattleTeamBase p1, IEnumerable<int> p2, Grid2D p3, Grid2D p4, out int p5)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1._0024CiA());
		if (battleActorSouShenMonsterRefiner == null)
		{
			p5 = 13857;
			return false;
		}
		foreach (int item in p2)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null)
			{
				p5 = 3101;
				return false;
			}
			if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				int p6 = configDataSouShenEffectInfo.P1;
				ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024XiC(p6);
				if (actorSkillBase == null)
				{
					p5 = 3101;
					return false;
				}
				if (!battleActorSouShenMonsterRefiner._0024siC(p6, out p5))
				{
					battleActorSouShenMonsterRefiner._0024yiC(p6);
					return false;
				}
				if (actorSkillBase._0024tCA())
				{
					p3 = battleActorSouShenMonsterRefiner._0024GGC();
				}
				if (!actorSkillBase._0024juC(battleActorSouShenMonsterRefiner._0024oGC()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p3)))
				{
					battleActorSouShenMonsterRefiner._0024yiC(p6);
					p5 = 1031;
					return false;
				}
				battleActorSouShenMonsterRefiner._0024yiC(p6);
				BattleGrid battleGrid = m_compMap._0024wEC(p3);
				if (battleGrid != null && _0024dQA(battleGrid._0024JH()))
				{
					p5 = 1031;
					return false;
				}
				battleGrid = m_compMap._0024wEC(p4);
				if (battleGrid != null && _0024dQA(battleGrid._0024JH()))
				{
					p5 = 1032;
					return false;
				}
			}
		}
		p5 = 0;
		return true;
	}

	private bool _0024dQA(BattleActorChar p1)
	{
		return p1?._0024xhC(FightLogicFlag.FightLogicFlag_ImmuneSpellCardTargetSelect) ?? false;
	}

	private void _0024DQA(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		FightCmd p6 = FightCmdGenerator._0024qib(m_compActorContainer._0024LVC(p1)._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), p2, p3, _0024jad(), p4, p5);
		_0024JAd(p6);
	}

	public override bool _0024bad(ControllerId p1, int p2, out int p3)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeEndTurn controllerId={0} teamId={1}", p1, p2);
		BattleTeamBase battleTeamBase = null;
		battleTeamBase = ((p2 == 0) ? m_compActorContainer._0024LVC(p1) : m_compActorContainer._0024MVC(p2));
		if (!_0024EQA(battleTeamBase, out p3))
		{
			DebugUtility._0024WDb("ManualActionCtxMakeEndTurn fail err:{0}", p3);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024niA();
		}
		if (battleTeamBase._0024YHA() is BattleActorChar battleActorChar && !battleActorChar._0024HJC())
		{
			_0024wT = true;
			_0024OQA(p1: false);
		}
		else
		{
			_0024FQA(battleTeamBase);
		}
		p3 = 0;
		return true;
	}

	private void _0024eQA(BattleTeamBase p1)
	{
		if (!_0024wT)
		{
			return;
		}
		if (p1._0024YHA() is BattleActorChar battleActorChar && !battleActorChar._0024HJC())
		{
			if (!battleActorChar._0024RKC(battleActorChar._0024GGC(), out var p2))
			{
				DebugUtility._0024wDb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", p1._0024CiA(), battleActorChar._0024wgC(), p2);
			}
		}
		else
		{
			_0024wT = false;
			_0024FQA(p1);
		}
	}

	private bool _0024EQA(BattleTeamBase p1, out int p2)
	{
		if (!_0024fQA(p1, out p2))
		{
			return false;
		}
		if (m_compRule._0024wbd(p1))
		{
			p2 = 13876;
			return false;
		}
		p2 = 0;
		return true;
	}

	private bool _0024fQA(BattleTeamBase p1, out int p2)
	{
		if (m_currInTurnTeam == null || m_currInTurnTeam != p1)
		{
			p2 = 1009;
			return false;
		}
		if (m_state != BattleFightState.InCampAction)
		{
			p2 = 1106;
			return false;
		}
		if (_0024Bad())
		{
			p2 = 1056;
			return false;
		}
		p2 = 0;
		return true;
	}

	public override bool _0024Bad()
	{
		if (base._0024Bad())
		{
			return true;
		}
		if (_0024wT)
		{
			return true;
		}
		return false;
	}

	private void _0024FQA(BattleTeamBase p1)
	{
		FightCmd p2 = FightCmdGenerator._0024Qib(p1._0024vHA(), p1._0024VHA(), _0024jad());
		_0024JAd(p2);
	}

	public override bool _0024cad(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeCastMonsterRefinerSpell controllerId:{0} param1={1} param2={2} extraIntParam={3}", p1, p2, p3, p4);
		if (!_0024Cad(p1, p2, p3, out p5))
		{
			DebugUtility._0024WDb("ManualActionCtxMakeCastMonsterRefinerSpell fail err:{0}", p5);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024niA();
		}
		_0024gQA(p1, p2, p3, p4);
		p5 = 0;
		return true;
	}

	public override bool _0024Cad(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		BattleTeamBase p5 = m_compActorContainer._0024LVC(p1);
		if (!_0024fQA(p5, out p4))
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			p4 = 13857;
			return false;
		}
		if (!battleActorSouShenMonsterRefiner._0024lHA(p2, p3, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	private void _0024gQA(ControllerId p1, Grid2D p2, Grid2D p3, int p4)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		FightCmd p5 = FightCmdGenerator._0024rib(m_compActorContainer._0024LVC(p1)._0024VHA(), battleActorSouShenMonsterRefiner._0024wgC(), p4, _0024jad(), p2, p3);
		_0024JAd(p5);
	}

	protected override void _0024dad(BattleCamp p1)
	{
		base._0024dad(p1);
		ControllerId p2 = BattleTeamControllerHelper._0024hEb(p1, 0);
		m_compActorContainer._0024EVC(p2)?._0024QHA();
		m_compCardGroup._0024PWC(p2, m_battleTurnCount);
	}

	protected override bool _0024Dad(FightCmd p1)
	{
		DebugUtility._0024VDb("ProcessCmdEndTurn, cmd:{0}, m_fightStep:{1}", p1, m_fightStep);
		int param = p1.m_param1;
		if (param != m_currInTurnTeam._0024vHA())
		{
			string text = $"ProcessCmdEndTurn inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024vHA()} cmd:{p1}";
			DebugUtility._0024WDb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: true));
			battleActorEnv._0024nfd(battleActorEnv._0024Kfd(), p2: true);
			battleActorEnv._0024nfd(p1._0024hzA());
		}
		m_compRule._0024Vbd(m_currInTurnTeam);
		ControllerId p2 = m_currInTurnTeam._0024CiA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p2);
		if (battleActorSouShenMonsterRefiner != null)
		{
			_0024ZOA(battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024rHA();
		}
		m_compCardGroup._0024qWC(p2);
		_0024ErA(p1);
		m_owner._0024sDd()._0024REC();
		m_currInTurnTeam = null;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: false));
		}
		return true;
	}

	protected override bool _0024ead(FightCmd p1)
	{
		DebugUtility._0024VDb("ProcessCmdPlayCard, cmd:{0}, m_fightStep:{1}", p1, m_fightStep);
		_0024erA(p1);
		_0024GQA(p1);
		_0024ErA(p1);
		m_owner._0024sDd()._0024REC();
		return true;
	}

	private void _0024GQA(FightCmd p1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: true));
			battleActorEnv._0024nfd(battleActorEnv._0024Kfd(), p2: true);
			battleActorEnv._0024nfd(p1._0024hzA());
		}
		IBattleCompSouShenCardGroup battleCompSouShenCardGroup = m_owner._0024Ded();
		if (battleCompSouShenCardGroup == null)
		{
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024CiA();
		int param = p1.m_param3;
		BattleSouShenCard battleSouShenCard = battleCompSouShenCardGroup._0024bWC(controllerId, param);
		if (battleSouShenCard == null)
		{
			DebugUtility._0024WDb("DoProcessPlayCard, {0} no hand card:{1}", controllerId, param);
			return;
		}
		int num = battleCompSouShenCardGroup._0024DWC(controllerId);
		battleCompSouShenCardGroup._0024sWC(controllerId, param, out var p2);
		if (!_0024mQA(controllerId, battleSouShenCard))
		{
			if (battleCompSouShenCardGroup._0024AWC(controllerId).Count == 0)
			{
				_0024nQA(battleSouShenCard);
			}
			if (num == p2)
			{
				_0024NQA(battleSouShenCard, p2);
			}
			SouShenCardType souShenCardType = battleSouShenCard._0024KmA()._0024mMb();
			DebugUtility._0024VDb("DoProcessPlayCard {0} cardType={1} cardInstanceId={2} carId={3} ", controllerId, souShenCardType, param, battleSouShenCard._0024hmA());
			switch (souShenCardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				_0024hQA(controllerId, p1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Monster:
				_0024HQA(controllerId, p1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Spell:
				_0024jQA(p1, battleSouShenCard);
				break;
			}
			battleCompSouShenCardGroup._0024UWC(controllerId, battleSouShenCard);
			_0024MQA(controllerId, battleSouShenCard, _0024jad(), p2);
			battleCompSouShenCardGroup._0024SWC(controllerId, battleSouShenCard);
			battleActorEnv._0024qgd();
			if (BattleLogSetting._0024JEb())
			{
				battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: false));
			}
		}
	}

	private void _0024hQA(ControllerId p1, FightCmd p2, BattleSouShenCard p3)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = p3._0024KmA();
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(souShenSimpleCardInfo._0024MMb());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024WDb("ProcessCharacterCard, no CharacterCard:{0}", souShenSimpleCardInfo._0024MMb());
			return;
		}
		Grid2D grid2D = new Grid2D(p2.m_param1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024fVC(p3, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024LQA(p1, battleActorBase);
			Grid2D? p4 = _0024iQA(m_currInTurnTeam._0024CiA());
			battleActorBase._0024QAb(battleActorBase, battleActorBase, 0, 0, p4);
			battleActorBase._0024ZfC();
			battleActorBase._0024EjC(battleActorBase as BattleActorChar);
			_0024Yad();
			(m_owner as IBattleActorEnv)._0024hAb();
		}
		else
		{
			DebugUtility._0024WDb("ProcessCharacterCard, failed to summon CharacterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024MMb(), characterId, grid2D);
		}
	}

	private void _0024HQA(ControllerId p1, FightCmd p2, BattleSouShenCard p3)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = p3._0024KmA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(souShenSimpleCardInfo._0024MMb());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024WDb("ProcessMonsterCard, no MonsterCard:{0}", souShenSimpleCardInfo._0024MMb());
			return;
		}
		Grid2D grid2D = new Grid2D(p2.m_param1);
		int characterId = configDataSouShenMonsterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024gVC(p3, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024LQA(p1, battleActorBase);
			Grid2D? p4 = _0024iQA(p1);
			battleActorBase._0024QAb(battleActorBase, battleActorBase, 0, 0, p4);
			battleActorBase._0024ZfC();
			battleActorBase._0024EjC(battleActorBase as BattleActorChar);
			_0024Yad();
			(m_owner as IBattleActorEnv)._0024hAb();
			m_compCardGroup._0024WWC(p1, battleActorBase);
		}
		else
		{
			DebugUtility._0024WDb("ProcessMonsterCard, failed to summon MonsterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024MMb(), characterId, grid2D);
		}
		m_compCardGroup._0024tWC(p1, p2, p3);
	}

	private Grid2D? _0024iQA(ControllerId p1)
	{
		if (_0024WT.TryGetValue(p1, out var value))
		{
			return value;
		}
		value = _0024IQA(p1);
		_0024WT.Add(p1, value);
		return value;
	}

	private Grid2D? _0024IQA(ControllerId p1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024HVC(p1);
		if (battleActorBase != null)
		{
			return battleActorBase._0024GGC();
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		if (!(m_compMap is BattleCompMap battleCompMap))
		{
			return null;
		}
		return new Grid2D(battleCompMap.m_maxX - 1 - battleActorSouShenMonsterRefiner._0024GGC().X, battleCompMap.m_maxY - 1 - battleActorSouShenMonsterRefiner._0024GGC().Y);
	}

	private void _0024jQA(FightCmd p1, BattleSouShenCard p2)
	{
		ControllerId p3 = m_currInTurnTeam._0024CiA();
		int num = p2._0024hmA();
		if (ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num) == null)
		{
			DebugUtility._0024WDb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			m_compCardGroup._0024TWC(p3, p1, p2);
		}
	}

	protected override bool _0024Ead(FightCmd p1)
	{
		DebugUtility._0024VDb("ProcessCmdCastMonsterRefinerSpell, cmd:{0}, m_fightStep:{1}", p1, m_fightStep);
		_0024erA(p1);
		_0024JQA(p1);
		_0024ErA(p1);
		m_owner._0024sDd()._0024REC();
		return true;
	}

	private void _0024JQA(FightCmd p1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: true));
			battleActorEnv._0024nfd(battleActorEnv._0024Kfd(), p2: true);
			battleActorEnv._0024nfd(p1._0024hzA());
		}
		ControllerId controllerId = m_currInTurnTeam._0024CiA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(controllerId);
		if (battleActorSouShenMonsterRefiner != null && m_owner._0024Ded() != null)
		{
			int p2 = battleActorSouShenMonsterRefiner._0024nHA();
			m_compCardGroup._0024xWC(controllerId, p2);
			IEnumerable<int> p3 = battleActorSouShenMonsterRefiner._0024LHA();
			m_compCardGroup._0024uWC(p3, controllerId, p1, null, battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024PHA();
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024dbb(controllerId);
			m_compProcessQueue._0024hAb();
			battleActorEnv._0024qgd();
			if (BattleLogSetting._0024JEb())
			{
				battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: false));
			}
		}
	}

	private bool _0024kQA(ControllerId p1, BattleGrid p2, ConfigDataSouShenSpellCardInfo p3)
	{
		BattleActorBase battleActorBase = p2._0024tH();
		foreach (SouShenCardSelectGridType gridSelectCond in p3.GridSelectConds)
		{
			switch (gridSelectCond)
			{
			case SouShenCardSelectGridType.SouShenCardSelectGridType_NotFriendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (_0024lQA(p1, battleActorBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectGridType.SouShenCardSelectGridType_Friendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!_0024lQA(p1, battleActorBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectGridType.SouShenCardSelectGridType_OpenSpace:
				if (battleActorBase != null)
				{
					return false;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return true;
	}

	private bool _0024KQA(ControllerId p1, ConfigDataSouShenSpellCardInfo p2, BattleActorBase p3)
	{
		foreach (SpellCardSelectTargetCondInfo selectTargetCond in p2.SelectTargetConds)
		{
			switch (selectTargetCond.CondType)
			{
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlySouShenActor:
				if (p3 == null)
				{
					return false;
				}
				p3._0024VgC();
				if (!(p3 is BattleActorSouShenCharacterBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlyRefiner:
				if (p3 == null)
				{
					return false;
				}
				p3._0024VgC();
				if (!(p3 is BattleActorSouShenMonsterRefiner))
				{
					return false;
				}
				break;
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlyActorSummonedByMonsterCard:
			{
				if (p3 == null)
				{
					return false;
				}
				if (!(p3 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
				{
					return false;
				}
				BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024hHA();
				if (battleSouShenCard == null)
				{
					return false;
				}
				if (battleSouShenCard._0024ImA() != SouShenCardType.SouShenCardType_Monster)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	private bool _0024lQA(ControllerId p1, BattleActorBase p2)
	{
		BattleTeamType p3 = ControllerIdHelper._0024HEb(p1);
		BattleTeamType p4 = p2._0024BGC();
		return BattleTeamTypeRelationship._0024BYA(p3, p4);
	}

	private void _0024LQA(ControllerId p1, BattleActorBase p2)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(p1);
		if (battleActorSouShenMonsterRefiner != null)
		{
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(battleActorSouShenMonsterRefiner._0024mHA());
			if (configDataSouShenMonsterRefinerNPCInfo != null && configDataSouShenMonsterRefinerNPCInfo.ActorAi != 0)
			{
				p2._0024djC(configDataSouShenMonsterRefinerNPCInfo.ActorAi);
			}
		}
	}

	public bool _0024mQA(ControllerId p1, BattleSouShenCard p2)
	{
		bool result = false;
		if (_0024VT != null)
		{
			result = _0024VT(p1, p2);
		}
		return result;
	}

	public override void _0024fad(BattleEvent p1)
	{
		if (_0024vT != null)
		{
			_0024vT._0024AyC(p1);
		}
	}

	private void _0024MQA(ControllerId p1, BattleSouShenCard p2, int p3, int p4)
	{
		BattleEventAfterPlayCard p5 = new BattleEventAfterPlayCard(p1, p2, p3, p4);
		_0024fad(p5);
	}

	private void _0024nQA(BattleSouShenCard p1)
	{
		BattleEventOnPlayLastHandCard p2 = new BattleEventOnPlayLastHandCard(p1);
		_0024fad(p2);
	}

	private void _0024NQA(BattleSouShenCard p1, int p2)
	{
		BattleEventOnSaveTheBestForLast p3 = new BattleEventOnSaveTheBestForLast(p1, p2);
		_0024fad(p3);
	}

	protected override void _0024Fad(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		m_compCardGroup._0024gWC((ControllerId)p2, p3, out p1);
	}

	protected override void _0024gad(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		m_compCardGroup._0024GWC((ControllerId)p2, p3);
		p1 = 0;
	}

	protected override void _0024Gad(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		m_compCardGroup._0024hWC((ControllerId)p2, p3);
		p1 = 0;
	}
}
