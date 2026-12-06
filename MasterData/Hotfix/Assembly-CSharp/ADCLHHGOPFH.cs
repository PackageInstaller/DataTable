using System;

public sealed class ADCLHHGOPFH : BHGOCOHMJGN
{
	public PKCCHEMPLAH NLCEOGLCJCH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public Type MHKMKLNCGBB => typeof(GLPOFEKIJNM);

	public CHIGEONHIOF MEEDAPJEEJI => CHIGEONHIOF.WorldEffect;

	internal static bool MCHDDPABJFP(uint OKIEOHGDNME)
	{
		if (OKIEOHGDNME == 0)
		{
			return false;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(OKIEOHGDNME, ignoreEmpty: true);
		if (dataById != null)
		{
			return dataById.PAPJDGEPNMB == 319;
		}
		return false;
	}

	public bool PFMOKNBCNKK(PJAOEEIIFAL FAMFIJKJMEL, out IFIOBOEODDF DGGEGKHBNIL)
	{
		DGGEGKHBNIL = default;
		if (!(FAMFIJKJMEL.BJMDHBMDEPI is GLPOFEKIJNM gLPOFEKIJNM) || !DPDOMOFBFAB(gLPOFEKIJNM))
		{
			return false;
		}
		PJOIKHJECGH pJOIKHJECGH = new PJOIKHJECGH();
		pJOIKHJECGH.JEKAPBCHDAD(new LOIBLPJHDGK(gLPOFEKIJNM));
		pJOIKHJECGH.KNGEEAGMJOE = gLPOFEKIJNM.KNGEEAGMJOE;
		DGGEGKHBNIL = new IFIOBOEODDF(gLPOFEKIJNM.KKGEHCPMFDC, pJOIKHJECGH, MEEDAPJEEJI);
		return true;
	}

	public ADCLHHGOPFH()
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

	public bool DPDOMOFBFAB(MGBKGPIMDIC OIPNMIIEPGM)
	{
		GLPOFEKIJNM gLPOFEKIJNM = OIPNMIIEPGM as GLPOFEKIJNM;
		if (gLPOFEKIJNM?.KKGEHCPMFDC == null || gLPOFEKIJNM.MGMLFPBAKDG == null || gLPOFEKIJNM.MGMLFPBAKDG.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < gLPOFEKIJNM.MGMLFPBAKDG.Count; i++)
		{
			if (MCHDDPABJFP(gLPOFEKIJNM.MGMLFPBAKDG.get_Item(i)))
			{
				return true;
			}
		}
		return false;
	}
}
