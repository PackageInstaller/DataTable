using UnityEngine;

public class AudioAutoPlayer : MonoBehaviour
{
	private PBFHMIAFLMF GENKJKLOOMH;

	private bool BFHPNFMMFLN;

	public void GLBPKGAEOHB(int CFOJAGIBLJB)
	{
		GENKJKLOOMH = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(CFOJAGIBLJB);
		if (GENKJKLOOMH != null)
		{
			BFHPNFMMFLN = true;
		}
	}

	public void KNIJAEIAICJ()
	{
		if (GENKJKLOOMH != null)
		{
			CGBMGEDJEOK.NPHMIBDANLB(GENKJKLOOMH.OALBLBHCHJH);
			BFHPNFMMFLN = false;
		}
	}

	public AudioAutoPlayer()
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

	private void OnDestroy()
	{
		GENKJKLOOMH = null;
		BFHPNFMMFLN = false;
	}

	private void Update()
	{
		if (BFHPNFMMFLN && GENKJKLOOMH != null)
		{
			CGBMGEDJEOK.JFOPOFOAAHD(GENKJKLOOMH.OALBLBHCHJH);
			BFHPNFMMFLN = false;
		}
	}
}
