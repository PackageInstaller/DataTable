using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CharInstanceInnerForceInfo
{
	public Dictionary<PropertiesId, int> TotalProperties = new Dictionary<PropertiesId, int>(EqualityComparer.m_propertiesIdComparer);

	public List<int> ActiveArcaneSkillIds = new List<int>();

	public List<int> PassiveArcaneSkillIds = new List<int>();

	public int Point;

	public CharInstanceInnerForceInfo _0024uFb()
	{
		CharInstanceInnerForceInfo charInstanceInnerForceInfo = new CharInstanceInnerForceInfo();
		foreach (KeyValuePair<PropertiesId, int> totalProperty in TotalProperties)
		{
			charInstanceInnerForceInfo.TotalProperties.Add(totalProperty.Key, totalProperty.Value);
		}
		charInstanceInnerForceInfo.ActiveArcaneSkillIds.AddRange(ActiveArcaneSkillIds);
		charInstanceInnerForceInfo.PassiveArcaneSkillIds.AddRange(PassiveArcaneSkillIds);
		charInstanceInnerForceInfo.Point = Point;
		return charInstanceInnerForceInfo;
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is CharInstanceInnerForceInfo charInstanceInnerForceInfo))
		{
			return false;
		}
		if (TotalProperties.Count != charInstanceInnerForceInfo.TotalProperties.Count)
		{
			DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals TotalProperties diff selfCount:{0} otherCount:{1}", TotalProperties.Count, charInstanceInnerForceInfo.TotalProperties.Count);
			return false;
		}
		foreach (KeyValuePair<PropertiesId, int> totalProperty in TotalProperties)
		{
			int value = 0;
			if (!charInstanceInnerForceInfo.TotalProperties.TryGetValue(totalProperty.Key, out value) || value != totalProperty.Value)
			{
				DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals TotalProperties diff id:{0} selfValue:{1} otherValue:{2}", totalProperty.Key, totalProperty.Value, value);
				return false;
			}
		}
		if (ActiveArcaneSkillIds.Count != charInstanceInnerForceInfo.ActiveArcaneSkillIds.Count)
		{
			DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals ActiveArcaneSkillIds diff selfCount:{0} otherCount:{1}", ActiveArcaneSkillIds.Count, charInstanceInnerForceInfo.ActiveArcaneSkillIds.Count);
			return false;
		}
		foreach (int activeArcaneSkillId in ActiveArcaneSkillIds)
		{
			if (!charInstanceInnerForceInfo.ActiveArcaneSkillIds.Contains(activeArcaneSkillId))
			{
				DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals ActiveArcaneSkillIds diff other not contains id:{0}", activeArcaneSkillId);
				return false;
			}
		}
		if (PassiveArcaneSkillIds.Count != charInstanceInnerForceInfo.PassiveArcaneSkillIds.Count)
		{
			DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals PassiveArcaneSkillIds diff selfCount:{0} otherCount:{1}", PassiveArcaneSkillIds.Count, charInstanceInnerForceInfo.PassiveArcaneSkillIds.Count);
			return false;
		}
		foreach (int passiveArcaneSkillId in PassiveArcaneSkillIds)
		{
			if (!charInstanceInnerForceInfo.PassiveArcaneSkillIds.Contains(passiveArcaneSkillId))
			{
				DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals PassiveArcaneSkillIds diff other not contains id:{0}", passiveArcaneSkillId);
				return false;
			}
		}
		if (Point != charInstanceInnerForceInfo.Point)
		{
			DebugUtility._0024Pdb("CharInstanceInnerForceInfo::Equals Point diff self:{0} other:{1}", Point, charInstanceInnerForceInfo.Point);
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}
}
