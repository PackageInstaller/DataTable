using System.Collections.Generic;
using System.Text;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DJIJCIIIKAJ : FAEPJHPADLC
{
	private const string AGLNAIDCMHM = "<color=#FF5E41>{0}</color>/{1}";

	private List<MJHJCPICCOD> FPJCMIPHMCC = new List<MJHJCPICCOD>();

	private List<AHBEHIDLBBG> OAGKFACJKAO = new List<AHBEHIDLBBG>();

	private StringBuilder MKBCPAMGEJG = new StringBuilder();

	private Animator EOBHELMIIEL;

	private int LHIODEKMKLG = Animator.StringToHash("Switch");

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text AMFPGGLMNAH;

	private GFButton NDHJMEADGPD;

	private GFButton NMLPJKFKOEG;

	private ScrollListChild NLNPNADJHPB;

	private ScrollListChild FAALMOIFKAC;

	private RectTransform GPINMPMAGHD;

	private RectTransform OHCDKHGNNFM;

	private RectTransform BIADDINIJDP;

	private SmoothMask FDFENBKFLKN;

	private RectTransform BBFCDCALDGI;

	private RectTransform DNBENIJCFAG;

	private RectTransform JJGICLFADDA;

	private RectTransform NFKIDPLLFGA;

	private RectTransform FOCFJHAFIMD;

	private RectTransform POLPBHOCHID;

	private Image GBPKIOJKBPO;

	private Image EFEGNMHMMLE;

	private RectTransform BJDKKBHOBPJ;

	public void MHEEICBDOEE()
	{
	}

	private void MNCDGGGKNPH(bool BIEDCEFJHGO = false)
	{
		CILOMMIAMEI cILOMMIAMEI = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF(IMGJCKONECM.IPIEGKJHOLK);
		if (cILOMMIAMEI == null)
		{
			return;
		}
		DCLHIBHKHKB.text = cILOMMIAMEI.LBAHFFPMGPP.EFBNCCHMFCE;
		int num = Singleton<LMAIIFAKIDH>.Instance.DALEDAADLBE();
		_ = cILOMMIAMEI.CFPDINLKEEA;
		bool flag = IDGJGFOCDPD((int)cILOMMIAMEI.HBAJGBJBAAD);
		bool flag2 = cILOMMIAMEI.HBAJGBJBAAD == 1;
		BBFCDCALDGI.KJKHOEOBEPE(!flag2);
		DNBENIJCFAG.KJKHOEOBEPE(!flag);
		int jJDBINEHHEK = Singleton<LMAIIFAKIDH>.Instance.GBEDBMJKOOI();
		CILOMMIAMEI cILOMMIAMEI2 = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF((int)(cILOMMIAMEI.HBAJGBJBAAD + 1));
		if (flag)
		{
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			OHCDKHGNNFM.KJKHOEOBEPE(IDGJGFOCDPD(jJDBINEHHEK));
			BIADDINIJDP.KJKHOEOBEPE(!IDGJGFOCDPD(jJDBINEHHEK));
		}
		else
		{
			BJDKKBHOBPJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			OHCDKHGNNFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			BIADDINIJDP.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (num <= cILOMMIAMEI.OOPCDMFNNIE)
			{
				AMFPGGLMNAH.text = $"<color=#FF5E41>{0}</color>/{cILOMMIAMEI2.OOPCDMFNNIE - cILOMMIAMEI.OOPCDMFNNIE}";
				FDFENBKFLKN.FillAmount = 0f;
			}
			else
			{
				if (num > cILOMMIAMEI2.OOPCDMFNNIE)
				{
					AMFPGGLMNAH.text = $"<color=#FF5E41>{cILOMMIAMEI2.OOPCDMFNNIE - cILOMMIAMEI.OOPCDMFNNIE}</color>/{cILOMMIAMEI2.OOPCDMFNNIE - cILOMMIAMEI.OOPCDMFNNIE}";
				}
				else
				{
					AMFPGGLMNAH.text = $"<color=#FF5E41>{num - cILOMMIAMEI.OOPCDMFNNIE}</color>/{cILOMMIAMEI2.OOPCDMFNNIE - cILOMMIAMEI.OOPCDMFNNIE}";
				}
				FDFENBKFLKN.FillAmount = 1f * (float)(num - cILOMMIAMEI.OOPCDMFNNIE) / (float)(cILOMMIAMEI2.OOPCDMFNNIE - cILOMMIAMEI.OOPCDMFNNIE);
			}
		}
		bool flag3 = cILOMMIAMEI.OHDGDCALNGB.OMLJOLDNBOE.Count > 0;
		bool flag4 = cILOMMIAMEI.LKOBCJJMNGH.Count > 0;
		bool flag5 = (!flag3 && !flag4) | flag2;
		NFKIDPLLFGA.KJKHOEOBEPE(flag5);
		JJGICLFADDA.KJKHOEOBEPE(!flag5);
		if (!flag5)
		{
			if (flag3)
			{
				FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: true);
				AGJCBFONBLP();
			}
			else
			{
				FOCFJHAFIMD.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			if (flag4)
			{
				POLPBHOCHID.KJKHOEOBEPE(JLDANEKNAAH: true);
				IJPADHMEGMP();
			}
			else
			{
				POLPBHOCHID.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
		if (!BIEDCEFJHGO)
		{
			EOBHELMIIEL.SetTrigger(LHIODEKMKLG);
		}
		string text = "UIRes/Atlas/KittyCafe/Img_KittyCafeHandbook_LevelBadge_1";
		if (!MFOJJCADFLK.FNGCCMMKDEK(cILOMMIAMEI.HEKAPLDLAML))
		{
			text = "UIRes/Atlas/KittyCafe/" + cILOMMIAMEI.HEKAPLDLAML;
		}
		Sprite sprite = APCFNMEIDEM.CBCCOEEJCOB(text.Replace("Badge", "Bg"));
		if (sprite != null)
		{
			GBPKIOJKBPO.KJKHOEOBEPE(JLDANEKNAAH: true);
			GBPKIOJKBPO.sprite = sprite;
		}
		else
		{
			GBPKIOJKBPO.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		EFEGNMHMMLE.sprite = APCFNMEIDEM.CBCCOEEJCOB(text);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		IMGJCKONECM.IPIEGKJHOLK = -1;
	}

	private void AGJCBFONBLP()
	{
		CILOMMIAMEI cILOMMIAMEI = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF(IMGJCKONECM.IPIEGKJHOLK);
		if (cILOMMIAMEI == null)
		{
			return;
		}
		JHCFGJPMEPJ jHCFGJPMEPJ = cILOMMIAMEI.OHDGDCALNGB;
		_ = jHCFGJPMEPJ.OMLJOLDNBOE.Count;
		_ = FPJCMIPHMCC.Count;
		for (int i = FPJCMIPHMCC.Count; i < jHCFGJPMEPJ.OMLJOLDNBOE.Count; i++)
		{
			FPJCMIPHMCC.Add(new MJHJCPICCOD(FAALMOIFKAC.JBJILGPFMHJ()));
		}
		for (int j = 0; j < FPJCMIPHMCC.Count; j++)
		{
			if (j < jHCFGJPMEPJ.OMLJOLDNBOE.Count)
			{
				uint num = jHCFGJPMEPJ.OMLJOLDNBOE[j];
				uint iNBEPFFJIJG = jHCFGJPMEPJ.DNKINNAGKKE[j];
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				FPJCMIPHMCC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: true);
				FPJCMIPHMCC.get_Item(j).AGBIEHDPONB(dataById, (int)iNBEPFFJIJG, 0L, NNDHIEINDCA: false, DFCNLEAMKFG: false, null, null, LOJFBLFMMMJ: false, GLHLJCMAEEH: false, EKLEMOKFHNL: true, 0L);
				FPJCMIPHMCC.get_Item(j).OEHACFHOMIH(Singleton<LMAIIFAKIDH>.Instance.DALEDAADLBE() >= cILOMMIAMEI.CFPDINLKEEA);
			}
			else
			{
				FPJCMIPHMCC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
		}
	}

	private int DFHDJGCEFMK()
	{
		return Singleton<LMAIIFAKIDH>.Instance.GBEDBMJKOOI();
	}

	private bool IDGJGFOCDPD(int JJDBINEHHEK)
	{
		CILOMMIAMEI cILOMMIAMEI = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF(JJDBINEHHEK + 1);
		if (Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF(JJDBINEHHEK) != null && cILOMMIAMEI == null)
		{
			return true;
		}
		return false;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		NDHJMEADGPD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Left");
		NMLPJKFKOEG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Right");
		NLNPNADJHPB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_UnlockList");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GPINMPMAGHD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Barista");
		OHCDKHGNNFM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpMax");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		FDFENBKFLKN = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Bar");
		BBFCDCALDGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLeft");
		DNBENIJCFAG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnRight");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		FOCFJHAFIMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpReward");
		POLPBHOCHID = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpUnlock");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		EFEGNMHMMLE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Logo");
		BJDKKBHOBPJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpProgress");
	}

	private void LGJNIDGAKIG(int BCKJAFJBHIA)
	{
		if (Singleton<LMAIIFAKIDH>.Instance.IJFPOMCBEHE(BCKJAFJBHIA) && BCKJAFJBHIA != IMGJCKONECM.IPIEGKJHOLK)
		{
			IMGJCKONECM.IPIEGKJHOLK = BCKJAFJBHIA;
			MNCDGGGKNPH();
		}
	}

	public DJIJCIIIKAJ(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		EOBHELMIIEL = IIOABMACGMK.GetComponent<Animator>();
		BAPLPIKFMKH();
	}

	private void DAHOMMONDGD(GameObject ILBHDFODPJI)
	{
		LGJNIDGAKIG(IMGJCKONECM.IPIEGKJHOLK - 1);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = null;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void IJPADHMEGMP()
	{
		CILOMMIAMEI cILOMMIAMEI = Singleton<LMAIIFAKIDH>.Instance.FJKHBIBHLJF(IMGJCKONECM.IPIEGKJHOLK);
		if (cILOMMIAMEI == null)
		{
			return;
		}
		RepeatedField<uint> repeatedField = cILOMMIAMEI.ODOOGKNMLHD;
		if (repeatedField.Count > 0)
		{
			HashSet<uint> hashSet = Singleton<LMAIIFAKIDH>.Instance.JNHBOAHEPIE(IMGJCKONECM.IPIEGKJHOLK - 1);
			HashSet<uint> hashSet2 = Singleton<LMAIIFAKIDH>.Instance.JNHBOAHEPIE(IMGJCKONECM.IPIEGKJHOLK);
			if (OAGKFACJKAO.Count < 2)
			{
				OAGKFACJKAO.Add(new AHBEHIDLBBG(NLNPNADJHPB.JBJILGPFMHJ()));
				OAGKFACJKAO.Add(new AHBEHIDLBBG(NLNPNADJHPB.JBJILGPFMHJ()));
			}
			if (hashSet2.Count - hashSet.Count > 0)
			{
				OAGKFACJKAO.get_Item(0).AGHHMENBCAK(IDJOLHPECMD: true);
				MKBCPAMGEJG.Clear();
				int num = 0;
				foreach (uint item in hashSet2)
				{
					MKBCPAMGEJG.Append("<color=#d67849>");
					if (!hashSet.Contains(item))
					{
						JEDEKMJOHBA dataById = LKPKEOCIFAI.DIBEPFNKOJI.GetDataById(item);
						if (num > 0)
						{
							MKBCPAMGEJG.Append("、");
						}
						MKBCPAMGEJG.Append(dataById.GOHECCOMGAD.EFBNCCHMFCE);
						num++;
					}
					MKBCPAMGEJG.Append("</color>");
				}
				string cKDEHPPKOEB = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275112), MKBCPAMGEJG.ToString());
				OAGKFACJKAO.get_Item(0).PKBKGFGNFBL(cKDEHPPKOEB, Singleton<LMAIIFAKIDH>.Instance.DALEDAADLBE() >= cILOMMIAMEI.CFPDINLKEEA);
			}
			else
			{
				OAGKFACJKAO.get_Item(0).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			MKBCPAMGEJG.Clear();
			if (repeatedField.Count > 0)
			{
				OAGKFACJKAO.get_Item(1).PKBKGFGNFBL(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(275113), $"<color=#d67849>{repeatedField.Count}</color>"), Singleton<LMAIIFAKIDH>.Instance.DALEDAADLBE() >= cILOMMIAMEI.CFPDINLKEEA);
				OAGKFACJKAO.get_Item(1).AGHHMENBCAK(IDJOLHPECMD: true);
			}
			else
			{
				OAGKFACJKAO.get_Item(1).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		else
		{
			OAGKFACJKAO.get_Item(0).AGHHMENBCAK(IDJOLHPECMD: false);
			OAGKFACJKAO.get_Item(1).AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(NMLPJKFKOEG).onClick = KPMHAFBJMKL;
		MHCKECCEIAH.DCCGIKDBLPO(NDHJMEADGPD).onClick = DAHOMMONDGD;
	}

	private void KPMHAFBJMKL(GameObject ILBHDFODPJI)
	{
		LGJNIDGAKIG(IMGJCKONECM.IPIEGKJHOLK + 1);
	}

	protected override void OHFINPJHGHO()
	{
		base.OHFINPJHGHO();
		if (IMGJCKONECM.IPIEGKJHOLK == -1)
		{
			IMGJCKONECM.IPIEGKJHOLK = DFHDJGCEFMK();
		}
		MNCDGGGKNPH(BIEDCEFJHGO: true);
	}
}
