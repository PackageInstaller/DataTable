using CfgTable;

namespace IQIGame.Onigao.GamePlay;

public class SkillBaseData
{
	private CfgSkill _cfgData;

	private CfgSkillLevel _cfgLv;

	public int cid { get; private set; }

	public int lv { get; private set; }

	public bool isUnlock { get; private set; }

	public CfgSkill cfgData
	{
		get
		{
			if (_cfgData == null && cid > 0)
			{
				_cfgData = TableCenter.skill.Get(cid);
			}
			return _cfgData;
		}
	}

	public CfgSkillLevel cfgLv
	{
		get
		{
			if (lv > 0 && (_cfgLv == null || _cfgLv.SkillLevel != lv))
			{
				_cfgLv = TableCenter.skillLevel.GetCfg(cid, lv);
			}
			return _cfgLv;
		}
	}

	public CfgSkillLevel cfgNextLv => TableCenter.skillLevel.GetCfg(cid, lv + 1);

	public int maxLv
	{
		get
		{
			int result = 0;
			CfgSkillLevel cfgSkillLevel = TableCenter.skillLevel.MaxCfg(cid);
			if (cfgSkillLevel != null)
			{
				result = cfgSkillLevel.SkillLevel;
			}
			return result;
		}
	}

	public bool isMaxLv => lv >= maxLv;

	public CfgSkillLevel GetCfgSkillLevel(int lv)
	{
		return TableCenter.skillLevel.GetCfg(cid, lv);
	}

	public void UpLv()
	{
		lv++;
	}

	public SkillBaseData Sync(int skillCid, int skillLev, bool isUnlock = true)
	{
		cid = skillCid;
		lv = skillLev;
		this.isUnlock = isUnlock;
		return this;
	}

	public void Clear()
	{
		cid = 0;
		lv = 0;
		isUnlock = false;
		ClearLogicData();
		OnClear();
	}

	private void ClearLogicData()
	{
		_cfgData = null;
		_cfgLv = null;
	}

	protected virtual void OnClear()
	{
	}

	public static SkillBaseData NewInstance()
	{
		return new SkillBaseData();
	}
}
