using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

[DisallowMultipleComponent]
public class StaticWeaponContainer : MonoBehaviour
{
	[Serializable]
	public class StaticWeaponInfo
	{
		public uint m_id;

		public List<Transform> m_weaponComponents = new List<Transform>();
	}

	public List<StaticWeaponInfo> m_weapons = new List<StaticWeaponInfo>();

	public int m_defaultValidIndex;

	public void ShowDefaultWeapon()
	{
		ShowWeapon(m_defaultValidIndex);
	}

	public void ShowWeapon(int p1)
	{
		if (p1 > m_weapons.Count)
		{
			p1 = 0;
		}
		foreach (StaticWeaponInfo weapon in m_weapons)
		{
			foreach (Transform weaponComponent in weapon.m_weaponComponents)
			{
				if (weaponComponent == null)
				{
					Debug.LogError("[WeaponGroup] " + gameObject.name + " weapon component missing");
				}
				else
				{
					weaponComponent.SetActiveSafely(p2: false);
				}
			}
		}
		StaticWeaponInfo staticWeaponInfo = null;
		foreach (StaticWeaponInfo weapon2 in m_weapons)
		{
			if (weapon2.m_id == p1)
			{
				staticWeaponInfo = weapon2;
				break;
			}
		}
		if (staticWeaponInfo == null)
		{
			Debug.LogError($"[Weapon] {gameObject.name}: 不合法的静态武器id: {p1}");
			return;
		}
		foreach (Transform weaponComponent2 in staticWeaponInfo.m_weaponComponents)
		{
			if (weaponComponent2 == null)
			{
				Debug.LogError("[WeaponGroup] " + gameObject.name + " weapon component missing");
			}
			else
			{
				weaponComponent2.SetActiveSafely(p2: true);
			}
		}
	}

	public void ShowNextValidWeapon()
	{
		int count = m_weapons.Count;
		if (count != 0)
		{
			m_defaultValidIndex = (m_defaultValidIndex + 1) % count;
			ShowWeapon(m_defaultValidIndex);
		}
	}
}
