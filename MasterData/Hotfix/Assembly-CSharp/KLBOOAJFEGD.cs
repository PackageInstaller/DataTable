using System.Runtime.CompilerServices;
using CustomLive2d;
using UnityEngine;
using UnityEngine.Rendering;

public class KLBOOAJFEGD
{
	[CompilerGenerated]
	private static JLCDDENKJKH HMBFDDBFHNH__BackingField;

	[CompilerGenerated]
	private CINEGBNCGNH[] FKHDLNIHGPG__BackingField;

	[CompilerGenerated]
	private CustomLive2dRender[] PPLNLCJHDPC__BackingField;

	[CompilerGenerated]
	private CustomLive2dMaskTexture DEAEDEHHKEF__BackingField;

	[CompilerGenerated]
	private BLGNPFKCDEM ELADGMPLEKJ__BackingField;

	[CompilerGenerated]
	private HFLHONHCIPM JOAHKLJCLHN__BackingField;

	private static JLCDDENKJKH ADBOCJGANED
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

	private CINEGBNCGNH[] GOIOPMDHAJD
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

	public CustomLive2dRender[] BOBMLGGPGJG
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

	private CustomLive2dMaskTexture KIGFKKONIBP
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

	private BLGNPFKCDEM BEFHKNCDBJO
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

	private HFLHONHCIPM MFELDHAGPGH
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

	public KLBOOAJFEGD IDKJKCOJCHG(CustomLive2dMaskTexture IMBDBDFDNLH)
	{
		KIGFKKONIBP = IMBDBDFDNLH;
		return this;
	}

	public KLBOOAJFEGD ECJJLNGFKAL(BLGNPFKCDEM IMBDBDFDNLH)
	{
		BEFHKNCDBJO = IMBDBDFDNLH;
		return this;
	}

	public KLBOOAJFEGD MHPFMFKFPIC(CustomLive2dRender[] IMBDBDFDNLH)
	{
		BOBMLGGPGJG = IMBDBDFDNLH;
		return this;
	}

	private void OEMCPJPKBMN()
	{
		Bounds bounds = GOIOPMDHAJD.FBEPBOAODPF();
		float num = ((bounds.size.x > bounds.size.y) ? bounds.size.x : bounds.size.y);
		MFELDHAGPGH = new HFLHONHCIPM
		{
			ADFJIOPPCGK = bounds.center,
			OJCMHBFMPAM = 1f / num
		};
		HFLHONHCIPM.MEKONCAOKFG(MFELDHAGPGH);
	}

	public KLBOOAJFEGD()
	{
		if (ADBOCJGANED == null)
		{
			ADBOCJGANED = new JLCDDENKJKH();
		}
	}

	public KLBOOAJFEGD PICAHDPAOGD(CINEGBNCGNH[] IMBDBDFDNLH)
	{
		GOIOPMDHAJD = IMBDBDFDNLH;
		return this;
	}

	internal void Update()
	{
		OEMCPJPKBMN();
		for (int i = 0; i < GOIOPMDHAJD.Length; i++)
		{
			GOIOPMDHAJD[i].OIKDFAGJAFA(MFELDHAGPGH);
		}
		JLCDDENKJKH jLCDDENKJKH = ADBOCJGANED;
		jLCDDENKJKH.IOLKFCPJKBE = KIGFKKONIBP;
		jLCDDENKJKH.ABNEJIKFFJB = BEFHKNCDBJO;
		jLCDDENKJKH.EEICGDNBCHC = MFELDHAGPGH;
		for (int j = 0; j < BOBMLGGPGJG.Length; j++)
		{
			BOBMLGGPGJG[j].FPIKEKIJMDM(jLCDDENKJKH);
		}
	}

	public void KNBGDEAFGPH(CommandBuffer EJAPKFKLGAL)
	{
		OEMCPJPKBMN();
		for (int i = 0; i < GOIOPMDHAJD.Length; i++)
		{
			GOIOPMDHAJD[i].ECJJLNGFKAL(BEFHKNCDBJO).OIKDFAGJAFA(MFELDHAGPGH).KNBGDEAFGPH(EJAPKFKLGAL);
		}
	}
}
