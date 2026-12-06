using System.Collections.Generic;
using UnityEngine;

public class BarrackTransparentObjManager : BarrackManagerBase
{
	private List<WeaponSkinHideObj> DDAILCKINDM;

	public BarrackTransparentObjManager()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF8*/;
	}

	private void Awake()
	{
		DDAILCKINDM = new List<WeaponSkinHideObj>();
	}

	public void FJNNJPKKIOL()
	{
		if (DDAILCKINDM == null || DDAILCKINDM.Count <= 0)
		{
			return;
		}
		foreach (WeaponSkinHideObj item in DDAILCKINDM)
		{
			if (!(item != null))
			{
				continue;
			}
			SkinnedMeshRenderer component = item.GetComponent<SkinnedMeshRenderer>();
			if (component != null && !component.enabled)
			{
				component.enabled = true;
			}
			else if (component == null)
			{
				MeshRenderer component2 = item.GetComponent<MeshRenderer>();
				if (component2 != null && !component2.enabled)
				{
					component2.enabled = true;
				}
			}
		}
		DDAILCKINDM.Clear();
	}

	public void GPNJPEPCJIE(GameObject BPHHALPPCME, float NCAKKBGLALN)
	{
		WeaponSkinHideObj weaponSkinHideObj = BPHHALPPCME.GetComponent<WeaponSkinHideObj>();
		if (null == weaponSkinHideObj)
		{
			weaponSkinHideObj = BPHHALPPCME.AddComponent<WeaponSkinHideObj>();
		}
		SkinnedMeshRenderer component = weaponSkinHideObj.GetComponent<SkinnedMeshRenderer>();
		if (component != null && component.enabled)
		{
			component.enabled = false;
			DDAILCKINDM.Add(weaponSkinHideObj);
		}
		else if (component == null)
		{
			MeshRenderer component2 = weaponSkinHideObj.GetComponent<MeshRenderer>();
			if (component2 != null && component2.enabled)
			{
				component2.enabled = false;
				DDAILCKINDM.Add(weaponSkinHideObj);
			}
		}
	}
}
