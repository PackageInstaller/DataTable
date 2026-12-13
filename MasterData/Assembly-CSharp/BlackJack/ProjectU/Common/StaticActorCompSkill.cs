using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompSkill : StaticActorCompBase, IStaticActorCompSkill, ICommonActorComp, IStaticActorSkill
{
	public ICommonActorCompSkill m_compSkillCommon;

	public ICommonActorCompInnerPower m_compInnerPowerCommon;

	private readonly IStaticActorSkillDataContainer _0024AXA;

	private ConfigDataCharacterInfo _0024bXA;

	private ConfigDataCharacterBaseInfo _0024BXA;

	public StaticActorCompSkill(IStaticActorCompOwner _1, IStaticActorSkillDataContainer _1)
		: base(_1)
	{
		_0024AXA = _1;
	}

	public override bool _0024hIC()
	{
		base._0024hIC();
		m_compSkillCommon = m_owner._0024Rcd();
		int num = m_owner._0024Qcd()._0024QeC();
		_0024bXA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		_0024BXA = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
		return true;
	}

	public SkillFormType _0024pHd(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024rcd();
			if (configDataSkillInfo.IsCommonSkill)
			{
				return SkillRangeInfoHelper.GetCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024BbC());
			}
			return SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024cbC());
		}
		throw new Exception("GetSkillSelectForm SkillFormType error skillId:" + _1);
	}

	public SkillFormType _0024PHd(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024rcd();
			return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(configDataSkillInfo.CastAreaFormType, commonActorCompPropertiesEntry._0024CbC());
		}
		throw new Exception("GetSkillSelectEffectForm SkillFormType error skillId:" + _1);
	}

	public ConfigDataSkillRangeInfo _0024qHd()
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(_0024pHd(_0024bXA.InitNormalSkillId));
	}

	public bool _0024LHd(bool _1, int _1, out int _1)
	{
		IEnumerable<int> source = ((!_1) ? _0024AXA._0024unC() : _0024AXA._0024TnC());
		if (!source.Contains(_1))
		{
			_1 = 3207;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024mHd(bool _1, int _1, out int _1)
	{
		bool result = _0024MHd(_1, _1, out _1);
		int num = (_1 ? 21 : 22);
		int num2 = m_owner._0024Qcd()._0024QeC();
		GameEventDefault gameEventDefault = new GameEventDefault((GameEventIdDefine)num, num2, _1);
		m_env._0024Cjd(gameEventDefault);
		return result;
	}

	public bool _0024MHd(bool _1, int _1, out int _1)
	{
		if (_1)
		{
			m_compSkillCommon._0024qCC(_1);
		}
		else
		{
			m_compSkillCommon._0024TCC(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024kHd(bool _1, int _1, out int _1)
	{
		if (!_0024oHd(_1, _1))
		{
			_1 = 1025;
			return false;
		}
		return m_compSkillCommon._0024VCC(_1, _1, out _1);
	}

	public bool _0024KHd(bool _1, int _1, out int _1)
	{
		bool result = _0024lHd(_1, _1, out _1);
		int num = (_1 ? 5 : 6);
		int num2 = m_owner._0024Qcd()._0024QeC();
		GameEventDefault gameEventDefault = new GameEventDefault((GameEventIdDefine)num, num2, _1);
		m_env._0024Cjd(gameEventDefault);
		return result;
	}

	public bool _0024lHd(bool _1, int _1, out int _1)
	{
		if (_1)
		{
			m_compSkillCommon._0024pCC(_1);
		}
		else
		{
			m_compSkillCommon._0024SCC(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024NHd(int _1)
	{
		return m_owner._0024Rcd()._0024rCC().Contains(_1);
	}

	public bool _0024oHd(bool _1, int _1, bool _1 = false)
	{
		if (_1)
		{
			return m_owner._0024Rcd()._0024rCC(_1).Contains(_1);
		}
		return m_owner._0024Rcd()._0024vCC(_1).Contains(_1);
	}

	public bool _0024OHd(int _1)
	{
		return m_owner._0024Rcd()._0024vCC().Contains(_1);
	}

	public void _0024nHd()
	{
		foreach (int item in m_compSkillCommon._0024OCC().ToList())
		{
			m_compSkillCommon._0024qCC(item);
		}
		foreach (int item2 in m_compSkillCommon._0024sCC().ToList())
		{
			m_compSkillCommon._0024TCC(item2);
		}
	}
}
