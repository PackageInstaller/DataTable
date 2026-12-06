using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class INCMADLFAOI : OGMFOFHFFAO
{
	private float HANPKNHMLMP;

	public bool CHBHOPHEGHL()
	{
		return HANPKNHMLMP <= 0f;
	}

	public INCMADLFAOI()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void Update()
	{
		HANPKNHMLMP -= Time.deltaTime;
	}

	public void APDEMOEDFJC(FOLIEOFGDCF HLENOEFFOKD, float LMPKNNDBFFF)
	{
		HANPKNHMLMP = LMPKNNDBFFF;
		Singleton<MessageSystemEx>.Instance.SendMessage(221032u, HLENOEFFOKD.BHHDFGNPJGE.DNDDFBCEICN, HANPKNHMLMP);
	}
}
