using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopy : ActorSkillNonNormalAttackBase, ILogicEventListener
{
	private BattleActorChar _0024RO;

	private static readonly List<BufCategory> _0024sO = new List<BufCategory>(1) { BufCategory.BufCategory_CopySkillNotInherit };

	private static readonly List<BufFuncType> _0024SO = new List<BufFuncType>
	{
		BufFuncType.BufFuncType_SummonOnStage,
		BufFuncType.BufFuncType_SummonFacilityOnStage,
		BufFuncType.BufFuncType_SummonAfterCastSkill,
		BufFuncType.BufFuncType_SummonByTargetAfterCastSkill,
		BufFuncType.BufFuncType_SummonFacilityBySelfBeforeCastSkill,
		BufFuncType.BufFuncType_SummonFacilitiesBySelfOnStage,
		BufFuncType.BufFuncType_SummonFacilitiesBySelfImm,
		BufFuncType.BufFuncType_SummonWeatherBufAfterCastSkill,
		BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForRhombus,
		BufFuncType.BufFuncType_SummonFacilitieInSkillEdgeGridForSquare,
		BufFuncType.BufFuncType_SummonDuplicatedActorOnStage,
		BufFuncType.BufFuncType_SummonDuplicatedActorAfterCastSkill,
		BufFuncType.BufFuncType_SummonWeatherBufOnStage,
		BufFuncType.BufFuncType_SummonFacilitiesOnGridSelectAfterCastSkill,
		BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImm,
		BufFuncType.BufFuncType_SummonFacilitiesBySpecialActorImmV2
	};

	protected bool m_execResult;

	public ActorSkillCopy(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024JoC(BattleGrid _1)
	{
		if (!base._0024JoC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024XOC(_1);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024yOC(battleActorChar))
		{
			return false;
		}
		return true;
	}

	protected virtual BattleActorChar _0024XOC(BattleGrid _1)
	{
		return _1._0024jH();
	}

	protected virtual bool _0024yOC(BattleActorChar _1)
	{
		if (_1._0024fCC(BufCategory.BufCategory_WuKong) || _1._0024fCC(BufCategory.BufCategory_WuKongCopyImmune) || _1._0024fCC(BufCategory.BufCategory_ZheTianBiRi) || _1._0024fCC(BufCategory.BufCategory_NewZheTianBiRi) || _1._0024fCC(BufCategory.BufCategory_DianDaoWeiZhi))
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_execResult = false;
		BattleActorChar battleActorChar = _0024XOC(_1);
		if (battleActorChar == null)
		{
			return;
		}
		_0024RO = null;
		_0024xOC()._0024KZA(battleActorChar._0024EbC());
		BattleActorChar charOwner = m_charOwner;
		Grid2D grid2D = charOwner._0024pbC();
		bool flag = false;
		if (_0024YOC())
		{
			charOwner._0024JaC();
		}
		else
		{
			charOwner._0024SEC();
			flag = true;
		}
		if (_0024YEA(m_charOwner, battleActorChar, grid2D, _1: false))
		{
			if (_0024bpC())
			{
				_0024RO._0024vbC(this);
			}
			if (_0024ApC())
			{
				m_charOwner._0024vbC(this);
			}
			m_execResult = true;
			if (flag)
			{
				charOwner._0024TcC();
				_0024zEA(battleActorChar, _0024RO);
			}
			_0024TdA()._0024SYC().ActionInitiator = _0024RO;
			_0024TdA()._0024GzC(_0024RO);
			if (_0024apC())
			{
				_0024RO._0024vEC();
				charOwner._0024rI(-2, _1: true);
			}
		}
	}

	protected virtual bool _0024YOC()
	{
		return true;
	}

	private bool _0024YEA(BattleActorChar _1, BattleActorChar _1, Grid2D _1, bool _1)
	{
		if (!m_env._0024JmC()._0024BAd(_1._0024mI()._0024LFb(), _1.GetHpPercent(), (int)_1._0024kbC(), _1._0024JbC(), _1.m_x, _1.m_y, out var _2, out var _, null, _1._0024Yi()))
		{
			DebugUtility._0024Pdb("ActorSkillCopy summon fail");
			return false;
		}
		_0024RO = _2 as BattleActorChar;
		_2._0024Zi(_1);
		_0024afA(_1, _2);
		_0024dfA(_1, _2);
		_0024AfA(_1, _1, _2, _1);
		_0024DfA(_1, _2, _1);
		_0024hfA(_1, _2);
		_0024FfA(_1, _2);
		_0024gfA(_1, _0024RO);
		_0024GfA(_2);
		_2._0024IaC();
		m_owner._0024Nab(_1, _2, _0024IfA(), _1: true);
		return true;
	}

	private void _0024zEA(BattleActorChar _1, BattleActorChar _1)
	{
		foreach (BattleActorChar item in _0024TdA()._0024oqC())
		{
			if (item.Master == _1)
			{
				item._0024zi(_1);
			}
		}
	}

	protected virtual bool _0024zOC()
	{
		return m_charOwner._0024Ci();
	}

	protected virtual bool _0024ZOC()
	{
		return false;
	}

	protected virtual bool _0024apC()
	{
		return true;
	}

	protected virtual bool _0024ApC()
	{
		return false;
	}

	protected virtual bool _0024bpC()
	{
		return true;
	}

	private void _0024ZEA(BattleActorChar _1)
	{
		if (_1 != null && !_1._0024QbC())
		{
			_0024HfA();
			BattleGrid battleGrid = _1._0024WbC();
			Grid2D grid2D = battleGrid._0024dH();
			_1._0024SEC();
			if (!m_charOwner._0024NI(battleGrid))
			{
				grid2D = m_charOwner._0024dj(grid2D)?._0024dH() ?? Grid2D.Zero;
			}
			m_owner._0024obC(grid2D);
			_0024afA(_1, m_owner);
			IBattleActorEnv battleActorEnv = m_env._0024JmC();
			battleActorEnv._0024zzC(m_owner);
			m_owner._0024jaC();
			m_owner._0024dbC(0);
			m_charOwner._0024pEC(_1: true);
			_0024TdA()._0024SYC().ActionInitiator = m_charOwner;
			_0024TdA()._0024GzC(m_charOwner);
			battleActorEnv._0024bab();
			battleActorEnv._0024Nab(_1, m_owner, _0024ifA(), _1: true);
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_1);
			battleActorEnv._0024bab();
			battleActorEnv._0024pAd(battleEventOnActorMove);
			battleActorEnv._0024bab();
			m_charOwner._0024zeC(_1: false);
			battleActorEnv._0024bab();
			if (!m_owner._0024LbC())
			{
				m_owner._0024YZA(m_owner);
			}
			_1._0024TcC();
		}
	}

	private void _0024afA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_0024jfA())
		{
			int hpPercent = _1.GetHpPercent();
			_1._0024DBC(hpPercent);
		}
	}

	private void _0024AfA(BattleActorBase _1, BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		int num = _0024JfA();
		if (num == 0)
		{
			return;
		}
		DebugUtility._0024Odb("[InheritBuf] start");
		List<ActorBufBase> list = _1._0024uBC().ToList();
		List<ActorBufBase> list2 = _1._0024uBC().ToList();
		DebugUtility._0024Odb("[InheritBuf] targetBufs List:");
		foreach (ActorBufBase item in list)
		{
			DebugUtility._0024Odb("[{0}] ", item.ToString());
		}
		DebugUtility._0024Odb("[InheritBuf] replaceBufs List:");
		foreach (ActorBufBase item2 in list2)
		{
			DebugUtility._0024Odb("[{0}] ", item2.ToString());
		}
		foreach (ActorBufBase item3 in list2)
		{
			if (item3.SrcType != BufSrcType.BattleAssist && _1._0024QBC(item3._0024wK()) == null)
			{
				DebugUtility._0024Odb("[InheritBuf] step1 delete replaceActor buf={0}", item3.ToString());
				_1._0024kcC(item3._0024wK());
			}
		}
		foreach (ActorBufBase item4 in list)
		{
			if (_0024cfA(item4))
			{
				_0024bfA(_1, _1, item4);
			}
		}
		if (num == 1)
		{
			ActorBufTriggerHelper._0024gU(_1, _1);
		}
		ActorBufTriggerHelper._0024GU(_1, _1, _1);
		DebugUtility._0024Odb("[InheritBuf] end");
	}

	private void _0024bfA(BattleActorBase _1, BattleActorBase _1, ActorBufBase _1)
	{
		ReplaceRule replaceRule = _1.Config.ReplaceRule;
		bool flag = true;
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Overlap:
		{
			int num = _0024BfA(_1, _1._0024wK());
			int num2 = _0024BfA(_1, _1._0024wK());
			flag = num > num2;
			break;
		}
		case ReplaceRule.ReplaceRule_OverlapBySrc:
			foreach (ActorBufBase item in _1._0024uBC())
			{
				if (item._0024wK() == _1._0024wK() && item._0024bl()._0024QeC() == (_1 as BattleActorChar)._0024QeC())
				{
					flag = false;
					break;
				}
			}
			break;
		default:
			flag = _1._0024QBC(_1._0024wK()) == null;
			break;
		}
		if (!flag)
		{
			return;
		}
		int num3 = _0024JfA();
		if (_1._0024Dl(ActorBufTriggerHelper.InheritBufCategories))
		{
			switch (num3)
			{
			case 0:
				flag = false;
				break;
			case 1:
				flag = false;
				break;
			default:
				_ = 2;
				break;
			}
		}
		if (flag)
		{
			DebugUtility._0024Odb("[InheritBuf] step2 MatchAndAttachBuf add targetActor Buf to replaceActor buf={0}", _1.ToString());
			_1._0024jcC(_1._0024wK(), _1._0024xK(), _1._0024Fl(), _1.SrcType, _1._0024bl(), _1._0024Bl(), _1._0024cl(), _1._0024Cl(), _1._0024Zl());
		}
	}

	private int _0024BfA(BattleActorBase _1, int _1)
	{
		return Enumerable.Count(_1._0024uBC(), (ActorBufBase actorBufBase) => actorBufBase._0024wK() == _1);
	}

	private bool _0024cfA(ActorBufBase _1)
	{
		ActorBufBase actorBufBase = _1._0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			return false;
		}
		if (_1._0024kl() || _1._0024Ol())
		{
			return false;
		}
		if (_1._0024VK() == BufFuncType.BufFuncType_Pack && _1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (item._0024kl() || item._0024Ol())
				{
					return false;
				}
			}
		}
		if (_1.SrcType == BufSrcType.BattleAssist)
		{
			return false;
		}
		if (_1._0024Dl(_0024sO))
		{
			return false;
		}
		KeyValuePair<int, ConfigDataCopySkillInheritBufFilterInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillInheritBufFilterInfo().FirstOrDefault();
		if (keyValuePair.Value != null && keyValuePair.Value.BufFuncTypes.ContainsForBufFuncType(_1._0024VK()))
		{
			return false;
		}
		if (_1.SrcType == BufSrcType.AuraApply || _1.SrcType == BufSrcType.AreaApply)
		{
			return false;
		}
		if (!_0024CfA(_1))
		{
			return false;
		}
		return true;
	}

	private bool _0024CfA(ActorBufBase _1)
	{
		return true;
	}

	private void _0024dfA(BattleActorBase _1, BattleActorBase _1)
	{
		_0024ffA(_1, _1);
		foreach (ActorSkillBase item in _1._0024JCC())
		{
			_0024efA(_1, item, _1);
		}
		foreach (ActorPassiveSkill item2 in _1._0024ydC(_1: false))
		{
			_0024efA(_1, item2, _1);
		}
		_0024EfA(_1, _1);
		_1._0024zdC(_1._0024kCC(), _1._0024YdC());
	}

	private void _0024DfA(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		_1._0024KdC(out var _2, out var _3, out var _4, out var _5);
		_1._0024KdC(out var _6, out var _7, out var _8, out var _9);
		bool num = (_2 != null && (_6 == null || _6._0024AoC() != _2._0024AoC())) | (_4 != null && (_8 == null || _8._0024AoC() != _4._0024AoC()));
		if (_2 != null)
		{
			_1._0024JdC(_2._0024AoC(), _3, _1: false, _5, _1: false);
		}
		if (_4 != null)
		{
			_1._0024JdC(_4._0024AoC(), -1, true, false, false);
		}
		if (num)
		{
			ActorBufTriggerHelper._0024GU(_1, _1, _1);
		}
		_1._0024KdC(out _6, out _7, out _8, out _9);
		if (_2 != null && _6 != null && _2._0024AoC() == _6._0024AoC())
		{
			_6._0024coC(_2._0024BoC());
		}
		if (_4 != null && _8 != null && _4._0024AoC() == _8._0024AoC())
		{
			_8._0024coC(_4._0024BoC());
		}
	}

	private void _0024efA(BattleActorBase _1, ISkill _1, BattleActorBase _1)
	{
		if (_1._0024ZNC())
		{
			int num = _1._0024YCC(_1._0024AoC());
			ActorSkillBase actorSkillBase = _1._0024yCC(num);
			if (actorSkillBase != null && (_1._0024doC() || actorSkillBase._0024doC()) && actorSkillBase._0024AoC() != _1._0024AoC())
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(actorSkillBase._0024DoC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == _1._0024AoC())
				{
					actorSkillBase._0024ECA();
					_1._0024nCC(actorSkillBase);
				}
				else
				{
					actorSkillBase._0024ECA();
					_1._0024nCC(actorSkillBase, _1._0024AoC());
				}
			}
		}
		if (_1._0024EoC())
		{
			_1._0024ddC(_1._0024foC(), _1._0024YGA(), true, true);
		}
		_1._0024CDC();
	}

	private void _0024EfA(BattleActorBase _1, BattleActorBase _1)
	{
		foreach (ActorSkillBase item in _1._0024JCC())
		{
			int num = _1._0024YCC(item._0024AoC());
			ActorSkillBase actorSkillBase = _1._0024yCC(num);
			if (actorSkillBase != null && item._0024AoC() != actorSkillBase._0024AoC())
			{
				_1._0024hdC(num, item._0024AoC());
			}
		}
		foreach (ActorPassiveSkill item2 in _1._0024ydC(_1: false))
		{
			int num2 = _1._0024ZCC(item2._0024AoC());
			ActorPassiveSkill actorPassiveSkill = _1._0024zCC(num2);
			if (actorPassiveSkill != null && item2._0024AoC() != actorPassiveSkill._0024AoC())
			{
				_1._0024HdC(num2, item2._0024AoC());
			}
		}
		foreach (ActorSkillBase item3 in _1._0024JCC())
		{
			_1._0024XCC(item3._0024AoC())?._0024coC(item3._0024BoC());
		}
	}

	private void _0024ffA(BattleActorBase _1, BattleActorBase _1)
	{
		int num = _1._0024NCC();
		int num2 = _1._0024NCC();
		if (num != num2)
		{
			(_1 as BattleActorChar)._0024cEC(num);
		}
	}

	private void _0024FfA(BattleActorBase _1, BattleActorBase _1)
	{
		if (!_1._0024EcC())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024fcC())
		{
			_1._0024jcC(item._0024wK(), item._0024xK(), item._0024Fl(), item.SrcType, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl(), item._0024Zl());
		}
	}

	private void _0024gfA(BattleActorChar _1, BattleActorChar _1)
	{
		List<CommonPropertyInfo> list = _1._0024yDC();
		if (list.Count > 0)
		{
			_1._0024YDC(list);
		}
	}

	private void _0024GfA(BattleActorBase _1)
	{
		KeyValuePair<int, ConfigDataCopySkillDeleteBufInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillDeleteBufInfo().FirstOrDefault();
		if (keyValuePair.Value == null || keyValuePair.Value.Categories.Count == 0)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024uBC().ToList())
		{
			foreach (BufCategory category in keyValuePair.Value.Categories)
			{
				if (item.Config.Categories.ContainsForBufCategory(category))
				{
					_1._0024JcC(item);
					break;
				}
			}
		}
	}

	private void _0024hfA(BattleActorChar _1, BattleActorBase _1)
	{
		int num = _1._0024FbC();
		int num2 = _0024kfA(num);
		if (num2 > 0)
		{
			_1._0024jcC(num2, 1, -1, BufSrcType.SkillAttach, _1, this, null, null);
		}
	}

	private void _0024HfA()
	{
		if (_0024RO == null)
		{
			return;
		}
		foreach (BattleActorChar item in m_env._0024JmC()._0024NqC())
		{
			if (item.Master == _0024RO)
			{
				if (item.Master._0024UEC())
				{
					m_charOwner._0024uEC();
				}
				item._0024zi(m_charOwner);
			}
		}
	}

	public LogicEventCategory _0024ZkC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024aKC(LogicEvent _1)
	{
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			return;
		}
		if (_0024zOC())
		{
			_0024ZEA(_0024RO);
		}
		if (!_0024ZOC() || _0024RO == null)
		{
			return;
		}
		_0024RO._0024wEC(_1: true);
		_0024RO._0024zeC(_1: false);
		_0024RO._0024wEC(_1: false);
		if (_0024cpC())
		{
			_0024RO._0024VEC();
			if (_0024RO._0024PEC())
			{
				_0024RO._0024YZA(_0024RO);
			}
		}
	}

	private int _0024ifA()
	{
		return m_conf.FuncParams.get_Item(2);
	}

	private int _0024IfA()
	{
		return 1;
	}

	private bool _0024jfA()
	{
		return m_conf.FuncParams.get_Item(0) == 1;
	}

	private int _0024JfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024BpC()
	{
		return 3;
	}

	private int _0024kfA(int _1)
	{
		if (_1 >= 3 && _1 <= 6)
		{
			int num = _1 - 3 + _0024BpC();
			if (m_conf.FuncParams.Count > num)
			{
				return m_conf.FuncParams.get_Item(num);
			}
		}
		return 0;
	}

	protected virtual bool _0024cpC()
	{
		return false;
	}
}
