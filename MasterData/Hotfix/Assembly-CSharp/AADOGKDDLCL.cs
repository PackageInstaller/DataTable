using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using VLB;

public static class AADOGKDDLCL
{
	public enum LOEIIGOOOLL
	{
		Additive,
		SoftAdditive,
		TraditionalTransparency,
		Count
	}

	public enum OHLKBCLJDHG
	{
		Off,
		On,
		Count
	}

	public enum LANHIKLMFJD
	{
		Off,
		On,
		Count
	}

	public enum FOALFEKIJAC
	{
		Off,
		MatrixLow,
		MatrixHigh,
		Count
	}

	public enum PENKBHMHIJO
	{
		Off,
		On,
		Count
	}

	public class BGFGOFKFCIK
	{
		public LOEIIGOOOLL KNFODOHJCOM;

		public OHLKBCLJDHG FPJEIBPMKBB;

		public LANHIKLMFJD BGOHJLAPBAP;

		public FOALFEKIJAC INAGOGFGGCE;

		public PENKBHMHIJO EGADCGPBJIB;

		public int OLGODLNOIOB => (int)((int)((int)((int)((int)KNFODOHJCOM * 2 + FPJEIBPMKBB) * 2 + BGOHJLAPBAP) * 3 + INAGOGFGGCE) * 2 + EGADCGPBJIB);

		public BGFGOFKFCIK()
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

		public void IPCEFHOMJNN(Material DJJEAPHOLIM)
		{
			DJJEAPHOLIM.EFKECMIBHKG("VLB_ALPHA_AS_BLACK", KPMGHBBCBGH[(int)KNFODOHJCOM]);
			DJJEAPHOLIM.SetInt(EDBGEEBMAHM.LHCHHPCMHEL, (int)CPPOADGNIDM[(int)KNFODOHJCOM]);
			DJJEAPHOLIM.SetInt(EDBGEEBMAHM.PFLBFJHOBPJ, (int)DHMDBDJGCGM[(int)KNFODOHJCOM]);
			DJJEAPHOLIM.EFKECMIBHKG("VLB_COLOR_GRADIENT_MATRIX_LOW", INAGOGFGGCE == FOALFEKIJAC.MatrixLow);
			DJJEAPHOLIM.EFKECMIBHKG("VLB_COLOR_GRADIENT_MATRIX_HIGH", INAGOGFGGCE == FOALFEKIJAC.MatrixHigh);
			DJJEAPHOLIM.EFKECMIBHKG("VLB_DEPTH_BLEND", BGOHJLAPBAP == LANHIKLMFJD.On);
			DJJEAPHOLIM.EFKECMIBHKG("VLB_NOISE_3D", FPJEIBPMKBB == OHLKBCLJDHG.On);
			DJJEAPHOLIM.EFKECMIBHKG("VLB_CLIPPING_PLANE", EGADCGPBJIB == PENKBHMHIJO.On);
		}
	}

	private class BPNDMJHOIJK
	{
		public Material[] BENLCAGKOJI = new Material[NKMLCFOMIME];
	}

	public static MaterialPropertyBlock EEPFNPAAHMC = new MaterialPropertyBlock();

	private static readonly BlendMode[] CPPOADGNIDM = new BlendMode[3]
	{
		BlendMode.One,
		BlendMode.OneMinusDstColor,
		BlendMode.SrcAlpha
	};

	private static readonly BlendMode[] DHMDBDJGCGM = new BlendMode[3]
	{
		BlendMode.One,
		BlendMode.One,
		BlendMode.OneMinusSrcAlpha
	};

	private static readonly bool[] KPMGHBBCBGH = new bool[3] { true, true, false };

	private static int NKMLCFOMIME = 72;

	private static Hashtable GBJKGDEKAJD = new Hashtable(1);

	public static Material EEJKCGLPFJA(uint FPFGDLHHJLN, BGFGOFKFCIK DIJAOLNLDBD)
	{
		BPNDMJHOIJK bPNDMJHOIJK = (BPNDMJHOIJK)GBJKGDEKAJD.get_Item((object)FPFGDLHHJLN);
		if (bPNDMJHOIJK == null)
		{
			bPNDMJHOIJK = new BPNDMJHOIJK();
			GBJKGDEKAJD.set_Item((object)FPFGDLHHJLN, (object)bPNDMJHOIJK);
		}
		int num = DIJAOLNLDBD.OLGODLNOIOB;
		Material material = bPNDMJHOIJK.BENLCAGKOJI[num];
		if (material == null)
		{
			material = IFKOGFOKIEC(PILNBNEEBIL: true);
			if ((bool)material)
			{
				bPNDMJHOIJK.BENLCAGKOJI[num] = material;
				DIJAOLNLDBD.IPCEFHOMJNN(material);
			}
		}
		return material;
	}

	public static Material IFKOGFOKIEC(bool PILNBNEEBIL)
	{
		Shader beamShader = Config.Instance.beamShader;
		if (!beamShader)
		{
			Debug.LogError("Invalid Beam Shader set in VLB Config");
			return null;
		}
		Material material = new Material(beamShader)
		{
			hideFlags = CMMJLJNNANI.BKNPEPNPAHK,
			renderQueue = Config.Instance.geometryRenderQueue
		};
		FDPPNMCDFEG.LDDGELEBMDC(material, PILNBNEEBIL);
		return material;
	}
}
