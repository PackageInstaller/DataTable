using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompSkill : StaticActorCompBase, IStaticActorCompSkill, ICommonActorComp, IStaticActorSkill
{
	public ICommonActorCompSkill m_compSkillCommon;

	public ICommonActorCompInnerPower m_compInnerPowerCommon;

	private readonly IStaticActorSkillDataContainer _0024pZA;

	private ConfigDataCharacterInfo _0024PZA;

	private ConfigDataCharacterBaseInfo _0024qZA;

	public StaticActorCompSkill(IStaticActorCompOwner p1, IStaticActorSkillDataContainer p2)
		: base(p1)
	{
		_0024pZA = p2;
	}

	public override bool _0024coC()
	{
		base._0024coC();
		m_compSkillCommon = m_owner._0024VHd();
		int p = m_owner._0024UHd()._0024IJC();
		_0024PZA = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p);
		_0024qZA = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p);
		return true;
	}

	public SkillFormType _0024Tnd(int p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024vHd();
			if (configDataSkillInfo.IsCommonSkill)
			{
				return SkillRangeInfoHelper.GetCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024tgC());
			}
			return SkillRangeInfoHelper.GetUnCommonSkillSelectFormByAdditionalRange(configDataSkillInfo.GridSelectFormType, commonActorCompPropertiesEntry._0024TgC());
		}
		throw new Exception("GetSkillSelectForm SkillFormType error skillId:" + p1);
	}

	public SkillFormType _0024und(int p1)
	{
		ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
		if (configDataSkillInfo != null)
		{
			ICommonActorCompPropertiesEntry commonActorCompPropertiesEntry = m_owner._0024vHd();
			return SkillRangeInfoHelper.GetEffectFormByAdditionalRange(configDataSkillInfo.CastAreaFormType, commonActorCompPropertiesEntry._0024ugC());
		}
		throw new Exception("GetSkillSelectEffectForm SkillFormType error skillId:" + p1);
	}

	public ConfigDataSkillRangeInfo _0024Und()
	{
		return SkillRangeInfoHelper.GetSkillRangeInfoBySkillFormType(_0024Tnd(_0024PZA.InitNormalSkillId));
	}

	public bool _0024qnd(bool p1, int p2, out int p3)
	{
		IEnumerable<int> source = ((!p1) ? _0024pZA._0024PSC() : _0024pZA._0024pSC());
		if (!source.Contains(p2))
		{
			p3 = 3207;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Qnd(bool p1, int p2, out int p3)
	{
		bool result = _0024rnd(p1, p2, out p3);
		int p4 = (p1 ? 21 : 22);
		int p5 = m_owner._0024UHd()._0024IJC();
		GameEventDefault p6 = new GameEventDefault((GameEventIdDefine)p4, p5, p2);
		m_env._0024HOd(p6);
		return result;
	}

	public bool _0024rnd(bool p1, int p2, out int p3)
	{
		if (p1)
		{
			m_compSkillCommon._0024HiC(p2);
		}
		else
		{
			m_compSkillCommon._0024liC(p2);
		}
		p3 = 0;
		return true;
	}

	public bool _0024Ond(bool p1, int p2, out int p3)
	{
		if (!_0024Snd(p1, p2))
		{
			p3 = 1025;
			return false;
		}
		return m_compSkillCommon._0024niC(p1, p2, out p3);
	}

	public bool _0024pnd(bool p1, int p2, out int p3)
	{
		bool result = _0024Pnd(p1, p2, out p3);
		int p4 = (p1 ? 5 : 6);
		int p5 = m_owner._0024UHd()._0024IJC();
		GameEventDefault p6 = new GameEventDefault((GameEventIdDefine)p4, p5, p2);
		m_env._0024HOd(p6);
		return result;
	}

	public bool _0024Pnd(bool p1, int p2, out int p3)
	{
		if (p1)
		{
			m_compSkillCommon._0024GiC(p2);
		}
		else
		{
			m_compSkillCommon._0024kiC(p2);
		}
		p3 = 0;
		return true;
	}

	public bool _0024snd(int p1)
	{
		return m_owner._0024VHd()._0024IiC().Contains(p1);
	}

	public bool _0024Snd(bool p1, int p2, bool p3 = false)
	{
		if (p1)
		{
			return m_owner._0024VHd()._0024IiC(p3).Contains(p2);
		}
		return m_owner._0024VHd()._0024MiC(p3).Contains(p2);
	}

	public bool _0024tnd(int p1)
	{
		return m_owner._0024VHd()._0024MiC().Contains(p1);
	}

	public void _0024Rnd()
	{
		foreach (int item in m_compSkillCommon._0024giC().ToList())
		{
			m_compSkillCommon._0024HiC(item);
		}
		foreach (int item2 in m_compSkillCommon._0024JiC().ToList())
		{
			m_compSkillCommon._0024liC(item2);
		}
	}
}
