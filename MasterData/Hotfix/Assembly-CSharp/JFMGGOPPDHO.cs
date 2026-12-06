using System.Collections.Generic;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JFMGGOPPDHO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BHAOKBCEIFM
	{
		public List<uint> BICHLBNJLDL;

		public BHAOKBCEIFM()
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

	private const int NKFKNGJDPCE = 903751;

	private const int BCNKEOGMECB = 903752;

	private List<JCFHFONLOLF> FMKLIFIKEOO = new List<JCFHFONLOLF>();

	private List<GNBGLFBKJND> IJOJEPKCNEK = new List<GNBGLFBKJND>();

	private readonly Dictionary<uint, uint> GABFFHHEGHL = new Dictionary<uint, uint>();

	private readonly Dictionary<int, int> HJMHGLMJJGH = new Dictionary<int, int>();

	private readonly Dictionary<int, int> FNLPBEIAJOL = new Dictionary<int, int>();

	private readonly Dictionary<int, int> JBMOPOOKKAH = new Dictionary<int, int>();

	private readonly Dictionary<int, int> GFLLPNLNGKL = new Dictionary<int, int>();

	private readonly Dictionary<int, int> HIGIGDOACNG = new Dictionary<int, int>();

	private int GFPEPJFBKKC;

	private LuaBindingNew EBPOFLJGDIC;

	private Button DCIBENLFOJL;

	private Button GDAFPBPJKPG;

	private Button HLBCLDBCECP;

	private Button EKLHLCICAGO;

	private SuperChatScrollerController JBOBDDPIHMG;

	private RectTransform LCJBOPKNICI;

	private Text ODBKPPCJABF;

	private int HKCFLAEJPJI()
	{
		return GFPEPJFBKKC;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCIBENLFOJL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_CloseBg");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HLBCLDBCECP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Cancel");
		EKLHLCICAGO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Confirm");
		JBOBDDPIHMG = EBPOFLJGDIC.GMBACJEEACH<SuperChatScrollerController>("mScroll_Content");
		LCJBOPKNICI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Tips");
		ODBKPPCJABF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tips");
	}

	private void MBGBDLPMPJE()
	{
		foreach (JCFHFONLOLF item in FMKLIFIKEOO)
		{
			if (item.HKCFLAEJPJI() <= 0)
			{
				item.ELKDEPCOLGO(BNHIHLCBMGB: false);
			}
		}
		HNAJGGKHIIF();
	}

	private void HNAJGGKHIIF()
	{
		IReadOnlyList<LoopListViewItem2ForChat> readOnlyList = JBOBDDPIHMG.LIEAFHPMJJP();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			if (readOnlyList.get_Item(i).DMLAAAJAFLL is GNBGLFBKJND gNBGLFBKJND)
			{
				gNBGLFBKJND.OLAPJHMODIH();
			}
		}
	}

	private static void FANDHAMDCEB(List<int> AMMMILOBPOE, int KFHKDLHKMLC)
	{
		if (!AMMMILOBPOE.Contains(KFHKDLHKMLC))
		{
			AMMMILOBPOE.Add(KFHKDLHKMLC);
		}
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = null;
		JBOBDDPIHMG.FNDPOPNPFMI = null;
		JBOBDDPIHMG.PLPAJEHLGFB = null;
	}

	private static void CINPOJPIKGD(List<int> AMMMILOBPOE)
	{
		if (AMMMILOBPOE.Count > 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(AMMMILOBPOE.get_Item(0)));
		}
	}

	private void HMMDLOCBCIO(JCFHFONLOLF NLNIODAMACF, List<int> AMMMILOBPOE)
	{
		foreach (GJFGFJBNDPM item in NLNIODAMACF.OLDCFFCHHMK)
		{
			CONGGCKOHHO(item, item.FAKCKFNIDBM, AMMMILOBPOE);
			if (item.NNEFJKEMBGN < item.FAKCKFNIDBM)
			{
				break;
			}
		}
		NLNIODAMACF.ELKDEPCOLGO(NLNIODAMACF.HKCFLAEJPJI() > 0);
	}

	private Dictionary<int, int> GHPOMGOAAOG(uint KOKKEMABOMA, int CCFNJIAIHMB)
	{
		HJMHGLMJJGH.Clear();
		foreach (KeyValuePair<uint, uint> item in GABFFHHEGHL)
		{
			HJMHGLMJJGH.set_Item((int)item.Key, (int)item.Value);
		}
		HJMHGLMJJGH.set_Item((int)KOKKEMABOMA, CCFNJIAIHMB);
		FNLPBEIAJOL.Clear();
		DGCMMKNMKAJ.OLBIIIPNHLJ(HJMHGLMJJGH, FNLPBEIAJOL);
		JBMOPOOKKAH.Clear();
		if (!DGCMMKNMKAJ.HHKPMDHFNCA(FNLPBEIAJOL, JBMOPOOKKAH))
		{
			return null;
		}
		return JBMOPOOKKAH;
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		IKKMNCBICKF();
		JBOBDDPIHMG.FHFAPLPACHG(FMKLIFIKEOO.Count);
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		for (int i = 0; i < IJOJEPKCNEK.Count; i++)
		{
			IJOJEPKCNEK.get_Item(i).MHEEICBDOEE();
		}
		IJOJEPKCNEK.Clear();
		base.FALCDMCOLAO();
	}

	private int CCDLJJLDJFI(uint KOKKEMABOMA, Dictionary<int, int> KFEIIHIONBF)
	{
		GFLLPNLNGKL.Clear();
		GFLLPNLNGKL.set_Item((int)KOKKEMABOMA, 1);
		HIGIGDOACNG.Clear();
		DGCMMKNMKAJ.OLBIIIPNHLJ(GFLLPNLNGKL, HIGIGDOACNG);
		int num = 0;
		foreach (KeyValuePair<int, int> item in KFEIIHIONBF)
		{
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(item.Key);
			if (oIJFLKHENML == null)
			{
				continue;
			}
			int num2;
			if (LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(oIJFLKHENML.PAPJDGEPNMB).HIOLAOAHEHF == 1)
			{
				num2 = (HIGIGDOACNG.TryGetValue(item.Key, out var value) ? value : 0);
			}
			else
			{
				num2 = 0;
				foreach (KeyValuePair<int, int> item2 in HIGIGDOACNG)
				{
					OIJFLKHENML oIJFLKHENML2 = HOMJKCMHFCE.OMFPOKKFHHO(item2.Key);
					if (oIJFLKHENML2 != null && oIJFLKHENML2.PAPJDGEPNMB == oIJFLKHENML.PAPJDGEPNMB)
					{
						num2 += item2.Value;
					}
				}
			}
			if (num2 <= 0)
			{
				return int.MaxValue;
			}
			num = Mathf.Max(num, Mathf.CeilToInt((float)item.Value / (float)num2));
		}
		return num;
	}

	private void GIEKCOCIJOH(JCFHFONLOLF NLNIODAMACF)
	{
		foreach (GJFGFJBNDPM item in NLNIODAMACF.OLDCFFCHHMK)
		{
			OAOFCNCINJF(item, item.NNEFJKEMBGN);
		}
		NLNIODAMACF.ELKDEPCOLGO(BNHIHLCBMGB: false);
	}

	private void LINPHCCGFEN(GJFGFJBNDPM DMLAAAJAFLL, int POCEMJKNCJO)
	{
		int nNEFJKEMBGN = DMLAAAJAFLL.NNEFJKEMBGN;
		if (nNEFJKEMBGN != POCEMJKNCJO)
		{
			DMLAAAJAFLL.NNEFJKEMBGN = POCEMJKNCJO;
			GFPEPJFBKKC += POCEMJKNCJO - nNEFJKEMBGN;
			if (POCEMJKNCJO > 0)
			{
				GABFFHHEGHL.set_Item(DMLAAAJAFLL.FENDEFKPEFH.IHCHOJFOAAJ, (uint)POCEMJKNCJO);
			}
			else
			{
				GABFFHHEGHL.Remove(DMLAAAJAFLL.FENDEFKPEFH.IHCHOJFOAAJ);
			}
		}
	}

	private void PPGDAGAMHFG(GJFGFJBNDPM DMLAAAJAFLL, int BAFCAECDAJF)
	{
		if (OAOFCNCINJF(DMLAAAJAFLL, BAFCAECDAJF))
		{
			DMLAAAJAFLL.BJHCINKIEBB?.ELKDEPCOLGO(BNHIHLCBMGB: false);
			MBGBDLPMPJE();
		}
	}

	private void GKLOCCJHCMN(LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		GNBGLFBKJND gNBGLFBKJND = new GNBGLFBKJND(OIAPNLFMIFI.transform);
		gNBGLFBKJND.LPGHBBNLIFA(KMBCFIMHFMN, OBIKNNCJCOM, PPGDAGAMHFG, JBOBDDPIHMG.PJDIBFNAAMB);
		OIAPNLFMIFI.DMLAAAJAFLL = gNBGLFBKJND;
		IJOJEPKCNEK.Add(gNBGLFBKJND);
	}

	private void OBIKNNCJCOM(GJFGFJBNDPM DMLAAAJAFLL, int LOLCHHKOLIP)
	{
		List<int> aMMMILOBPOE = new List<int>();
		if (CONGGCKOHHO(DMLAAAJAFLL, LOLCHHKOLIP, aMMMILOBPOE))
		{
			if (DMLAAAJAFLL.BJHCINKIEBB != null && DMLAAAJAFLL.BJHCINKIEBB.LLKBMEJMKIG())
			{
				DMLAAAJAFLL.BJHCINKIEBB.ELKDEPCOLGO(BNHIHLCBMGB: true);
			}
			MBGBDLPMPJE();
		}
		CINPOJPIKGD(aMMMILOBPOE);
	}

	private void FOLNLNJKBCA()
	{
		FMKLIFIKEOO.Clear();
		GABFFHHEGHL.Clear();
		GFPEPJFBKKC = 0;
		if (!(MMCIMBBDCPD.CEGOMBCLFEM is BHAOKBCEIFM { BICHLBNJLDL: var bICHLBNJLDL }))
		{
			return;
		}
		Dictionary<uint, JCFHFONLOLF> dictionary = new Dictionary<uint, JCFHFONLOLF>();
		foreach (uint item2 in bICHLBNJLDL)
		{
			MMLMEFGGGFA dataById = LKPKEOCIFAI.ADKMHFKBLHB.GetDataById(item2);
			if (dataById == null)
			{
				continue;
			}
			OIJFLKHENML dataById2 = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item2);
			if (dataById2 == null)
			{
				continue;
			}
			int num = Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(item2, MDNIILLFDAD: false, 0L);
			if (num <= 0)
			{
				continue;
			}
			if (!dictionary.TryGetValue(dataById.CIBEBLIKFNH, out var value))
			{
				GBOLMMHBEND dataById3 = LKPKEOCIFAI.ODLCLCBPIPI.GetDataById(dataById.CIBEBLIKFNH);
				if (dataById3 == null)
				{
					continue;
				}
				value = new JCFHFONLOLF
				{
					DEFNBHAHBOM = dataById3
				};
				dictionary.Add(dataById.CIBEBLIKFNH, value);
				FMKLIFIKEOO.Add(value);
			}
			GJFGFJBNDPM item = new GJFGFJBNDPM
			{
				BJHCINKIEBB = value,
				FENDEFKPEFH = dataById2,
				FAKCKFNIDBM = num
			};
			value.OLDCFFCHHMK.Add(item);
		}
		FMKLIFIKEOO.Sort((JCFHFONLOLF l, JCFHFONLOLF r) => l.DEFNBHAHBOM.GGHLJDGKJOH.CompareTo(r.DEFNBHAHBOM.GGHLJDGKJOH));
		foreach (JCFHFONLOLF item3 in FMKLIFIKEOO)
		{
			item3.OLDCFFCHHMK.Sort((GJFGFJBNDPM l, GJFGFJBNDPM r) =>
			{
				int num2 = l.FENDEFKPEFH.HDLBLNMJEIF.CompareTo(r.FENDEFKPEFH.HDLBLNMJEIF);
				if (num2 == 0)
				{
					num2 = l.FENDEFKPEFH.IHCHOJFOAAJ.CompareTo(r.FENDEFKPEFH.IHCHOJFOAAJ);
				}
				return num2;
			});
		}
	}

	public JFMGGOPPDHO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private bool CONGGCKOHHO(GJFGFJBNDPM DMLAAAJAFLL, int LOLCHHKOLIP, List<int> AMMMILOBPOE)
	{
		if (LOLCHHKOLIP <= 0)
		{
			return false;
		}
		int num = Mathf.Min(DMLAAAJAFLL.NNEFJKEMBGN + LOLCHHKOLIP, DMLAAAJAFLL.FAKCKFNIDBM);
		int b = (int)LKPKEOCIFAI.HJEOEEHIBHG.KABGAPGLFJL - GFPEPJFBKKC + DMLAAAJAFLL.NNEFJKEMBGN;
		int num2 = Mathf.Min(num, b);
		if (num2 <= DMLAAAJAFLL.NNEFJKEMBGN)
		{
			if (num > DMLAAAJAFLL.NNEFJKEMBGN)
			{
				FANDHAMDCEB(AMMMILOBPOE, 903752);
			}
			return false;
		}
		Dictionary<int, int> dictionary = GHPOMGOAAOG(DMLAAAJAFLL.FENDEFKPEFH.IHCHOJFOAAJ, num2);
		if (dictionary == null)
		{
			LINPHCCGFEN(DMLAAAJAFLL, num2);
			if (num2 < num)
			{
				FANDHAMDCEB(AMMMILOBPOE, 903752);
			}
			return true;
		}
		FANDHAMDCEB(AMMMILOBPOE, 903751);
		if (num2 < num)
		{
			FANDHAMDCEB(AMMMILOBPOE, 903752);
		}
		int num3 = num2 - CCDLJJLDJFI(DMLAAAJAFLL.FENDEFKPEFH.IHCHOJFOAAJ, dictionary);
		if (num3 <= DMLAAAJAFLL.NNEFJKEMBGN)
		{
			return false;
		}
		LINPHCCGFEN(DMLAAAJAFLL, num3);
		return true;
	}

	private void IFIBHFNAELA(GameObject ILBHDFODPJI)
	{
		if (HKCFLAEJPJI() <= 0)
		{
			PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(1122));
			return;
		}
		Singleton<EEDEOLNDCFF>.Instance.FAEKFPOOIHO(GABFFHHEGHL, (int errorCode) =>
		{
			if (errorCode.PDGJBGCPCDD())
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		});
		OBBAHOMKLNP();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(DCIBENLFOJL).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(GDAFPBPJKPG).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(HLBCLDBCECP).onClick = JDCDBANLCCB;
		MHCKECCEIAH.DCCGIKDBLPO(EKLHLCICAGO).onClick = IFIBHFNAELA;
		JBOBDDPIHMG.FNDPOPNPFMI = GKLOCCJHCMN;
		JBOBDDPIHMG.PLPAJEHLGFB = LHHHPBKIBJF;
	}

	private void JDCDBANLCCB(GameObject ILBHDFODPJI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = 8;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		BAPLPIKFMKH();
		FOLNLNJKBCA();
	}

	private bool OAOFCNCINJF(GJFGFJBNDPM DMLAAAJAFLL, int BAFCAECDAJF)
	{
		if (DMLAAAJAFLL.NNEFJKEMBGN <= 0 || BAFCAECDAJF <= 0)
		{
			return false;
		}
		LINPHCCGFEN(DMLAAAJAFLL, Mathf.Max(0, DMLAAAJAFLL.NNEFJKEMBGN - BAFCAECDAJF));
		return true;
	}

	private void KMBCFIMHFMN(JCFHFONLOLF OKPIGCJIMLI)
	{
		if (OKPIGCJIMLI != null)
		{
			List<int> aMMMILOBPOE = new List<int>();
			if (OKPIGCJIMLI.OJGNKHMKCDF)
			{
				GIEKCOCIJOH(OKPIGCJIMLI);
			}
			else
			{
				HMMDLOCBCIO(OKPIGCJIMLI, aMMMILOBPOE);
			}
			CINPOJPIKGD(aMMMILOBPOE);
			MBGBDLPMPJE();
		}
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopListViewItem2ForChat OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI.DMLAAAJAFLL is GNBGLFBKJND gNBGLFBKJND)
		{
			gNBGLFBKJND.PKBKGFGNFBL(FMKLIFIKEOO.get_Item(JFDBEBMJNEE));
		}
	}

	private void IKKMNCBICKF()
	{
		List<int> list = new List<int>();
		bool eCACABAAFDJ = false;
		foreach (JCFHFONLOLF item in FMKLIFIKEOO)
		{
			list.Clear();
			HMMDLOCBCIO(item, list);
			if (list.Contains(903751))
			{
				item.GBAHFMJDMEJ(HOMJKCMHFCE.OEFJKLGKDEC(903751));
			}
			if (list.Contains(903752))
			{
				eCACABAAFDJ = true;
			}
		}
		ODBKPPCJABF.text = HOMJKCMHFCE.OEFJKLGKDEC(903752);
		LCJBOPKNICI.gameObject.JMHGAPHAOEO(eCACABAAFDJ);
	}
}
