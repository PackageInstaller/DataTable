using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class FCEGDIDIDPG : ENDBHLPHEKC
{
	[CompilerGenerated]
	private BECIJEEFCEB IBEDIIEABII__BackingField;

	public override BECIJEEFCEB OLHHOHBGCGP
	{
		[CompilerGenerated]
		get
		{
			return IBEDIIEABII__BackingField;
		}
		[CompilerGenerated]
		set
		{
			IBEDIIEABII__BackingField = value;
		}
	}

	public unsafe FCEGDIDIDPG()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ < 7)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void IFDOLALENLD()
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC();
		if (hIKBIPGBMCJ != null)
		{
			hIKBIPGBMCJ.HEBKNOICEHN.MHPLJOKMBAP();
			GJDKIDGLNPM();
			Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnClearSelectActor, IHCHOJFOAAJ, null);
		}
	}

	private HIKBIPGBMCJ PJOPLFMLOPC()
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP();
		if (hIKBIPGBMCJ == null)
		{
			JPEAOPCAEDK.MLMGJKIELBH($"选择的Actor不存在：{IHCHOJFOAAJ}");
			return null;
		}
		return hIKBIPGBMCJ;
	}

	protected override void LDDLGCPBFMJ()
	{
		if (Singleton<EALCOLPADAD>.Instance.GHBNNLGDGMH())
		{
			HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC();
			if (hIKBIPGBMCJ != null)
			{
				uint aDGAEJOCILH = hIKBIPGBMCJ.OCGEABOCHDJ.BJHIGAPDGBP;
				Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<LKCNFFOLLLD>(aDGAEJOCILH);
				Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<AIIFFBFGNGO>(aDGAEJOCILH);
			}
		}
	}

	public override bool AKNNIFMCAHJ()
	{
		return Singleton<HAPJHGJPHMA>.Instance.PLLACMJHICP()?.HEBKNOICEHN.GENHMNKEKID() ?? false;
	}

	protected override void GJDKIDGLNPM(bool NHGJFIGOIGG = false)
	{
		if (!Singleton<EALCOLPADAD>.Instance.GHBNNLGDGMH())
		{
			return;
		}
		HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC();
		if (hIKBIPGBMCJ != null)
		{
			uint aDGAEJOCILH = hIKBIPGBMCJ.OCGEABOCHDJ.BJHIGAPDGBP;
			Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<AIIFFBFGNGO>(aDGAEJOCILH);
			if (NHGJFIGOIGG)
			{
				Singleton<KMLMIFNHHKP>.Instance.AAHAFAJOEDN<LKCNFFOLLLD>(aDGAEJOCILH);
			}
			else
			{
				Singleton<KMLMIFNHHKP>.Instance.BCFKDBAHPAI<LKCNFFOLLLD>(aDGAEJOCILH);
			}
		}
	}

	protected override void EANFJGHKCNK()
	{
	}

	public override void IBKBJFNKMKD()
	{
	}

	public override void OAIIEPEECLI()
	{
		Singleton<CKLDCNIBFAG>.Instance.OJPKJKGGLJI.NALMLFBHNBK(this);
	}

	public override void CMLNJFAEFHI()
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC();
		if (hIKBIPGBMCJ != null)
		{
			hIKBIPGBMCJ.HEBKNOICEHN.MHPLJOKMBAP();
			GJDKIDGLNPM(NHGJFIGOIGG: true);
			Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnCanSelectActor, IHCHOJFOAAJ, null);
		}
	}

	public override void MADIPFCCMIB()
	{
		HIKBIPGBMCJ hIKBIPGBMCJ = PJOPLFMLOPC();
		if (hIKBIPGBMCJ != null)
		{
			hIKBIPGBMCJ.HEBKNOICEHN.MADIPFCCMIB(KNEIEALBCIK.CJDDKPOPEKM.Selected);
			LDDLGCPBFMJ();
			Singleton<MessageSystemEx>.Instance.SendMessage(DBPIFMNAPEO.OnSelectActor, IHCHOJFOAAJ, null);
		}
	}
}
