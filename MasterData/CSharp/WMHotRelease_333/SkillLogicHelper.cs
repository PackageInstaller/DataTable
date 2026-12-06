using System.Text;
using UnityEngine;

public class SkillLogicHelper
{
	private static StringBuilder _sb;

	public static float CalcSubVal(float curVal, float subVal, ref float totalRecord)
	{
		if (curVal >= subVal)
		{
			totalRecord += subVal;
		}
		else
		{
			totalRecord += curVal;
		}
		return Mathf.Max(0f, curVal - subVal);
	}

	public static int CalcRealSubVal(int curVal, int subVal)
	{
		if (curVal >= subVal)
		{
			return subVal;
		}
		return curVal;
	}

	public static void Log(string skillName, BaseUnitCtrl target, AttributeType attr, float changeVal, float newVal, bool add)
	{
		if (HotApp.inst.IsEditor)
		{
			if (_sb == null)
			{
				_sb = new StringBuilder();
			}
			_sb.Clear();
			_sb.Append("【" + skillName + "】");
			_sb.Append(attr.ToString());
			_sb.Append(" ");
			_sb.Append((!add) ? "Down" : "Up");
			_sb.Append(", change:");
			_sb.Append(changeVal);
			_sb.Append(", new:");
			_sb.Append(newVal);
			LogStackManager.Log(target.gameObject, LogType.SkillController, _sb.ToString());
		}
	}

	public static int GetSKillCD(ActiveSkillCtrl skill)
	{
		int result = 100;
		SkillInfo skillInfo = skill.SkillInfo;
		if (skillInfo.skBase.CDType == SkillCDType.CD)
		{
			SkillCDCtrl skillCDCtrl = skill.CDCtrl as SkillCDCtrl;
			result = skillCDCtrl.CooldownRound;
		}
		else
		{
			SkillChargeCtrl skillChargeCtrl = skill.CDCtrl as SkillChargeCtrl;
			if (skillChargeCtrl.MaxPower <= skillChargeCtrl.Power)
			{
				result = 0;
			}
		}
		return result;
	}

	public static bool GetSkillIsReady(ActiveSkillCtrl skill)
	{
		return GetSKillCD(skill) <= 0;
	}
}
