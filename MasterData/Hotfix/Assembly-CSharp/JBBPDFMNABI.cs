using System.Runtime.CompilerServices;
using Live2D.Cubism.Rendering;
using Live2D.Cubism.Rendering.Masking;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class JBBPDFMNABI
{
	[CompilerGenerated]
	private static PLPDBHPGCGE HMBFDDBFHNH__BackingField;

	[CompilerGenerated]
	private HAMGIGFGFCN[] FKHDLNIHGPG__BackingField;

	[CompilerGenerated]
	private CubismRenderer[] PPLNLCJHDPC__BackingField;

	[CompilerGenerated]
	private CubismMaskTexture DEAEDEHHKEF__BackingField;

	[CompilerGenerated]
	private CBKOCBNOIIN ELADGMPLEKJ__BackingField;

	[CompilerGenerated]
	private GDBFHOCGFDP JOAHKLJCLHN__BackingField;

	private static PLPDBHPGCGE ADBOCJGANED
	{
		[CompilerGenerated]
		get
		{
			return HMBFDDBFHNH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HMBFDDBFHNH__BackingField = value;
		}
	}

	private HAMGIGFGFCN[] GOIOPMDHAJD
	{
		[CompilerGenerated]
		get
		{
			return FKHDLNIHGPG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			FKHDLNIHGPG__BackingField = value;
		}
	}

	public CubismRenderer[] BOBMLGGPGJG
	{
		[CompilerGenerated]
		get
		{
			return PPLNLCJHDPC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			PPLNLCJHDPC__BackingField = value;
		}
	}

	private CubismMaskTexture KIGFKKONIBP
	{
		[CompilerGenerated]
		get
		{
			return DEAEDEHHKEF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DEAEDEHHKEF__BackingField = value;
		}
	}

	private CBKOCBNOIIN BEFHKNCDBJO
	{
		[CompilerGenerated]
		get
		{
			return ELADGMPLEKJ__BackingField;
		}
		[CompilerGenerated]
		set
		{
			ELADGMPLEKJ__BackingField = value;
		}
	}

	private GDBFHOCGFDP MFELDHAGPGH
	{
		[CompilerGenerated]
		get
		{
			return JOAHKLJCLHN__BackingField;
		}
		[CompilerGenerated]
		set
		{
			JOAHKLJCLHN__BackingField = value;
		}
	}

	public JBBPDFMNABI ECJJLNGFKAL(CBKOCBNOIIN IMBDBDFDNLH)
	{
		BEFHKNCDBJO = IMBDBDFDNLH;
		return this;
	}

	public JBBPDFMNABI MHPFMFKFPIC(CubismRenderer[] IMBDBDFDNLH)
	{
		BOBMLGGPGJG = IMBDBDFDNLH;
		return this;
	}

	private void OEMCPJPKBMN()
	{
		Bounds bounds = GOIOPMDHAJD.FBEPBOAODPF();
		float num = ((bounds.size.x > bounds.size.y) ? bounds.size.x : bounds.size.y);
		MFELDHAGPGH = new GDBFHOCGFDP
		{
			ADFJIOPPCGK = bounds.center,
			OJCMHBFMPAM = 1f / num
		};
	}

	public JBBPDFMNABI IDKJKCOJCHG(CubismMaskTexture IMBDBDFDNLH)
	{
		KIGFKKONIBP = IMBDBDFDNLH;
		return this;
	}

	public JBBPDFMNABI PICAHDPAOGD(HAMGIGFGFCN[] IMBDBDFDNLH)
	{
		GOIOPMDHAJD = IMBDBDFDNLH;
		return this;
	}

	public void KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		OEMCPJPKBMN();
		for (int i = 0; i < GOIOPMDHAJD.Length; i++)
		{
			GOIOPMDHAJD[i].ECJJLNGFKAL(BEFHKNCDBJO).OIKDFAGJAFA(MFELDHAGPGH).KNBGDEAFGPH(EJAPKFKLGAL);
		}
	}

	public JBBPDFMNABI()
	{
		if (ADBOCJGANED == null)
		{
			ADBOCJGANED = new PLPDBHPGCGE();
		}
	}

	internal void Update()
	{
		OEMCPJPKBMN();
		for (int i = 0; i < GOIOPMDHAJD.Length; i++)
		{
			GOIOPMDHAJD[i].OIKDFAGJAFA(MFELDHAGPGH);
		}
		PLPDBHPGCGE pLPDBHPGCGE = ADBOCJGANED;
		pLPDBHPGCGE.IOLKFCPJKBE = KIGFKKONIBP;
		pLPDBHPGCGE.ABNEJIKFFJB = BEFHKNCDBJO;
		pLPDBHPGCGE.EEICGDNBCHC = MFELDHAGPGH;
		for (int j = 0; j < BOBMLGGPGJG.Length; j++)
		{
			BOBMLGGPGJG[j].FPIKEKIJMDM(pLPDBHPGCGE);
		}
	}
}
