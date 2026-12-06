using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PKBHHGBHEAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public static GGNNICINCMJ KOPKKHABKOA;

	public static int JKIJIJEMHLO;

	public static PNNKLEKEGNE BIKEAGGNKOO;

	public static int DFOKDAMPGLB;

	public static int IEHPBGPBNPG;

	private List<string> EAHJEPJENHG = new List<string>
	{
		LKPKEOCIFAI.HJEOEEHIBHG.MHANAHDLGFJ,
		LKPKEOCIFAI.HJEOEEHIBHG.KLOALEJFBNF
	};

	private List<string> OOMPMKEGHFJ = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(394024),
		HOMJKCMHFCE.OEFJKLGKDEC(394025)
	};

	private List<uint> JANFBAJHINJ = new List<uint> { 71u, 72u };

	private BOAEPCGAHPE AFCAAJMKELO;

	private CGDAGBPAAHB GPIBMEEFAIM;

	private bool PLIGAJMFEBE;

	private int AAGAGIJLKIO;

	private List<HIGLGPBIFOF> LICMPFIKNKN = new List<HIGLGPBIFOF>();

	private bool HCAPBLDENCA;

	private List<GameObject> OMBAEGACMBB;

	private List<GBLPLBHLLMP> KDOFLFBJCHA = new List<GBLPLBHLLMP>(2) { null, null };

	private GBLPLBHLLMP DJKKAPAHGFF;

	private bool JPPMOKBJDOE;

	private bool ILMAECEKCNC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private Button HKOJPDINBFE;

	private ScrollListChild MAPNFODGIPL;

	private ScrollListChild BNDIALGGEMJ;

	private ScrollListChild NKLIKGPKLIM;

	private ScrollListChild CAGOOGALKNF;

	private Animator IIELBLPBLKC;

	private RectTransform AEKHFMJNKDK;

	public void FOEAPGNGJAG()
	{
		IIELBLPBLKC.SetTrigger("FadeOut");
	}

	protected override bool HCDKEKMLENA()
	{
		return !PLIGAJMFEBE;
	}

	private void FCHIEDHFKIF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIRegressBpPanel);
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (ILMAECEKCNC && JFDBEBMJNEE == 1)
		{
			AOGMGGFOMDB();
			return;
		}
		if (!HCAPBLDENCA && JFDBEBMJNEE == 0)
		{
			KOPKKHABKOA = GGNNICINCMJ.FristShow;
			HCAPBLDENCA = true;
		}
		AAGAGIJLKIO = JFDBEBMJNEE;
		if (JFDBEBMJNEE == 1 && GPIBMEEFAIM == null)
		{
			GPIBMEEFAIM = new CGDAGBPAAHB(BNDIALGGEMJ.GHHMGPGKEBD(), this);
			KDOFLFBJCHA.set_Item(1, (GBLPLBHLLMP)GPIBMEEFAIM);
			GPIBMEEFAIM.EEJMJGMPEBJ(DCKEKGFGFOF);
		}
		JKIJIJEMHLO = JFDBEBMJNEE;
		DJKKAPAHGFF = KDOFLFBJCHA.get_Item(JFDBEBMJNEE);
		DJKKAPAHGFF.FJCKNDEFDKB(OFMJFDHMOBG: false);
		for (int i = 0; i < OMBAEGACMBB.Count; i++)
		{
			bool eCACABAAFDJ = JFDBEBMJNEE == i;
			OMBAEGACMBB.get_Item(i).JMHGAPHAOEO(eCACABAAFDJ);
		}
		for (int j = 0; j < LICMPFIKNKN.Count; j++)
		{
			bool flag = JFDBEBMJNEE == j;
			LICMPFIKNKN.get_Item(j).GHFBIPNAGJM(!flag);
		}
		POHMCJOBCEN(JFDBEBMJNEE);
	}

	protected override void CGECMKLPJAO()
	{
		base.CGECMKLPJAO();
		JHLIBBFMJIG();
		DCKEKGFGFOF();
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
		Singleton<MKEEOCNKMMM>.Instance.LPMJBJNIIGE();
	}

	public static void EJJLNKCOOKD(Dictionary<int, uint> DIFJEDCCLJP, Dictionary<int, uint> MNOHMJFLONP)
	{
		for (uint num = Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB; num >= 1; num--)
		{
			OKHABBCCACK dataById = LKPKEOCIFAI.CGOIELNFHFL.GetDataById(Singleton<CNDEDCDMLAG>.Instance.KLKFILKBPDC * 1000 + num, ignoreEmpty: true);
			if (dataById != null)
			{
				if (Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: true, num))
				{
					foreach (KeyValuePair<uint, uint> item in dataById.ODOGJLIGNNF)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
						{
							DIFJEDCCLJP.set_Item((int)num, item.Key);
						}
					}
				}
				if (Singleton<CNDEDCDMLAG>.Instance.JFOHCHJKKKG(BPLAIKECKJD: false, num))
				{
					foreach (KeyValuePair<uint, uint> item2 in dataById.AGJIEINGDGJ)
					{
						if (HOMJKCMHFCE.OMFPOKKFHHO(item2.Key).PAPJDGEPNMB == LGKMAACCKOO.Giftpick.GetHashCode())
						{
							MNOHMJFLONP.set_Item((int)num, item2.Key);
						}
					}
				}
			}
		}
	}

	private void PBBCBNHOBMM(OAJBOCNGKKP IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = FNPEFJKOMKG;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = CFDDNGDEHAC;
		PLIGAJMFEBE = false;
		AAGAGIJLKIO = 0;
		HCAPBLDENCA = false;
		OMBAEGACMBB = new List<GameObject> { MAPNFODGIPL.gameObject, BNDIALGGEMJ.gameObject };
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		JMKLCKEIIIA();
		AFCAAJMKELO = new BOAEPCGAHPE(MAPNFODGIPL.GHHMGPGKEBD());
		KDOFLFBJCHA.set_Item(0, (GBLPLBHLLMP)AFCAAJMKELO);
		BKLNOBHICGJ();
	}

	private void MELCDMIKKLM(int JFDBEBMJNEE)
	{
		KOPKKHABKOA = GGNNICINCMJ.ClickTab;
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	private void AOGMGGFOMDB()
	{
		MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192099), null, null, (object obj) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		});
	}

	private void JPGJFALILII(IJEGIKNOHPF IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.CBLHHMLLKCE != Singleton<CNDEDCDMLAG>.Instance.LLFCBMABAKH)
		{
			KOPKKHABKOA = GGNNICINCMJ.LevelUp;
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRegressBpLevelUpDialog);
		}
	}

	public PKBHHGBHEAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
	}

	private void MODICEEOPPK()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<OAJBOCNGKKP>(AFKDMDMGOAJ.MsgScActivityBackClaimBattlePassReward, PBBCBNHOBMM);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<IJEGIKNOHPF>(AFKDMDMGOAJ.MsgScActivityBackBattlePassLvUp, JPGJFALILII);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ALKKPEDONEI>(AFKDMDMGOAJ.MsgScActivityBackStatusUpgrade, KEINCBFOPLF);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HHBLIEAEAEO>(AFKDMDMGOAJ.MsgScActivityBackBattlePassRewardUpdate, OCFNCMBCKPH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1503u, FCHIEDHFKIF);
	}

	private void ONLDEJINHBA()
	{
		if (LKPKEOCIFAI.HJEOEEHIBHG.NNDBILCGNGC == "")
		{
			KOEBFIMBAJM();
			return;
		}
		AEKHFMJNKDK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		PLIGAJMFEBE = true;
		PBFFJGGCJIH.LLCFHNLCHIG(LKPKEOCIFAI.HJEOEEHIBHG.NNDBILCGNGC, DMOMGLOICFB.eVideoPath, KOEBFIMBAJM, KDENJOBHODO: true);
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		HKOJPDINBFE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnDescription");
		MAPNFODGIPL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Main");
		BNDIALGGEMJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Mission");
		NKLIKGPKLIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopMidBtn");
		CAGOOGALKNF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpCurrency");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		AEKHFMJNKDK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTran_Black");
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IEHPBGPBNPG = 0;
		IIELBLPBLKC.SetTrigger("FadeIn");
		AFCAAJMKELO.EKPALGJNNIE();
	}

	private void JGEOOKHMDHP(int FKIIPJDABHC)
	{
		Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF = OEGLCICNAOB.Normal;
		DJKKAPAHGFF?.OOBMAFNFHCM(DBBDAAEOGJN: false);
		AEKHFMJNKDK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		PLIGAJMFEBE = false;
		Singleton<MessageSystemEx>.Instance.SendMessage(1440u, null);
	}

	private void JMKLCKEIIIA()
	{
		for (int i = 0; i < 2; i++)
		{
			HIGLGPBIFOF hIGLGPBIFOF = new HIGLGPBIFOF(NKLIKGPKLIM.GHHMGPGKEBD());
			hIGLGPBIFOF.PKBKGFGNFBL(i, MELCDMIKKLM);
			hIGLGPBIFOF.MEGBENKDIPG(OOMPMKEGHFJ.get_Item(i));
			hIGLGPBIFOF.LDHOJBIGGDF(JANFBAJHINJ.get_Item(i));
			hIGLGPBIFOF.GHFBIPNAGJM(NGADOECMJMP: true);
			LICMPFIKNKN.Add(hIGLGPBIFOF);
		}
		LICMPFIKNKN.get_Item(0).GHFBIPNAGJM(NGADOECMJMP: false);
	}

	private void KOEBFIMBAJM()
	{
		Singleton<CNDEDCDMLAG>.Instance.ODMLCFMFOKJ(JGEOOKHMDHP);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		KOPKKHABKOA = GGNNICINCMJ.OnTop;
		JANJCJEIHJC(JKIJIJEMHLO);
		CGECMKLPJAO();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		MODICEEOPPK();
		if (DJKKAPAHGFF is BOAEPCGAHPE bOAEPCGAHPE)
		{
			bOAEPCGAHPE.JFDGPGHLCKL();
		}
		for (int i = 0; i < LICMPFIKNKN.Count; i++)
		{
			LICMPFIKNKN.get_Item(i).MHEEICBDOEE();
		}
		for (int j = 0; j < KDOFLFBJCHA.Count; j++)
		{
			if (KDOFLFBJCHA.get_Item(j) != null)
			{
				KDOFLFBJCHA.get_Item(j).MHEEICBDOEE();
			}
		}
		IEHPBGPBNPG = 0;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		IIELBLPBLKC.Rebind();
		DJKKAPAHGFF?.FJCKNDEFDKB(OFMJFDHMOBG: false);
		IIELBLPBLKC.SetTrigger("FadeIn");
		KOPKKHABKOA = GGNNICINCMJ.OnTop;
		CGECMKLPJAO();
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		POHMCJOBCEN(JKIJIJEMHLO);
	}

	private void KEINCBFOPLF(ALKKPEDONEI IHIJNGMLPPK)
	{
		CGECMKLPJAO();
		Singleton<MessageSystemEx>.Instance.SendMessage(1186u, null);
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (!HCAPBLDENCA)
		{
			JANJCJEIHJC(0);
		}
		CGECMKLPJAO();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		DJKKAPAHGFF?.LKOLLIOIEBI();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<OAJBOCNGKKP>(AFKDMDMGOAJ.MsgScActivityBackClaimBattlePassReward, PBBCBNHOBMM);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<IJEGIKNOHPF>(AFKDMDMGOAJ.MsgScActivityBackBattlePassLvUp, JPGJFALILII);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ALKKPEDONEI>(AFKDMDMGOAJ.MsgScActivityBackStatusUpgrade, KEINCBFOPLF);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HHBLIEAEAEO>(AFKDMDMGOAJ.MsgScActivityBackBattlePassRewardUpdate, OCFNCMBCKPH);
		Singleton<MessageSystemEx>.Instance.AddListener(1503u, FCHIEDHFKIF);
	}

	private void LKLLPBOCBFH()
	{
		if (Singleton<CNDEDCDMLAG>.Instance.OCJNIGJJBJF == OEGLCICNAOB.Normal)
		{
			ONLDEJINHBA();
		}
	}

	private void FNPEFJKOMKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	private void CFDDNGDEHAC(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	private void DCKEKGFGFOF()
	{
		LICMPFIKNKN.get_Item(1).MAIFJPCNBGP(Singleton<CNDEDCDMLAG>.Instance.FJKLJOLMFJL() > 0);
	}

	private void JHLIBBFMJIG()
	{
		LICMPFIKNKN.get_Item(0).MAIFJPCNBGP(Singleton<CNDEDCDMLAG>.Instance.PAADBPIMBJK() > 0);
	}

	private void OCFNCMBCKPH(HHBLIEAEAEO BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB2*/;
	}

	private void POHMCJOBCEN(int JFDBEBMJNEE)
	{
		IEFJJDIPBFP.JPCFHINBFMJ.AEPHPDAIKNC(EAHJEPJENHG.get_Item(JFDBEBMJNEE));
	}
}
