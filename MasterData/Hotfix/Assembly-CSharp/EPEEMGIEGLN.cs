using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EPEEMGIEGLN
{
	public class BJDHOCDDCAA
	{
		public uint IHCHOJFOAAJ;

		public uint INBEPFFJIJG;

		public OIJFLKHENML LIBJHDKCLGM;

		public GPJHOIEDJGH HGDCNNHOGIK;

		public BJDHOCDDCAA()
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

	public int AMBEGJFIDFJ;

	public Dictionary<uint, BJDHOCDDCAA> CBAKBCOCBJH = new Dictionary<uint, BJDHOCDDCAA>();

	public List<BJDHOCDDCAA> BBDDJFOGABC = new List<BJDHOCDDCAA>();

	public BGLPIEGMLGM LFCNFAODOGI;

	public List<BJDHOCDDCAA> MJBEIBBKNIN = new List<BJDHOCDDCAA>();

	public List<MJHJCPICCOD> CPFJIIBIPEJ = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Text DCLHIBHKHKB;

	private ScrollListChild FAALMOIFKAC;

	private Component GOHHAFLNAGG;

	private RectTransform GKDDENBLEGI;

	public void MHEEICBDOEE()
	{
		HNPDKPBBNJF.BGEOHDGJPOC(IIOABMACGMK);
		MJBEIBBKNIN = null;
		CBAKBCOCBJH.Clear();
		BBDDJFOGABC.Clear();
		if (CPFJIIBIPEJ == null)
		{
			return;
		}
		foreach (MJHJCPICCOD item in CPFJIIBIPEJ)
		{
			item.MHEEICBDOEE();
		}
		CPFJIIBIPEJ.Clear();
	}

	public EPEEMGIEGLN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void PKBKGFGNFBL(int AMBEGJFIDFJ)
	{
		this.AMBEGJFIDFJ = AMBEGJFIDFJ;
		LFCNFAODOGI = LKPKEOCIFAI.FPNGIGMFBFG.GetDataById(AMBEGJFIDFJ);
		MJBEIBBKNIN.Clear();
		CBAKBCOCBJH.Clear();
		BBDDJFOGABC.Clear();
		for (int i = 0; i < LFCNFAODOGI.EMPMEEGDDMO.OMLJOLDNBOE.Count; i++)
		{
			MJBEIBBKNIN.Add(new BJDHOCDDCAA
			{
				IHCHOJFOAAJ = LFCNFAODOGI.EMPMEEGDDMO.OMLJOLDNBOE[i],
				INBEPFFJIJG = LFCNFAODOGI.EMPMEEGDDMO.DNKINNAGKKE[i]
			});
		}
		foreach (uint item in LKPKEOCIFAI.PBHPNMFDOKE.GetDataById(AMBEGJFIDFJ).BJHIGAPDGBP)
		{
			foreach (KeyValuePair<uint, uint> item2 in LKPKEOCIFAI.GBCMHPCMLON.GetDataById(item).EMPMEEGDDMO)
			{
				MJBEIBBKNIN.Add(new BJDHOCDDCAA
				{
					IHCHOJFOAAJ = item2.Key,
					INBEPFFJIJG = item2.Value
				});
			}
		}
		foreach (BJDHOCDDCAA item3 in MJBEIBBKNIN)
		{
			if (CBAKBCOCBJH.ContainsKey(item3.IHCHOJFOAAJ))
			{
				CBAKBCOCBJH.get_Item(item3.IHCHOJFOAAJ).INBEPFFJIJG += item3.INBEPFFJIJG;
				continue;
			}
			BJDHOCDDCAA bJDHOCDDCAA = new BJDHOCDDCAA();
			bJDHOCDDCAA.IHCHOJFOAAJ = item3.IHCHOJFOAAJ;
			bJDHOCDDCAA.INBEPFFJIJG = item3.INBEPFFJIJG;
			bJDHOCDDCAA.LIBJHDKCLGM = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(item3.IHCHOJFOAAJ);
			bJDHOCDDCAA.HGDCNNHOGIK = LKPKEOCIFAI.KLPCFEOOLAF.GetDataById(bJDHOCDDCAA.LIBJHDKCLGM.PAPJDGEPNMB);
			CBAKBCOCBJH.Add(item3.IHCHOJFOAAJ, bJDHOCDDCAA);
		}
		BBDDJFOGABC = CBAKBCOCBJH.Values.ToList();
		BBDDJFOGABC.Sort((BJDHOCDDCAA a, BJDHOCDDCAA b) =>
		{
			if (a.HGDCNNHOGIK.LLHOLOLDGHL != b.HGDCNNHOGIK.LLHOLOLDGHL)
			{
				return b.HGDCNNHOGIK.LLHOLOLDGHL.CompareTo(a.HGDCNNHOGIK.LLHOLOLDGHL);
			}
			if (a.LIBJHDKCLGM.PAPJDGEPNMB != b.LIBJHDKCLGM.PAPJDGEPNMB)
			{
				return b.LIBJHDKCLGM.PAPJDGEPNMB.CompareTo(a.LIBJHDKCLGM.PAPJDGEPNMB);
			}
			return (a.LIBJHDKCLGM.LLHOLOLDGHL != b.LIBJHDKCLGM.LLHOLOLDGHL) ? a.LIBJHDKCLGM.LLHOLOLDGHL.CompareTo(b.LIBJHDKCLGM.LLHOLOLDGHL) : b.IHCHOJFOAAJ.CompareTo(a.IHCHOJFOAAJ);
		});
		BJDHOCDDCAA bJDHOCDDCAA2 = BBDDJFOGABC.FirstOrDefault((BJDHOCDDCAA item) => item.IHCHOJFOAAJ == 1015);
		if (bJDHOCDDCAA2 != null)
		{
			BBDDJFOGABC.Remove(bJDHOCDDCAA2);
			BBDDJFOGABC.Add(bJDHOCDDCAA2);
		}
		DCLHIBHKHKB.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(112048), AMBEGJFIDFJ.ToString());
		PCHJACLDKCP();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		GOHHAFLNAGG = EBPOFLJGDIC.GMBACJEEACH<Component>("mVirtualListEx_List");
		GKDDENBLEGI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Complete");
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PCHJACLDKCP()
	{
		int num = 1;
		bool flag = Singleton<MGPGAIFINMN>.Instance.EABELMJBJIH((uint)AMBEGJFIDFJ);
		for (int num2 = BBDDJFOGABC.Count - 1; num2 >= 0; num2--)
		{
			MJHJCPICCOD mJHJCPICCOD = ((CPFJIIBIPEJ.Count > num - 1) ? CPFJIIBIPEJ.get_Item(num - 1) : null);
			num++;
			if (mJHJCPICCOD == null)
			{
				mJHJCPICCOD = new MJHJCPICCOD(FAALMOIFKAC.transform, OCGOGGDCOFE: true);
				CPFJIIBIPEJ.Add(mJHJCPICCOD);
			}
			mJHJCPICCOD.OEFDOBHINHI(BBDDJFOGABC.get_Item(num2).IHCHOJFOAAJ, (int)BBDDJFOGABC.get_Item(num2).INBEPFFJIJG, 0L);
			mJHJCPICCOD.OEHACFHOMIH(flag);
			mJHJCPICCOD.EMEKLHGJJBL(BBDDJFOGABC.get_Item(num2).IHCHOJFOAAJ == 1015);
		}
		GKDDENBLEGI.gameObject.SetActive(flag);
	}
}
