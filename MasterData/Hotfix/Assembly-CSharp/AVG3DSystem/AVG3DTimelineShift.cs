using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

public class AVG3DTimelineShift : MonoBehaviour
{
	private BFHNKFBCALO DHDFBKCONKE;

	public AVG3DTimelineShift()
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

	public void CMKGOACFIJG(PlayableDirector FEJNILNCPEL, PlayableDirector BHPNAHLMIHE, float MKLGCENPBKL, Dictionary<string, string> KAEMJKEILPB)
	{
		DHDFBKCONKE = new BFHNKFBCALO(FEJNILNCPEL, BHPNAHLMIHE, MKLGCENPBKL, KAEMJKEILPB);
	}

	private void Update()
	{
		if (DHDFBKCONKE != null && DHDFBKCONKE.Update())
		{
			DHDFBKCONKE = null;
		}
	}

	public void BDFHPABDAFO()
	{
		if (DHDFBKCONKE != null)
		{
			DHDFBKCONKE.NIJCKENBIHJ();
		}
	}

	private void OnDestroy()
	{
		if (DHDFBKCONKE != null)
		{
			DHDFBKCONKE.NIJCKENBIHJ();
			DHDFBKCONKE = null;
		}
	}
}
