using System.Collections.Generic;

public class CFGPNIGDMFP : FGICJGNGFLB
{
	private HashSet<HIDInputActionBinding> IAJECGLFODC = new HashSet<HIDInputActionBinding>();

	public int PLOJGEPEHHL => IAJECGLFODC.Count;

	public bool FEDNPAPIMFJ()
	{
		return true;
	}

	public HIDInputActionBinding GMINPLCJMIP()
	{
		foreach (HIDInputActionBinding item in IAJECGLFODC)
		{
			if (item.IsBind && item.AFFJPPPMDLD() && item.BindVisible && item.RootVisible)
			{
				return item;
			}
		}
		return null;
	}

	public void HAPEFBNPIIL()
	{
	}

	public EAHFCLCHNPL.PDGBGJBODJB IBAJPAAAHLK()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public void LDLOOKIHCMO(HIDInputActionBinding OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null && !AOPLGLFGGIA(OIAPNLFMIFI))
		{
			IAJECGLFODC.Add(OIAPNLFMIFI);
		}
	}

	public void GGMBBFPLMHH()
	{
		IAJECGLFODC.Clear();
	}

	public bool AOPLGLFGGIA(HIDInputActionBinding OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return false;
		}
		return IAJECGLFODC.Contains(OIAPNLFMIFI);
	}

	public void BPHECINOEEH(HIDInputActionBinding OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI != null)
		{
			IAJECGLFODC.Remove(OIAPNLFMIFI);
		}
	}
}
