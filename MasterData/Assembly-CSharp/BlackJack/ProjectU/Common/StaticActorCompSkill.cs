using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompSkill : StaticActorCompBase, IStaticActorCompSkill, ICommonActorComp, IStaticActorSkill
{
	public ICommonActorCompSkill m_compSkillCommon;

	public ICommonActorCompInnerPower m_compInnerPowerCommon;

	private readonly IStaticActorSkillDataContainer _0024RzA;

	private ConfigDataCharacterInfo _0024szA;

	private ConfigDataCharacterBaseInfo _0024SzA;

	public StaticActorCompSkill(IStaticActorCompOwner _1, IStaticActorSkillDataContainer _1)
		: base(_1)
	{
		_0024RzA = _1;
	}

	public override bool _0024DnC()
	{
		base._0024DnC();
		m_compSkillCommon = m_owner._0024TGd();
		int num = m_owner._0024SGd()._0024MIC();
		_0024szA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
		_0024SzA = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num);
		return true;
	}

	public SkillFormType _0024Rmd(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024tGd();
			if (configDataSkillInfo.IsCommonSkill)
			{
				return SkillRangeInfoHelper.GetCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024XfC());
			}
			return SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024yfC());
		}
		throw new Exception("GetSkillSelectForm SkillFormType error skillId:" + _1);
	}

	public SkillFormType _0024smd(int _1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024tGd();
			return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(configDataSkillInfo.CastAreaFormType, commonActorCompPropertiesEntry._0024YfC());
		}
		throw new Exception("GetSkillSelectEffectForm SkillFormType error skillId:" + _1);
	}

	public ConfigDataSkillRangeInfo _0024Smd()
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(_0024Rmd(_0024szA.InitNormalSkillId));
	}

	public bool _0024omd(bool _1, int _1, out int _1)
	{
		IEnumerable<int> source = ((!_1) ? _0024RzA._0024rRC() : _0024RzA._0024QRC());
		if (!source.Contains(_1))
		{
			_1 = 3207;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024Omd(bool _1, int _1, out int _1)
	{
		bool result = _0024pmd(_1, _1, out _1);
		int num = (_1 ? 21 : 22);
		int num2 = m_owner._0024SGd()._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault((GameEventIdDefine)num, num2, _1);
		m_env._0024FNd(gameEventDefault);
		return result;
	}

	public bool _0024pmd(bool _1, int _1, out int _1)
	{
		if (_1)
		{
			m_compSkillCommon._0024LhC(_1);
		}
		else
		{
			m_compSkillCommon._0024phC(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024Mmd(bool _1, int _1, out int _1)
	{
		if (!_0024Qmd(_1, _1))
		{
			_1 = 1025;
			return false;
		}
		return m_compSkillCommon._0024rhC(_1, _1, out _1);
	}

	public bool _0024nmd(bool _1, int _1, out int _1)
	{
		bool result = _0024Nmd(_1, _1, out _1);
		int num = (_1 ? 5 : 6);
		int num2 = m_owner._0024SGd()._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault((GameEventIdDefine)num, num2, _1);
		m_env._0024FNd(gameEventDefault);
		return result;
	}

	public bool _0024Nmd(bool _1, int _1, out int _1)
	{
		if (_1)
		{
			m_compSkillCommon._0024KhC(_1);
		}
		else
		{
			m_compSkillCommon._0024ohC(_1);
		}
		_1 = 0;
		return true;
	}

	public bool _0024qmd(int _1)
	{
		return m_owner._0024TGd()._0024MhC().Contains(_1);
	}

	public bool _0024Qmd(bool _1, int _1, bool _1 = false)
	{
		if (_1)
		{
			return m_owner._0024TGd()._0024MhC(_1).Contains(_1);
		}
		return m_owner._0024TGd()._0024QhC(_1).Contains(_1);
	}

	public bool _0024rmd(int _1)
	{
		return m_owner._0024TGd()._0024QhC().Contains(_1);
	}

	public void _0024Pmd()
	{
		foreach (int item in m_compSkillCommon._0024khC().ToList())
		{
			m_compSkillCommon._0024LhC(item);
		}
		foreach (int item2 in m_compSkillCommon._0024NhC().ToList())
		{
			m_compSkillCommon._0024phC(item2);
		}
	}
}
