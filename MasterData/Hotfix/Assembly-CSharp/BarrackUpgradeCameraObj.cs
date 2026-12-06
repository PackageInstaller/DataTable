using UnityEngine;

public class BarrackUpgradeCameraObj : MonoBehaviour
{
	private bool EGPMNEHPPFC;

	public int[] IgnoreIndexs;

	private void OnDisable()
	{
		if (EGPMNEHPPFC)
		{
			ILNFNOGCAIG(DOPNDNCHIAB: false);
		}
	}

	private void JPNJBFACIFI(Collider FAGMGGJEEDO)
	{
		if (!(FAGMGGJEEDO.gameObject != null))
		{
			return;
		}
		_ = FAGMGGJEEDO.gameObject;
		if (!(transform.parent?.parent?.gameObject != null))
		{
			return;
		}
		string text = transform.parent?.parent?.gameObject.name;
		if (!text.Contains("_Upgrade") && !text.Contains("_Class"))
		{
			return;
		}
		WeaponSkinHideObj component = FAGMGGJEEDO.gameObject.GetComponent<WeaponSkinHideObj>();
		if (component != null)
		{
			BarrackHelper.IMGMOKJAGLF.GPNJPEPCJIE(component.gameObject, 0f);
			return;
		}
		WeaponSkinCollider component2 = FAGMGGJEEDO.gameObject.GetComponent<WeaponSkinCollider>();
		if (!(component2 != null))
		{
			return;
		}
		WeaponSkinHideObj[] componentsInChildren = transform.parent.parent.GetComponentsInChildren<WeaponSkinHideObj>(includeInactive: true);
		if (componentsInChildren.Length == 0)
		{
			return;
		}
		WeaponSkinHideObj[] array = componentsInChildren;
		foreach (WeaponSkinHideObj weaponSkinHideObj in array)
		{
			string[] hideWeaponComponents = component2.HideWeaponComponents;
			for (int j = 0; j < hideWeaponComponents.Length; j++)
			{
				if (hideWeaponComponents[j] == weaponSkinHideObj.gameObject.name)
				{
					BarrackHelper.IMGMOKJAGLF.GPNJPEPCJIE(weaponSkinHideObj.gameObject, 0f);
				}
			}
		}
	}

	private void OnTriggerEnter(Collider FAGMGGJEEDO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 0 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_000e: Stack underflow*/)[8] = (int)/*Error near IL_000c: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private void OnEnable()
	{
		if (!(transform.parent != null) || !(transform.parent.parent != null) || transform.parent.parent.GetComponentsInChildren<WeaponSkinHideObj>(includeInactive: true).Length == 0)
		{
			return;
		}
		EGPMNEHPPFC = true;
		ILNFNOGCAIG(DOPNDNCHIAB: true);
		WeaponSkinCollider[] componentsInChildren = transform.parent.parent.GetComponentsInChildren<WeaponSkinCollider>(includeInactive: true);
		foreach (WeaponSkinCollider weaponSkinCollider in componentsInChildren)
		{
			if (!PBEJNHEILLP(weaponSkinCollider.Index))
			{
				weaponSkinCollider.gameObject.SetActive(value: true);
				weaponSkinCollider.PIINFHBHEOD();
			}
		}
	}

	private void Awake()
	{
		EGPMNEHPPFC = false;
	}

	public BarrackUpgradeCameraObj()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnTriggerExit(Collider FAGMGGJEEDO)
	{
		if (!EGPMNEHPPFC || !(FAGMGGJEEDO.gameObject != null))
		{
			return;
		}
		_ = FAGMGGJEEDO.gameObject;
		if (!(transform.parent?.parent?.gameObject != null))
		{
			return;
		}
		string text = transform.parent?.parent?.gameObject.name;
		if (text.Contains("_Upgrade") || text.Contains("_Class"))
		{
			if (FAGMGGJEEDO.gameObject.GetComponent<WeaponSkinHideObj>() != null)
			{
				BarrackHelper.IMGMOKJAGLF.FJNNJPKKIOL();
			}
			if (FAGMGGJEEDO.gameObject.GetComponent<WeaponSkinCollider>() != null)
			{
				BarrackHelper.IMGMOKJAGLF.FJNNJPKKIOL();
			}
		}
	}

	public static void ILNFNOGCAIG(bool DOPNDNCHIAB)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnTriggerStay(Collider FAGMGGJEEDO)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/% /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: stloc 0 (out-of-bounds)*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((int[])/*Error near IL_000e: Stack underflow*/)[8] = (int)/*Error near IL_000c: ldloc 3 (out-of-bounds)*/;
		if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0010: Read out of bounds.*/;
	}

	private bool PBEJNHEILLP(int JGHOMMNALCB)
	{
		if (IgnoreIndexs.Length == 0)
		{
			return false;
		}
		int[] ignoreIndexs = IgnoreIndexs;
		for (int i = 0; i < ignoreIndexs.Length; i++)
		{
			if (ignoreIndexs[i] == JGHOMMNALCB)
			{
				return true;
			}
		}
		return false;
	}
}
