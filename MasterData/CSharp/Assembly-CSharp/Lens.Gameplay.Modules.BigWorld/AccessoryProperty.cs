using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class AccessoryProperty : BaseProperty
{
	public List<int> skills { get; private set; }

	public AccessoryProperty()
	{
		skills = new List<int>();
	}

	public void AddSkill(int id)
	{
		skills.Add(id);
	}

	public override void OnReset()
	{
		base.OnReset();
		skills.Clear();
	}
}
