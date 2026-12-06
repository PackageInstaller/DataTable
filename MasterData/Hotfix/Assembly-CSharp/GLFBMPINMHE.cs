using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GLFBMPINMHE : JBLDELIMJME.GDKALPLFHLC
{
	[CompilerGenerated]
	private sealed class OPAHJLBIENN
	{
		public LJEMKOFNGPL tabItem;

		public GLFBMPINMHE _003C_003E4__this;

		internal void OKNDECJKFIP(GameObject go)
		{
			_003C_003E4__this.JHFMOKNFGKF(tabItem);
		}

		public OPAHJLBIENN()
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

	private int DODEOAFNNKD;

	private List<LJEMKOFNGPL> OIPPPLJHFBI = new List<LJEMKOFNGPL>();

	private LJEMKOFNGPL HBBKNEAOJLE;

	private JBLDELIMJME NENGOOHEDMN;

	private LJEMKOFNGPL FBCJNNLKDEM;

	private HashSet<PAHKGHKFAPC> FMBBACFOJLO = new HashSet<PAHKGHKFAPC>();

	private bool IBFAGJJHOOD;

	private List<DBLBIMMFHMH> JPFCMHEDDEJ;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ALECGJNLLNK;

	private Image DFPALKFMADL;

	private RectTransform KNGFDEPDMFJ;

	private RectTransform HFGHFMJGDEH;

	private Button NMLEDDFACCG;

	private VirtualListEx PHKPFJOBJFJ;

	private RectTransform OLAHEPKDKMA;

	private MonoScrollerFadeManager LGLPHJJJALJ;

	private RectTransform AEJKHIPKDNJ;

	private CanvasGroup JELLPENAJCL;

	private GFPSNavigableGrid NGGKNLHLKEK;

	private void LBCCEJJHPBL()
	{
		foreach (LJEMKOFNGPL item in OIPPPLJHFBI)
		{
			item?.BFGDLCJNHGK();
		}
		IBFAGJJHOOD = false;
		DNNLPENNJME();
	}

	private void PAJMOAMBHPK()
	{
		if (OIPPPLJHFBI == null)
		{
			OIPPPLJHFBI = new List<LJEMKOFNGPL>();
		}
		List<HFNGFKHEJMG> list = Singleton<MGBNOPPFPEK>.Instance.LCMHBPECADB();
		for (int i = OIPPPLJHFBI.Count; i < list.Count; i++)
		{
			OIPPPLJHFBI.Add(null);
		}
		for (int j = 0; j < list.Count; j++)
		{
			OPAHJLBIENN CS_0024_003C_003E8__locals7 = new OPAHJLBIENN();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			HFNGFKHEJMG hFNGFKHEJMG = list.get_Item(j);
			if (OIPPPLJHFBI.get_Item(j) != null)
			{
				OIPPPLJHFBI.get_Item(j).PKBKGFGNFBL(hFNGFKHEJMG);
			}
			else
			{
				LJEMKOFNGPL lJEMKOFNGPL = new LJEMKOFNGPL(OLAHEPKDKMA);
				lJEMKOFNGPL.PKBKGFGNFBL(hFNGFKHEJMG);
				OIPPPLJHFBI.set_Item(j, lJEMKOFNGPL);
			}
			CS_0024_003C_003E8__locals7.tabItem = OIPPPLJHFBI.get_Item(j);
			MHCKECCEIAH.DCCGIKDBLPO(CS_0024_003C_003E8__locals7.tabItem.BOGPGHEBCNM()).onClick = (GameObject go) =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.JHFMOKNFGKF(CS_0024_003C_003E8__locals7.tabItem);
			};
			if (hFNGFKHEJMG.IHCHOJFOAAJ == DODEOAFNNKD)
			{
				JHFMOKNFGKF(CS_0024_003C_003E8__locals7.tabItem);
				FBCJNNLKDEM = CS_0024_003C_003E8__locals7.tabItem;
			}
		}
	}

	public void LCLBPPALKCI()
	{
		LBCCEJJHPBL();
	}

	[CompilerGenerated]
	private void MDPBDDNMBCG()
	{
		LBCCEJJHPBL();
	}

	private void IBKHNIKNMJB(int JFDBEBMJNEE, OONLPLPJHMF FDMMKGKDJHI)
	{
		if (HBBKNEAOJLE == null)
		{
			LoggerHelper.Error("[ItemRenderer] curTagItem null!");
			return;
		}
		if (JPFCMHEDDEJ == null)
		{
			JPFCMHEDDEJ = Singleton<MGBNOPPFPEK>.Instance.MNPFOBOPAJM(HBBKNEAOJLE.DLLNHEHNJLO);
		}
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= JPFCMHEDDEJ.Count)
		{
			return;
		}
		DBLBIMMFHMH dBLBIMMFHMH = JPFCMHEDDEJ.get_Item(JFDBEBMJNEE);
		if (dBLBIMMFHMH != null)
		{
			PAHKGHKFAPC pAHKGHKFAPC = (PAHKGHKFAPC)FDMMKGKDJHI.DMLAAAJAFLL;
			pAHKGHKFAPC.PKBKGFGNFBL(dBLBIMMFHMH);
			ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(pAHKGHKFAPC.HMLGIBKEEOI());
			if (buttonEventTriggerListener != null)
			{
				buttonEventTriggerListener.onClick = GNJBGDMLEOF;
				buttonEventTriggerListener.param = dBLBIMMFHMH;
			}
			ButtonEventTriggerListener buttonEventTriggerListener2 = MHCKECCEIAH.DCCGIKDBLPO(pAHKGHKFAPC.NBGAFOCMGCL());
			if (buttonEventTriggerListener2 != null)
			{
				buttonEventTriggerListener2.onClick = MMHBFKKCKCJ;
				buttonEventTriggerListener2.param = dBLBIMMFHMH;
			}
		}
	}

	public void PCDNAMDGCKH()
	{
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
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		KNGFDEPDMFJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AchievementList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		NMLEDDFACCG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnReceive");
		PHKPFJOBJFJ = EBPOFLJGDIC.GMBACJEEACH<VirtualListEx>("mVirtualListEx_AchievementList");
		OLAHEPKDKMA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LeftTabList");
		LGLPHJJJALJ = EBPOFLJGDIC.GMBACJEEACH<MonoScrollerFadeManager>("mMonoScrollerFadeManager_Content");
		AEJKHIPKDNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Action");
		JELLPENAJCL = EBPOFLJGDIC.GMBACJEEACH<CanvasGroup>("mCanvas_AchievementList");
		NGGKNLHLKEK = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mNav_Content");
	}

	public void BNMIMODLHDJ()
	{
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void MMHBFKKCKCJ(GameObject LLJMDMEOLKJ)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(LLJMDMEOLKJ);
		if (buttonEventTriggerListener == null)
		{
			LoggerHelper.Error("[OnReceiveClick] click btn null!");
			return;
		}
		DBLBIMMFHMH dBLBIMMFHMH = (DBLBIMMFHMH)buttonEventTriggerListener.param;
		if (dBLBIMMFHMH == null)
		{
			LoggerHelper.Error("[OnReceiveClick] btn param AchieveCmdData null!");
			return;
		}
		uint[] iHCHOJFOAAJ = new uint[1] { dBLBIMMFHMH.BJHIGAPDGBP };
		Singleton<MGBNOPPFPEK>.Instance.CPDJPDMOCMF(iHCHOJFOAAJ, JKDCJPCOPMH);
	}

	public bool HCDKEKMLENA()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void DJJGFPLEHMD()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: true);
	}

	private void JKDCJPCOPMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.EIHKBNCHOHM)
			{
				Action fGFAEDLPNDI = () =>
				{
					LBCCEJJHPBL();
				};
				BKOCEAKNIHO.BBFMIHHBNBB bBFMIHHBNBB = new BKOCEAKNIHO.BBFMIHHBNBB();
				bBFMIHHBNBB.NCKJEFLCKJB = BKOCEAKNIHO.HJNNBCGFBMN.CommanderLevelUp;
				bBFMIHHBNBB.FGFAEDLPNDI = fGFAEDLPNDI;
				bBFMIHHBNBB.BNMFGGKBIDC = true;
				bBFMIHHBNBB.NMJBCPNMOOA = true;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComCommanderLvUpPanelV2, bBFMIHHBNBB);
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(new PBAGCMJFFDJ(null, () =>
				{
					LBCCEJJHPBL();
				}, EGNEOBEKBEO: true));
			}
		}
		else
		{
			IBFAGJJHOOD = false;
		}
	}

	[CompilerGenerated]
	private void DDNIAJLAHML()
	{
		NENGOOHEDMN?.DPOGBMIGHCB(ECACABAAFDJ: false);
	}

	private void DNNLPENNJME()
	{
		JPFCMHEDDEJ = Singleton<MGBNOPPFPEK>.Instance.MNPFOBOPAJM(HBBKNEAOJLE.DLLNHEHNJLO);
		List<uint> list = new List<uint>();
		PHKPFJOBJFJ.PLPAJEHLGFB = IBKHNIKNMJB;
		for (int i = 0; i < JPFCMHEDDEJ.Count; i++)
		{
			DBLBIMMFHMH dBLBIMMFHMH = JPFCMHEDDEJ.get_Item(i);
			if (dBLBIMMFHMH.ANCLLGMIGPE && !dBLBIMMFHMH.EDLALKJILIH)
			{
				list.Add(dBLBIMMFHMH.BJHIGAPDGBP);
			}
		}
		LGLPHJJJALJ.enabled = false;
		LGLPHJJJALJ.enabled = true;
		PHKPFJOBJFJ.content.anchoredPosition = Vector2.zero;
		PHKPFJOBJFJ.OOBMAFNFHCM();
		PHKPFJOBJFJ.NDHGHLJMJKB = JPFCMHEDDEJ.Count;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).param = list;
		LBACPLKOAKK();
	}

	public void JHFMOKNFGKF(LJEMKOFNGPL OIAPNLFMIFI)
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

	[CompilerGenerated]
	private void FCMFCCCEGGO()
	{
		LBCCEJJHPBL();
	}

	public void GCOIBHGFMOC()
	{
		HBBKNEAOJLE = null;
		if (FMBBACFOJLO != null)
		{
			foreach (PAHKGHKFAPC item in FMBBACFOJLO)
			{
				item?.GCOIBHGFMOC();
			}
			FMBBACFOJLO.Clear();
		}
		if (OIPPPLJHFBI != null)
		{
			for (int i = 0; i < OIPPPLJHFBI.Count; i++)
			{
				OIPPPLJHFBI.get_Item(i)?.GCOIBHGFMOC();
			}
			OIPPPLJHFBI.Clear();
		}
	}

	private void GNJBGDMLEOF(GameObject LLJMDMEOLKJ)
	{
		ButtonEventTriggerListener buttonEventTriggerListener = MHCKECCEIAH.DCCGIKDBLPO(LLJMDMEOLKJ);
		if (buttonEventTriggerListener == null)
		{
			LoggerHelper.Error("[OnGotoClick] click btn null!");
			return;
		}
		DBLBIMMFHMH dBLBIMMFHMH = (DBLBIMMFHMH)buttonEventTriggerListener.param;
		if (dBLBIMMFHMH == null)
		{
			LoggerHelper.Error("[OnGotoClick] btn param AchieveCmdData null!");
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(dBLBIMMFHMH.NJIBNLIEJJH);
		}
	}

	public int LEIOGGBLFKO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private OONLPLPJHMF IMEGMNLEKDE()
	{
		PAHKGHKFAPC pAHKGHKFAPC = new PAHKGHKFAPC(HFGHFMJGDEH);
		OONLPLPJHMF result = new OONLPLPJHMF
		{
			DNGMPHCIJAM = pAHKGHKFAPC.IIOABMACGMK.gameObject,
			DMLAAAJAFLL = pAHKGHKFAPC
		};
		FMBBACFOJLO.Add(pAHKGHKFAPC);
		return result;
	}

	private void NOJBIAGEPPN()
	{
		if (OIPPPLJHFBI == null)
		{
			return;
		}
		foreach (LJEMKOFNGPL item in OIPPPLJHFBI)
		{
			if (item != null)
			{
				item.CKJPJBLGFNC();
				if (item.HGJCJACOFBD)
				{
					FBCJNNLKDEM = item;
					break;
				}
			}
		}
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
		NENGOOHEDMN?.OOBMAFNFHCM();
	}

	public GLFBMPINMHE(Transform IIHMKDNGOAA, JBLDELIMJME NENGOOHEDMN, int DODEOAFNNKD)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		OIPPPLJHFBI = new List<LJEMKOFNGPL>();
		this.NENGOOHEDMN = NENGOOHEDMN;
		this.DODEOAFNNKD = DODEOAFNNKD;
		MHCKECCEIAH.DCCGIKDBLPO(NMLEDDFACCG).onClick = EHDPLOGKOKJ;
		PHKPFJOBJFJ.ABEOKLHACPO = IMEGMNLEKDE;
		FBCJNNLKDEM = null;
		HBBKNEAOJLE = null;
		PAJMOAMBHPK();
		IBFAGJJHOOD = false;
		FMBBACFOJLO = new HashSet<PAHKGHKFAPC>();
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

	public void EHDPLOGKOKJ(GameObject LLJMDMEOLKJ)
	{
		uint[] array = Singleton<MGBNOPPFPEK>.Instance.EEIEFCNLEOJ();
		if (array != null && array.Length != 0)
		{
			if (!IBFAGJJHOOD)
			{
				IBFAGJJHOOD = true;
				Singleton<MGBNOPPFPEK>.Instance.CPDJPDMOCMF(array, JKDCJPCOPMH);
			}
		}
		else
		{
			IBFAGJJHOOD = false;
		}
	}

	private void LBACPLKOAKK()
	{
		int num = Singleton<MGBNOPPFPEK>.Instance.HMKBDJCFFAG();
		int num2 = Singleton<MGBNOPPFPEK>.Instance.PMMLPCLGFPM();
		ALECGJNLLNK.text = $"<color=#f26c1c>{num}</color>/{num2}";
		DFPALKFMADL.fillAmount = (float)num / (float)num2;
		HNPDKPBBNJF.BOCNBCKMHOI(AEJKHIPKDNJ, Singleton<MGBNOPPFPEK>.Instance.MMHKPEPPICO());
	}

	public uint LFKPMFPILNF()
	{
		/*Error: Read out of bounds.*/;
	}
}
