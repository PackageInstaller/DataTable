using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopy : ActorSkillNonNormalAttackBase, ILogicEventListener
{
	private BattleActorChar _0024mO;

	private static readonly List<BufCategory> _0024MO = new List<BufCategory>(1) { BufCategory.BufCategory_CopySkillNotInherit };

	private static readonly List<BufFuncType> _0024nO = new List<BufFuncType>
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

	protected override bool _0024GSC(BattleGrid _1)
	{
		if (!base._0024GSC(_1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024utC(_1);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024UtC(battleActorChar))
		{
			return false;
		}
		return true;
	}

	protected virtual BattleActorChar _0024utC(BattleGrid _1)
	{
		return _1._0024JH();
	}

	protected virtual bool _0024UtC(BattleActorChar _1)
	{
		if (_1._0024AhC(BufCategory.BufCategory_WuKong) || _1._0024AhC(BufCategory.BufCategory_WuKongCopyImmune) || _1._0024AhC(BufCategory.BufCategory_ZheTianBiRi) || _1._0024AhC(BufCategory.BufCategory_NewZheTianBiRi) || _1._0024AhC(BufCategory.BufCategory_DianDaoWeiZhi))
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		m_execResult = false;
		BattleActorChar battleActorChar = _0024utC(_1);
		if (battleActorChar == null)
		{
			return;
		}
		_0024mO = null;
		_0024TtC()._0024mZA(battleActorChar._0024AFC());
		BattleActorChar charOwner = m_charOwner;
		Grid2D grid2D = charOwner._0024lFC();
		bool flag = false;
		if (_0024vtC())
		{
			charOwner._0024fEC();
		}
		else
		{
			charOwner._0024OjC();
			flag = true;
		}
		if (_0024WEA(m_charOwner, battleActorChar, grid2D, _1: false))
		{
			if (_0024XtC())
			{
				_0024mO._0024rFC(this);
			}
			if (_0024xtC())
			{
				m_charOwner._0024rFC(this);
			}
			m_execResult = true;
			if (flag)
			{
				charOwner._0024pGC();
				_0024xEA(battleActorChar, _0024mO);
			}
			_0024rdA()._0024Udd().ActionInitiator = _0024mO;
			_0024rdA()._0024IDd(_0024mO);
			if (_0024WtC())
			{
				_0024mO._0024rjC();
				charOwner._0024rI(-2, _1: true);
			}
		}
	}

	protected virtual bool _0024vtC()
	{
		return true;
	}

	private bool _0024WEA(BattleActorChar _1, BattleActorChar _1, Grid2D _1, bool _1)
	{
		if (!m_env._0024gQC()._0024Dfd(_1._0024mI()._0024nFb(), _1.GetHpPercent(), (int)_1._0024gFC(), _1._0024FFC(), _1.m_x, _1.m_y, out var _2, out var _, null, _1._0024Yi()))
		{
			DebugUtility._0024rdb("ActorSkillCopy summon fail");
			return false;
		}
		_0024mO = _2 as BattleActorChar;
		_2._0024Zi(_1);
		_0024yEA(_1, _2);
		_0024bfA(_1, _2);
		_0024YEA(_1, _1, _2, _1);
		_0024BfA(_1, _2, _1);
		_0024ffA(_1, _2);
		_0024DfA(_1, _2);
		_0024efA(_1, _0024mO);
		_0024EfA(_2);
		_2._0024eEC();
		m_owner._0024pab(_1, _2, _0024GfA(), _1: true);
		return true;
	}

	private void _0024xEA(BattleActorChar _1, BattleActorChar _1)
	{
		foreach (BattleActorChar item in _0024rdA()._0024QUC())
		{
			if (item.Master == _1)
			{
				item._0024zi(_1);
			}
		}
	}

	protected virtual bool _0024VtC()
	{
		return m_charOwner._0024di();
	}

	protected virtual bool _0024wtC()
	{
		return false;
	}

	protected virtual bool _0024WtC()
	{
		return true;
	}

	protected virtual bool _0024xtC()
	{
		return false;
	}

	protected virtual bool _0024XtC()
	{
		return true;
	}

	private void _0024XEA(BattleActorChar _1)
	{
		if (_1 != null && !_1._0024MFC())
		{
			_0024FfA();
			BattleGrid battleGrid = _1._0024SFC();
			Grid2D grid2D = battleGrid._0024DH();
			_1._0024OjC();
			if (!m_charOwner._0024NI(battleGrid))
			{
				grid2D = m_charOwner._0024dj(grid2D)?._0024DH() ?? Grid2D.Zero;
			}
			m_owner._0024kFC(grid2D);
			_0024yEA(_1, m_owner);
			IBattleActorEnv battleActorEnv = m_env._0024gQC();
			battleActorEnv._0024bed(m_owner);
			m_owner._0024EEC();
			m_owner._0024zfC(0);
			m_charOwner._0024ljC(_1: true);
			_0024rdA()._0024Udd().ActionInitiator = m_charOwner;
			_0024rdA()._0024IDd(m_charOwner);
			battleActorEnv._0024Cab();
			battleActorEnv._0024pab(_1, m_owner, _0024gfA(), _1: true);
			BattleEventOnActorMove battleEventOnActorMove = new BattleEventOnActorMove(_1);
			battleActorEnv._0024Cab();
			battleActorEnv._0024rfd(battleEventOnActorMove);
			battleActorEnv._0024Cab();
			m_charOwner._0024vIC(_1: false);
			battleActorEnv._0024Cab();
			if (!m_owner._0024HFC())
			{
				m_owner._0024aab(m_owner);
			}
			_1._0024pGC();
		}
	}

	private void _0024yEA(BattleActorBase _1, BattleActorBase _1)
	{
		if (_0024hfA())
		{
			int hpPercent = _1.GetHpPercent();
			_1._0024ZFC(hpPercent);
		}
	}

	private void _0024YEA(BattleActorBase _1, BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		int num = _0024HfA();
		if (num == 0)
		{
			return;
		}
		DebugUtility._0024qdb("[InheritBuf] start");
		List<ActorBufBase> list = _1._0024PgC().ToList();
		List<ActorBufBase> list2 = _1._0024PgC().ToList();
		DebugUtility._0024qdb("[InheritBuf] targetBufs List:");
		foreach (ActorBufBase item in list)
		{
			DebugUtility._0024qdb("[{0}] ", item.ToString());
		}
		DebugUtility._0024qdb("[InheritBuf] replaceBufs List:");
		foreach (ActorBufBase item2 in list2)
		{
			DebugUtility._0024qdb("[{0}] ", item2.ToString());
		}
		foreach (ActorBufBase item3 in list2)
		{
			if (item3.SrcType != BufSrcType.BattleAssist && _1._0024mgC(item3._0024wK()) == null)
			{
				DebugUtility._0024qdb("[InheritBuf] step1 delete replaceActor buf={0}", item3.ToString());
				_1._0024FGC(item3._0024wK());
			}
		}
		foreach (ActorBufBase item4 in list)
		{
			if (_0024afA(item4))
			{
				_0024zEA(_1, _1, item4);
			}
		}
		if (num == 1)
		{
			ActorBufTriggerHelper._0024FU(_1, _1);
		}
		ActorBufTriggerHelper._0024gU(_1, _1, _1);
		DebugUtility._0024qdb("[InheritBuf] end");
	}

	private void _0024zEA(BattleActorBase _1, BattleActorBase _1, ActorBufBase _1)
	{
		ReplaceRule replaceRule = _1.Config.ReplaceRule;
		bool flag = true;
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Overlap:
		{
			int num = _0024ZEA(_1, _1._0024wK());
			int num2 = _0024ZEA(_1, _1._0024wK());
			flag = num > num2;
			break;
		}
		case ReplaceRule.ReplaceRule_OverlapBySrc:
			foreach (ActorBufBase item in _1._0024PgC())
			{
				if (item._0024wK() == _1._0024wK() && item._0024bl()._0024MIC() == (_1 as BattleActorChar)._0024MIC())
				{
					flag = false;
					break;
				}
			}
			break;
		default:
			flag = _1._0024mgC(_1._0024wK()) == null;
			break;
		}
		if (!flag)
		{
			return;
		}
		int num3 = _0024HfA();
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
			DebugUtility._0024qdb("[InheritBuf] step2 MatchAndAttachBuf add targetActor Buf to replaceActor buf={0}", _1.ToString());
			_1._0024EGC(_1._0024wK(), _1._0024xK(), _1._0024Fl(), _1.SrcType, _1._0024bl(), _1._0024Bl(), _1._0024cl(), _1._0024Cl(), _1._0024Zl());
		}
	}

	private int _0024ZEA(BattleActorBase _1, int _1)
	{
		return Enumerable.Count(_1._0024PgC(), (ActorBufBase actorBufBase) => actorBufBase._0024wK() == _1);
	}

	private bool _0024afA(ActorBufBase _1)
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
		if (_1._0024Dl(_0024MO))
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
		if (!_0024AfA(_1))
		{
			return false;
		}
		return true;
	}

	private bool _0024AfA(ActorBufBase _1)
	{
		return true;
	}

	private void _0024bfA(BattleActorBase _1, BattleActorBase _1)
	{
		_0024dfA(_1, _1);
		foreach (ActorSkillBase item in _1._0024fhC())
		{
			_0024cfA(_1, item, _1);
		}
		foreach (ActorPassiveSkill item2 in _1._0024THC(_1: false))
		{
			_0024cfA(_1, item2, _1);
		}
		_0024CfA(_1, _1);
		_1._0024UHC(_1._0024FhC(), _1._0024uHC());
	}

	private void _0024BfA(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		_1._0024gHC(out var _2, out var _3, out var _4, out var _5);
		_1._0024gHC(out var _6, out var _7, out var _8, out var _9);
		bool num = (_2 != null && (_6 == null || _6._0024XsC() != _2._0024XsC())) | (_4 != null && (_8 == null || _8._0024XsC() != _4._0024XsC()));
		if (_2 != null)
		{
			_1._0024fHC(_2._0024XsC(), _3, _1: false, _5, _1: false);
		}
		if (_4 != null)
		{
			_1._0024fHC(_4._0024XsC(), -1, true, false, false);
		}
		if (num)
		{
			ActorBufTriggerHelper._0024gU(_1, _1, _1);
		}
		_1._0024gHC(out _6, out _7, out _8, out _9);
		if (_2 != null && _6 != null && _2._0024XsC() == _6._0024XsC())
		{
			_6._0024zsC(_2._0024YsC());
		}
		if (_4 != null && _8 != null && _4._0024XsC() == _8._0024XsC())
		{
			_8._0024zsC(_4._0024YsC());
		}
	}

	private void _0024cfA(BattleActorBase _1, ISkill _1, BattleActorBase _1)
	{
		if (_1._0024WsC())
		{
			int num = _1._0024uhC(_1._0024XsC());
			ActorSkillBase actorSkillBase = _1._0024ThC(num);
			if (actorSkillBase != null && (_1._0024aSC() || actorSkillBase._0024aSC()) && actorSkillBase._0024XsC() != _1._0024XsC())
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(actorSkillBase._0024ASC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == _1._0024XsC())
				{
					actorSkillBase._0024cCA();
					_1._0024IhC(actorSkillBase);
				}
				else
				{
					actorSkillBase._0024cCA();
					_1._0024IhC(actorSkillBase, _1._0024XsC());
				}
			}
		}
		if (_1._0024BSC())
		{
			_1._0024YhC(_1._0024cSC(), _1._0024VGA(), true, true);
		}
		_1._0024yHC();
	}

	private void _0024CfA(BattleActorBase _1, BattleActorBase _1)
	{
		foreach (ActorSkillBase item in _1._0024fhC())
		{
			int num = _1._0024uhC(item._0024XsC());
			ActorSkillBase actorSkillBase = _1._0024ThC(num);
			if (actorSkillBase != null && item._0024XsC() != actorSkillBase._0024XsC())
			{
				_1._0024CHC(num, item._0024XsC());
			}
		}
		foreach (ActorPassiveSkill item2 in _1._0024THC(_1: false))
		{
			int num2 = _1._0024vhC(item2._0024XsC());
			ActorPassiveSkill actorPassiveSkill = _1._0024UhC(num2);
			if (actorPassiveSkill != null && item2._0024XsC() != actorPassiveSkill._0024XsC())
			{
				_1._0024dHC(num2, item2._0024XsC());
			}
		}
		foreach (ActorSkillBase item3 in _1._0024fhC())
		{
			_1._0024thC(item3._0024XsC())?._0024zsC(item3._0024YsC());
		}
	}

	private void _0024dfA(BattleActorBase _1, BattleActorBase _1)
	{
		int num = _1._0024jhC();
		int num2 = _1._0024jhC();
		if (num != num2)
		{
			(_1 as BattleActorChar)._0024yIC(num);
		}
	}

	private void _0024DfA(BattleActorBase _1, BattleActorBase _1)
	{
		if (!_1._0024aGC())
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024AGC())
		{
			_1._0024EGC(item._0024wK(), item._0024xK(), item._0024Fl(), item.SrcType, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl(), item._0024Zl());
		}
	}

	private void _0024efA(BattleActorChar _1, BattleActorChar _1)
	{
		List<CommonPropertyInfo> list = _1._0024TiC();
		if (list.Count > 0)
		{
			_1._0024uiC(list);
		}
	}

	private void _0024EfA(BattleActorBase _1)
	{
		KeyValuePair<int, ConfigDataCopySkillDeleteBufInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillDeleteBufInfo().FirstOrDefault();
		if (keyValuePair.Value == null || keyValuePair.Value.Categories.Count == 0)
		{
			return;
		}
		foreach (ActorBufBase item in _1._0024PgC().ToList())
		{
			foreach (BufCategory category in keyValuePair.Value.Categories)
			{
				if (item.Config.Categories.ContainsForBufCategory(category))
				{
					_1._0024fGC(item);
					break;
				}
			}
		}
	}

	private void _0024ffA(BattleActorChar _1, BattleActorBase _1)
	{
		int num = _1._0024BFC();
		int num2 = _0024ifA(num);
		if (num2 > 0)
		{
			_1._0024EGC(num2, 1, -1, BufSrcType.SkillAttach, _1, this, null, null);
		}
	}

	private void _0024FfA()
	{
		if (_0024mO == null)
		{
			return;
		}
		foreach (BattleActorChar item in m_env._0024gQC()._0024qUC())
		{
			if (item.Master == _0024mO)
			{
				if (item.Master._0024QjC())
				{
					m_charOwner._0024qjC();
				}
				item._0024zi(m_charOwner);
			}
		}
	}

	public LogicEventCategory _0024wOC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024WOC(LogicEvent _1)
	{
		if (_1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			return;
		}
		if (_0024VtC())
		{
			_0024XEA(_0024mO);
		}
		if (!_0024wtC() || _0024mO == null)
		{
			return;
		}
		_0024mO._0024sjC(_1: true);
		_0024mO._0024vIC(_1: false);
		_0024mO._0024sjC(_1: false);
		if (_0024YtC())
		{
			_0024mO._0024RjC();
			if (_0024mO._0024LjC())
			{
				_0024mO._0024aab(_0024mO);
			}
		}
	}

	private int _0024gfA()
	{
		return m_conf.FuncParams.get_Item(2);
	}

	private int _0024GfA()
	{
		return 1;
	}

	private bool _0024hfA()
	{
		return m_conf.FuncParams.get_Item(0) == 1;
	}

	private int _0024HfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024ytC()
	{
		return 3;
	}

	private int _0024ifA(int _1)
	{
		if (_1 >= 3 && _1 <= 6)
		{
			int num = _1 - 3 + _0024ytC();
			if (m_conf.FuncParams.Count > num)
			{
				return m_conf.FuncParams.get_Item(num);
			}
		}
		return 0;
	}

	protected virtual bool _0024YtC()
	{
		return false;
	}
}
