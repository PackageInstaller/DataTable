using UnityEngine;

namespace GF2.Battle;

public class SortOrderDynamic : MonoBehaviour
{
	private Renderer IDLCFGBIHFG;

	private int NGOCEONLDFC;

	public void MBJFFBPPGAH()
	{
		if (IDLCFGBIHFG != null)
		{
			IDLCFGBIHFG.sortingOrder = NGOCEONLDFC;
			IDLCFGBIHFG = null;
		}
	}

	public SortOrderDynamic()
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

	public void HJJHKPFEFHA(bool LBHEGJDMDEF, int CJNEODFGAGP)
	{
		if (LBHEGJDMDEF)
		{
			IDLCFGBIHFG = gameObject.GetComponent<SpriteRenderer>();
		}
		else
		{
			IDLCFGBIHFG = gameObject.GetComponent<MeshRenderer>();
		}
		if (IDLCFGBIHFG != null)
		{
			NGOCEONLDFC = IDLCFGBIHFG.sortingOrder;
			IDLCFGBIHFG.sortingOrder = CJNEODFGAGP;
		}
	}
}
