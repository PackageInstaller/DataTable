using System.Collections.Generic;
using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Azur.Gameplay.PlayerModule;

public class FormationGroup : IStoreData<GroupManager>
{
	public Dictionary<uint, Formation> formationDic = new Dictionary<uint, Formation>();

	public uint curFormationIndex;

	public uint formationType;

	public void Populate(GroupManager formationGroup)
	{
		foreach (Group group in formationGroup.groups)
		{
			if (!formationDic.ContainsKey(group.id))
			{
				formationDic.Add(group.id, new Formation());
			}
			formationDic.get_Item(group.id).Populate(group);
		}
		if (formationGroup.ShouldSerializeCurGroup())
		{
			curFormationIndex = formationGroup.curGroup;
		}
		if (formationGroup.ShouldSerializeType())
		{
			formationType = formationGroup.type;
		}
	}

	public Formation GetFormation(uint formationId)
	{
		formationDic.TryGetValue(formationId, out var value);
		return value;
	}

	public Formation GetCurUseFormation()
	{
		return GetFormation(curFormationIndex);
	}
}
