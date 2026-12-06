using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DDJDPPBEBGM : JBLDELIMJME.GDKALPLFHLC
{
	[CompilerGenerated]
	private sealed class EMPMLPIJHID
	{
		public DFDGOHLMBAL item;

		public DDJDPPBEBGM _003C_003E4__this;

		public EMPMLPIJHID()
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

		internal void OKNDECJKFIP(GameObject gameObj)
		{
			_003C_003E4__this.JHFMOKNFGKF(item);
		}
	}

	private List<DFDGOHLMBAL> LLOHOOGHAPE = new List<DFDGOHLMBAL>();

	private JBLDELIMJME NENGOOHEDMN;

	private int DODEOAFNNKD;

	private DFDGOHLMBAL FBCJNNLKDEM;

	private List<DJINAHNHCPP> JPFCMHEDDEJ;

	private DFDGOHLMBAL HBBKNEAOJLE;

	private bool IBFAGJJHOOD;

	private HashSet<FHKMLCPKHBB> BLHPMOJFOKG = new HashSet<FHKMLCPKHBB>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private GFButton KGEOMFFGCLN;

	private Button NMLEDDFACCG;

	private RectTransform KNGFDEPDMFJ;

	private RectTransform HFGHFMJGDEH;

	private Image DFPALKFMADL;

	private VirtualListEx PHKPFJOBJFJ;

	private RectTransform OLAHEPKDKMA;

	private RectTransform AEJKHIPKDNJ;

	private CanvasGroup JELLPENAJCL;

	private MonoScrollerFadeManager LGLPHJJJALJ;

	private GFPSNavigableGrid NGGKNLHLKEK;

	public void IGBGCCDKINN(GameObject LLJMDMEOLKJ)
	{
		Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(5021);
	}

	public int LEIOGGBLFKO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		FHKMLCPKHBB fHKMLCPKHBB = new FHKMLCPKHBB(HFGHFMJGDEH);
		OONLPLPJHMF result = new OONLPLPJHMF
		{
			DNGMPHCIJAM = fHKMLCPKHBB.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = fHKMLCPKHBB
		};
		BLHPMOJFOKG.Add(fHKMLCPKHBB);
		return result;
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		if (HBBKNEAOJLE == null)
		{
			return;
		}
		if (JPFCMHEDDEJ == null)
		{
			JPFCMHEDDEJ = Singleton<MGBNOPPFPEK>.Instance.DPPOEHBDDNK(HBBKNEAOJLE.DLLNHEHNJLO);
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JPFCMHEDDEJ.Count)
		{
			return;
		}
		DJINAHNHCPP dJINAHNHCPP = JPFCMHEDDEJ.get_Item(JFDBEBMJNEE);
		if (dJINAHNHCPP == null)
		{
			return;
		}
		FHKMLCPKHBB fHKMLCPKHBB = (FHKMLCPKHBB)FDMMKGKDJHI.DMLAAAJAFLL;
		if (fHKMLCPKHBB == null)
		{
			LoggerHelper.Error("[ItemRenderer] renderData null!");
			return;
		}
		fHKMLCPKHBB.PKBKGFGNFBL(dJINAHNHCPP);
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(fHKMLCPKHBB.NBGAFOCMGCL());
		if (buttonEventTriggerListener != null)
		{
			buttonEventTriggerListener.onClick = MMHBFKKCKCJ;
			buttonEventTriggerListener.param = dJINAHNHCPP;
		}
	}

	public void PCDNAMDGCKH()
	{
	}

	public void LBCCEJJHPBL()
	{
		foreach (DFDGOHLMBAL item in LLOHOOGHAPE)
		{
			item?.BFGDLCJNHGK();
		}
		IBFAGJJHOOD = false;
		DNNLPENNJME();
	}

	[CompilerGenerated]
	private void DJJGFPLEHMD()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: true);
	}

	public void JHFMOKNFGKF(DFDGOHLMBAL OIAPNLFMIFI)
	{
		if (OIAPNLFMIFI == null)
		{
			return;
		}
		NGGKNLHLKEK?.DKLIENKLLPF();
		if (HBBKNEAOJLE != null)
		{
			if (OIAPNLFMIFI.DLLNHEHNJLO == HBBKNEAOJLE.DLLNHEHNJLO)
			{
				return;
			}
			HBBKNEAOJLE.APHONHMEMJG(JJBLGHEKMCD: false);
		}
		IBFAGJJHOOD = false;
		OIAPNLFMIFI.APHONHMEMJG(JJBLGHEKMCD: true);
		HBBKNEAOJLE = OIAPNLFMIFI;
		LBCCEJJHPBL();
	}

	public void NOJBIAGEPPN()
	{
		if (LLOHOOGHAPE == null)
		{
			return;
		}
		for (int i = 0; i < LLOHOOGHAPE.Count; i++)
		{
			DFDGOHLMBAL dFDGOHLMBAL = LLOHOOGHAPE.get_Item(i);
			if (dFDGOHLMBAL != null)
			{
				dFDGOHLMBAL.CKJPJBLGFNC();
				if (dFDGOHLMBAL.HGJCJACOFBD)
				{
					FBCJNNLKDEM = dFDGOHLMBAL;
					break;
				}
			}
		}
	}

	public void MMHBFKKCKCJ(GameObject LLJMDMEOLKJ)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(LLJMDMEOLKJ);
		if (buttonEventTriggerListener == null)
		{
			LoggerHelper.Error("[OnReceiveClick] itemBtn invalid!");
			return;
		}
		DJINAHNHCPP dJINAHNHCPP = (DJINAHNHCPP)buttonEventTriggerListener.param;
		if (dJINAHNHCPP == null)
		{
			LoggerHelper.Error("[OnReceiveClick] dailyData cast AchievementChallengeData error!");
			return;
		}
		List<uint> list = new List<uint> { dJINAHNHCPP.BJHIGAPDGBP };
		Singleton<MGBNOPPFPEK>.Instance.NHEKKADGINK(list.ToArray(), JKDCJPCOPMH);
	}

	public DDJDPPBEBGM(Transform IIHMKDNGOAA, JBLDELIMJME NENGOOHEDMN, int DODEOAFNNKD)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LLOHOOGHAPE = new List<DFDGOHLMBAL>();
		this.NENGOOHEDMN = NENGOOHEDMN;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = EHDPLOGKOKJ;
		MHCKECCEIAH.DCCGIKDBLPO(KGEOMFFGCLN).onClick = IGBGCCDKINN;
		this.DODEOAFNNKD = DODEOAFNNKD;
		PHKPFJOBJFJ.ABEOKLHACPO = IMEGMNLEKDE;
		FBCJNNLKDEM = null;
		PAJMOAMBHPK();
		JPFCMHEDDEJ = null;
		if (NGGKNLHLKEK != null)
		{
			EBPOFLJGDIC.BBHACHIMJDN(NGGKNLHLKEK.transform, () =>
			{
				this.NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: false);
			});
			EBPOFLJGDIC.LPFGCBMGACF(NGGKNLHLKEK.transform, () =>
			{
				this.NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: true);
			});
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		KGEOMFFGCLN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Store");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		KNGFDEPDMFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AchievementList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		PHKPFJOBJFJ = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_AchievementList");
		OLAHEPKDKMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabList");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		JELLPENAJCL = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_AchievementList");
		LGLPHJJJALJ = EBPOFLJGDIC.GMBACJEEACH<MonoScrollerFadeManager>("mMonoScrollerFadeManager_Content");
		NGGKNLHLKEK = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mNav_Content");
	}

	[CompilerGenerated]
	private void MDPBDDNMBCG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public void JKDCJPCOPMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF6*/;
			}, EGNEOBEKBEO: true));
		}
		else
		{
			Debug.Log("领取失败");
			IBFAGJJHOOD = false;
		}
	}

	public void DNNLPENNJME()
	{
		if (HBBKNEAOJLE == null)
		{
			return;
		}
		JPFCMHEDDEJ = Singleton<MGBNOPPFPEK>.Instance.DPPOEHBDDNK(HBBKNEAOJLE.DLLNHEHNJLO);
		if (JPFCMHEDDEJ == null)
		{
			LoggerHelper.Error($"[UpdateAchieveList] tag {HBBKNEAOJLE.DLLNHEHNJLO} invalid!");
			return;
		}
		List<uint> list = new List<uint>();
		PHKPFJOBJFJ.PLPAJEHLGFB = IBKHNIKNMJB;
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			DJINAHNHCPP dJINAHNHCPP = JPFCMHEDDEJ.get_Item(i);
			if (Singleton<MGBNOPPFPEK>.Instance.GOFLGPCOFCO(dJINAHNHCPP.BJHIGAPDGBP))
			{
				list.Add(dJINAHNHCPP.BJHIGAPDGBP);
			}
		}
		LGLPHJJJALJ.enabled = false;
		LGLPHJJJALJ.enabled = true;
		PHKPFJOBJFJ.content.anchoredPosition = Vector2.zero;
		PHKPFJOBJFJ.OOBMAFNFHCM();
		PHKPFJOBJFJ.NDHGHLJMJKB = JPFCMHEDDEJ.Count;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).param = list;
		LBACPLKOAKK(HBBKNEAOJLE.JPCDKDEOKMG);
	}

	public void BNMIMODLHDJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void FJCKNDEFDKB()
	{
		NOJBIAGEPPN();
		PAJMOAMBHPK();
		if (FBCJNNLKDEM != null)
		{
			JHFMOKNFGKF(FBCJNNLKDEM);
		}
		AGHHMENBCAK(IDJOLHPECMD: true);
		JELLPENAJCL.blocksRaycasts = true;
		NENGOOHEDMN.OOBMAFNFHCM();
	}

	public uint LFKPMFPILNF()
	{
		/*Error: Read out of bounds.*/;
	}

	public void LBACPLKOAKK(object DMLAAAJAFLL)
	{
		int num = Singleton<MGBNOPPFPEK>.Instance.EIGFFABDPFP();
		int num2 = Singleton<MGBNOPPFPEK>.Instance.DJPEEIEKJOC();
		ALECGJNLLNK.text = $"<color=#f26c1c>{num}</color>/{num2}";
		DFPALKFMADL.fillAmount = (float)num / (float)num2;
		HNPDKPBBNJF.BOCNBCKMHOI(AEJKHIPKDNJ, Singleton<MGBNOPPFPEK>.Instance.PJDOBIFHIMF());
	}

	public bool HCDKEKMLENA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void LCLBPPALKCI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF6*/;
	}

	public void GCOIBHGFMOC()
	{
		HBBKNEAOJLE = null;
		if (LLOHOOGHAPE != null)
		{
			for (int i = 0; i < LLOHOOGHAPE.Count; i++)
			{
				LLOHOOGHAPE.get_Item(i)?.GCOIBHGFMOC();
			}
		}
		if (BLHPMOJFOKG == null)
		{
			return;
		}
		foreach (FHKMLCPKHBB item in BLHPMOJFOKG)
		{
			item?.GCOIBHGFMOC();
		}
	}

	public void EHDPLOGKOKJ(GameObject LLJMDMEOLKJ)
	{
		uint[] array = Singleton<MGBNOPPFPEK>.Instance.MDLIABLNOCA();
		if (array != null && array.Length != 0)
		{
			if (!IBFAGJJHOOD)
			{
				IBFAGJJHOOD = true;
				Singleton<MGBNOPPFPEK>.Instance.NHEKKADGINK(array, JKDCJPCOPMH);
			}
		}
		else
		{
			IBFAGJJHOOD = false;
		}
	}

	private void PAJMOAMBHPK()
	{
		List<PEMMOHFFODA> list = Singleton<MGBNOPPFPEK>.Instance.MNEFIHBJODH();
		for (int i = 0; i < list.Count; i++)
		{
			EMPMLPIJHID CS_0024_003C_003E8__locals7 = new EMPMLPIJHID();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			PEMMOHFFODA pEMMOHFFODA = list.get_Item(i);
			if (i < LLOHOOGHAPE.Count)
			{
				LLOHOOGHAPE.get_Item(i).PKBKGFGNFBL(pEMMOHFFODA);
			}
			else
			{
				DFDGOHLMBAL dFDGOHLMBAL = new DFDGOHLMBAL(OLAHEPKDKMA);
				dFDGOHLMBAL.PKBKGFGNFBL(pEMMOHFFODA);
				LLOHOOGHAPE.Add(dFDGOHLMBAL);
			}
			CS_0024_003C_003E8__locals7.item = LLOHOOGHAPE.get_Item(i);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals7.item.BOGPGHEBCNM()).onClick = (GameObject gameObj) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JHFMOKNFGKF(CS_0024_003C_003E8__locals7.item);
			};
			if (pEMMOHFFODA.IHCHOJFOAAJ == DODEOAFNNKD)
			{
				JHFMOKNFGKF(CS_0024_003C_003E8__locals7.item);
				FBCJNNLKDEM = CS_0024_003C_003E8__locals7.item;
			}
		}
	}

	[CompilerGenerated]
	private void DDNIAJLAHML()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: false);
	}
}
