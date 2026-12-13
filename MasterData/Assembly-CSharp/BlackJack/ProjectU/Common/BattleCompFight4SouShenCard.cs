using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompFight4SouShenCard(IBattleCompOwner _1, uint _1) : BattleCompFight4PVP(_1, _1)
{
	protected IBattleCompSouShenCardGroup m_compCardGroup;

	private IBattleCompSouShenBattleEventPipe _0024kT;

	protected BattleCompFormationSetupSouShenCard m_compCardFormation;

	[CompilerGenerated]
	private Func<ControllerId, BattleSouShenCard, bool> _0024KT;

	private bool _0024lT;

	private readonly Dictionary<ControllerId, Grid2D?> _0024LT = new Dictionary<ControllerId, Grid2D?>();

	public event Func<ControllerId, BattleSouShenCard, bool> InterceptorPlayCard
	{
		[CompilerGenerated]
		add
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024KT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Combine(func2, value);
				func = Interlocked.CompareExchange(ref _0024KT, value2, func2);
			}
			while ((object)func != func2);
		}
		[CompilerGenerated]
		remove
		{
			Func<ControllerId, BattleSouShenCard, bool> func = _0024KT;
			Func<ControllerId, BattleSouShenCard, bool> func2;
			do
			{
				func2 = func;
				Func<ControllerId, BattleSouShenCard, bool> value2 = (Func<ControllerId, BattleSouShenCard, bool>)Delegate.Remove(func2, value);
				func = Interlocked.CompareExchange(ref _0024KT, value2, func2);
			}
			while ((object)func != func2);
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compCardGroup = m_owner._0024Bdd();
		m_compCardFormation = m_compFormationSetup as BattleCompFormationSetupSouShenCard;
		_0024kT = m_owner._0024cdd();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Combine(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (_0024lT)
			{
				if (battleTeamBase._0024kHA() is BattleActorChar battleActorChar && !battleActorChar._0024LIC())
				{
					if (!battleActorChar._0024uJC(battleActorChar._0024lFC(), out var ))
					{
						DebugUtility._0024Qdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", battleTeamBase._0024oHA(), battleActorChar._0024AFC(), );
					}
				}
				else
				{
					_0024lT = false;
					_0024MqA(battleTeamBase);
				}
			}
		}));
		return true;
	}

	public override void _0024jUC()
	{
		base._0024jUC();
		EventOnWaitInput = (Action<BattleTeamBase>)Delegate.Remove(EventOnWaitInput, (Action<BattleTeamBase>)((BattleTeamBase battleTeamBase) =>
		{
			if (_0024lT)
			{
				if (battleTeamBase._0024kHA() is BattleActorChar battleActorChar && !battleActorChar._0024LIC())
				{
					if (!battleActorChar._0024uJC(battleActorChar._0024lFC(), out var ))
					{
						DebugUtility._0024Qdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", battleTeamBase._0024oHA(), battleActorChar._0024AFC(), );
					}
				}
				else
				{
					_0024lT = false;
					_0024MqA(battleTeamBase);
				}
			}
		}));
	}

	public override void _0024KUC(BattleEvent _1)
	{
		base._0024KUC(_1);
		if (_0024eqA(_1))
		{
			_0024ezC(_1);
		}
	}

	private bool _0024eqA(BattleEvent _1)
	{
		BattleEventType battleEventType = _1._0024GYA();
		if ((uint)(battleEventType - 33) <= 2u || (uint)(battleEventType - 38) <= 3u)
		{
			return false;
		}
		return true;
	}

	protected override void _0024RYC(BattleActorChar _1)
	{
		base._0024RYC(_1);
		if (!(_1 is BattleActorSouShenCharacterBase) && _1.Master != null && _1.Master._0024LIC())
		{
			_1._0024zfC(0);
			_1._0024ljC(_1: true);
			_1._0024aab(_1);
		}
	}

	public override bool _0024sYC(BattleTeamBase _1, int _1, out int _1)
	{
		if (_1 != null)
		{
			int num = 0;
			foreach (BattleActorBase item in _1._0024JHA())
			{
				if (item is BattleActorChar battleActorChar && !battleActorChar._0024LIC() && (battleActorChar._0024jIC() || battleActorChar._0024IIC()))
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

	public override Grid2D _0024SYC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return Grid2D.Null;
		}
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024rLA());
		if (configDataSouShenSpellCardInfo == null)
		{
			return _1.get_Item(0);
		}
		return _0024tYC(_1, configDataSouShenSpellCardInfo.CardEffects, _1);
	}

	public override Grid2D _0024tYC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1)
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
			ActorSkillBase actorSkillBase = _1._0024BHC(p);
			if (actorSkillBase == null)
			{
				continue;
			}
			Grid2D grid2D = Grid2D.Null;
			int num = 0;
			foreach (Grid2D item3 in _1)
			{
				BattleGrid battleGrid = m_compMap._0024AeC(item3);
				List<BattleGridInfo4Attack> list2 = actorSkillBase._0024HSC(battleGrid);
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
			_1._0024cHC(p);
			if (Grid2D._0024Bfb(grid2D, Grid2D.Null))
			{
				return grid2D;
			}
		}
		return _1.get_Item(0);
	}

	public override bool _0024TYC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		if (battleTeamBase == null)
		{
			_1 = 1004;
			return false;
		}
		SouShenSimpleCardInfo souShenSimpleCardInfo = battleSouShenCard._0024ULA();
		switch (souShenSimpleCardInfo._0024gmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
		{
			int num = souShenSimpleCardInfo._0024YHd();
			_1 = _0024IqA(battleTeamBase, num);
			_1 = 0;
			return true;
		}
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024rLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				bool result = _0024FqA(_1, configDataSouShenSpellCardInfo.CardEffects, out _1, out var _2);
				_0024EqA(_1, configDataSouShenSpellCardInfo, _2, out _1);
				return result;
			}
			_1 = new List<Grid2D>();
			_1 = 0;
			foreach (BattleGrid item in m_compMap._0024CeC())
			{
				if (item != null && _0024rqA(_1, item, configDataSouShenSpellCardInfo))
				{
					BattleActorBase battleActorBase = item._0024tH();
					if (_0024RqA(_1, configDataSouShenSpellCardInfo, battleActorBase))
					{
						_1.Add(item._0024DH());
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

	private void _0024EqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, List<Grid2D> _1, out List<Grid2D> _1)
	{
		if (_1.GridSelectConds.Count == 0 && _1.SelectTargetConds.Count == 0)
		{
			_1 = _1;
			return;
		}
		_1 = new List<Grid2D>();
		foreach (Grid2D item in _1)
		{
			if (_0024fqA(_1, _1, item))
			{
				_1.Add(item);
			}
		}
	}

	private bool _0024fqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, Grid2D _1)
	{
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		if (battleGrid == null)
		{
			return false;
		}
		if (!_0024rqA(_1, battleGrid, _1))
		{
			return false;
		}
		BattleActorBase battleActorBase = battleGrid._0024tH();
		if (!_0024RqA(_1, _1, battleActorBase))
		{
			return false;
		}
		return true;
	}

	public override bool _0024uYC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		if (Grid2D._0024bfb(_1, Grid2D.Null))
		{
			_1 = 1031;
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		if (m_compActorContainer._0024lUC(_1) == null)
		{
			_1 = 1004;
			return false;
		}
		switch (battleSouShenCard._0024ULA()._0024gmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			_1 = 1032;
			return false;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024rLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				_1 = 3101;
				return false;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024gqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1, out _1, out _1);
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

	private bool _0024FqA(ControllerId _1, IEnumerable<int> _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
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
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024BHC(p);
			if (actorSkillBase == null)
			{
				_1 = 3101;
				return false;
			}
			if (actorSkillBase._0024oCA())
			{
				result = false;
			}
			else
			{
				foreach (BattleGridInfo4Select item3 in actorSkillBase._0024jtC(battleActorSouShenMonsterRefiner._0024SFC()))
				{
					if (!item3.m_selectable)
					{
						continue;
					}
					BattleActorChar battleActorChar = item3.m_battleGrid._0024JH();
					if (!_0024kqA(battleActorChar))
					{
						Grid2D item = item3.m_battleGrid._0024DH();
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
			battleActorSouShenMonsterRefiner._0024cHC(p);
		}
		_1 = 0;
		return result;
	}

	private bool _0024gqA(ControllerId _1, IEnumerable<int> _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		bool result = false;
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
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
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024BHC(p);
			if (actorSkillBase == null)
			{
				_1 = 3101;
				return false;
			}
			foreach (BattleGridInfo4Select item3 in actorSkillBase._0024VeA(battleGrid))
			{
				if (item3.m_selectable)
				{
					Grid2D item = item3.m_battleGrid._0024DH();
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
			battleActorSouShenMonsterRefiner._0024cHC(p);
			result = true;
		}
		_1 = 0;
		return result;
	}

	public override IEnumerable<Grid2D> _0024UYC(ControllerId _1, int _1, Grid2D _1)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		if (battleSouShenCard == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		if (m_compActorContainer._0024lUC(_1) == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		switch (battleSouShenCard._0024ULA()._0024gmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return new List<Grid2D> { _1 };
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024rLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return EnumerableEmptyRefs.EmptyGrid2DList;
			}
			return _0024GqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1);
		}
		default:
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
	}

	private IEnumerable<Grid2D> _0024GqA(ControllerId _1, IEnumerable<int> _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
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
			ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024BHC(p);
			if (actorSkillBase == null)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item3 in actorSkillBase._0024HSC(battleGrid))
			{
				if (list == null)
				{
					list = new List<Grid2D>();
				}
				Grid2D item = item3.m_battleGrid._0024DH();
				BattleActorChar battleActorChar = item3.m_battleGrid._0024JH();
				if (!_0024kqA(battleActorChar) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
			battleActorSouShenMonsterRefiner._0024cHC(p);
			break;
		}
		if (list == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		return list;
	}

	public override bool _0024vYC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024xhA();
		return _0024FqA(_1, enumerable, out _1, out _1);
	}

	public override bool _0024VYC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			_1 = EnumerableEmptyRefs.EmptyGrid2DList;
			return false;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024xhA();
		return _0024gqA(_1, enumerable, _1, out _1, out _1);
	}

	public override IEnumerable<Grid2D> _0024wYC(ControllerId _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024xhA();
		return _0024GqA(_1, enumerable, _1);
	}

	public override bool _0024WYC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		return _0024JqA(battleTeamBase, battleActorSouShenMonsterRefiner._0024xhA(), _1, _1, out _1);
	}

	public override int _0024xYC(ControllerId _1, int _1)
	{
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		if (battleSouShenCard == null)
		{
			return 0;
		}
		switch (battleSouShenCard._0024ULA()._0024gmb())
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			return 1;
		case SouShenCardType.SouShenCardType_Spell:
		{
			ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(battleSouShenCard._0024rLA());
			if (configDataSouShenSpellCardInfo == null)
			{
				return 0;
			}
			if (!configDataSouShenSpellCardInfo.UseCardSelectCond)
			{
				return _0024hqA(configDataSouShenSpellCardInfo.CardEffects);
			}
			return 1;
		}
		default:
			return 0;
		}
	}

	public override int _0024XYC(ControllerId _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return 0;
		}
		return _0024hqA(battleActorSouShenMonsterRefiner._0024xhA());
	}

	public override FightCmd _0024yYC(ControllerId _1, BattleActorChar _1)
	{
		FightCmd fightCmd = m_compCardGroup._0024AwC(_1, _1);
		if (fightCmd != null)
		{
			return fightCmd;
		}
		return base._0024yYC(_1, _1);
	}

	private int _0024hqA(IEnumerable<int> _1)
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
				if (SkillFuncTypeHelper._0024meb(configDataSkillInfo.SkillFuncType) || SkillFuncTypeHelper._0024Leb(configDataSkillInfo.SkillFuncType))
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

	public override bool _0024YYC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakePlayCard controllerId:{0} cardInstanceId={1} param1={2} param2={3} extraIntParam={4}", _1, _1, _1, _1, _1);
		if (!_0024ZYC(_1, _1, _1, _1, out _1))
		{
			DebugUtility._0024rdb("ManualActionCtxMakePlayCard fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024YHA();
		}
		_0024KqA(_1, _1, _1, _1, _1);
		_1 = 0;
		return true;
	}

	public override bool _0024zYC(ControllerId _1, int _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		if (!_0024mqA(battleTeamBase, out _1))
		{
			return false;
		}
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		if (battleSouShenCard == null)
		{
			_1 = 13853;
			return false;
		}
		int num = m_compCardGroup._0024dVC(_1);
		if (m_compCardGroup._0024HVC(_1, battleSouShenCard) > num)
		{
			_1 = 13854;
			return false;
		}
		if (m_compActorContainer._0024eUC(_1) == null)
		{
			_1 = 13857;
			return false;
		}
		if (m_compCardGroup._0024xVC(_1) >= ConfigDataSouShenCardGameRuleInfo.Instance.EachTurnUseCardLimit)
		{
			_1 = 13875;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024ZYC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		if (!_0024zYC(_1, _1, out _1))
		{
			return false;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		BattleSouShenCard battleSouShenCard = m_compCardGroup._0024AVC(_1, _1);
		SouShenCardType souShenCardType = battleSouShenCard._0024ULA()._0024gmb();
		bool result = false;
		switch (souShenCardType)
		{
		case SouShenCardType.SouShenCardType_Character:
		case SouShenCardType.SouShenCardType_Monster:
			result = _0024HqA(battleTeamBase, battleSouShenCard, _1, out _1);
			break;
		case SouShenCardType.SouShenCardType_Spell:
			result = _0024jqA(battleTeamBase, battleSouShenCard, _1, _1, out _1);
			break;
		}
		return result;
	}

	private bool _0024HqA(BattleTeamBase _1, BattleSouShenCard _1, Grid2D _1, out int _1)
	{
		int num = _1._0024ULA()._0024YHd();
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		if (configDataCharacterInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024sYC(_1, 1, out _1))
		{
			return false;
		}
		if (!_0024iqA(_1, configDataCharacterInfo.MoveType, out _1))
		{
			return false;
		}
		if (!m_compCardFormation._0024FNA(_1).Contains(_1))
		{
			_1 = 1014;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024iqA(Grid2D _1, MoveType _1, out int _1)
	{
		BattleGrid battleGrid = m_compMap._0024AeC(_1);
		if (battleGrid == null)
		{
			_1 = 1014;
			return false;
		}
		if (battleGrid._0024JH() != null)
		{
			_1 = 1014;
			return false;
		}
		if (!battleGrid._0024gH(_1))
		{
			_1 = 1013;
			return false;
		}
		_1 = 0;
		return true;
	}

	private List<Grid2D> _0024IqA(BattleTeamBase _1, int _1)
	{
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo == null)
		{
			return EnumerableEmptyRefs.EmptyGrid2DList;
		}
		List<Grid2D> list = m_compCardFormation._0024FNA(_1);
		List<Grid2D> list2 = new List<Grid2D>();
		foreach (Grid2D item in list)
		{
			if (_0024iqA(item, configDataCharacterInfo.MoveType, out var _))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	private bool _0024jqA(BattleTeamBase _1, BattleSouShenCard _1, Grid2D _1, Grid2D _1, out int _1)
	{
		ConfigDataSouShenSpellCardInfo configDataSouShenSpellCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(_1._0024rLA());
		if (configDataSouShenSpellCardInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if ((configDataSouShenSpellCardInfo.GridSelectConds.Count > 0 || configDataSouShenSpellCardInfo.SelectTargetConds.Count > 0) && !_0024fqA(_1._0024oHA(), configDataSouShenSpellCardInfo, _1))
		{
			_1 = 1031;
			return false;
		}
		return _0024JqA(_1, configDataSouShenSpellCardInfo.CardEffects, _1, _1, out _1);
	}

	private bool _0024JqA(BattleTeamBase _1, IEnumerable<int> _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1._0024oHA());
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
				ActorSkillBase actorSkillBase = battleActorSouShenMonsterRefiner._0024BHC(p);
				if (actorSkillBase == null)
				{
					_1 = 3101;
					return false;
				}
				if (!battleActorSouShenMonsterRefiner._0024whC(p, out _1))
				{
					battleActorSouShenMonsterRefiner._0024cHC(p);
					return false;
				}
				if (actorSkillBase._0024oCA())
				{
					_1 = battleActorSouShenMonsterRefiner._0024lFC();
				}
				if (!actorSkillBase._0024jtC(battleActorSouShenMonsterRefiner._0024SFC()).Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1)))
				{
					battleActorSouShenMonsterRefiner._0024cHC(p);
					_1 = 1031;
					return false;
				}
				battleActorSouShenMonsterRefiner._0024cHC(p);
				BattleGrid battleGrid = m_compMap._0024AeC(_1);
				if (battleGrid != null && _0024kqA(battleGrid._0024JH()))
				{
					_1 = 1031;
					return false;
				}
				battleGrid = m_compMap._0024AeC(_1);
				if (battleGrid != null && _0024kqA(battleGrid._0024JH()))
				{
					_1 = 1032;
					return false;
				}
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024kqA(BattleActorChar _1)
	{
		return _1?._0024bGC(FightLogicFlag.FightLogicFlag_ImmuneSpellCardTargetSelect) ?? false;
	}

	private void _0024KqA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		FightCmd fightCmd = FightCmdGenerator._0024kHb(m_compActorContainer._0024lUC(_1)._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), _1, _1, _0024izC(), _1, _1);
		_0024IZC(fightCmd);
	}

	public override bool _0024azC(ControllerId _1, int _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeEndTurn controllerId={0} teamId={1}", _1, _1);
		BattleTeamBase battleTeamBase = null;
		battleTeamBase = ((_1 == 0) ? m_compActorContainer._0024lUC(_1) : m_compActorContainer._0024mUC(_1));
		if (!_0024LqA(battleTeamBase, out _1))
		{
			DebugUtility._0024rdb("ManualActionCtxMakeEndTurn fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024YHA();
		}
		if (battleTeamBase._0024kHA() is BattleActorChar battleActorChar && !battleActorChar._0024LIC())
		{
			_0024lT = true;
			_0024VqA(_1: false);
		}
		else
		{
			_0024MqA(battleTeamBase);
		}
		_1 = 0;
		return true;
	}

	private void _0024lqA(BattleTeamBase _1)
	{
		if (!_0024lT)
		{
			return;
		}
		if (_1._0024kHA() is BattleActorChar battleActorChar && !battleActorChar._0024LIC())
		{
			if (!battleActorChar._0024uJC(battleActorChar._0024lFC(), out var _2))
			{
				DebugUtility._0024Qdb("OnSouShenWaitInput controllerId:{0} failed to wait actor:{1}, code:{2}", _1._0024oHA(), battleActorChar._0024AFC(), _2);
			}
		}
		else
		{
			_0024lT = false;
			_0024MqA(_1);
		}
	}

	private bool _0024LqA(BattleTeamBase _1, out int _1)
	{
		if (!_0024mqA(_1, out _1))
		{
			return false;
		}
		if (m_compRule._0024vad(_1))
		{
			_1 = 13876;
			return false;
		}
		_1 = 0;
		return true;
	}

	private bool _0024mqA(BattleTeamBase _1, out int _1)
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
		if (_0024AzC())
		{
			_1 = 1056;
			return false;
		}
		_1 = 0;
		return true;
	}

	public override bool _0024AzC()
	{
		if (base._0024AzC())
		{
			return true;
		}
		if (_0024lT)
		{
			return true;
		}
		return false;
	}

	private void _0024MqA(BattleTeamBase _1)
	{
		FightCmd fightCmd = FightCmdGenerator._0024KHb(_1._0024GHA(), _1._0024hHA(), _0024izC());
		_0024IZC(fightCmd);
	}

	public override bool _0024bzC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeCastMonsterRefinerSpell controllerId:{0} param1={1} param2={2} extraIntParam={3}", _1, _1, _1, _1);
		if (!_0024BzC(_1, _1, _1, out _1))
		{
			DebugUtility._0024rdb("ManualActionCtxMakeCastMonsterRefinerSpell fail err:{0}", _1);
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024YHA();
		}
		_0024nqA(_1, _1, _1, _1);
		_1 = 0;
		return true;
	}

	public override bool _0024BzC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		if (!_0024mqA(battleTeamBase, out _1))
		{
			return false;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			_1 = 13857;
			return false;
		}
		if (!battleActorSouShenMonsterRefiner._0024WhA(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024nqA(ControllerId _1, Grid2D _1, Grid2D _1, int _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		FightCmd fightCmd = FightCmdGenerator._0024lHb(m_compActorContainer._0024lUC(_1)._0024hHA(), battleActorSouShenMonsterRefiner._0024AFC(), _1, _0024izC(), _1, _1);
		_0024IZC(fightCmd);
	}

	protected override void _0024czC(BattleCamp _1)
	{
		base._0024czC(_1);
		ControllerId controllerId = BattleTeamControllerHelper._0024Beb(_1, 0);
		m_compActorContainer._0024eUC(controllerId)?._0024cHA();
		m_compCardGroup._0024pVC(controllerId, m_battleTurnCount);
	}

	protected override bool _0024CzC(FightCmd _1)
	{
		DebugUtility._0024qdb("ProcessCmdEndTurn, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		int param = _1.m_param1;
		if (param != m_currInTurnTeam._0024GHA())
		{
			string text = $"ProcessCmdEndTurn inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024GHA()} cmd:{_1}";
			DebugUtility._0024rdb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: true));
			battleActorEnv._0024led(battleActorEnv._0024Ied(), _1: true);
			battleActorEnv._0024led(_1._0024mYA());
		}
		m_compRule._0024Uad(m_currInTurnTeam);
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(controllerId);
		if (battleActorSouShenMonsterRefiner != null)
		{
			_0024HOA(battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024CHA();
		}
		m_compCardGroup._0024PVC(controllerId);
		_0024LQA(_1);
		m_owner._0024qCd()._0024WDC();
		m_currInTurnTeam = null;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: false));
		}
		return true;
	}

	protected override bool _0024dzC(FightCmd _1)
	{
		DebugUtility._0024qdb("ProcessCmdPlayCard, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		_0024lQA(_1);
		_0024NqA(_1);
		_0024LQA(_1);
		m_owner._0024qCd()._0024WDC();
		return true;
	}

	private void _0024NqA(FightCmd _1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: true));
			battleActorEnv._0024led(battleActorEnv._0024Ied(), _1: true);
			battleActorEnv._0024led(_1._0024mYA());
		}
		IBattleCompSouShenCardGroup battleCompSouShenCardGroup = m_owner._0024Bdd();
		if (battleCompSouShenCardGroup == null)
		{
			return;
		}
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		int param = _1.m_param3;
		BattleSouShenCard battleSouShenCard = battleCompSouShenCardGroup._0024AVC(controllerId, param);
		if (battleSouShenCard == null)
		{
			DebugUtility._0024rdb("DoProcessPlayCard, {0} no hand card:{1}", controllerId, param);
			return;
		}
		int num = battleCompSouShenCardGroup._0024dVC(controllerId);
		battleCompSouShenCardGroup._0024RVC(controllerId, param, out var _2);
		if (!_0024tqA(controllerId, battleSouShenCard))
		{
			if (battleCompSouShenCardGroup._0024aVC(controllerId).Count == 0)
			{
				_0024uqA(battleSouShenCard);
			}
			if (num == _2)
			{
				_0024UqA(battleSouShenCard, _2);
			}
			SouShenCardType souShenCardType = battleSouShenCard._0024ULA()._0024gmb();
			DebugUtility._0024qdb("DoProcessPlayCard {0} cardType={1} cardInstanceId={2} carId={3} ", controllerId, souShenCardType, param, battleSouShenCard._0024rLA());
			switch (souShenCardType)
			{
			case SouShenCardType.SouShenCardType_Character:
				_0024oqA(controllerId, _1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Monster:
				_0024OqA(controllerId, _1, battleSouShenCard);
				break;
			case SouShenCardType.SouShenCardType_Spell:
				_0024qqA(_1, battleSouShenCard);
				break;
			}
			battleCompSouShenCardGroup._0024uVC(controllerId, battleSouShenCard);
			_0024TqA(controllerId, battleSouShenCard, _0024izC(), _2);
			battleCompSouShenCardGroup._0024sVC(controllerId, battleSouShenCard);
			battleActorEnv._0024ofd();
			if (BattleLogSetting._0024eeb())
			{
				battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: false));
			}
		}
	}

	private void _0024oqA(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = _1._0024ULA();
		ConfigDataSouShenCharacterCardInfo configDataSouShenCharacterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCharacterCardInfo(souShenSimpleCardInfo._0024Gmb());
		if (configDataSouShenCharacterCardInfo == null)
		{
			DebugUtility._0024rdb("ProcessCharacterCard, no CharacterCard:{0}", souShenSimpleCardInfo._0024Gmb());
			return;
		}
		Grid2D grid2D = new Grid2D(_1.m_param1);
		int characterId = configDataSouShenCharacterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024EUC(_1, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024SqA(_1, battleActorBase);
			Grid2D? grid2D2 = _0024pqA(m_currInTurnTeam._0024oHA());
			battleActorBase._0024mab(battleActorBase, battleActorBase, 0, 0, grid2D2);
			battleActorBase._0024eEC();
			battleActorBase._0024IiC(battleActorBase as BattleActorChar);
			_0024XzC();
			(m_owner as IBattleActorEnv)._0024Cab();
		}
		else
		{
			DebugUtility._0024rdb("ProcessCharacterCard, failed to summon CharacterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024Gmb(), characterId, grid2D);
		}
	}

	private void _0024OqA(ControllerId _1, FightCmd _1, BattleSouShenCard _1)
	{
		SouShenSimpleCardInfo souShenSimpleCardInfo = _1._0024ULA();
		ConfigDataSouShenMonsterCardInfo configDataSouShenMonsterCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterCardInfo(souShenSimpleCardInfo._0024Gmb());
		if (configDataSouShenMonsterCardInfo == null)
		{
			DebugUtility._0024rdb("ProcessMonsterCard, no MonsterCard:{0}", souShenSimpleCardInfo._0024Gmb());
			return;
		}
		Grid2D grid2D = new Grid2D(_1.m_param1);
		int characterId = configDataSouShenMonsterCardInfo.CharacterId;
		BattleActorBase battleActorBase = m_compActorContainer._0024FUC(_1, m_currInTurnTeam, grid2D);
		if (battleActorBase != null)
		{
			_0024SqA(_1, battleActorBase);
			Grid2D? grid2D2 = _0024pqA(_1);
			battleActorBase._0024mab(battleActorBase, battleActorBase, 0, 0, grid2D2);
			battleActorBase._0024eEC();
			battleActorBase._0024IiC(battleActorBase as BattleActorChar);
			_0024XzC();
			(m_owner as IBattleActorEnv)._0024Cab();
			m_compCardGroup._0024wVC(_1, battleActorBase);
		}
		else
		{
			DebugUtility._0024rdb("ProcessMonsterCard, failed to summon MonsterCard:{0}, charId:{1}, pos:{2}", souShenSimpleCardInfo._0024Gmb(), characterId, grid2D);
		}
		m_compCardGroup._0024SVC(_1, _1, _1);
	}

	private Grid2D? _0024pqA(ControllerId _1)
	{
		if (_0024LT.TryGetValue(_1, out var value))
		{
			return value;
		}
		value = _0024PqA(_1);
		_0024LT.Add(_1, value);
		return value;
	}

	private Grid2D? _0024PqA(ControllerId _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer._0024hUC(_1);
		if (battleActorBase != null)
		{
			return battleActorBase._0024lFC();
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner == null)
		{
			return null;
		}
		if (!(m_compMap is BattleCompMap battleCompMap))
		{
			return null;
		}
		return new Grid2D(battleCompMap.m_maxX - 1 - battleActorSouShenMonsterRefiner._0024lFC().X, battleCompMap.m_maxY - 1 - battleActorSouShenMonsterRefiner._0024lFC().Y);
	}

	private void _0024qqA(FightCmd _1, BattleSouShenCard _1)
	{
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		int num = _1._0024rLA();
		if (ConfigDataLoader.Instance.GetConfigDataSouShenSpellCardInfo(num) == null)
		{
			DebugUtility._0024rdb("ProcessSpellCard:Spell card Id={1} not find", num);
		}
		else
		{
			m_compCardGroup._0024tVC(controllerId, _1, _1);
		}
	}

	protected override bool _0024DzC(FightCmd _1)
	{
		DebugUtility._0024qdb("ProcessCmdCastMonsterRefinerSpell, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		_0024lQA(_1);
		_0024QqA(_1);
		_0024LQA(_1);
		m_owner._0024qCd()._0024WDC();
		return true;
	}

	private void _0024QqA(FightCmd _1)
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: true));
			battleActorEnv._0024led(battleActorEnv._0024Ied(), _1: true);
			battleActorEnv._0024led(_1._0024mYA());
		}
		ControllerId controllerId = m_currInTurnTeam._0024oHA();
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(controllerId);
		if (battleActorSouShenMonsterRefiner != null && m_owner._0024Bdd() != null)
		{
			int num = battleActorSouShenMonsterRefiner._0024YhA();
			m_compCardGroup._0024WVC(controllerId, num);
			IEnumerable<int> enumerable = battleActorSouShenMonsterRefiner._0024xhA();
			m_compCardGroup._0024TVC(enumerable, controllerId, _1, null, battleActorSouShenMonsterRefiner);
			battleActorSouShenMonsterRefiner._0024bHA();
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024Yab(controllerId);
			m_compProcessQueue._0024Cab();
			battleActorEnv._0024ofd();
			if (BattleLogSetting._0024eeb())
			{
				battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: false));
			}
		}
	}

	private bool _0024rqA(ControllerId _1, BattleGrid _1, ConfigDataSouShenSpellCardInfo _1)
	{
		BattleActorBase battleActorBase = _1._0024tH();
		foreach (SouShenCardSelectGridType gridSelectCond in _1.GridSelectConds)
		{
			switch (gridSelectCond)
			{
			case SouShenCardSelectGridType.SouShenCardSelectGridType_NotFriendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (_0024sqA(_1, battleActorBase))
				{
					return false;
				}
				break;
			case SouShenCardSelectGridType.SouShenCardSelectGridType_Friendly:
				if (battleActorBase == null)
				{
					return false;
				}
				if (!_0024sqA(_1, battleActorBase))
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

	private bool _0024RqA(ControllerId _1, ConfigDataSouShenSpellCardInfo _1, BattleActorBase _1)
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
				_1._0024aFC();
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
				_1._0024aFC();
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
				BattleSouShenCard battleSouShenCard = battleActorSouShenCharacterBase._0024ShA();
				if (battleSouShenCard == null)
				{
					return false;
				}
				if (battleSouShenCard._0024SLA() != SouShenCardType.SouShenCardType_Monster)
				{
					return false;
				}
				break;
			}
			}
		}
		return true;
	}

	private bool _0024sqA(ControllerId _1, BattleActorBase _1)
	{
		BattleTeamType battleTeamType = ControllerIdHelper._0024ceb(_1);
		BattleTeamType battleTeamType2 = _1._0024gFC();
		return BattleTeamTypeRelationship._0024HyA(battleTeamType, battleTeamType2);
	}

	private void _0024SqA(ControllerId _1, BattleActorBase _1)
	{
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(_1);
		if (battleActorSouShenMonsterRefiner != null)
		{
			ConfigDataSouShenMonsterRefinerNPCInfo configDataSouShenMonsterRefinerNPCInfo = ConfigDataLoader.Instance.GetConfigDataSouShenMonsterRefinerNPCInfo(battleActorSouShenMonsterRefiner._0024XhA());
			if (configDataSouShenMonsterRefinerNPCInfo != null && configDataSouShenMonsterRefinerNPCInfo.ActorAi != 0)
			{
				_1._0024hiC(configDataSouShenMonsterRefinerNPCInfo.ActorAi);
			}
		}
	}

	public bool _0024tqA(ControllerId _1, BattleSouShenCard _1)
	{
		bool result = false;
		if (_0024KT != null)
		{
			result = _0024KT(_1, _1);
		}
		return result;
	}

	public override void _0024ezC(BattleEvent _1)
	{
		if (_0024kT != null)
		{
			_0024kT._0024axC(_1);
		}
	}

	private void _0024TqA(ControllerId _1, BattleSouShenCard _1, int _1, int _1)
	{
		BattleEventAfterPlayCard battleEventAfterPlayCard = new BattleEventAfterPlayCard(_1, _1, _1, _1);
		_0024ezC(battleEventAfterPlayCard);
	}

	private void _0024uqA(BattleSouShenCard _1)
	{
		BattleEventOnPlayLastHandCard battleEventOnPlayLastHandCard = new BattleEventOnPlayLastHandCard(_1);
		_0024ezC(battleEventOnPlayLastHandCard);
	}

	private void _0024UqA(BattleSouShenCard _1, int _1)
	{
		BattleEventOnSaveTheBestForLast battleEventOnSaveTheBestForLast = new BattleEventOnSaveTheBestForLast(_1, _1);
		_0024ezC(battleEventOnSaveTheBestForLast);
	}

	protected override void _0024EzC(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		m_compCardGroup._0024FVC((ControllerId)num, num2, out _1);
	}

	protected override void _0024fzC(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		m_compCardGroup._0024gVC((ControllerId)num, num2);
		_1 = 0;
	}

	protected override void _0024FzC(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		m_compCardGroup._0024GVC((ControllerId)num, num2);
		_1 = 0;
	}
}
