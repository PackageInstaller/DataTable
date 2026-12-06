using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;

public class GDGLPNBBDKG : JBLPJHGOEJL
{
	[CompilerGenerated]
	private sealed class LLEADJPGLOE
	{
		public GDGLPNBBDKG _003C_003E4__this;

		public JGPBBPNAOMA popupContent;

		public LLEADJPGLOE()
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

		internal void BAOOGMFIOBJ(CMENKALMHHI item)
		{
			_003C_003E4__this.GCAHBKIDKGJ(item as EFCONHDMOAA);
		}

		internal CMENKALMHHI NKHHEPNLJHN()
		{
			return (ILCDABFKGOF)_003C_003E4__this.IGGAGHNMANJ((CHJKJFJFAFM)popupContent);
		}
	}

	[CompilerGenerated]
	private readonly int GOKJEAGFICF__BackingField;

	public override int PMMOBDFIGNP
	{
		[CompilerGenerated]
		get
		{
			return GOKJEAGFICF__BackingField;
		}
	}

	private EJPKLONJLPF MFFBPBOHDJB => DMAIBPDOCDD.DMCHGOPBECL.HMLIFCOFDKK<EJPKLONJLPF>(HCALNIFMNNG.DzMainTips);

	public override void BOOANDLFHCI()
	{
		MFFBPBOHDJB.CPMEGFGMGON();
	}

	public GDGLPNBBDKG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(110045u, HNJOJPIDECG);
	}

	private void HNJOJPIDECG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		(MFFBPBOHDJB as EIKDJNAMNMH)?.ABDJHMBFMBN(NMBFAHLNFFF: true);
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public override void HNPGLFMMBGJ()
	{
		MFFBPBOHDJB.DJOGKCCAGML();
	}

	public override void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(110045u, HNJOJPIDECG);
	}

	public override void ABIICOBLCLM()
	{
		LLEADJPGLOE CS_0024_003C_003E8__locals6 = new LLEADJPGLOE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.popupContent = EGPNJBAGLPE.Dequeue();
		CHJKJFJFAFM cHJKJFJFAFM = (CHJKJFJFAFM)CS_0024_003C_003E8__locals6.popupContent;
		cHJKJFJFAFM.FDPIDBBFLPM = () => (ILCDABFKGOF)CS_0024_003C_003E8__locals6._003C_003E4__this.IGGAGHNMANJ((CHJKJFJFAFM)CS_0024_003C_003E8__locals6.popupContent);
		cHJKJFJFAFM.NALMLFBHNBK = (CMENKALMHHI item) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.GCAHBKIDKGJ(item as EFCONHDMOAA);
		};
		MFFBPBOHDJB.CHDOCJMFNEK(cHJKJFJFAFM);
	}
}
