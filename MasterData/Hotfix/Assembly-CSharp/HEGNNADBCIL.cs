using System.Collections.Generic;
using UnityEngine;

public class HEGNNADBCIL
{
	public class BHEMDBIJEMO
	{
		public Material GBHHJDCNCLH;

		public Material[] BENLCAGKOJI;

		public Material BFJFHIPEICK(int JFDBEBMJNEE)
		{
			if (JFDBEBMJNEE < 0)
			{
				return null;
			}
			if (BENLCAGKOJI == null || BENLCAGKOJI.Length <= JFDBEBMJNEE)
			{
				return null;
			}
			return BENLCAGKOJI[JFDBEBMJNEE];
		}

		public BHEMDBIJEMO(Material DJJEAPHOLIM, Material[] ADFOIFIKBIP)
		{
			GBHHJDCNCLH = DJJEAPHOLIM;
			BENLCAGKOJI = ADFOIFIKBIP;
		}
	}

	public enum JOKPBEDPPID
	{
		Opaque,
		Cutout,
		Fade,
		Transparent
	}

	private static readonly int OGGFPCMLIMB = Shader.PropertyToID("_MainTex");

	private static readonly int HNMINPNLJAL = Shader.PropertyToID("_BaseMap");

	public static Dictionary<Renderer, BHEMDBIJEMO> HONNABAKKIG = new Dictionary<Renderer, BHEMDBIJEMO>();

	public static Material IJHPDJCCLJE(Renderer PIKMELFJMGI)
	{
		if (HONNABAKKIG.ContainsKey(PIKMELFJMGI))
		{
			return HONNABAKKIG.get_Item(PIKMELFJMGI).GBHHJDCNCLH;
		}
		BHEMDBIJEMO bHEMDBIJEMO = new BHEMDBIJEMO(PIKMELFJMGI.material, PIKMELFJMGI.materials);
		HONNABAKKIG.Add(PIKMELFJMGI, bHEMDBIJEMO);
		return bHEMDBIJEMO.GBHHJDCNCLH;
	}

	public static void HJBJNOJCIIM(Material IEELGIJIDAL, Texture AOADCNPBNJH)
	{
		if (IEELGIJIDAL.HasProperty(OGGFPCMLIMB))
		{
			IEELGIJIDAL.SetTexture(OGGFPCMLIMB, AOADCNPBNJH);
		}
	}

	public HEGNNADBCIL()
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

	public static void NGMKKNCHECE(Material GBHHJDCNCLH, JOKPBEDPPID DELNBPDCHMC)
	{
		switch (DELNBPDCHMC)
		{
		case JOKPBEDPPID.Opaque:
			GBHHJDCNCLH.SetInt("_SrcBlend", 1);
			GBHHJDCNCLH.SetInt("_DstBlend", 0);
			GBHHJDCNCLH.SetInt("_ZWrite", 1);
			GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = -1;
			break;
		case JOKPBEDPPID.Cutout:
			GBHHJDCNCLH.SetInt("_SrcBlend", 1);
			GBHHJDCNCLH.SetInt("_DstBlend", 0);
			GBHHJDCNCLH.SetInt("_ZWrite", 1);
			GBHHJDCNCLH.EnableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 2450;
			break;
		case JOKPBEDPPID.Fade:
			GBHHJDCNCLH.SetInt("_SrcBlend", 5);
			GBHHJDCNCLH.SetInt("_DstBlend", 10);
			GBHHJDCNCLH.SetInt("_ZWrite", 0);
			GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.EnableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 3000;
			break;
		case JOKPBEDPPID.Transparent:
			GBHHJDCNCLH.SetInt("_SrcBlend", 1);
			GBHHJDCNCLH.SetInt("_DstBlend", 10);
			GBHHJDCNCLH.SetInt("_ZWrite", 0);
			GBHHJDCNCLH.DisableKeyword("_ALPHATEST_ON");
			GBHHJDCNCLH.DisableKeyword("_ALPHABLEND_ON");
			GBHHJDCNCLH.EnableKeyword("_ALPHAPREMULTIPLY_ON");
			GBHHJDCNCLH.renderQueue = 3000;
			break;
		}
	}

	public static void ENHEOMIDOEC(Material EHBNHFPIOKD, Material BHPNAHLMIHE)
	{
		if (EHBNHFPIOKD.HasProperty(HNMINPNLJAL))
		{
			BHPNAHLMIHE.SetTexture(OGGFPCMLIMB, EHBNHFPIOKD.GetTexture(HNMINPNLJAL));
		}
		else if (EHBNHFPIOKD.HasProperty(OGGFPCMLIMB))
		{
			BHPNAHLMIHE.SetTexture(OGGFPCMLIMB, EHBNHFPIOKD.GetTexture(OGGFPCMLIMB));
		}
	}

	public static Material IJHPDJCCLJE(Renderer PIKMELFJMGI, int JFDBEBMJNEE)
	{
		if (HONNABAKKIG.ContainsKey(PIKMELFJMGI))
		{
			return HONNABAKKIG.get_Item(PIKMELFJMGI).BFJFHIPEICK(JFDBEBMJNEE);
		}
		BHEMDBIJEMO bHEMDBIJEMO = new BHEMDBIJEMO(PIKMELFJMGI.material, PIKMELFJMGI.materials);
		HONNABAKKIG.Add(PIKMELFJMGI, bHEMDBIJEMO);
		return bHEMDBIJEMO.BFJFHIPEICK(JFDBEBMJNEE);
	}

	public static Texture MEKNOFNAJCD(Material IEELGIJIDAL)
	{
		if (!IEELGIJIDAL.HasProperty(OGGFPCMLIMB))
		{
			return null;
		}
		return IEELGIJIDAL.GetTexture(OGGFPCMLIMB);
	}

	public static void GDILEKIBHEH(Renderer PIKMELFJMGI)
	{
		if (!HONNABAKKIG.ContainsKey(PIKMELFJMGI))
		{
			HONNABAKKIG.Add(PIKMELFJMGI, new BHEMDBIJEMO(PIKMELFJMGI.material, PIKMELFJMGI.materials));
		}
	}

	public static void KDOIHEGFNOL(Renderer PIKMELFJMGI)
	{
		if (HONNABAKKIG.ContainsKey(PIKMELFJMGI))
		{
			Object.Destroy(PIKMELFJMGI.material);
			PIKMELFJMGI.material = null;
			HONNABAKKIG.Remove(PIKMELFJMGI);
		}
	}

	public static Material[] NIDCEEDEBIH(Renderer PIKMELFJMGI)
	{
		if (HONNABAKKIG.ContainsKey(PIKMELFJMGI))
		{
			return HONNABAKKIG.get_Item(PIKMELFJMGI).BENLCAGKOJI;
		}
		BHEMDBIJEMO bHEMDBIJEMO = new BHEMDBIJEMO(PIKMELFJMGI.material, PIKMELFJMGI.materials);
		HONNABAKKIG.Add(PIKMELFJMGI, bHEMDBIJEMO);
		return bHEMDBIJEMO.BENLCAGKOJI;
	}
}
