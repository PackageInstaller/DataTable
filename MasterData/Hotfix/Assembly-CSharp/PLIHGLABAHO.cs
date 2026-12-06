using CommonFrameWork;
using GF2.Message;
using StaticTable;

public class PLIHGLABAHO : KKCKODPIGNM
{
	private int AHLAAJKHGCN;

	public override void FGLHFNNDOOM()
	{
		base.FGLHFNNDOOM();
		Singleton<MessageSystemEx>.Instance.SendMessage(NAOHNJFPNOP.ReconnectFailed, "", null);
		MessageBox.ShowTopMessageBox(LanguageDataManager.Instance.GetLanguageStringContent(112L), LanguageDataManager.Instance.GetLanguageStringContent(105L), null, DHKANLEIBBF, null, -100, showCancelButton: false);
	}

	protected override void BCMIACGNMLN()
	{
		base.BCMIACGNMLN();
		if (!(CKPOFGGPFPD is BMNLFLNNJEL bMNLFLNNJEL))
		{
			return;
		}
		GGIPNFAELMM[] array = DMAIBPDOCDD.BNNAOFANOEO.CEHFLNFNONE.FGHGKIBKNKH.MNOPONDEPEB;
		if (array.Length != 0)
		{
			if (array.Length <= AHLAAJKHGCN)
			{
				AHLAAJKHGCN = 0;
			}
			GGIPNFAELMM gGIPNFAELMM = array[AHLAAJKHGCN];
			bMNLFLNNJEL.FLKEPOJDCPL(JHPJFMOGIBC.DMPICIMAGNL(gGIPNFAELMM.IJFEJPCDBKJ), gGIPNFAELMM.ECMOCKMILON);
		}
	}

	public override void COMOOCECGDF()
	{
		base.COMOOCECGDF();
	}

	public PLIHGLABAHO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xA6*/;
	}

	public override void PBDCKMCGLBN()
	{
		base.PBDCKMCGLBN();
		ABMCBOLACMJ = new FGGOHMPKDHA(this);
		ABMCBOLACMJ.Start();
	}

	private void DHKANLEIBBF(object ILNNHDBMNMF)
	{
		JCKFIGDOFFE jCKFIGDOFFE = Singleton<OLOPEGPBALI>.Instance.KIBDCFHAHFG(OLOPEGPBALI.JIIHPOBAENM.Main);
		if (jCKFIGDOFFE != null && jCKFIGDOFFE.EDIPEPHAHKE())
		{
			Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP();
		}
		else
		{
			Singleton<AccountNetCmdHandler>.Instance.BPDEEIPELBJ();
		}
		COMOOCECGDF();
	}

	public override void BNMGLBOBEMG()
	{
		base.BNMGLBOBEMG();
	}

	public override void CPBHFLMNCNG()
	{
		AHLAAJKHGCN++;
		base.CPBHFLMNCNG();
	}
}
