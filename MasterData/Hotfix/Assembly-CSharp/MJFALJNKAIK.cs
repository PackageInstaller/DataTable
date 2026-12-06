using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class MJFALJNKAIK : LBLOGPKEDLI
{
	[CompilerGenerated]
	private sealed class OLFDBJOBBHC
	{
		public Action successCallback;

		public OLFDBJOBBHC()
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

		internal void OGDDPPKHDHH(int ret)
		{
			if (ret != -1000001)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903458));
			}
			else
			{
				successCallback?.Invoke();
			}
		}
	}

	private GNCKIBJKNCI MDOEPDEILIN;

	private int PHKLNKJGBKE;

	public override BLFLIPEJEAF MJFOKKLDAHN
	{
		get
		{
			if ((int)/*Error near IL_0002: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override void GEBLNEFJAEG(int DCNCKLOKFJM, KEPKGPJDHAP LIGNEHLDCCF)
	{
	}

	public MJFALJNKAIK(BDMBBEEBBJP CLIKMHMGOEF)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 53;
		/*Error near IL_0004: Unknown opcode: 0xEC*/;
	}

	protected override void PBNECOCHBGP(JGPJCNIDCEF JCHFKGHKDAF)
	{
		MDOEPDEILIN = GNCKIBJKNCI.MBJEKCKOAJM(JCHFKGHKDAF);
	}

	public void OLDAEMHPPJM(uint GLMHFKJLMDP, int HOHLCFJLBCE, Action EMOKKBAOCPE = null)
	{
		OLFDBJOBBHC CS_0024_003C_003E8__locals2 = new OLFDBJOBBHC();
		CS_0024_003C_003E8__locals2.successCallback = EMOKKBAOCPE;
		if (PHKLNKJGBKE >= MDOEPDEILIN.MIHBFNAANKJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903604));
			return;
		}
		JCFBEKBMEJI.MJPCBDEJIBN.JLPFLCGMNIG(MAOHHLJACDI.EJNJEKKMDMC, GLMHFKJLMDP, (MAJJKGOBIAC.LCJGKPGCDHA.LBAFIBJLMND.LOCBGPBFGFG.JAGGJCCHBPF)HOHLCFJLBCE, (int ret) =>
		{
			if (ret != -1000001)
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903458));
			}
			else
			{
				CS_0024_003C_003E8__locals2.successCallback?.Invoke();
			}
		});
	}

	public override void GGHJDMHBNOE()
	{
	}

	public override void FKLDFEAANNH(uint INBEPFFJIJG)
	{
		PHKLNKJGBKE = (int)INBEPFFJIJG;
		Singleton<MessageSystemEx>.Instance.SendMessage(1000024u, null);
	}

	public override void ABBBNCGFAON()
	{
		if (PHKLNKJGBKE >= MDOEPDEILIN.MIHBFNAANKJ)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(903604));
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(889, this);
		}
	}

	public float FIGBPKLJPGL()
	{
		return MDOEPDEILIN.JPDOPGOLENP();
	}

	public int EPKFFINAHGH()
	{
		return (int)MDOEPDEILIN.AIHBPPJJGDA;
	}

	public int EPAKGNHNFHH()
	{
		return (int)MDOEPDEILIN.EPAKGNHNFHH();
	}

	public float FNGPMBLKDLK()
	{
		return MDOEPDEILIN.JCCNLHJFJGL();
	}

	public int DGNMGPICNLF()
	{
		return MDOEPDEILIN.MIHBFNAANKJ - PHKLNKJGBKE;
	}

	public int MHACBAIEMDD()
	{
		return MDOEPDEILIN.MIHBFNAANKJ;
	}

	public int IIKKIPNLGCF()
	{
		return (int)MDOEPDEILIN.IIKKIPNLGCF();
	}
}
