using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public class WeaponProperty : BaseProperty
{
	public int mainWeaponId { get; private set; }

	public Dictionary<int, int> weaponList { get; private set; }

	public float fadeValue { get; private set; }

	public void SetMainWeaponId(int id)
	{
		mainWeaponId = id;
	}

	public WeaponProperty()
	{
		weaponList = new Dictionary<int, int>();
		mainWeaponId = 0;
		fadeValue = 0f;
	}

	public void AddSkill(int s, int lv)
	{
		weaponList.Add(s, lv);
	}

	public void SetFadeValue(float value)
	{
		fadeValue = value;
	}

	public override void OnReset()
	{
		base.OnReset();
		mainWeaponId = 0;
		fadeValue = 0f;
		weaponList.Clear();
	}
}
