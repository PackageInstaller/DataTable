using UnityEngine;
using UnityEngine.Playables;

public class LobbyTimelineTransition : MonoBehaviour
{
	private IDHMPIIFMKF AGDGOHALFBI;

	private void OnDestroy()
	{
		if (AGDGOHALFBI != null)
		{
			AGDGOHALFBI.NIJCKENBIHJ();
			AGDGOHALFBI = null;
		}
	}

	public LobbyTimelineTransition()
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

	private void Update()
	{
		if (AGDGOHALFBI != null && AGDGOHALFBI.Update())
		{
			AGDGOHALFBI = null;
		}
	}

	public void PPCBHCDODMI(PlayableDirector MEOOGGNGNGG, PlayableDirector PDNAMHGGFIJ, float MKLGCENPBKL)
	{
		AGDGOHALFBI = new IDHMPIIFMKF(MEOOGGNGNGG, PDNAMHGGFIJ, MKLGCENPBKL, NGLAEIKDHJO: false);
	}

	public void BDFHPABDAFO()
	{
		if (AGDGOHALFBI != null)
		{
			AGDGOHALFBI.NIJCKENBIHJ();
		}
	}
}
