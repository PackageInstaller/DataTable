using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillCopy : ActorSkillNonNormalAttackBase, ILogicEventListener
{
	private BattleActorChar _0024TO;

	private static readonly List<BufCategory> _0024uO = new List<BufCategory>(1) { BufCategory.BufCategory_CopySkillNotInherit };

	private static readonly List<BufFuncType> _0024UO = new List<BufFuncType>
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

	public ActorSkillCopy(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024fTC(BattleGrid p1)
	{
		if (!base._0024fTC(p1))
		{
			return false;
		}
		BattleActorChar battleActorChar = _0024uuC(p1);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024UuC(battleActorChar))
		{
			return false;
		}
		return true;
	}

	protected virtual BattleActorChar _0024uuC(BattleGrid p1)
	{
		return p1._0024JH();
	}

	protected virtual bool _0024UuC(BattleActorChar p1)
	{
		if (p1._0024WHC(BufCategory.BufCategory_WuKong) || p1._0024WHC(BufCategory.BufCategory_WuKongCopyImmune) || p1._0024WHC(BufCategory.BufCategory_ZheTianBiRi) || p1._0024WHC(BufCategory.BufCategory_NewZheTianBiRi) || p1._0024WHC(BufCategory.BufCategory_DianDaoWeiZhi))
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		m_execResult = false;
		BattleActorChar battleActorChar = _0024uuC(p1);
		if (battleActorChar == null)
		{
			return;
		}
		_0024TO = null;
		_0024TuC()._0024Qab(battleActorChar._0024wgC());
		BattleActorChar charOwner = m_charOwner;
		Grid2D p4 = charOwner._0024GGC();
		bool flag = false;
		if (_0024vuC())
		{
			charOwner._0024AFC();
		}
		else
		{
			charOwner._0024KkC();
			flag = true;
		}
		if (_0024BfA(m_charOwner, battleActorChar, p4, p4: false))
		{
			if (_0024XuC())
			{
				_0024TO._0024MGC(this);
			}
			if (_0024xuC())
			{
				m_charOwner._0024MGC(this);
			}
			m_execResult = true;
			if (flag)
			{
				charOwner._0024lHC();
				_0024cfA(battleActorChar, _0024TO);
			}
			_0024wdA()._0024Wed().ActionInitiator = _0024TO;
			_0024wdA()._0024KEd(_0024TO);
			if (_0024WuC())
			{
				_0024TO._0024nkC();
				charOwner._0024rI(-2, p2: true);
			}
		}
	}

	protected virtual bool _0024vuC()
	{
		return true;
	}

	private bool _0024BfA(BattleActorChar p1, BattleActorChar p2, Grid2D p3, bool p4)
	{
		if (!m_env._0024ERC()._0024Fgd(p2._0024mI()._0024tgb(), p2.GetHpPercent(), (int)p1._0024BGC(), p1._0024bGC(), p3.m_x, p3.m_y, out var p5, out var _, null, p2._0024Yi()))
		{
			DebugUtility._0024WDb("ActorSkillCopy summon fail");
			return false;
		}
		_0024TO = p5 as BattleActorChar;
		p5._0024Zi(p1);
		_0024dfA(p1, p5);
		_0024gfA(p2, p5);
		_0024DfA(p1, p2, p5, p4);
		_0024GfA(p2, p5, p4);
		_0024kfA(p1, p5);
		_0024IfA(p2, p5);
		_0024jfA(p2, _0024TO);
		_0024JfA(p5);
		p5._0024ZfC();
		m_owner._0024TAb(p1, p5, _0024LfA(), p5: true);
		return true;
	}

	private void _0024cfA(BattleActorChar p1, BattleActorChar p2)
	{
		foreach (BattleActorChar item in _0024wdA()._0024rVC())
		{
			if (item.Master == p1)
			{
				item._0024zi(p2);
			}
		}
	}

	protected virtual bool _0024VuC()
	{
		return m_charOwner._0024di();
	}

	protected virtual bool _0024wuC()
	{
		return false;
	}

	protected virtual bool _0024WuC()
	{
		return true;
	}

	protected virtual bool _0024xuC()
	{
		return false;
	}

	protected virtual bool _0024XuC()
	{
		return true;
	}

	private void _0024CfA(BattleActorChar p1)
	{
		if (p1 != null && !p1._0024iGC())
		{
			_0024KfA();
			BattleGrid battleGrid = p1._0024oGC();
			Grid2D p2 = battleGrid._0024DH();
			p1._0024KkC();
			if (!m_charOwner._0024NI(battleGrid))
			{
				p2 = m_charOwner._0024dj(p2)?._0024DH() ?? Grid2D.Zero;
			}
			m_owner._0024FGC(p2);
			_0024dfA(p1, m_owner);
			IBattleActorEnv battleActorEnv = m_env._0024ERC();
			battleActorEnv._0024dfd(m_owner);
			m_owner._0024aFC();
			m_owner._0024UgC(0);
			m_charOwner._0024hkC(p1: true);
			_0024wdA()._0024Wed().ActionInitiator = m_charOwner;
			_0024wdA()._0024KEd(m_charOwner);
			battleActorEnv._0024hAb();
			battleActorEnv._0024TAb(p1, m_owner, _0024lfA(), p5: true);
			BattleEventOnActorMove p3 = new BattleEventOnActorMove(p1);
			battleActorEnv._0024hAb();
			battleActorEnv._0024tgd(p3);
			battleActorEnv._0024hAb();
			m_charOwner._0024rJC(p1: false);
			battleActorEnv._0024hAb();
			if (!m_owner._0024dGC())
			{
				m_owner._0024EAb(m_owner);
			}
			p1._0024lHC();
		}
	}

	private void _0024dfA(BattleActorBase p1, BattleActorBase p2)
	{
		if (_0024mfA())
		{
			int hpPercent = p1.GetHpPercent();
			p2._0024vGC(hpPercent);
		}
	}

	private void _0024DfA(BattleActorBase p1, BattleActorBase p2, BattleActorBase p3, bool p4)
	{
		int num = _0024MfA();
		if (num == 0)
		{
			return;
		}
		DebugUtility._0024VDb("[InheritBuf] start");
		List<ActorBufBase> list = p2._0024LhC().ToList();
		List<ActorBufBase> list2 = p3._0024LhC().ToList();
		DebugUtility._0024VDb("[InheritBuf] targetBufs List:");
		foreach (ActorBufBase item in list)
		{
			DebugUtility._0024VDb("[{0}] ", item.ToString());
		}
		DebugUtility._0024VDb("[InheritBuf] replaceBufs List:");
		foreach (ActorBufBase item2 in list2)
		{
			DebugUtility._0024VDb("[{0}] ", item2.ToString());
		}
		foreach (ActorBufBase item3 in list2)
		{
			if (item3.SrcType != BufSrcType.BattleAssist && p2._0024ihC(item3._0024wK()) == null)
			{
				DebugUtility._0024VDb("[InheritBuf] step1 delete replaceActor buf={0}", item3.ToString());
				p3._0024BHC(item3._0024wK());
			}
		}
		foreach (ActorBufBase item4 in list)
		{
			if (_0024ffA(item4))
			{
				_0024efA(p2, p3, item4);
			}
		}
		if (num == 1)
		{
			ActorBufTriggerHelper._0024hU(p1, p3);
		}
		ActorBufTriggerHelper._0024HU(p2, p3, p4);
		DebugUtility._0024VDb("[InheritBuf] end");
	}

	private void _0024efA(BattleActorBase p1, BattleActorBase p2, ActorBufBase p3)
	{
		ReplaceRule replaceRule = p3.Config.ReplaceRule;
		bool flag = true;
		switch (replaceRule)
		{
		case ReplaceRule.ReplaceRule_Overlap:
		{
			int num = _0024EfA(p1, p3._0024wK());
			int num2 = _0024EfA(p2, p3._0024wK());
			flag = num > num2;
			break;
		}
		case ReplaceRule.ReplaceRule_OverlapBySrc:
			foreach (ActorBufBase item in p2._0024LhC())
			{
				if (item._0024wK() == p3._0024wK() && item._0024bl()._0024IJC() == (p1 as BattleActorChar)._0024IJC())
				{
					flag = false;
					break;
				}
			}
			break;
		default:
			flag = p2._0024ihC(p3._0024wK()) == null;
			break;
		}
		if (!flag)
		{
			return;
		}
		int num3 = _0024MfA();
		if (p3._0024Dl(ActorBufTriggerHelper.InheritBufCategories))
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
			DebugUtility._0024VDb("[InheritBuf] step2 MatchAndAttachBuf add targetActor Buf to replaceActor buf={0}", p3.ToString());
			p2._0024AHC(p3._0024wK(), p3._0024xK(), p3._0024Fl(), p3.SrcType, p3._0024bl(), p3._0024Bl(), p3._0024cl(), p3._0024Cl(), p3._0024Zl());
		}
	}

	private int _0024EfA(BattleActorBase p1, int p2)
	{
		return Enumerable.Count(p1._0024LhC(), (ActorBufBase actorBufBase) => actorBufBase._0024wK() == p2);
	}

	private bool _0024ffA(ActorBufBase p1)
	{
		ActorBufBase actorBufBase = p1._0024zK();
		if (actorBufBase != null && actorBufBase._0024VK() == BufFuncType.BufFuncType_Pack)
		{
			return false;
		}
		if (p1._0024kl() || p1._0024Ol())
		{
			return false;
		}
		if (p1._0024VK() == BufFuncType.BufFuncType_Pack && p1 is ActorBufPack actorBufPack)
		{
			foreach (ActorBufBase item in actorBufPack._0024pP())
			{
				if (item._0024kl() || item._0024Ol())
				{
					return false;
				}
			}
		}
		if (p1.SrcType == BufSrcType.BattleAssist)
		{
			return false;
		}
		if (p1._0024Dl(_0024uO))
		{
			return false;
		}
		KeyValuePair<int, ConfigDataCopySkillInheritBufFilterInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillInheritBufFilterInfo().FirstOrDefault();
		if (keyValuePair.Value != null && keyValuePair.Value.BufFuncTypes.ContainsForBufFuncType(p1._0024VK()))
		{
			return false;
		}
		if (p1.SrcType == BufSrcType.AuraApply || p1.SrcType == BufSrcType.AreaApply)
		{
			return false;
		}
		if (!_0024FfA(p1))
		{
			return false;
		}
		return true;
	}

	private bool _0024FfA(ActorBufBase p1)
	{
		return true;
	}

	private void _0024gfA(BattleActorBase p1, BattleActorBase p2)
	{
		_0024ifA(p1, p2);
		foreach (ActorSkillBase item in p1._0024biC())
		{
			_0024hfA(p1, item, p2);
		}
		foreach (ActorPassiveSkill item2 in p1._0024PIC(p1: false))
		{
			_0024hfA(p1, item2, p2);
		}
		_0024HfA(p1, p2);
		p2._0024QIC(p1._0024BiC(), p1._0024qIC());
	}

	private void _0024GfA(BattleActorBase p1, BattleActorBase p2, bool p3)
	{
		p1._0024cIC(out var p4, out var p5, out var p6, out var p7);
		p2._0024cIC(out var p8, out var p9, out var p10, out var p11);
		bool num = (p4 != null && (p8 == null || p8._0024wtC() != p4._0024wtC())) | (p6 != null && (p10 == null || p10._0024wtC() != p6._0024wtC()));
		if (p4 != null)
		{
			p2._0024bIC(p4._0024wtC(), p5, p3: false, p7, p5: false);
		}
		if (p6 != null)
		{
			p2._0024bIC(p6._0024wtC(), -1, p3: true, p4: false, p5: false);
		}
		if (num)
		{
			ActorBufTriggerHelper._0024HU(p1, p2, p3);
		}
		p2._0024cIC(out p8, out p9, out p10, out p11);
		if (p4 != null && p8 != null && p4._0024wtC() == p8._0024wtC())
		{
			p8._0024XtC(p4._0024xtC());
		}
		if (p6 != null && p10 != null && p6._0024wtC() == p10._0024wtC())
		{
			p10._0024XtC(p6._0024xtC());
		}
	}

	private void _0024hfA(BattleActorBase p1, ISkill p2, BattleActorBase p3)
	{
		if (p2._0024vtC())
		{
			int p4 = p1._0024qiC(p2._0024wtC());
			ActorSkillBase actorSkillBase = p3._0024PiC(p4);
			if (actorSkillBase != null && (p2._0024YtC() || actorSkillBase._0024YtC()) && actorSkillBase._0024wtC() != p2._0024wtC())
			{
				ConfigDataSkillSwapInfo configDataSkillSwapInfo = ConfigDataLoader.Instance.GetConfigDataSkillSwapInfo(actorSkillBase._0024ztC());
				if (configDataSkillSwapInfo != null && configDataSkillSwapInfo.SwapSkill == p2._0024wtC())
				{
					actorSkillBase._0024hCA();
					p3._0024EiC(actorSkillBase);
				}
				else
				{
					actorSkillBase._0024hCA();
					p3._0024EiC(actorSkillBase, p2._0024wtC());
				}
			}
		}
		if (p2._0024aTC())
		{
			p3._0024UiC(p2._0024ATC(), p2._0024khA(), p3: true, p4: true);
		}
		p3._0024uIC();
	}

	private void _0024HfA(BattleActorBase p1, BattleActorBase p2)
	{
		foreach (ActorSkillBase item in p1._0024biC())
		{
			int p3 = p1._0024qiC(item._0024wtC());
			ActorSkillBase actorSkillBase = p2._0024PiC(p3);
			if (actorSkillBase != null && item._0024wtC() != actorSkillBase._0024wtC())
			{
				p2._0024YiC(p3, item._0024wtC());
			}
		}
		foreach (ActorPassiveSkill item2 in p1._0024PIC(p1: false))
		{
			int p4 = p1._0024riC(item2._0024wtC());
			ActorPassiveSkill actorPassiveSkill = p2._0024QiC(p4);
			if (actorPassiveSkill != null && item2._0024wtC() != actorPassiveSkill._0024wtC())
			{
				p2._0024ziC(p4, item2._0024wtC());
			}
		}
		foreach (ActorSkillBase item3 in p1._0024biC())
		{
			p2._0024piC(item3._0024wtC())?._0024XtC(item3._0024xtC());
		}
	}

	private void _0024ifA(BattleActorBase p1, BattleActorBase p2)
	{
		int num = p1._0024fiC();
		int num2 = p2._0024fiC();
		if (num != num2)
		{
			(p2 as BattleActorChar)._0024uJC(num);
		}
	}

	private void _0024IfA(BattleActorBase p1, BattleActorBase p2)
	{
		if (!p1._0024whC())
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024WhC())
		{
			p2._0024AHC(item._0024wK(), item._0024xK(), item._0024Fl(), item.SrcType, item._0024bl(), item._0024Bl(), item._0024cl(), item._0024Cl(), item._0024Zl());
		}
	}

	private void _0024jfA(BattleActorChar p1, BattleActorChar p2)
	{
		List<CommonPropertyInfo> list = p1._0024PjC();
		if (list.Count > 0)
		{
			p2._0024qjC(list);
		}
	}

	private void _0024JfA(BattleActorBase p1)
	{
		KeyValuePair<int, ConfigDataCopySkillDeleteBufInfo> keyValuePair = ConfigDataLoader.Instance.GetAllConfigDataCopySkillDeleteBufInfo().FirstOrDefault();
		if (keyValuePair.Value == null || keyValuePair.Value.Categories.Count == 0)
		{
			return;
		}
		foreach (ActorBufBase item in p1._0024LhC().ToList())
		{
			foreach (BufCategory category in keyValuePair.Value.Categories)
			{
				if (item.Config.Categories.ContainsForBufCategory(category))
				{
					p1._0024bHC(item);
					break;
				}
			}
		}
	}

	private void _0024kfA(BattleActorChar p1, BattleActorBase p2)
	{
		int p3 = p1._0024xgC();
		int num = _0024nfA(p3);
		if (num > 0)
		{
			p2._0024AHC(num, 1, -1, BufSrcType.SkillAttach, p1, this, null, null);
		}
	}

	private void _0024KfA()
	{
		if (_0024TO == null)
		{
			return;
		}
		foreach (BattleActorChar item in m_env._0024ERC()._0024QVC())
		{
			if (item.Master == _0024TO)
			{
				if (item.Master._0024MkC())
				{
					m_charOwner._0024mkC();
				}
				item._0024zi(m_charOwner);
			}
		}
	}

	public LogicEventCategory _0024UPC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	public void _0024vPC(LogicEvent p1)
	{
		if (p1.m_eventId != LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd)
		{
			return;
		}
		if (_0024VuC())
		{
			_0024CfA(_0024TO);
		}
		if (!_0024wuC() || _0024TO == null)
		{
			return;
		}
		_0024TO._0024qkC(p1: true);
		_0024TO._0024rJC(p1: false);
		_0024TO._0024qkC(p1: false);
		if (_0024YuC())
		{
			_0024TO._0024PkC();
			if (_0024TO._0024HkC())
			{
				_0024TO._0024EAb(_0024TO);
			}
		}
	}

	private int _0024lfA()
	{
		return m_conf.FuncParams.get_Item(2);
	}

	private int _0024LfA()
	{
		return 1;
	}

	private bool _0024mfA()
	{
		return m_conf.FuncParams.get_Item(0) == 1;
	}

	private int _0024MfA()
	{
		return m_conf.FuncParams.get_Item(1);
	}

	protected virtual int _0024yuC()
	{
		return 3;
	}

	private int _0024nfA(int p1)
	{
		if (p1 >= 3 && p1 <= 6)
		{
			int num = p1 - 3 + _0024yuC();
			if (m_conf.FuncParams.Count > num)
			{
				return m_conf.FuncParams.get_Item(num);
			}
		}
		return 0;
	}

	protected virtual bool _0024YuC()
	{
		return false;
	}
}
