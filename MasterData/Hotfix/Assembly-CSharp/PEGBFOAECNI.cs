using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;

internal sealed class PEGBFOAECNI : IDisposable
{
	[CompilerGenerated]
	private sealed class FDNLHOICAAA
	{
		public PEGBFOAECNI _003C_003E4__this;

		public bool isRight;

		public FDNLHOICAAA()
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

		internal void BMKIHKGHJFB(HIDInputActionBinding _)
		{
			if (!_003C_003E4__this.CPACJJKDDPK && _003C_003E4__this.OGOKEDELMAE != null && _003C_003E4__this.OGOKEDELMAE.Status == MPHHOBGBBKB.Hooked && _003C_003E4__this.LAHNACLCFAO())
			{
				_003C_003E4__this.MDLBMONIJHP(isRight);
			}
		}
	}

	private readonly HIDInputBindMainPage OGOKEDELMAE;

	private readonly Action<bool> MDLBMONIJHP;

	private readonly Func<bool> LAHNACLCFAO;

	private HIDInputActionBinding KCFOJDNHHKM;

	private HIDInputActionBinding NGACCPNALIN;

	private bool CPACJJKDDPK;

	private HIDInputActionBinding EBOAOLMIOAF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, bool FMMBNIDCIAG)
	{
		FDNLHOICAAA CS_0024_003C_003E8__locals8 = new FDNLHOICAAA();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.isRight = FMMBNIDCIAG;
		HIDInputActionBinding obj = (EAHFCLCHNPL.CPHAJOBJLKL(EAHFCLCHNPL.PDGBGJBODJB.ActionBinding) as HIDInputActionBinding) ?? throw new InvalidOperationException("Cannot create player details gamepad tab binding.");
		obj.LPGHBBNLIFA(EKKHGACDHMG, OGOKEDELMAE);
		obj.DGNCKMMEILA((HIDInputActionBinding _) =>
		{
			if (!CS_0024_003C_003E8__locals8._003C_003E4__this.CPACJJKDDPK && CS_0024_003C_003E8__locals8._003C_003E4__this.OGOKEDELMAE != null && CS_0024_003C_003E8__locals8._003C_003E4__this.OGOKEDELMAE.Status == MPHHOBGBBKB.Hooked && CS_0024_003C_003E8__locals8._003C_003E4__this.LAHNACLCFAO())
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.MDLBMONIJHP(CS_0024_003C_003E8__locals8.isRight);
			}
		});
		return obj;
	}

	public PEGBFOAECNI(HIDInputBindMainPage LHKIBIICEFP, Action<bool> JACLEOOCNAJ, Func<bool> BEJNDODKIBD)
	{
		if (LHKIBIICEFP == null)
		{
			throw new ArgumentNullException("page");
		}
		OGOKEDELMAE = LHKIBIICEFP;
		MDLBMONIJHP = JACLEOOCNAJ ?? throw new ArgumentNullException("switchTab");
		LAHNACLCFAO = BEJNDODKIBD ?? throw new ArgumentNullException("canSwitchTab");
		if (!NCLIFGJMABN.KMAGMOFBKMM())
		{
			return;
		}
		OGOKEDELMAE.LPGHBBNLIFA();
		try
		{
			KCFOJDNHHKM = EBOAOLMIOAF(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LB, FMMBNIDCIAG: false);
			NGACCPNALIN = EBOAOLMIOAF(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RB, FMMBNIDCIAG: true);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(OGOKEDELMAE, KCFOJDNHHKM, NJHOOKGFIDN: true);
			Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(OGOKEDELMAE, NGACCPNALIN, NJHOOKGFIDN: true);
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	private void JIAGMIHMEPB(ref HIDInputActionBinding NFOHEPHCHGM)
	{
		if (NFOHEPHCHGM != null)
		{
			if (OGOKEDELMAE != null)
			{
				Singleton<NNIJOGMCHKA>.Instance.KFFCDGEIFJJ(OGOKEDELMAE, NFOHEPHCHGM, NJHOOKGFIDN: false);
			}
			EAHFCLCHNPL.MGBABOEPEIH(NFOHEPHCHGM);
			NFOHEPHCHGM = null;
		}
	}

	public void Dispose()
	{
		if (!CPACJJKDDPK)
		{
			CPACJJKDDPK = true;
			JIAGMIHMEPB(ref KCFOJDNHHKM);
			JIAGMIHMEPB(ref NGACCPNALIN);
		}
	}
}
