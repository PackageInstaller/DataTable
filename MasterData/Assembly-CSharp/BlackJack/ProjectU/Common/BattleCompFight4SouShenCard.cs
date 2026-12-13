using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4SouShenCard(IBattleCompOwner _1, uint _1) : BattleCompFight4PVP(_1, _1)
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	private IBattleCompSouShenBattleEventPipe _0024gT;

	protected BattleCompFormationSetupSouShenCard m_compCardFormation;

	[CompilerGenerated]
	private Func<ControllerId, BattleSouShenCard, bool> _0024GT;

	private bool _0024hT;

	private readonly Dictionary<ControllerId, Grid2D?> _0024HT = new Dictionary<ControllerId, Grid2D?>();

	public event Func<ControllerId, BattleSouShenCard, bool> InterceptorPlayCard
	{
		[CompilerGenerated]
		add
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024GT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Combine(func2, value);
				func = Interlocked.CompareExchange(ref _0024GT, value2, func2);
			}
			while ((object)func != func2);
		}
		[CompilerGenerated]
		remove
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024GT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Remove(func2, value);
				func = Interlocked.CompareExchange(ref _0024GT, value2, func2);
			}
			while ((object)func != func2);
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compCardGroup = m_owner._0024ZyC();
		m_compCardFormation = m_compFormationSetup as BattleCompFormationSetupSouShenCard;
		_0024gT = m_owner._0024aYC();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (_0024hT)
			{
				if (battleTeamBase._0024nHA() is BattleActorChar battleActorChar && !battleActorChar._0024qeC())
				{
					if (!battleActorChar._0024XfC(battleActorChar._0024pbC(), out var ))
					{
						DebugUtility._0024pdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", battleTeamBase._0024rHA(), battleActorChar._0024EbC(), );
					}
				}
				else
				{
					_0024hT = false;
					_0024kqA(battleTeamBase);
				}
			}
		}));
		return true;
	}

	public override void _0024GqC()
	{
		base._0024GqC();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (_0024hT)
			{
				if (battleTeamBase._0024nHA() is BattleActorChar battleActorChar && !battleActorChar._0024qeC())
				{
					if (!battleActorChar._0024XfC(battleActorChar._0024pbC(), out var ))
					{
						DebugUtility._0024pdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", battleTeamBase._0024rHA(), battleActorChar._0024EbC(), );
					}
				}
				else
				{
					_0024hT = false;
					_0024kqA(battleTeamBase);
				}
			}
		}));
	}

	public override void _0024iqC(BattleEvent _1)
	{
		base._0024iqC(_1);
		if (_0024BqA(_1))
		{
			_0024cUC(_1);
		}
	}

	private bool _0024BqA(BattleEvent _1)
	{
		BattleEventType battleEventType = _1._0024FYA();
		if ((uint)(battleEventType - 33) <= 2u || (uint)(battleEventType - 38) <= 3u)
		{
			return false;
		}
		return true;
	}

	protected override void _0024PuC(BattleActorChar _1)
	{
		base._0024PuC(_1);
		if (!(_1 is BattleActorSouShenCharacterBase) && _1.Master != null && _1.Master._0024qeC())
		{
			_1._0024dbC(0);
			_1._0024pEC(_1: true);
			_1._0024YZA(_1);
		}
	}

	public override bool _0024quC(BattleTeamBase _1, int _1, out int _1)
	{
		if (_1 != null)
		{
			int num = 0;
			foreach (BattleActorBase item in _1._0024MHA())
			{
				if (item is BattleActorChar battleActorChar && !battleActorChar._0024qeC() && (battleActorChar._0024NeC() || battleActorChar._0024neC()))
				{
					num++;
				}
			}
			if (num + _1 > ConfigDataSouShenCardGameRuleInfo.Instance.CharacterCountLimit)
			{
				_1 = 13874;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public override Grid2D _0024QuC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return Grid2D.Null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024MLA());
		if (configDataSouShenSpellCardInfo == null)
		{
			return _1.get_Item(0);
		}
		return _0024ruC(_1, configDataSouShenSpellCardInfo.CardEffects, _1);
	}

	public override Grid2D _0024ruC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return Grid2D.Null;
		}
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (int item2 in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = _1._0024gdC(p);
			if (actorSkillBase == null)
			{
				continue;
			}
			Grid2D grid2D = Grid2D.Null;
			int num = 0;
			foreach (Grid2D item3 in _1)
			{
				BattleGrid battleGrid = m_compMap._0024fZc(item3);
				List<BattleGridInfo4Attack> list2 = actorSkillBase._0024KoC(battleGrid);
				int num2 = 0;
				list.Clear();
				foreach (BattleGridInfo4Attack item4 in list2)
				{
					if (item4.m_attackable)
					{
						BattleActorBase item = item4.m_battleGrid._0024SH();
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
			_1._0024GdC(p);
			if (Grid2D._0024afb(grid2D, Grid2D.Null))
			{
				return grid2D;
			}
		}
		return _1.get_Item(0);
	}

	public override bool _0024RuC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		if (battleTeamBase == null)
		{
			_1 = 1004;
			return false;
		}
		SouShenSimpleCardInfo souShenSimpleCardInfo = battleSouShenCard._0024qLA();
		switch (souShenSimpleCardInfo._0024Cmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
		{
			int num = souShenSimpleCardInfo._0024Wdd();
			_1 = _0024gqA(battleTeamBase, num);
			_1 = 0;
			return true;
		}
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024MLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				bool result = _0024dqA(_1, configDataSouShenSpellCardInfo.CardEffects, out _1, out var _2);
				_0024cqA(_1, configDataSouShenSpellCardInfo, _2, out _1);
				return result;
			}
			_1 = new List<Grid2D>();
			_1 = 0;
			foreach (BattleGrid item in m_compMap._0024hZc())
			{
				if (item != null && _0024OqA(_1, item, configDataSouShenSpellCardInfo))
				{
					BattleActorBase battleActorBase = item._0024SH();
					if (_0024pqA(_1, configDataSouShenSpellCardInfo, battleActorBase))
					{
						_1.Add(item._0024dH());
					}
				}
			}
			return true;
		}
		default:
			_1 = 13853;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
	}

	private void _0024cqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, List<Grid2D> _1, out List<Grid2D> _1)
	{
		if (_1.GridSelectConds.Count == 0 && _1.SelectTargetConds.Count == 0)
		{
			_1 = _1;
			return;
		}
		_1 = new List<Grid2D>();
		foreach (Grid2D item in _1)
		{
			if (_0024CqA(_1, _1, item))
			{
				_1.Add(item);
			}
		}
	}

	private bool _0024CqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, Grid2D _1)
	{
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024OqA(_1, battleGrid, _1))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleGrid._0024SH();
		if (!_0024pqA(_1, _1, battleActorBase))
		{
			return false;
		}
		return true;
	}

	public override bool _0024suC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		if (Grid2D._0024ZEb(_1, Grid2D.Null))
		{
			_1 = 1031;
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		if (m_compActorContainer._0024IqC(_1) == null)
		{
			_1 = 1004;
			return false;
		}
		switch (battleSouShenCard._0024qLA()._0024Cmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			_1 = 1032;
			return false;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024MLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024DqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1, out _1, out _1);
			}
			_1 = 3101;
			return false;
		}
		default:
			_1 = 13853;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
	}

	private bool _0024dqA(ControllerId _1, IEnumerable<int> _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		bool result = false;
		foreach (int item2 in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
			if (actorSkillBase == null)
			{
				_1 = 3101;
				return false;
			}
			if (actorSkillBase._0024QCA())
			{
				result = false;
			}
			else
			{
				foreach (BattleGridInfo4Select item3 in actorSkillBase._0024MOC(battleActorSouShenMonsterRefiner._0024WbC()))
				{
					if (!item3.m_selectable)
					{
						continue;
					}
					BattleActorChar battleActorChar = item3.m_battleGrid._0024jH();
					if (!_0024HqA(battleActorChar))
					{
						Grid2D item = item3.m_battleGrid._0024dH();
						if (_1.Count == 0)
						{
							_1 = new List<Grid2D>();
						}
						if (!_1.Contains(item))
						{
							_1.Add(item);
						}
					}
				}
				result = true;
			}
			battleActorSouShenMonsterRefiner._0024GdC(p);
		}
		_1 = 0;
		return result;
	}

	private bool _0024DqA(ControllerId _1, IEnumerable<int> _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		bool result = false;
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (battleGrid == null)
		{
			_1 = 1031;
			return false;
		}
		foreach (int item2 in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
			if (actorSkillBase == null)
			{
				_1 = 3101;
				return false;
			}
			foreach (BattleGridInfo4Select item3 in actorSkillBase._0024XeA(battleGrid))
			{
				if (item3.m_selectable)
				{
					Grid2D item = item3.m_battleGrid._0024dH();
					if (_1.Count == 0)
					{
						_1 = new List<Grid2D>();
					}
					if (!_1.Contains(item))
					{
						_1.Add(item);
					}
				}
			}
			battleActorSouShenMonsterRefiner._0024GdC(p);
			result = true;
		}
		_1 = 0;
		return result;
	}

	public override IEnumerable<Grid2D> _0024SuC(ControllerId _1, int _1, Grid2D _1)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		if (battleSouShenCard == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		if (m_compActorContainer._0024IqC(_1) == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		switch (battleSouShenCard._0024qLA()._0024Cmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return new List<Grid2D> { _1 };
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024MLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return EnumerableEmptyRefs.EmptyGrid2DList;
			}
			return _0024eqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1);
		}
		default:
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
	}

	private IEnumerable<Grid2D> _0024eqA(ControllerId _1, IEnumerable<int> _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (battleGrid == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		List<Grid2D> list = null;
		foreach (int item2 in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item2);
			if (configDataSouShenEffectInfo == null || configDataSouShenEffectInfo.EffectType != SouShenEffectType.SouShenEffectType_CastSkill)
			{
				continue;
			}
			int p = configDataSouShenEffectInfo.P1;
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
			if (actorSkillBase == null)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item3 in actorSkillBase._0024KoC(battleGrid))
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				Grid2D item = item3.m_battleGrid._0024dH();
				BattleActorChar battleActorChar = item3.m_battleGrid._0024jH();
				if (!_0024HqA(battleActorChar) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			battleActorSouShenMonsterRefiner._0024GdC(p);
			break;
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		return list;
	}

	public override bool _0024tuC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024aHA();
		return _0024dqA(_1, enumerable, out _1, out _1);
	}

	public override bool _0024TuC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024aHA();
		return _0024DqA(_1, enumerable, _1, out _1, out _1);
	}

	public override IEnumerable<Grid2D> _0024uuC(ControllerId _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024aHA();
		return _0024eqA(_1, enumerable, _1);
	}

	public override bool _0024UuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		return _0024hqA(battleTeamBase, battleActorSouShenMonsterRefiner._0024aHA(), _1, _1, out _1);
	}

	public override int _0024vuC(ControllerId _1, int _1)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		if (battleSouShenCard == null)
		{
			return 0;
		}
		switch (battleSouShenCard._0024qLA()._0024Cmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return 1;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024MLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return 0;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024EqA(configDataSouShenSpellCardInfo.CardEffects);
			}
			return 1;
		}
		default:
			return 0;
		}
	}

	public override int _0024VuC(ControllerId _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return 0;
		}
		return _0024EqA(battleActorSouShenMonsterRefiner._0024aHA());
	}

	public override FightCmd _0024wuC(ControllerId _1, BattleActorChar _1)
	{
		FightCmd fightCmd = m_compCardGroup._0024yrC(_1, _1);
		if (fightCmd != null)
		{
			return fightCmd;
		}
		return base._0024wuC(_1, _1);
	}

	private int _0024EqA(IEnumerable<int> _1)
	{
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
				if (SkillFuncTypeHelper._0024Keb(configDataSkillInfo.SkillFuncType) || SkillFuncTypeHelper._0024keb(configDataSkillInfo.SkillFuncType))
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

	public override bool _0024WuC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakePlayCard controllerId:{0} cardInstanceId={1} param1={2} param2={3} extraIntParam={4}", _1, _1, _1, _1, _1);
		if (!_0024XuC(_1, _1, _1, _1, out _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakePlayCard fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024BiA();
		}
		_0024iqA(_1, _1, _1, _1, _1);
		_1 = 0;
		return true;
	}

	public override bool _0024xuC(ControllerId _1, int _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		if (!_0024JqA(battleTeamBase, out _1))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		int num = m_compCardGroup._0024ArC(_1);
		if (m_compCardGroup._0024frC(_1, battleSouShenCard) > num)
		{
			_1 = 13854;
			return false;
		}
		if (m_compActorContainer._0024BqC(_1) == null)
		{
			_1 = 13857;
			return false;
		}
		if (m_compCardGroup._0024UrC(_1) >= ConfigDataSouShenCardGameRuleInfo.Instance.EachTurnUseCardLimit)
		{
			_1 = 13875;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024XuC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!_0024xuC(_1, _1, out _1))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024yQC(_1, _1);
		SouShenCardType souShenCardType = battleSouShenCard._0024qLA()._0024Cmb();
		bool result = false;
		switch (souShenCardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			result = _0024fqA(battleTeamBase, battleSouShenCard, _1, out _1);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			result = _0024GqA(battleTeamBase, battleSouShenCard, _1, _1, out _1);
			break;
		}
		return result;
	}

	private bool _0024fqA(BattleTeamBase _1, BattleSouShenCard _1, Grid2D _1, out int _1)
	{
		int num = _1._0024qLA()._0024Wdd();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024quC(_1, 1, out _1))
		{
			return false;
		}
		if (!_0024FqA(_1, configDataCharacterInfo.MoveType, out _1))
		{
			return false;
		}
		if (!m_compCardFormation._0024bNA(_1).Contains(_1))
		{
			_1 = 1014;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024FqA(Grid2D _1, MoveType _1, out int _1)
	{
		BattleGrid battleGrid = m_compMap._0024fZc(_1);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (battleGrid._0024jH() != null)
		{
			_1 = 1014;
			return false;
		}
		if (!battleGrid._0024FH(_1))
		{
			_1 = 1013;
			return false;
		}
		_1 = 0;
		return true;
	}

	private List<Grid2D> _0024gqA(BattleTeamBase _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		List<Grid2D> list = m_compCardFormation._0024bNA(_1);
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (Grid2D item in list)
		{
			if (_0024FqA(item, configDataCharacterInfo.MoveType, out var _))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private bool _0024GqA(BattleTeamBase _1, BattleSouShenCard _1, Grid2D _1, Grid2D _1, out int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024MLA());
		if (configDataSouShenSpellCardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if ((configDataSouShenSpellCardInfo.GridSelectConds.Count > 0 || configDataSouShenSpellCardInfo.SelectTargetConds.Count > 0) && !_0024CqA(_1._0024rHA(), configDataSouShenSpellCardInfo, _1))
		{
			_1 = 1031;
			return false;
		}
		return _0024hqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1, _1, out _1);
	}

	private bool _0024hqA(BattleTeamBase _1, IEnumerable<int> _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1._0024rHA());
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		foreach (int item in _1)
		{
			ConfigDataSouShenEffectInfo configDataSouShenEffectInfo = ConfigDataLoader.Instance.GetConfigDataSouShenEffectInfo(item);
			if (configDataSouShenEffectInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (configDataSouShenEffectInfo.EffectType == SouShenEffectType.SouShenEffectType_CastSkill)
			{
				int p = configDataSouShenEffectInfo.P1;
				ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024gdC(p);
				if (actorSkillBase == null)
				{
					_1 = 3101;
					return false;
				}
				if (!battleActorSouShenMonsterRefiner._0024AdC(p, out _1))
				{
					battleActorSouShenMonsterRefiner._0024GdC(p);
					return false;
				}
				if (actorSkillBase._0024QCA())
				{
					_1 = battleActorSouShenMonsterRefiner._0024pbC();
				}
				if (!actorSkillBase._0024MOC(battleActorSouShenMonsterRefiner._0024WbC()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1)))
				{
					battleActorSouShenMonsterRefiner._0024GdC(p);
					_1 = 1031;
					return false;
				}
				battleActorSouShenMonsterRefiner._0024GdC(p);
				BattleGrid battleGrid = m_compMap._0024fZc(_1);
				if (battleGrid != null && _0024HqA(battleGrid._0024jH()))
				{
					_1 = 1031;
					return false;
				}
				battleGrid = m_compMap._0024fZc(_1);
				if (battleGrid != null && _0024HqA(battleGrid._0024jH()))
				{
					_1 = 1032;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024HqA(BattleActorChar _1)
	{
		return _1?._0024FcC(FightLogicFlag.FightLogicFlag_ImmuneSpellCardTargetSelect) ?? false;
	}

	private void _0024iqA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		FightCmd fightCmd = FightCmdGenerator._0024HHb(m_compActorContainer._0024IqC(_1)._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), _1, _1, _0024gUC(), _1, _1);
		_0024GvC(fightCmd);
	}

	public override bool _0024yuC(ControllerId _1, int _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeEndTurn controllerId={0} teamId={1}", _1, _1);
		BattleTeamBase battleTeamBase = null;
		battleTeamBase = ((_1 == 0) ? m_compActorContainer._0024IqC(_1) : m_compActorContainer._0024JqC(_1));
		if (!_0024jqA(battleTeamBase, out _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeEndTurn fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024BiA();
		}
		if (battleTeamBase._0024nHA() is BattleActorChar battleActorChar && !battleActorChar._0024qeC())
		{
			_0024hT = true;
			_0024tqA(_1: false);
		}
		else
		{
			_0024kqA(battleTeamBase);
		}
		_1 = 0;
		return true;
	}

	private void _0024IqA(BattleTeamBase _1)
	{
		if (!_0024hT)
		{
			return;
		}
		if (_1._0024nHA() is BattleActorChar battleActorChar && !battleActorChar._0024qeC())
		{
			if (!battleActorChar._0024XfC(battleActorChar._0024pbC(), out var _2))
			{
				DebugUtility._0024pdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", _1._0024rHA(), battleActorChar._0024EbC(), _2);
			}
		}
		else
		{
			_0024hT = false;
			_0024kqA(_1);
		}
	}

	private bool _0024jqA(BattleTeamBase _1, out int _1)
	{
		if (!_0024JqA(_1, out _1))
		{
			return false;
		}
		if (m_compRule._0024tVC(_1))
		{
			_1 = 13876;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024JqA(BattleTeamBase _1, out int _1)
	{
		if (m_currInTurnTeam == null || m_currInTurnTeam != _1)
		{
			_1 = 1009;
			return false;
		}
		if (m_state != BattleFightState.InCampAction)
		{
			_1 = 1106;
			return false;
		}
		if (_0024YuC())
		{
			_1 = 1056;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024YuC()
	{
		if (base._0024YuC())
		{
			return true;
		}
		if (_0024hT)
		{
			return true;
		}
		return false;
	}

	private void _0024kqA(BattleTeamBase _1)
	{
		FightCmd fightCmd = FightCmdGenerator._0024iHb(_1._0024JHA(), _1._0024kHA(), _0024gUC());
		_0024GvC(fightCmd);
	}

	public override bool _0024zuC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeCastMonsterRefinerSpell controllerId:{0} param1={1} param2={2} extraIntParam={3}", _1, _1, _1, _1);
		if (!_0024ZuC(_1, _1, _1, out _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeCastMonsterRefinerSpell fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024BiA();
		}
		_0024KqA(_1, _1, _1, _1);
		_1 = 0;
		return true;
	}

	public override bool _0024ZuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		if (!_0024JqA(battleTeamBase, out _1))
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		if (!battleActorSouShenMonsterRefiner._0024ZhA(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024KqA(ControllerId _1, Grid2D _1, Grid2D _1, int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		FightCmd fightCmd = FightCmdGenerator._0024IHb(m_compActorContainer._0024IqC(_1)._0024kHA(), battleActorSouShenMonsterRefiner._0024EbC(), _1, _0024gUC(), _1, _1);
		_0024GvC(fightCmd);
	}

	protected override void _0024aUC(BattleCamp _1)
	{
		base._0024aUC(_1);
		ControllerId controllerId = BattleTeamControllerHelper._0024aeb(_1, 0);
		m_compActorContainer._0024BqC(controllerId)?._0024fHA();
		m_compCardGroup._0024MrC(controllerId, m_battleTurnCount);
	}

	protected override bool _0024AUC(FightCmd _1)
	{
		DebugUtility._0024Odb("ProcessCmdEndTurn, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		int param = _1.m_param1;
		if (param != m_currInTurnTeam._0024JHA())
		{
			string text = $"ProcessCmdEndTurn inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024JHA()} cmd:{_1}";
			DebugUtility._0024Pdb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: true));
			battleActorEnv._0024jZC(battleActorEnv._0024GZC(), _1: true);
			battleActorEnv._0024jZC(_1._0024lYA());
		}
		m_compRule._0024SVC(m_currInTurnTeam);
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(controllerId);
		if (battleActorSouShenMonsterRefiner != null)
		{
			_0024fOA(battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024FHA();
		}
		m_compCardGroup._0024nrC(controllerId);
		_0024jQA(_1);
		m_owner._0024oyC()._0024AZc();
		m_currInTurnTeam = null;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: false));
		}
		return true;
	}

	protected override bool _0024bUC(FightCmd _1)
	{
		DebugUtility._0024Odb("ProcessCmdPlayCard, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		_0024IQA(_1);
		_0024lqA(_1);
		_0024jQA(_1);
		m_owner._0024oyC()._0024AZc();
		return true;
	}

	private void _0024lqA(FightCmd _1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: true));
			battleActorEnv._0024jZC(battleActorEnv._0024GZC(), _1: true);
			battleActorEnv._0024jZC(_1._0024lYA());
		}
		IBattleCompSouShenCardGroup battleCompSouShenCardGroup = m_owner._0024ZyC();
		if (battleCompSouShenCardGroup == null)
		{
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		int param = _1.m_param3;
		BattleSouShenCard battleSouShenCard = battleCompSouShenCardGroup._0024yQC(controllerId, param);
		if (battleSouShenCard == null)
		{
			DebugUtility._0024Pdb("DoProcessPlayCard, {0} no hand card:{1}", controllerId, param);
			return;
		}
		int num = battleCompSouShenCardGroup._0024ArC(controllerId);
		battleCompSouShenCardGroup._0024prC(controllerId, param, out var _2);
		if (!_0024QqA(controllerId, battleSouShenCard))
		{
			if (battleCompSouShenCardGroup._0024XQC(controllerId).Count == 0)
			{
				_0024RqA(battleSouShenCard);
			}
			if (num == _2)
			{
				_0024sqA(battleSouShenCard, _2);
			}
			SouShenCardType souShenCardType = battleSouShenCard._0024qLA()._0024Cmb();
			DebugUtility._0024Odb("DoProcessPlayCard {0} cardType={1} cardInstanceId={2} carId={3} ", controllerId, souShenCardType, param, battleSouShenCard._0024MLA());
			switch (souShenCardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				_0024LqA(controllerId, _1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Monster:
				_0024mqA(controllerId, _1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Spell:
				_0024NqA(_1, battleSouShenCard);
				break;
			}
			battleCompSouShenCardGroup._0024RrC(controllerId, battleSouShenCard);
			_0024rqA(controllerId, battleSouShenCard, _0024gUC(), _2);
			battleCompSouShenCardGroup._0024PrC(controllerId, battleSouShenCard);
			battleActorEnv._0024mAd();
			if (BattleLogSetting._0024Ceb())
			{
				battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: false));
			}
		}
	}

	private void _0024LqA(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = _1._0024qLA();
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(souShenSimpleCardInfo._0024dmb());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024Pdb("ProcessCharacterCard, no CharacterCard:{0}", souShenSimpleCardInfo._0024dmb());
			return;
		}
		Grid2D grid2D = new Grid2D(_1.m_param1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024cqC(_1, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024qqA(_1, battleActorBase);
			Grid2D? grid2D2 = _0024MqA(m_currInTurnTeam._0024rHA());
			battleActorBase._0024Kab(battleActorBase, battleActorBase, 0, 0, grid2D2);
			battleActorBase._0024IaC();
			battleActorBase._0024nDC(battleActorBase as BattleActorChar);
			_0024VUC();
			(m_owner as IBattleActorEnv)._0024bab();
		}
		else
		{
			DebugUtility._0024Pdb("ProcessCharacterCard, failed to summon CharacterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024dmb(), characterId, grid2D);
		}
	}

	private void _0024mqA(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = _1._0024qLA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(souShenSimpleCardInfo._0024dmb());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024Pdb("ProcessMonsterCard, no MonsterCard:{0}", souShenSimpleCardInfo._0024dmb());
			return;
		}
		Grid2D grid2D = new Grid2D(_1.m_param1);
		int characterId = configDataSouShenMonsterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024dqC(_1, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024qqA(_1, battleActorBase);
			Grid2D? grid2D2 = _0024MqA(_1);
			battleActorBase._0024Kab(battleActorBase, battleActorBase, 0, 0, grid2D2);
			battleActorBase._0024IaC();
			battleActorBase._0024nDC(battleActorBase as BattleActorChar);
			_0024VUC();
			(m_owner as IBattleActorEnv)._0024bab();
			m_compCardGroup._0024TrC(_1, battleActorBase);
		}
		else
		{
			DebugUtility._0024Pdb("ProcessMonsterCard, failed to summon MonsterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024dmb(), characterId, grid2D);
		}
		m_compCardGroup._0024qrC(_1, _1, _1);
	}

	private Grid2D? _0024MqA(ControllerId _1)
	{
		if (_0024HT.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = _0024nqA(_1);
		_0024HT.Add(_1, value);
		return value;
	}

	private Grid2D? _0024nqA(ControllerId _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024EqC(_1);
		if (battleActorBase != null)
		{
			return battleActorBase._0024pbC();
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		if (!(m_compMap is BattleCompMap battleCompMap))
		{
			return null;
		}
		return new Grid2D(battleCompMap.m_maxX - 1 - battleActorSouShenMonsterRefiner._0024pbC().X, battleCompMap.m_maxY - 1 - battleActorSouShenMonsterRefiner._0024pbC().Y);
	}

	private void _0024NqA(FightCmd _1, BattleSouShenCard _1)
	{
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		int num = _1._0024MLA();
		if (ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num) == null)
		{
			DebugUtility._0024Pdb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			m_compCardGroup._0024QrC(controllerId, _1, _1);
		}
	}

	protected override bool _0024BUC(FightCmd _1)
	{
		DebugUtility._0024Odb("ProcessCmdCastMonsterRefinerSpell, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		_0024IQA(_1);
		_0024oqA(_1);
		_0024jQA(_1);
		m_owner._0024oyC()._0024AZc();
		return true;
	}

	private void _0024oqA(FightCmd _1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: true));
			battleActorEnv._0024jZC(battleActorEnv._0024GZC(), _1: true);
			battleActorEnv._0024jZC(_1._0024lYA());
		}
		ControllerId controllerId = m_currInTurnTeam._0024rHA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(controllerId);
		if (battleActorSouShenMonsterRefiner != null && m_owner._0024ZyC() != null)
		{
			int num = battleActorSouShenMonsterRefiner._0024BHA();
			m_compCardGroup._0024urC(controllerId, num);
			IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024aHA();
			m_compCardGroup._0024rrC(enumerable, controllerId, _1, null, battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024eHA();
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024xab(controllerId);
			m_compProcessQueue._0024bab();
			battleActorEnv._0024mAd();
			if (BattleLogSetting._0024Ceb())
			{
				battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: false));
			}
		}
	}

	private bool _0024OqA(ControllerId _1, BattleGrid _1, ConfigDataSouShenSpellCardInfo _1)
	{
		BattleActorBase battleActorBase = _1._0024SH();
		foreach (SouShenCardSelectGridType gridSelectCond in _1.GridSelectConds)
		{
			switch (gridSelectCond)
			{
			case SouShenCardSelectGridType.SouShenCardSelectGridType_NotFriendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (_0024PqA(_1, battleActorBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectGridType.SouShenCardSelectGridType_Friendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!_0024PqA(_1, battleActorBase))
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

	private bool _0024pqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, BattleActorBase _1)
	{
		foreach (SpellCardSelectTargetCondInfo selectTargetCond in _1.SelectTargetConds)
		{
			switch (selectTargetCond.CondType)
			{
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlySouShenActor:
				if (_1 == null)
				{
					return false;
				}
				_1._0024ebC();
				if (!(_1 is BattleActorSouShenCharacterBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlyRefiner:
				if (_1 == null)
				{
					return false;
				}
				_1._0024ebC();
				if (!(_1 is BattleActorSouShenMonsterRefiner))
				{
					return false;
				}
				break;
			case SouShenCardSelectTargetType.SouShenCardSelectTargetType_OnlyActorSummonedByMonsterCard:
			{
				if (_1 == null)
				{
					return false;
				}
				if (!(_1 is BattleActorSouShenCharacterBase battleActorSouShenCharacterBase))
				{
					return false;
				}
				BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024VhA();
				if (battleSouShenCard == null)
				{
					return false;
				}
				if (battleSouShenCard._0024oLA() != SouShenCardType.SouShenCardType_Monster)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	private bool _0024PqA(ControllerId _1, BattleActorBase _1)
	{
		BattleTeamType battleTeamType = ControllerIdHelper._0024Aeb(_1);
		BattleTeamType battleTeamType2 = _1._0024kbC();
		return BattleTeamTypeRelationship._0024gyA(battleTeamType, battleTeamType2);
	}

	private void _0024qqA(ControllerId _1, BattleActorBase _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(_1);
		if (battleActorSouShenMonsterRefiner != null)
		{
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(battleActorSouShenMonsterRefiner._0024AHA());
			if (configDataSouShenMonsterRefinerNPCInfo != null && configDataSouShenMonsterRefinerNPCInfo.ActorAi != 0)
			{
				_1._0024LDC(configDataSouShenMonsterRefinerNPCInfo.ActorAi);
			}
		}
	}

	public bool _0024QqA(ControllerId _1, BattleSouShenCard _1)
	{
		bool result = false;
		if (_0024GT != null)
		{
			result = _0024GT(_1, _1);
		}
		return result;
	}

	public override void _0024cUC(BattleEvent _1)
	{
		if (_0024gT != null)
		{
			_0024gT._0024XsC(_1);
		}
	}

	private void _0024rqA(ControllerId _1, BattleSouShenCard _1, int _1, int _1)
	{
		BattleEventAfterPlayCard battleEventAfterPlayCard = new BattleEventAfterPlayCard(_1, _1, _1, _1);
		_0024cUC(battleEventAfterPlayCard);
	}

	private void _0024RqA(BattleSouShenCard _1)
	{
		BattleEventOnPlayLastHandCard battleEventOnPlayLastHandCard = new BattleEventOnPlayLastHandCard(_1);
		_0024cUC(battleEventOnPlayLastHandCard);
	}

	private void _0024sqA(BattleSouShenCard _1, int _1)
	{
		BattleEventOnSaveTheBestForLast battleEventOnSaveTheBestForLast = new BattleEventOnSaveTheBestForLast(_1, _1);
		_0024cUC(battleEventOnSaveTheBestForLast);
	}

	protected override void _0024CUC(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		m_compCardGroup._0024drC((ControllerId)num, num2, out _1);
	}

	protected override void _0024dUC(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		m_compCardGroup._0024DrC((ControllerId)num, num2);
		_1 = 0;
	}

	protected override void _0024DUC(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		m_compCardGroup._0024erC((ControllerId)num, num2);
		_1 = 0;
	}
}
