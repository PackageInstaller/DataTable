using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IIMCOAJPHFF
{
	[CompilerGenerated]
	private sealed class GECMAOADOLI
	{
		public IIMCOAJPHFF _003C_003E4__this;

		public uint gunId;

		internal void MNDHDONBCED(string s, UnityEngine.Object o, object arg3)
		{
			_003C_003E4__this.ALIAJIDADBH = false;
			if (o != null || !_003C_003E4__this.KMJPIJLKPBL.ContainsKey(gunId))
			{
				GameObject gameObject = (GameObject)o;
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				component.DJIOLGHPPHJ = _003C_003E4__this.KBMILBEPOAE;
				component.spine.enabled = true;
				component.DFGBMGNIAOB(NMBFAHLNFFF: true);
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(gunId);
				string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).ENLMGGLOEFO;
				try
				{
					component.PBEDHJLFBHF(oAJMKJOAHPO);
				}
				catch (Exception)
				{
					component.PBEDHJLFBHF("default");
				}
				MHCKECCEIAH.CDGBJPIFIIN(gameObject, _003C_003E4__this.JALNFBIMOMK.gameObject);
				_003C_003E4__this.KMJPIJLKPBL.Add(gunId, component);
				_003C_003E4__this.PPMHKGPKKJF(gunId);
				_003C_003E4__this.BLKEKEBECPI();
				_003C_003E4__this.OEMACALCBHE();
			}
		}

		public GECMAOADOLI()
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
	}

	private Dictionary<uint, GFSpineUI> KMJPIJLKPBL;

	private GFSpineUI KMPDNKBNPNB;

	private GFButton OBLAOAMOPNF;

	private RectTransform HNCOCAOELJK;

	private RectTransform JALNFBIMOMK;

	private AJKNCHEJGEA EADNKKMGHJE;

	private bool KAKLDOEMKAD;

	private bool EKNLLAFOOKK;

	private bool KBMILBEPOAE = true;

	private bool CCBLCJDFNDI = true;

	private bool MPMMKDGPGCJ;

	private AJKNCHEJGEA IKACMGEFNEG;

	private string KMCDNGDMNHO = "Img_DarkzoneExplorePut_Map1";

	private string PDAFKFDDGMI = "Img_DarkzoneExplorePut_Map2";

	private string LEIOGCNAAGJ = "Img_DarkzoneExplorePut_Map3";

	private Action<FKCIOIHBONG, IIMCOAJPHFF> JKHNJJHLHAB;

	private Action<IIMCOAJPHFF> JMKHJCGGAPP;

	private Action PBGBLIFAKDI;

	private Action<FKCIOIHBONG> JMMHJPMHOKF;

	private Func<bool> EALHAEEAMAP;

	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private FKCIOIHBONG IGFACIHNPMN__BackingField;

	private Material BKJNOAFIBDF;

	private bool ALIAJIDADBH;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text AEAEMNGPIFA;

	private GFButton FFMKONOGMHJ;

	private RectTransform HCCCMKBBEIF;

	private RectTransform HFDBCEHBAKL;

	private Animator KNLOEPNJDIK;

	private RectTransform PCCKGMKFIFD;

	private RectTransform BIADDINIJDP;

	private RectTransform FADLIAOMDFA;

	private RectTransform OEJJFBBMOGN;

	private RectTransform NFKIDPLLFGA;

	private RectTransform GMJKGEAEFPD;

	private RectTransform OONGMLIFMDB;

	private SmoothMask DNBNKFKHCCD;

	private CanvasGroup MAIOBFCCDPA;

	private RectTransform MCICICNEPDL;

	private Image GBPKIOJKBPO;

	private RectTransform PDJNPEMOFMJ;

	private RectTransform LBJAMBJGDIO;

	private RectTransform CPGCFLLBDBD;

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public FKCIOIHBONG MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public bool IDHNKHMOEHN => EKNLLAFOOKK;

	private void NFEBILGOHCL(GameObject PJIBLJBPEAO)
	{
		if (KBMILBEPOAE && OMPKIALFHKL != 0)
		{
			KAKLDOEMKAD = true;
			Transform transform = KMPDNKBNPNB.transform;
			transform.SetParent(JALNFBIMOMK);
			transform.localScale = Vector3.one;
			Vector3 vector = Singleton<GKIBAODEDHB>.Instance.DNAPMHGODMK();
			RectTransformUtility.ScreenPointToLocalPointInRectangle(JALNFBIMOMK, vector, Singleton<KOOODOBOGBA>.Instance.MGMHNNGBGMA, out var localPoint);
			localPoint.y -= KOMNJBFFJKB.BJJPBHLIEAB;
			HNCOCAOELJK.anchoredPosition = localPoint;
			JMKHJCGGAPP(this);
		}
	}

	private void IFCJOCBBOOK(GameObject PJIBLJBPEAO)
	{
		BLKEKEBECPI();
		PBGBLIFAKDI();
		KAKLDOEMKAD = false;
		KBMILBEPOAE = true;
	}

	private void OEMACALCBHE()
	{
		if (!(KMPDNKBNPNB != null))
		{
			return;
		}
		string text = KMPDNKBNPNB.PGDLEPENCMN?.GetCurrent(0)?.Animation.Name ?? string.Empty;
		if (EALHAEEAMAP())
		{
			if (text != OMMJIBKJKGE.KOKDAPHLDLA)
			{
				KMPDNKBNPNB.PADJHECFOCO(OMMJIBKJKGE.KOKDAPHLDLA, EIJJJNEBLLN: true);
			}
			BKJNOAFIBDF.SetFloat(KOMNJBFFJKB.MOKHCCKLLIM, 0f);
		}
		else
		{
			if (text != OMMJIBKJKGE.FEEJPOONKEC)
			{
				KMPDNKBNPNB.PADJHECFOCO(OMMJIBKJKGE.FEEJPOONKEC, EIJJJNEBLLN: true);
			}
			BKJNOAFIBDF.SetFloat(KOMNJBFFJKB.MOKHCCKLLIM, KOMNJBFFJKB.IGKCNLDBNBM);
		}
	}

	private void GDOIEPJPBPM(bool JMIBAFKJDJF)
	{
		HCCCMKBBEIF.parent.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK.gameObject);
		if (EADNKKMGHJE != null)
		{
			EADNKKMGHJE.OFCHJEBIIKP();
			EADNKKMGHJE = null;
		}
		if (IKACMGEFNEG != null)
		{
			IKACMGEFNEG.OFCHJEBIIKP();
			IKACMGEFNEG = null;
		}
	}

	private void DDMCCFFMKOE(FKCIOIHBONG DMLAAAJAFLL)
	{
		MPMMKDGPGCJ = Singleton<GKIBAODEDHB>.Instance.KKGDPAAFLLI(DMLAAAJAFLL) == 1;
		if (MPMMKDGPGCJ)
		{
			Singleton<GKIBAODEDHB>.Instance.GIMCAIKCAAC(DMLAAAJAFLL.BJHIGAPDGBP);
		}
		GDOIEPJPBPM(MPMMKDGPGCJ);
	}

	public void MKHNEMMOCOG(bool ECACABAAFDJ)
	{
		KMPDNKBNPNB.KJKHOEOBEPE(ECACABAAFDJ);
	}

	private void EHOAKDCGKGI(GameObject PJIBLJBPEAO)
	{
		KBMILBEPOAE = EALHAEEAMAP();
	}

	public void EMNCNMIGLFD(uint GLMHFKJLMDP)
	{
		OMPKIALFHKL = GLMHFKJLMDP;
		if (OMPKIALFHKL == 0 || !EKNLLAFOOKK)
		{
			JONGGBBFALP();
		}
		else
		{
			GEJECEKPDGF();
		}
	}

	private void PPOLBKBKEEC(object BPNAMLNEDMJ)
	{
		Singleton<GKIBAODEDHB>.Instance.BIIAPJBKBKE.TryGetValue(MDOEPDEILIN.BJHIGAPDGBP, out var value);
		uint num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		long num2 = num;
		if (value != null)
		{
			num2 = ((value.OLFFCCHBKAN > num) ? num : value.OLFFCCHBKAN);
		}
		bool flag = value != null && num - value.OLFFCCHBKAN >= MDOEPDEILIN.DMBKLALGHNG && value.OMPKIALFHKL == OMPKIALFHKL;
		if (flag && !FADLIAOMDFA.gameObject.activeInHierarchy)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(41318u, null);
		}
		FADLIAOMDFA.KJKHOEOBEPE(flag);
		if (MDOEPDEILIN.CNHNFJHFNBG + num2 <= num)
		{
			OONGMLIFMDB.KJKHOEOBEPE(JLDANEKNAAH: true);
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: false);
			DNBNKFKHCCD.FillAmount = 1f;
			LBJAMBJGDIO.KJKHOEOBEPE(JLDANEKNAAH: false);
			PDJNPEMOFMJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			BKJNOAFIBDF.SetFloat(KOMNJBFFJKB.MOKHCCKLLIM, 0f);
			EADNKKMGHJE?.GGEDAFGGFOG();
			NBDPGCKLGAB(OMMJIBKJKGE.KOKDAPHLDLA);
		}
		else
		{
			AEAEMNGPIFA.text = NJLJGIPKOMP.JAHIEIOIAOO(MDOEPDEILIN.CNHNFJHFNBG + num2);
			OONGMLIFMDB.KJKHOEOBEPE(JLDANEKNAAH: false);
			CPGCFLLBDBD.KJKHOEOBEPE(JLDANEKNAAH: true);
			PDJNPEMOFMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			LBJAMBJGDIO.KJKHOEOBEPE(JLDANEKNAAH: true);
			DNBNKFKHCCD.FillAmount = (float)(num - num2) / (float)MDOEPDEILIN.CNHNFJHFNBG;
		}
		LBJAMBJGDIO.anchoredPosition = new Vector2(DNBNKFKHCCD.FillAmount * 221f + -3f, OONGMLIFMDB.anchoredPosition.y);
	}

	private void GEJECEKPDGF()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(OMPKIALFHKL);
		KKCBCIPGHGB();
		AEPHPJEBDEG(MDOEPDEILIN.AKJFLNJEBCF);
		NGHOGNLHBNE(OMPKIALFHKL, eOICOPLMKAL.FFHKAFDGNAD.PEJHJCMIFHL);
		NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: false);
		GMJKGEAEFPD.KJKHOEOBEPE(JLDANEKNAAH: true);
		PFDKDJKEKJK();
		KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void NGHOGNLHBNE(uint GLMHFKJLMDP, string CHLDNALBNJM)
	{
		GECMAOADOLI CS_0024_003C_003E8__locals16 = new GECMAOADOLI();
		CS_0024_003C_003E8__locals16._003C_003E4__this = this;
		CS_0024_003C_003E8__locals16.gunId = GLMHFKJLMDP;
		if (KMJPIJLKPBL.ContainsKey(CS_0024_003C_003E8__locals16.gunId))
		{
			PPMHKGPKKJF(CS_0024_003C_003E8__locals16.gunId);
			BLKEKEBECPI();
			OEMACALCBHE();
		}
		else
		{
			if (ALIAJIDADBH)
			{
				return;
			}
			ALIAJIDADBH = true;
			Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CHLDNALBNJM, (string s, UnityEngine.Object o, object arg3) =>
			{
				CS_0024_003C_003E8__locals16._003C_003E4__this.ALIAJIDADBH = false;
				if (o != null || !CS_0024_003C_003E8__locals16._003C_003E4__this.KMJPIJLKPBL.ContainsKey(CS_0024_003C_003E8__locals16.gunId))
				{
					GameObject gameObject = (GameObject)o;
					GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
					component.DJIOLGHPPHJ = CS_0024_003C_003E8__locals16._003C_003E4__this.KBMILBEPOAE;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(CS_0024_003C_003E8__locals16.gunId);
					string oAJMKJOAHPO = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById.HFEHAIICHFN).ENLMGGLOEFO;
					try
					{
						component.PBEDHJLFBHF(oAJMKJOAHPO);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					MHCKECCEIAH.CDGBJPIFIIN(gameObject, CS_0024_003C_003E8__locals16._003C_003E4__this.JALNFBIMOMK.gameObject);
					CS_0024_003C_003E8__locals16._003C_003E4__this.KMJPIJLKPBL.Add(CS_0024_003C_003E8__locals16.gunId, component);
					CS_0024_003C_003E8__locals16._003C_003E4__this.PPMHKGPKKJF(CS_0024_003C_003E8__locals16.gunId);
					CS_0024_003C_003E8__locals16._003C_003E4__this.BLKEKEBECPI();
					CS_0024_003C_003E8__locals16._003C_003E4__this.OEMACALCBHE();
				}
			});
		}
	}

	private void BHJDPPFLDPM(GameObject PJIBLJBPEAO)
	{
		if (!EKNLLAFOOKK)
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(MDOEPDEILIN.LFGKLDPELDJ));
			return;
		}
		GDOIEPJPBPM(JMIBAFKJDJF: false);
		if (!KAKLDOEMKAD)
		{
			if (!CCBLCJDFNDI)
			{
				PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(112002));
			}
			else
			{
				JKHNJJHLHAB(MDOEPDEILIN, this);
			}
		}
	}

	private void NBDPGCKLGAB(string HIPAOHCBMEM)
	{
		if (KMPDNKBNPNB != null)
		{
			KMPDNKBNPNB.PADJHECFOCO(HIPAOHCBMEM, EIJJJNEBLLN: true);
		}
	}

	public void HBBCAOGAIGE(FKCIOIHBONG DMLAAAJAFLL, uint GLMHFKJLMDP, bool AKJFLNJEBCF, RectTransform FJLDHJOMDCO, in Dictionary<uint, GFSpineUI> FMNFKHFNOJO)
	{
		JALNFBIMOMK = FJLDHJOMDCO;
		MDOEPDEILIN = DMLAAAJAFLL;
		EKNLLAFOOKK = AKJFLNJEBCF;
		KMJPIJLKPBL = FMNFKHFNOJO;
		DDMCCFFMKOE(DMLAAAJAFLL);
		PCCKGMKFIFD.KJKHOEOBEPE(EKNLLAFOOKK);
		BIADDINIJDP.KJKHOEOBEPE(!EKNLLAFOOKK);
		EMNCNMIGLFD(GLMHFKJLMDP);
	}

	private void JONGGBBFALP()
	{
		EDFOGOICICN();
		KKCBCIPGHGB();
		KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
		GMJKGEAEFPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMPDNKBNPNB = null;
	}

	private void GGMLBEOELNA(object BPNAMLNEDMJ)
	{
		KNLOEPNJDIK.SetTrigger(KOMNJBFFJKB.GKMHDFCGMCG);
	}

	public void GNPMEPJBKBM(Action<FKCIOIHBONG, IIMCOAJPHFF> PEJLAGFDDPN, Action<IIMCOAJPHFF> EIOEJLOKNNM, Action OKICCMJLHHP, Action<FKCIOIHBONG> ODLJDGMOEGK, Func<bool> FFGFCELMNJH)
	{
		EALHAEEAMAP = FFGFCELMNJH;
		JKHNJJHLHAB = PEJLAGFDDPN;
		JMKHJCGGAPP = EIOEJLOKNNM;
		PBGBLIFAKDI = OKICCMJLHHP;
		JMMHJPMHOKF = ODLJDGMOEGK;
	}

	public void ALHMKMBIFOC()
	{
		OMPKIALFHKL = 0u;
		OBLAOAMOPNF.KJKHOEOBEPE(JLDANEKNAAH: false);
		NFKIDPLLFGA.KJKHOEOBEPE(JLDANEKNAAH: true);
		GMJKGEAEFPD.KJKHOEOBEPE(JLDANEKNAAH: false);
		FADLIAOMDFA.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: false);
		KMPDNKBNPNB = null;
	}

	public void CFHCDPHLFGL()
	{
		if (MPMMKDGPGCJ)
		{
			if (IKACMGEFNEG != null)
			{
				IKACMGEFNEG.OFCHJEBIIKP();
				IKACMGEFNEG = null;
			}
			IKACMGEFNEG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(KOMNJBFFJKB.EPAPPAEHCLN, GGMLBEOELNA);
			MPMMKDGPGCJ = false;
		}
	}

	public void MPBBNLMHLLC()
	{
		KNLOEPNJDIK.SetTrigger(KOMNJBFFJKB.FKGFGOOGAKH);
	}

	private void AEPHPJEBDEG(uint JPFNKHLHHGF)
	{
		if (BKJNOAFIBDF == null)
		{
			BKJNOAFIBDF = new Material(GBPKIOJKBPO.material);
			GBPKIOJKBPO.material = BKJNOAFIBDF;
		}
		switch (JPFNKHLHHGF)
		{
		case 0u:
		case 1u:
		case 2u:
		case 3u:
		case 4u:
		case 5u:
			GBPKIOJKBPO.sprite = Singleton<JIHMNDGPNMF>.Instance.INOLJPEOLIH(KMCDNGDMNHO);
			break;
		case 6u:
		case 7u:
		case 8u:
		case 9u:
			GBPKIOJKBPO.sprite = Singleton<JIHMNDGPNMF>.Instance.INOLJPEOLIH(PDAFKFDDGMI);
			break;
		default:
			GBPKIOJKBPO.sprite = Singleton<JIHMNDGPNMF>.Instance.INOLJPEOLIH(LEIOGCNAAGJ);
			break;
		}
	}

	public void PIBBHIBHOGI(IIMCOAJPHFF KPPELIGFJCO)
	{
		uint gLMHFKJLMDP = KPPELIGFJCO.OMPKIALFHKL;
		KPPELIGFJCO.EMNCNMIGLFD(OMPKIALFHKL);
		EMNCNMIGLFD(gLMHFKJLMDP);
		KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: true);
		KPPELIGFJCO.KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: true);
	}

	private void PFDKDJKEKJK()
	{
		PPOLBKBKEEC(null);
		if (EADNKKMGHJE != null)
		{
			EADNKKMGHJE.IJMGCDPDGDA();
		}
		else
		{
			EADNKKMGHJE = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, PPOLBKBKEEC, null, -1);
		}
	}

	private void BLKEKEBECPI()
	{
		if (!(KMPDNKBNPNB == null))
		{
			Transform transform = KMPDNKBNPNB.transform;
			transform.SetParent(HFDBCEHBAKL);
			transform.localScale = Vector3.one;
			HNCOCAOELJK.localPosition = Vector3.zero;
		}
	}

	public void NGDOKFHPBFI(bool NMBFAHLNFFF)
	{
		MCICICNEPDL.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!IDJOLHPECMD && OBLAOAMOPNF != null)
		{
			OBLAOAMOPNF.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void PPMHKGPKKJF(uint IHCHOJFOAAJ)
	{
		KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: false);
		foreach (KeyValuePair<uint, GFSpineUI> item in KMJPIJLKPBL)
		{
			if (item.Key == IHCHOJFOAAJ)
			{
				KMPDNKBNPNB = item.Value;
				HNCOCAOELJK = KMPDNKBNPNB.GetComponent<RectTransform>();
				OBLAOAMOPNF = KMPDNKBNPNB.GGIKAPJFCNL<GFButton>();
				KMPDNKBNPNB.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	private void KKCBCIPGHGB()
	{
		CCBLCJDFNDI = Singleton<GKIBAODEDHB>.Instance.EEPMANICDLF(MDOEPDEILIN.BJHIGAPDGBP);
		if (!CCBLCJDFNDI && OMPKIALFHKL != 0)
		{
			JMMHJPMHOKF(MDOEPDEILIN);
		}
	}

	private void EDFOGOICICN()
	{
		if (EADNKKMGHJE != null)
		{
			EADNKKMGHJE.GGEDAFGGFOG();
			EADNKKMGHJE = null;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AEAEMNGPIFA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Time");
		FFMKONOGMHJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Root");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		HFDBCEHBAKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Spine");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		PCCKGMKFIFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpOpen");
		BIADDINIJDP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLock");
		FADLIAOMDFA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reward");
		OEJJFBBMOGN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgSel");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		GMJKGEAEFPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWorking");
		OONGMLIFMDB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Grpfull");
		DNBNKFKHCCD = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_Time");
		MAIOBFCCDPA = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_ImgSel");
		MCICICNEPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpChoose");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		PDJNPEMOFMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgBarFullLight");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		CPGCFLLBDBD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpTime");
	}

	public IIMCOAJPHFF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(FFMKONOGMHJ).onClick = BHJDPPFLDPM;
		MHCKECCEIAH.BOCIIACNIHB(FFMKONOGMHJ).onBeginDrag = EHOAKDCGKGI;
		MHCKECCEIAH.BOCIIACNIHB(FFMKONOGMHJ).onDrag = NFEBILGOHCL;
		MHCKECCEIAH.BOCIIACNIHB(FFMKONOGMHJ).onEndDrag = IFCJOCBBOOK;
	}
}
