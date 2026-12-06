using UnityEngine;

public class PlatformNodeSwitcher : MonoBehaviour
{
	[Tooltip("PC 端激活、移动端禁用的节点")]
	public GameObject[] pcActiveNodes;

	[Tooltip("移动端激活、PC 端禁用的节点")]
	public GameObject[] mobileActiveNodes;

	public PlatformNodeSwitcher()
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

	private static void FPNPPHIPMGF(GameObject[] PDDJJPFGMJO, bool ECACABAAFDJ)
	{
		if (PDDJJPFGMJO == null)
		{
			return;
		}
		foreach (GameObject gameObject in PDDJJPFGMJO)
		{
			if (gameObject != null)
			{
				gameObject.KJKHOEOBEPE(ECACABAAFDJ);
			}
		}
	}

	private void Awake()
	{
		bool flag = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;
		FPNPPHIPMGF(pcActiveNodes, flag);
		FPNPPHIPMGF(mobileActiveNodes, !flag);
	}
}
