using UnityEngine;
using UnityEngine.Playables;

namespace AVG3DSystem;

public class AVG3DTimelineTransition : MonoBehaviour
{
	private PECDIOCHCKC AGDGOHALFBI;

	private void OnDestroy()
	{
		if (AGDGOHALFBI != null)
		{
			AGDGOHALFBI.NIJCKENBIHJ();
			AGDGOHALFBI = null;
		}
	}

	public void PPCBHCDODMI(PlayableDirector MEOOGGNGNGG, JJMBFFJGNJO PDNAMHGGFIJ, JJMBFFJGNJO.EPCHOPLBEOB BLBAOLKJKLI, float MKLGCENPBKL, bool NGLAEIKDHJO, bool MLEGFKBKHFC)
	{
		AGDGOHALFBI = new PECDIOCHCKC(MEOOGGNGNGG, PDNAMHGGFIJ, MKLGCENPBKL, BLBAOLKJKLI, NGLAEIKDHJO, MLEGFKBKHFC);
	}

	public AVG3DTimelineTransition()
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

	public void BDFHPABDAFO()
	{
		if (AGDGOHALFBI != null)
		{
			AGDGOHALFBI.NIJCKENBIHJ();
		}
	}

	private void Update()
	{
		if (AGDGOHALFBI != null && AGDGOHALFBI.Update())
		{
			AGDGOHALFBI = null;
		}
	}
}
