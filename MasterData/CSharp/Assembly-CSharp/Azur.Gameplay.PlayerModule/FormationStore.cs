using System.Collections.Generic;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class FormationStore : PlayerBaseData
{
	public Dictionary<uint, FormationGroup> formationGroupDic = new Dictionary<uint, FormationGroup>();

	public override void Initialize()
	{
	}

	public override void Clear()
	{
		formationGroupDic.Clear();
	}

	public void SyncFormationGroupData(List<GroupManager> data)
	{
		foreach (GroupManager datum in data)
		{
			uint type = datum.type;
			if (!formationGroupDic.ContainsKey(type))
			{
				formationGroupDic.Add(type, new FormationGroup());
			}
			formationGroupDic.get_Item(type).Populate(datum);
		}
	}

	public FormationGroup GetFormationGroup(uint formationType)
	{
		formationGroupDic.TryGetValue(formationType, out var value);
		return value;
	}
}
