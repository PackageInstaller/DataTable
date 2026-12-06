using System.Collections.Generic;

public class CHEGJBILHEL : FGICJGNGFLB
{
	private HashSet<NavigableGridBase> IAJECGLFODC = new HashSet<NavigableGridBase>();

	public int PLOJGEPEHHL => IAJECGLFODC.Count;

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void BPHECINOEEH(NavigableGridBase OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null))
		{
			IAJECGLFODC.Remove(OIAPNLFMIFI);
		}
	}

	public void LDLOOKIHCMO(NavigableGridBase OIAPNLFMIFI)
	{
		if (!(OIAPNLFMIFI == null) && !AOPLGLFGGIA(OIAPNLFMIFI))
		{
			IAJECGLFODC.Add(OIAPNLFMIFI);
		}
	}

	public bool AOPLGLFGGIA(NavigableGridBase OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		return IAJECGLFODC.Contains(OIAPNLFMIFI);
	}

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public void HAPEFBNPIIL()
	{
	}

	public void GGMBBFPLMHH()
	{
		IAJECGLFODC.Clear();
	}
}
