using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJMCDAPHFIB
{
	[CompilerGenerated]
	private sealed class JNKBBDHEPOC
	{
		public EKKPLCCGKOG item;

		internal void NDMLKEEHJJK()
		{
			item.LIGEKHLIBHL(!item.LNHBGBEAHIP());
		}

		public JNKBBDHEPOC()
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

	[CompilerGenerated]
	private sealed class NFAKBAOBLDK
	{
		public EKKPLCCGKOG subBanner;

		public EJMCDAPHFIB _003C_003E4__this;

		public NFAKBAOBLDK()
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

		internal void OIADBMBMFDK()
		{
			subBanner.LIGEKHLIBHL(!subBanner.LNHBGBEAHIP(), EBDIEHKCIKP: false, NNPPOLLLKCL: false);
			Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
			foreach (KeyValuePair<uint, EKKPLCCGKOG> item in _003C_003E4__this.OJIBKDPOEKC)
			{
				dictionary.set_Item(item.Key, item.Value.LNHBGBEAHIP());
			}
			_003C_003E4__this.HJBJLGCOAAC?.Invoke(dictionary);
		}
	}

	private readonly int PGEJJIDFIGH = Animator.StringToHash("Selected");

	private readonly int CFGEOMMLGCL = Animator.StringToHash("Bool");

	private const float GHDOLLHLLNN = 0.3f;

	private Action OMFBGKIILBF;

	private bool MNLCEFNHAPC = true;

	private bool OEDLBAHOGDB;

	private uint NLIMHIJNFBA;

	private GIDAIDHJBFI.IHGNNBGCBKB DPHKIJKNJMH;

	private Action OJOOAHEHHKL;

	private bool BOMFMEHBEPD;

	private bool AMJDHNICCAB;

	private bool ILBHBELPGNP;

	private uint ILEKFOPKPNK;

	private int DBDFKLPEBBI;

	private int DKIDBMPAMPM;

	private Dictionary<ELCLECKEIGP.POPDFBCHMBE, EKKPLCCGKOG> KCNHHCOCNFM = new Dictionary<ELCLECKEIGP.POPDFBCHMBE, EKKPLCCGKOG>();

	private Dictionary<uint, EKKPLCCGKOG> OJIBKDPOEKC = new Dictionary<uint, EKKPLCCGKOG>();

	private Action<Dictionary<uint, bool>> HJBJLGCOAAC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton EIKEJBEIJJP;

	private GFButton NENOAFNDENM;

	private GFButton FCMNOBCFLKI;

	private ScrollListChild FBLCFOGHIEP;

	private ScrollListChild FAALMOIFKAC;

	private Animator PFGLHHPLDLH;

	private RectTransform GICDFPPFEMJ;

	private Animator HJEIEOLKEDN;

	private RectTransform KOHOCCKLHCJ;

	private RectTransform MCJLDCECHKJ;

	private RectTransform MBMCIEDOFJP;

	private RectTransform HFGHFMJGDEH;

	private RectTransform DLKGNKNFGEA;

	private Text AGHDHNHNECK;

	private Button LGABHCHHAKH;

	private RectTransform EMDGGLDLAON;

	private CanvasGroup NKGKKCFMCIN;

	private CanvasGroup KOGJEONLGCB;

	public void CBHNBBGNINH(string DOLLMPLBIIJ)
	{
		ALECGJNLLNK.text = DOLLMPLBIIJ;
	}

	[CompilerGenerated]
	private void LJMLHJDBNOH(GameObject BPHHALPPCME)
	{
		OJOOAHEHHKL?.Invoke();
	}

	public void IGNMCJFBNIP(Dictionary<uint, (string wallName, List<(uint key, int total, int owned, bool isByItemId)> data)> OAIMKFKAMOB, bool PPKJGPHDGAL)
	{
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, EKKPLCCGKOG> item5 in OJIBKDPOEKC)
		{
			if (!OAIMKFKAMOB.ContainsKey(item5.Key))
			{
				list.Add(item5.Key);
			}
		}
		foreach (uint item6 in list)
		{
			OJIBKDPOEKC.get_Item(item6).MHEEICBDOEE();
			OJIBKDPOEKC.Remove(item6);
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<uint, (string, List<(uint, int, int, bool)>)> item7 in OAIMKFKAMOB)
		{
			NFAKBAOBLDK CS_0024_003C_003E8__locals16 = new NFAKBAOBLDK();
			CS_0024_003C_003E8__locals16._003C_003E4__this = this;
			uint key = item7.Key;
			string item = item7.Value.Item1;
			List<(uint, int, int, bool)> item2 = item7.Value.Item2;
			if (!OJIBKDPOEKC.TryGetValue(key, out CS_0024_003C_003E8__locals16.subBanner))
			{
				CS_0024_003C_003E8__locals16.subBanner = new EKKPLCCGKOG(FAALMOIFKAC.GHHMGPGKEBD());
				CS_0024_003C_003E8__locals16.subBanner.CEJLOKCKGEN(ELCLECKEIGP.POPDFBCHMBE.StickerTotal);
				CS_0024_003C_003E8__locals16.subBanner.JBBKKCLMIIL(EMNDJLIDDNF());
				CS_0024_003C_003E8__locals16.subBanner.HOPDIPMFOEO(ILEKFOPKPNK);
				CS_0024_003C_003E8__locals16.subBanner.FCHNNDCJJHO(!EMNDJLIDDNF());
				CS_0024_003C_003E8__locals16.subBanner.LNMCDCBPAPN(AMJDHNICCAB);
				CS_0024_003C_003E8__locals16.subBanner.PBKIGMIJOPD(() =>
				{
					CS_0024_003C_003E8__locals16.subBanner.LIGEKHLIBHL(!CS_0024_003C_003E8__locals16.subBanner.LNHBGBEAHIP(), EBDIEHKCIKP: false, NNPPOLLLKCL: false);
					Dictionary<uint, bool> dictionary = new Dictionary<uint, bool>();
					foreach (KeyValuePair<uint, EKKPLCCGKOG> item8 in CS_0024_003C_003E8__locals16._003C_003E4__this.OJIBKDPOEKC)
					{
						dictionary.set_Item(item8.Key, item8.Value.LNHBGBEAHIP());
					}
					CS_0024_003C_003E8__locals16._003C_003E4__this.HJBJLGCOAAC?.Invoke(dictionary);
				});
				OJIBKDPOEKC.set_Item(key, CS_0024_003C_003E8__locals16.subBanner);
			}
			CS_0024_003C_003E8__locals16.subBanner.MHCBHMHCEJC(item);
			(int, int) tuple = CS_0024_003C_003E8__locals16.subBanner.FFNMHNMIPDJ(item2, PPKJGPHDGAL);
			int item3 = tuple.Item1;
			int item4 = tuple.Item2;
			num += item3;
			num2 += item4;
		}
		int num3 = DBDFKLPEBBI + num;
		int num4 = DKIDBMPAMPM + num2;
		CBHNBBGNINH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802240), num3, num4));
		BEJBIOCMOHF(num3 < num4);
	}

	public void PKBKGFGNFBL(Dictionary<ELCLECKEIGP.POPDFBCHMBE, object> DMLAAAJAFLL, bool PPKJGPHDGAL)
	{
		ILBHBELPGNP = PPKJGPHDGAL;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		foreach (ELCLECKEIGP.POPDFBCHMBE value4 in Enum.GetValues(typeof(ELCLECKEIGP.POPDFBCHMBE)))
		{
			switch (value4)
			{
			case ELCLECKEIGP.POPDFBCHMBE.Furniture:
			{
				if (DMLAAAJAFLL.TryGetValue(value4, out var value3))
				{
					Dictionary<(uint, uint), int> jHJCGKOGPFD = value3 as Dictionary<(uint, uint), int>;
					(int, int) tuple3 = KCNHHCOCNFM.get_Item(value4).PKBKGFGNFBL(jHJCGKOGPFD, ILBHBELPGNP);
					num3 = tuple3.Item1;
					num4 = tuple3.Item2;
					num += num3;
					num2 += num4;
				}
				else
				{
					KCNHHCOCNFM.get_Item(value4).GFLBMHNJPDB(JMIBAFKJDJF: false);
				}
				break;
			}
			case ELCLECKEIGP.POPDFBCHMBE.Exhibition:
			{
				if (DMLAAAJAFLL.TryGetValue(value4, out var value2))
				{
					List<(uint, GIDAIDHJBFI.NPEENCDBOJC)> iJJBLEEDEHA2 = value2 as List<(uint, GIDAIDHJBFI.NPEENCDBOJC)>;
					(int, int) tuple2 = KCNHHCOCNFM.get_Item(value4).PKBKGFGNFBL(iJJBLEEDEHA2, ILBHBELPGNP);
					num3 = tuple2.Item1;
					num4 = tuple2.Item2;
					num += num3;
					num2 += num4;
				}
				else
				{
					KCNHHCOCNFM.get_Item(value4).GFLBMHNJPDB(JMIBAFKJDJF: false);
				}
				break;
			}
			default:
			{
				if (DMLAAAJAFLL.TryGetValue(value4, out var value))
				{
					List<uint> iJJBLEEDEHA = value as List<uint>;
					(int, int) tuple = KCNHHCOCNFM.get_Item(value4).PKBKGFGNFBL(iJJBLEEDEHA, ILBHBELPGNP);
					num3 = tuple.Item1;
					num4 = tuple.Item2;
					num += num3;
					num2 += num4;
				}
				else
				{
					KCNHHCOCNFM.get_Item(value4).GFLBMHNJPDB(JMIBAFKJDJF: false);
				}
				break;
			}
			}
		}
		DBDFKLPEBBI = num;
		DKIDBMPAMPM = num2;
		CBHNBBGNINH(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(802240), num, num2));
		BEJBIOCMOHF(num < num2);
	}

	[CompilerGenerated]
	private void HJCAKEKMLCG()
	{
		if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802040));
			return;
		}
		CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
		{
			JFFHGMLMFFD = NLIMHIJNFBA,
			HDMALLJCHOM = 0u
		};
		Singleton<FBMILMFLJFI>.Instance.EHJJNAKOAOB(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA, NLIMHIJNFBA);
	}

	public void FDEEDJMBJFD(Action<Dictionary<uint, bool>> JJKNCOLEFOO)
	{
		HJBJLGCOAAC = JJKNCOLEFOO;
	}

	public void PBKIGMIJOPD(Action JJKNCOLEFOO)
	{
		OMFBGKIILBF = JJKNCOLEFOO;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		EIKEJBEIJJP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_TopTitle");
		NENOAFNDENM = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnHint");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		FBLCFOGHIEP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LobbyProjectImportTitleItem");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		PFGLHHPLDLH = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Check");
		GICDFPPFEMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgHint");
		HJEIEOLKEDN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_TopTitle");
		KOHOCCKLHCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnHint");
		MCJLDCECHKJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Reach");
		MBMCIEDOFJP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Normal");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		AGHDHNHNECK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameRoom");
		LGABHCHHAKH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnSave");
		EMDGGLDLAON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSave");
		NKGKKCFMCIN = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_Content");
		KOGJEONLGCB = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvasGroup_TopTitle");
	}

	public bool LNHBGBEAHIP()
	{
		return OEDLBAHOGDB;
	}

	public void OHFINPJHGHO()
	{
		OHEALBOHPAA();
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.OHFINPJHGHO();
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.OHFINPJHGHO();
		}
	}

	[CompilerGenerated]
	private void KKHCKCKIKPH(GameObject BPHHALPPCME)
	{
		OMFBGKIILBF?.Invoke();
	}

	public void HOPDIPMFOEO(uint FGGOFDJBDKM)
	{
		ILEKFOPKPNK = FGGOFDJBDKM;
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.HOPDIPMFOEO(FGGOFDJBDKM);
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.HOPDIPMFOEO(FGGOFDJBDKM);
		}
	}

	public void LNMCDCBPAPN(bool MMBAFBIKDJE)
	{
		AMJDHNICCAB = MMBAFBIKDJE;
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.LNMCDCBPAPN(AMJDHNICCAB);
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.LNMCDCBPAPN(AMJDHNICCAB);
		}
		LOBMAFIIBKA();
	}

	public void IAPMMJGCLGM(bool NJGKJGCJKAH)
	{
		float alpha = (NJGKJGCJKAH ? 0.3f : 1f);
		NKGKKCFMCIN.alpha = alpha;
		KOGJEONLGCB.alpha = alpha;
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			if (NJGKJGCJKAH)
			{
				value.IAPMMJGCLGM(NJGKJGCJKAH: false);
			}
			else
			{
				value.IAPMMJGCLGM(!value.LNHBGBEAHIP());
			}
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			if (NJGKJGCJKAH)
			{
				value2.IAPMMJGCLGM(NJGKJGCJKAH: false);
			}
			else
			{
				value2.IAPMMJGCLGM(!value2.LNHBGBEAHIP());
			}
		}
	}

	public void BEJBIOCMOHF(bool NNJKAFHMILJ)
	{
		GICDFPPFEMJ.KJKHOEOBEPE(!EMNDJLIDDNF() & NNJKAFHMILJ);
		KOHOCCKLHCJ.KJKHOEOBEPE(!EMNDJLIDDNF() & NNJKAFHMILJ);
		MCJLDCECHKJ.KJKHOEOBEPE(!EMNDJLIDDNF() && !NNJKAFHMILJ);
		MBMCIEDOFJP.KJKHOEOBEPE(EMNDJLIDDNF());
	}

	private void DMHCNBADHNM()
	{
		PFGLHHPLDLH.SetBool(CFGEOMMLGCL, OEDLBAHOGDB);
	}

	public GIDAIDHJBFI.IHGNNBGCBKB NJJCFDNBFLL()
	{
		return DPHKIJKNJMH;
	}

	public void FCHNNDCJJHO(bool HAGLNLAFGNA)
	{
		BOMFMEHBEPD = HAGLNLAFGNA;
		LOBMAFIIBKA();
	}

	public void CGLEPKMNKDJ(Dictionary<uint, bool> LFINFBDFFJP)
	{
		foreach (KeyValuePair<uint, EKKPLCCGKOG> item in OJIBKDPOEKC)
		{
			if (LFINFBDFFJP.TryGetValue(item.Key, out var value))
			{
				item.Value.LIGEKHLIBHL(value, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
			}
			else
			{
				item.Value.LIGEKHLIBHL(JGOFOKFGDKI: false, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
			}
		}
		bool flag = false;
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, EKKPLCCGKOG> item2 in KCNHHCOCNFM)
		{
			flag = flag || item2.Value.LNHBGBEAHIP();
		}
		foreach (KeyValuePair<uint, EKKPLCCGKOG> item3 in OJIBKDPOEKC)
		{
			flag = flag || item3.Value.LNHBGBEAHIP();
		}
		OEDLBAHOGDB = flag;
		DMHCNBADHNM();
		if (!EMNDJLIDDNF())
		{
			IAPMMJGCLGM(!OEDLBAHOGDB);
		}
	}

	private void LOBMAFIIBKA()
	{
		FCMNOBCFLKI.KJKHOEOBEPE(!AMJDHNICCAB && BOMFMEHBEPD);
		DMHCNBADHNM();
	}

	public void EHOBBIFIKGH()
	{
		if (!EMNDJLIDDNF())
		{
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		NGGBAOMODNK dataById = LKPKEOCIFAI.JIBMJKOPLEJ.GetDataById(NLIMHIJNFBA);
		if (dataById == null)
		{
			DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		DLKGNKNFGEA.KJKHOEOBEPE(JLDANEKNAAH: true);
		AGHDHNHNECK.text = dataById.NAIMIILIFKG.EFBNCCHMFCE;
		OJOOAHEHHKL = () =>
		{
			if (Singleton<ELCLECKEIGP>.Instance.JNLDCHLOGLB())
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(802040));
			}
			else
			{
				CJEECKCOALA.GIFIECIOHNA gIFIECIOHNA = new CJEECKCOALA.GIFIECIOHNA
				{
					JFFHGMLMFFD = NLIMHIJNFBA,
					HDMALLJCHOM = 0u
				};
				Singleton<FBMILMFLJFI>.Instance.EHJJNAKOAOB(LODPNJFOIBN.UILobbyCleanPanel, gIFIECIOHNA, NLIMHIJNFBA);
			}
		};
	}

	public void MHCBHMHCEJC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void AINMAOMCKGM(Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> LFINFBDFFJP)
	{
		bool flag = false;
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, EKKPLCCGKOG> item in KCNHHCOCNFM)
		{
			if (LFINFBDFFJP.TryGetValue(item.Key, out var value))
			{
				item.Value.LIGEKHLIBHL(value, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
				flag |= value;
			}
			else
			{
				item.Value.LIGEKHLIBHL(JGOFOKFGDKI: false, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
			}
		}
		foreach (KeyValuePair<uint, EKKPLCCGKOG> item2 in OJIBKDPOEKC)
		{
			flag = flag || item2.Value.LNHBGBEAHIP();
		}
		OEDLBAHOGDB = flag;
		DMHCNBADHNM();
		if (!EMNDJLIDDNF())
		{
			IAPMMJGCLGM(!OEDLBAHOGDB);
		}
	}

	private bool EMNDJLIDDNF()
	{
		return NLIMHIJNFBA != 0;
	}

	public void OHEALBOHPAA()
	{
		HJEIEOLKEDN.SetBool(PGEJJIDFIGH, MNLCEFNHAPC);
		DMHCNBADHNM();
	}

	public void CEJLOKCKGEN(GIDAIDHJBFI.IHGNNBGCBKB IPIMIMDKPOO)
	{
		DPHKIJKNJMH = IPIMIMDKPOO;
		if (DPHKIJKNJMH == GIDAIDHJBFI.IHGNNBGCBKB.Furniture)
		{
			MHCBHMHCEJC(HOMJKCMHFCE.OEFJKLGKDEC(800216));
		}
	}

	public void HAHPHHABMLP(Dictionary<ELCLECKEIGP.POPDFBCHMBE, bool> LFINFBDFFJP)
	{
		bool flag = false;
		foreach (KeyValuePair<ELCLECKEIGP.POPDFBCHMBE, bool> item in LFINFBDFFJP)
		{
			if (LFINFBDFFJP.TryGetValue(item.Key, out var value))
			{
				flag = value;
				if (flag)
				{
					break;
				}
			}
		}
		if (!flag)
		{
			foreach (KeyValuePair<uint, EKKPLCCGKOG> item2 in OJIBKDPOEKC)
			{
				if (item2.Value.LNHBGBEAHIP())
				{
					flag = true;
					break;
				}
			}
		}
		OEDLBAHOGDB = flag;
		DMHCNBADHNM();
		if (!EMNDJLIDDNF())
		{
			IAPMMJGCLGM(!OEDLBAHOGDB);
		}
	}

	public void PFOPPBCIFEP(bool JIKKEIMOBHN = true)
	{
		MNLCEFNHAPC = JIKKEIMOBHN;
		HJEIEOLKEDN.SetBool(PGEJJIDFIGH, MNLCEFNHAPC);
		HFGHFMJGDEH.KJKHOEOBEPE(JIKKEIMOBHN);
		if (!JIKKEIMOBHN)
		{
			return;
		}
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.OHFINPJHGHO();
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.OHFINPJHGHO();
		}
	}

	public EJMCDAPHFIB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PCPANOLKFGF();
		EKIFFOHJCLB();
		JBBKKCLMIIL(0u);
	}

	public void JBBKKCLMIIL(uint FGGOFDJBDKM)
	{
		NLIMHIJNFBA = FGGOFDJBDKM;
		IAPMMJGCLGM(EMNDJLIDDNF());
		FCHNNDCJJHO(!EMNDJLIDDNF());
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.JBBKKCLMIIL(EMNDJLIDDNF());
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.JBBKKCLMIIL(EMNDJLIDDNF());
		}
		EHOBBIFIKGH();
	}

	[CompilerGenerated]
	private void BHBAMGNDGDP(GameObject BPHHALPPCME)
	{
		PFOPPBCIFEP(!MNLCEFNHAPC);
	}

	public void MHEEICBDOEE()
	{
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.MHEEICBDOEE();
		}
		KCNHHCOCNFM.Clear();
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.MHEEICBDOEE();
		}
		OJIBKDPOEKC.Clear();
	}

	private void PCPANOLKFGF()
	{
		ButtonEventTriggerListener.GMBACJEEACH(FCMNOBCFLKI).onClick = (GameObject BPHHALPPCME) =>
		{
			OMFBGKIILBF?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(EIKEJBEIJJP).onClick = (GameObject BPHHALPPCME) =>
		{
			PFOPPBCIFEP(!MNLCEFNHAPC);
		};
		ButtonEventTriggerListener.GMBACJEEACH(NENOAFNDENM).onClick = (GameObject o) =>
		{
			if (/*Error: ldloca 144 (out-of-bounds)*/ >= /*Error near IL_0002: ldloc 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 99;
			/*Error near IL_0007: Unknown opcode: 0xAA*/;
		};
		ButtonEventTriggerListener.GMBACJEEACH(LGABHCHHAKH).onClick = (GameObject BPHHALPPCME) =>
		{
			OJOOAHEHHKL?.Invoke();
		};
	}

	private void EKIFFOHJCLB()
	{
		foreach (ELCLECKEIGP.POPDFBCHMBE value in Enum.GetValues(typeof(ELCLECKEIGP.POPDFBCHMBE)))
		{
			JNKBBDHEPOC CS_0024_003C_003E8__locals7 = new JNKBBDHEPOC();
			CS_0024_003C_003E8__locals7.item = new EKKPLCCGKOG(FAALMOIFKAC.GHHMGPGKEBD());
			CS_0024_003C_003E8__locals7.item.GFLBMHNJPDB(JMIBAFKJDJF: false);
			CS_0024_003C_003E8__locals7.item.CEJLOKCKGEN(value);
			CS_0024_003C_003E8__locals7.item.PBKIGMIJOPD(() =>
			{
				CS_0024_003C_003E8__locals7.item.LIGEKHLIBHL(!CS_0024_003C_003E8__locals7.item.LNHBGBEAHIP());
			});
			KCNHHCOCNFM.set_Item(value, CS_0024_003C_003E8__locals7.item);
		}
	}

	public void LIGEKHLIBHL(bool JGOFOKFGDKI)
	{
		OEDLBAHOGDB = JGOFOKFGDKI;
		DMHCNBADHNM();
		if (!EMNDJLIDDNF())
		{
			IAPMMJGCLGM(!OEDLBAHOGDB);
		}
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.LIGEKHLIBHL(OEDLBAHOGDB, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
		}
		foreach (EKKPLCCGKOG value2 in OJIBKDPOEKC.Values)
		{
			value2.LIGEKHLIBHL(OEDLBAHOGDB, EBDIEHKCIKP: true, NNPPOLLLKCL: false);
		}
	}

	public void JCILHGGFGPD(bool JMIBAFKJDJF)
	{
		foreach (EKKPLCCGKOG value in KCNHHCOCNFM.Values)
		{
			value.FCHNNDCJJHO(JMIBAFKJDJF);
		}
	}
}
