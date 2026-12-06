using UnityEngine;

public class GridSyncHelper : MonoBehaviour
{
	private ushort PNJEBJOLJPF;

	private ushort ILPHEADKOLE;

	private Transform CGALHNDBCOK;

	private Transform JMEKFDBFBDE;

	private void Start()
	{
		CGALHNDBCOK = transform;
		JMEKFDBFBDE = CGALHNDBCOK.parent;
	}

	private void LateUpdate()
	{
		Vector3 oAIDLDDMEKA = LAPHFPGPNCG.ECKIIOJOJLF(JMEKFDBFBDE.position);
		ushort num = (ushort)oAIDLDDMEKA.x;
		ushort num2 = (ushort)oAIDLDDMEKA.z;
		if (num != PNJEBJOLJPF || num2 != ILPHEADKOLE)
		{
			Vector3 position = LAPHFPGPNCG.ECODGCKNFCL(oAIDLDDMEKA);
			position.y = CGALHNDBCOK.position.y;
			CGALHNDBCOK.position = position;
		}
	}

	public GridSyncHelper()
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
}
