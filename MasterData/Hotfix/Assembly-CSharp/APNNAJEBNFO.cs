using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;

public class APNNAJEBNFO : PAKFDMOIIFN
{
	private bool KAGJJNEOJNH;

	public Transform GGFFAOOEBIO;

	private HIABMGLFBIG DMABPAPKDIN = new HIABMGLFBIG();

	public HBNAENDIDKG CINJEKNFILK;

	private EOICOPLMKAL EPKCNLCKBAA;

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

	private void HCEDNEPDCEE()
	{
		if (null != LLJMDMEOLKJ && null != MJKGBIBNEHC)
		{
			OCPKOJOMJJE.IBHLNCGFODE(LLJMDMEOLKJ, MJKGBIBNEHC.gameObject.layer, DEGIKJNDPNE: true);
		}
	}

	public APNNAJEBNFO()
	{
		DMABPAPKDIN.HEOJINBAGIF.BKLNOBHICGJ(GHJFMBBELKG);
	}

	public void LBCPININLDM(bool LHAKAMMMCHM = false)
	{
		if (!HKIAHPPIIPP)
		{
			return;
		}
		GunEffectSetting gunEffectSetting = LLJMDMEOLKJ.GGIKAPJFCNL<GunEffectSetting>();
		if (gunEffectSetting == null)
		{
			LoggerHelper.Error("BarrackModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
			return;
		}
		EOICOPLMKAL ePKCNLCKBAA = EPKCNLCKBAA;
		if (ePKCNLCKBAA == null || ePKCNLCKBAA.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
		{
			gunEffectSetting.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
		}
		else
		{
			gunEffectSetting.HDPIPHPJHBL(LHAKAMMMCHM, EPKCNLCKBAA?.OCKHIGMCDLE ?? 0);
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
			Singleton<JIHMNDGPNMF>.Instance.JHDHJBEFLBG(cLPIBAHMDDP, (string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
			{
				ECIGKMBKOAJ(LJOKKHADJFE, BPNAMLNEDMJ as RuntimeAnimatorController);
				GHJFMBBELKG();
			});
		}
		else
		{
			GameObject bPNAMLNEDMJ = Singleton<JIHMNDGPNMF>.Instance.LLLONIEJFCK(CINJEKNFILK.OIHEGFCFBPG);
			OEJMNOCODHC(LJOKKHADJFE, bPNAMLNEDMJ);
			RuntimeAnimatorController oINGEAGOEFI = Singleton<JIHMNDGPNMF>.Instance.IFCJHMEBKND(cLPIBAHMDDP);
			ECIGKMBKOAJ(LJOKKHADJFE, oINGEAGOEFI);
			GHJFMBBELKG();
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

	[CompilerGenerated]
	private void DBNMNFLHAEH(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		OEJMNOCODHC(LJOKKHADJFE, BPNAMLNEDMJ as GameObject);
		GHJFMBBELKG();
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

	public void LIFPHPNPADC(EOICOPLMKAL HFFBNOLPGEK, int COACHGFPJNP = 0)
	{
		JGHOMMNALCB = COACHGFPJNP;
		uint gHOANJEJADK = (uint)HFFBNOLPGEK.ABJMLBBDLJF;
		uint eICKOKPLAJM = HFFBNOLPGEK.GOOJKACKHMK?.CMJCEJMNODO ?? HFFBNOLPGEK.GOPBIHCCKAD.FBCJAAKEGHB;
		GHOANJEJADK = gHOANJEJADK;
		EPKCNLCKBAA = HFFBNOLPGEK;
		DMABPAPKDIN.AJOCDGNEOAL = BFANDOFGJBP;
		DMABPAPKDIN.IBCBOAOGLLO(eICKOKPLAJM, EPKCNLCKBAA.GOOJKACKHMK);
		OKOHJMONMDH = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(EPKCNLCKBAA.BOHJCMEPBHO);
		if (OKOHJMONMDH == null)
		{
			LoggerHelper.Error($"clothesData is null! id: {EPKCNLCKBAA.BOHJCMEPBHO}");
		}
		else
		{
			CINJEKNFILK = HOMJKCMHFCE.NMLFEMACNPN(OKOHJMONMDH.DHHOFLAJEIH);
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
		if (!(LLJMDMEOLKJ.GetComponent<ReplaceableModel>() != null) || OKOHJMONMDH == null)
		{
			return;
		}
		if (!EPKCNLCKBAA.BDFCKFKNCJN)
		{
			OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.HOHCDIKOPPK(OKOHJMONMDH?.BJHIGAPDGBP ?? 0, EPKCNLCKBAA.DHANAGEHHOM.HJAMBANEMFE));
			return;
		}
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(EPKCNLCKBAA.IHCHOJFOAAJ);
		if (dataById.NFNNCOGKONI != 0 && dataById.KNBBDFBGIMH != null && dataById.KNBBDFBGIMH.Count > 0)
		{
			OCPKOJOMJJE.AABFLHBICFC(LLJMDMEOLKJ, 0, DPAAPGDMIKK.NPLKIBKPGIP(OKOHJMONMDH?.BJHIGAPDGBP ?? 0, dataById.KNBBDFBGIMH.HFIOGCOCBPK(OKOHJMONMDH?.BJHIGAPDGBP ?? 0)));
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
				ODODIBLBEKF?.Invoke(LLJMDMEOLKJ);
				lodCustomGroup.FOILKELLMPC(0, EEHMCOEDBDI: true);
			}
		}
	}

	[CompilerGenerated]
	private void GMOKJHBCAEC(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		ECIGKMBKOAJ(LJOKKHADJFE, BPNAMLNEDMJ as RuntimeAnimatorController);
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

	private void GLGDGONNDCH()
	{
		OCLFFAMLFHI();
		DMABPAPKDIN.MJPFBJJGMND();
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
}
