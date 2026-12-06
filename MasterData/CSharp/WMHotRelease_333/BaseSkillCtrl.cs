using System.Collections.Generic;
using System.Text;

public abstract class BaseSkillCtrl
{
	protected BaseUnitCtrl _attacker;

	protected SkillInfo _skillInfo;

	protected List<BaseUnitCtrl> _skillTargets;

	protected List<MapGridItemCtrl> _skillGrids;

	protected StringBuilder _sb;

	protected string _logTitle;

	public virtual void End(PerformData performData)
	{
	}

	public virtual void LogState(string log)
	{
		if (HotApp.inst.IsEditor)
		{
			LogStackManager.Log(_attacker.gameObject, LogType.SkillController, _logTitle + log);
		}
	}
}
