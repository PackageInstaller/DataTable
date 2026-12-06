using System.Runtime.CompilerServices;

public sealed class KAGGMIDOMBH : OGCPIJPJHII, BOAMCAIFKJE
{
	[CompilerGenerated]
	private sealed class IDDEBKIAADC
	{
		public KAGGMIDOMBH _003C_003E4__this;

		public int token;

		public IDDEBKIAADC()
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

		internal void JDBBCAAFJLG(KAJAAOODPAK result)
		{
			_003C_003E4__this.OKPFFKACFBJ(token, result);
		}
	}

	private uint KDIKMCIFLKM;

	private int BPAPCNIAGAJ;

	private EDDBFAJMELK AGJGCDIDOIH;

	public bool FECCJGGOLLC => true;

	public bool PLBOBPNMIIK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public EDDBFAJMELK BFNMHCFDELN => AGJGCDIDOIH;

	public float NEHFDPJHGJF
	{
		get
		{
			/*Error: stloc 48 (out-of-bounds)*/;
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Read out of bounds.*/;
		}
	}

	private void OKPFFKACFBJ(int FLJLLILPOHI, KAJAAOODPAK PLDNADKNAIA)
	{
		if (FLJLLILPOHI == BPAPCNIAGAJ && AGJGCDIDOIH == EDDBFAJMELK.Showing)
		{
			if (PLDNADKNAIA.MAAHNFPPCKM == IHNJFIOKOIH.Error)
			{
				ICGIBJMKKJL.JDBICMFCDPD(string.Format("{0} cutscene cue failed id={1}", "[DarKovGuide]", PLDNADKNAIA.BBMEMCDLKCO) + " err=" + PLDNADKNAIA.HCACLDKOOCC + "(演出没播成,本步照常放行)");
				AGJGCDIDOIH = EDDBFAJMELK.Failed;
			}
			else
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
				AGJGCDIDOIH = EDDBFAJMELK.Finished;
			}
		}
	}

	public void OKLKJLAPMGP(float MDIJHOFAPFM)
	{
	}

	public KAGGMIDOMBH()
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

	public void BNMIMODLHDJ()
	{
		if (AGJGCDIDOIH == EDDBFAJMELK.Showing)
		{
			BPAPCNIAGAJ++;
			MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
			if (mADPHEKFNMM != null && mADPHEKFNMM.LMCOHIDCKJK == KDIKMCIFLKM)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
				mADPHEKFNMM.CMDIPCEEPHO(HPJBDJAJMHL.External);
			}
		}
		AGJGCDIDOIH = EDDBFAJMELK.Idle;
	}

	public bool FJCKNDEFDKB(PMIHJNFOGCN LBAGFFMFJLC, CNDEPAJMCDE FJOHFBDLKDH)
	{
		IDDEBKIAADC CS_0024_003C_003E8__locals4 = new IDDEBKIAADC();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		if (!(FJOHFBDLKDH is BEIOHIOPCBC { BBMEMCDLKCO: not 0u } bEIOHIOPCBC))
		{
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		MADPHEKFNMM mADPHEKFNMM = MADPHEKFNMM.IMEHFOJFKKB;
		if (mADPHEKFNMM == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC(string.Format("{0} cutscene cue no cutscene system id={1}", "[DarKovGuide]", bEIOHIOPCBC.BBMEMCDLKCO));
			AGJGCDIDOIH = EDDBFAJMELK.Failed;
			return false;
		}
		KDIKMCIFLKM = bEIOHIOPCBC.BBMEMCDLKCO;
		CS_0024_003C_003E8__locals4.token = ++BPAPCNIAGAJ;
		AGJGCDIDOIH = EDDBFAJMELK.Showing;
		MNEBNGBPJIN FJOHFBDLKDH2 = new MNEBNGBPJIN
		{
			BBMEMCDLKCO = KDIKMCIFLKM,
			DGFNHEKFACP = bEIOHIOPCBC.DGFNHEKFACP,
			GAOCGIAIMNH = LBAGFFMFJLC.GAOCGIAIMNH,
			IMGJCKONECM = null
		};
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Guide);
		mADPHEKFNMM.PADJHECFOCO(in FJOHFBDLKDH2, (KAJAAOODPAK result) =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.OKPFFKACFBJ(CS_0024_003C_003E8__locals4.token, result);
		});
		return true;
	}
}
