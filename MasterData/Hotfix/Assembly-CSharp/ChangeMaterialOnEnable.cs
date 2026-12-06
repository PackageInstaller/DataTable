using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ChangeMaterialOnEnable : MonoBehaviour
{
	private Material IEPJBNAMJDD;

	private Material LEALFJLLHML;

	[CompilerGenerated]
	private int MDDGLBLMPKP__BackingField;

	private bool DHBGLLGMPDB;

	private MeshRenderer OLOAFNINGCD;

	public int IILPPJKCLIO
	{
		[CompilerGenerated]
		get
		{
			return MDDGLBLMPKP__BackingField;
		}
		[CompilerGenerated]
		set
		{
			MDDGLBLMPKP__BackingField = value;
		}
	}

	private void Awake()
	{
		DHBGLLGMPDB = true;
	}

	private void OnDestroy()
	{
		if (IEPJBNAMJDD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(IEPJBNAMJDD);
			IEPJBNAMJDD = null;
		}
		if (OLOAFNINGCD != null)
		{
			OLOAFNINGCD.material = LEALFJLLHML;
			OLOAFNINGCD = null;
		}
		LEALFJLLHML = null;
	}

	public ChangeMaterialOnEnable()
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

	private void OnEnable()
	{
		if (DHBGLLGMPDB)
		{
			DHBGLLGMPDB = false;
			return;
		}
		if (OLOAFNINGCD == null)
		{
			OLOAFNINGCD = GetComponentInParent<MeshRenderer>();
			if (OLOAFNINGCD == null)
			{
				OLOAFNINGCD = transform.parent.parent.GetComponentInChildren<MeshRenderer>();
			}
		}
		IEPJBNAMJDD = Singleton<JIHMNDGPNMF>.Instance.BMEGCGKDHBM(IILPPJKCLIO);
		LEALFJLLHML = OLOAFNINGCD.material;
		OLOAFNINGCD.material = IEPJBNAMJDD;
	}
}
