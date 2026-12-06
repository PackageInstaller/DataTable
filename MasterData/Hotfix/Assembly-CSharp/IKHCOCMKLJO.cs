using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class IKHCOCMKLJO : PAKFDMOIIFN
{
	private bool KAGJJNEOJNH;

	public Transform GGFFAOOEBIO;

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	public HBNAENDIDKG CINJEKNFILK;

	private DNKJAAMJPIM OCKNBKOCOBI;

	private BDFHLHEJMNG FKFJGGJJNIP;

	private PBFHMIAFLMF KFLOCINDAAA;

	private OOEDOMCFFAM OKOHJMONMDH;

	private RuntimeAnimatorController EOBHELMIIEL;

	public bool HBDBPEHOLAP;

	public int JGHOMMNALCB = -1;

	public Action<GameObject> ODODIBLBEKF;

	public override bool HKIAHPPIIPP
	{
		get
		{
			if (KAGJJNEOJNH)
			{
				return DMABPAPKDIN.EFPIIBJIGCB;
			}
			return false;
		}
	}

	private void ECIGKMBKOAJ(string LJOKKHADJFE, RuntimeAnimatorController OINGEAGOEFI)
	{
		EOBHELMIIEL = OINGEAGOEFI;
		if (EOBHELMIIEL == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("未加载到人形的状态机, gunId:{0}, path:{1}.", GHOANJEJADK, LJOKKHADJFE);
		}
	}

	private void OCLFFAMLFHI()
	{
		string cLPIBAHMDDP = (string.IsNullOrEmpty(CINJEKNFILK.BGBBEOAFHIB) ? CINJEKNFILK.FPGEFLMBLHH : CINJEKNFILK.BGBBEOAFHIB);
		if (BFANDOFGJBP)
		{
			Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(CINJEKNFILK.OIHEGFCFBPG, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				OEJMNOCODHC(LJOKKHADJFE, BPNAMLNEDMJ as GameObject);
				GHJFMBBELKG();
			}, null, GGFFAOOEBIO);
			Singleton<JIHMNDGPNMF>.Instance.DCMKPKDLGNL(cLPIBAHMDDP, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				ECIGKMBKOAJ(LJOKKHADJFE, BPNAMLNEDMJ as RuntimeAnimatorController);
				GHJFMBBELKG();
			});
		}
		else
		{
			GameObject bPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(CINJEKNFILK.OIHEGFCFBPG);
			OEJMNOCODHC(LJOKKHADJFE, bPNAMLNEDMJ);
			RuntimeAnimatorController oINGEAGOEFI = Singleton<JIHMNDGPNMF>.Instance.JMMECCMHPBB(cLPIBAHMDDP);
			ECIGKMBKOAJ(LJOKKHADJFE, oINGEAGOEFI);
			GHJFMBBELKG();
		}
	}

	private void OEJMNOCODHC(string LJOKKHADJFE, GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("未加载到模型, gunId:{0}, path:{1}.", GHOANJEJADK, LJOKKHADJFE);
			GHJFMBBELKG();
			return;
		}
		base.LJOKKHADJFE = LJOKKHADJFE;
		LLJMDMEOLKJ = BPNAMLNEDMJ;
		Transform transform = LLJMDMEOLKJ.transform.Find("lgp_Chest");
		if (transform != null)
		{
			transform.name = CINJEKNFILK.BJHIGAPDGBP.ToString();
		}
		LLJMDMEOLKJ.SetActive(value: false);
		if (LLJMDMEOLKJ.GetComponent<ReplaceableModel>() != null && OKOHJMONMDH != null)
		{
			switch (OCKNBKOCOBI.FKFNMLMJDPM)
			{
			case IJBPHFMEBMH.Fight:
				OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.HOHCDIKOPPK(OKOHJMONMDH.BJHIGAPDGBP, OCKNBKOCOBI.HJAMBANEMFE));
				break;
			case IJBPHFMEBMH.Dorm:
				OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.NPLKIBKPGIP(OKOHJMONMDH.BJHIGAPDGBP, OCKNBKOCOBI.HJAMBANEMFE));
				break;
			}
		}
	}

	[CompilerGenerated]
	private void AFJBCNLLFAP(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		OEJMNOCODHC(LJOKKHADJFE, BPNAMLNEDMJ as GameObject);
		GHJFMBBELKG();
	}

	public override void BGEOHDGJPOC()
	{
		DMABPAPKDIN.HEOJINBAGIF.MODICEEOPPK(GHJFMBBELKG);
		base.BGEOHDGJPOC();
		DMABPAPKDIN.FKBEHNIDJED();
		if (EOBHELMIIEL != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(EOBHELMIIEL);
		}
		ODODIBLBEKF = null;
		HBDBPEHOLAP = true;
	}

	public override void CIAEDPEJOJI(string ADFAFGDMBLM)
	{
		if (!(LLJMDMEOLKJ == null) && !string.IsNullOrEmpty(ADFAFGDMBLM))
		{
			LLJMDMEOLKJ.GetComponent<Animator>()?.SetTrigger(ADFAFGDMBLM);
		}
	}

	public void LBCPININLDM(bool LHAKAMMMCHM = false)
	{
		if (HKIAHPPIIPP)
		{
			GunEffectSetting gunEffectSetting = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
			if (gunEffectSetting == null)
			{
				LoggerHelper.Error("BarrackModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			}
			else if (OCKNBKOCOBI == null || !OCKNBKOCOBI.PDGPAEAIEKP)
			{
				gunEffectSetting.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
			}
			else
			{
				gunEffectSetting.HDPIPHPJHBL(LHAKAMMMCHM, OCKNBKOCOBI.IKFEJIEOGIP);
			}
		}
	}

	public override void FJCKNDEFDKB(bool KGLHBNLBMMA)
	{
		if (LLJMDMEOLKJ != null)
		{
			LLJMDMEOLKJ.SetActive(KGLHBNLBMMA);
			LBCPININLDM(KGLHBNLBMMA);
		}
		DMABPAPKDIN.FCHGPGONDMM(KGLHBNLBMMA);
	}

	private async void GHJFMBBELKG()
	{
		KAGJJNEOJNH = LLJMDMEOLKJ != null && EOBHELMIIEL != null;
		if (!HKIAHPPIIPP)
		{
			return;
		}
		if (HBDBPEHOLAP)
		{
			BGEOHDGJPOC();
			return;
		}
		DMABPAPKDIN.BHADCGHBAEJ((CODGBPCDCNP)CINJEKNFILK.JLDINKFOIDK, LLJMDMEOLKJ);
		HCEDNEPDCEE();
		Animator component = LLJMDMEOLKJ.GetComponent<Animator>();
		if (component != null)
		{
			component.runtimeAnimatorController = EOBHELMIIEL;
		}
		JBBIPFANPKH?.Invoke(this);
		LODCustomGroup lodCustomGroup = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
		if (null != lodCustomGroup)
		{
			lodCustomGroup.MLMEEEDKBPA();
			await lodCustomGroup.OANIFNMHBIK(0, BOGLNCMNGGG: false);
			if (!HBDBPEHOLAP)
			{
				LLJMDMEOLKJ.SetActive(value: true);
				FJIKJLHJPHK();
				ODODIBLBEKF?.Invoke(LLJMDMEOLKJ);
				lodCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: true);
			}
		}
		else
		{
			FJIKJLHJPHK();
		}
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		if (CINJEKNFILK == null)
		{
			LoggerHelper.Error("missing item from [Table]: model_config tableId:" + GHOANJEJADK);
			return;
		}
		KAGJJNEOJNH = false;
		GLGDGONNDCH();
	}

	[CompilerGenerated]
	private void OKOMFOBKGOM(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		ECIGKMBKOAJ(LJOKKHADJFE, BPNAMLNEDMJ as RuntimeAnimatorController);
		GHJFMBBELKG();
	}

	public void CONPNEBKIEA(DNKJAAMJPIM DMLAAAJAFLL, int COACHGFPJNP = 0)
	{
		if (DMLAAAJAFLL != null)
		{
			OCKNBKOCOBI = DMLAAAJAFLL;
			JGHOMMNALCB = COACHGFPJNP;
			GHOANJEJADK = DMLAAAJAFLL.OMPKIALFHKL;
			DMABPAPKDIN.AJOCDGNEOAL = BFANDOFGJBP;
			if (DMLAAAJAFLL.HGMCBKNLAEM != null)
			{
				DMABPAPKDIN.IBCBOAOGLLO(DMLAAAJAFLL.HGMCBKNLAEM);
			}
			else
			{
				DMABPAPKDIN.IBCBOAOGLLO(DMLAAAJAFLL.HPHLNJKNOOL);
			}
			OKOHJMONMDH = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DMLAAAJAFLL.OKKOOLHAJIJ);
			if (OKOHJMONMDH == null)
			{
				LoggerHelper.Error($"clothesData is null! id: {DMLAAAJAFLL.OKKOOLHAJIJ}");
			}
			else
			{
				CINJEKNFILK = HOMJKCMHFCE.NMLFEMACNPN(OKOHJMONMDH.DHHOFLAJEIH);
			}
		}
	}

	public unsafe void EHOILLBDKKK(int NJJONCGCLMK)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (!float.IsFinite(/*Error near IL_0003: Stack underflow*/))
		{
			throw new ArithmeticException();
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ == 0)
		{
			if (/*Error near IL_000b: Stack underflow*/ < ~/*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(short*)(nint)/*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: Unknown opcode: 0xC0*/;
		}
		if (/*Error near IL_001d: Stack underflow*/ < /*Error near IL_0019: ldloca 63 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error near IL_001e: Unknown opcode: 0xCC*/;
	}

	private void HCEDNEPDCEE()
	{
		if (null != LLJMDMEOLKJ && null != MJKGBIBNEHC)
		{
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, MJKGBIBNEHC.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public IKHCOCMKLJO()
	{
		DMABPAPKDIN.HEOJINBAGIF.BKLNOBHICGJ(GHJFMBBELKG);
	}

	public bool PKDGCLHIGJO(DNKJAAMJPIM DMLAAAJAFLL)
	{
		if (OCKNBKOCOBI != null)
		{
			return OCKNBKOCOBI.PKDGCLHIGJO(DMLAAAJAFLL);
		}
		return false;
	}

	private void GLGDGONNDCH()
	{
		OCLFFAMLFHI();
		DMABPAPKDIN.MJPFBJJGMND();
	}
}
