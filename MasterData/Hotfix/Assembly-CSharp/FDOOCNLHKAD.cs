using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDOOCNLHKAD
{
	[CompilerGenerated]
	private sealed class BGMLNOJLMOL
	{
		public Action callback;

		internal void PCAOHCGAKFN(object o)
		{
			callback?.Invoke();
		}

		public BGMLNOJLMOL()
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
	private sealed class KDKMLECEMLP
	{
		public FDOOCNLHKAD _003C_003E4__this;

		public bool isBoss;

		internal void MFPIFHKDKBN()
		{
			_003C_003E4__this.FLEIPGGKKJL.SetBool(NOHCHDKMGFH, isBoss);
		}

		public KDKMLECEMLP()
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
	private sealed class NKGIKJJINLC
	{
		public FDOOCNLHKAD _003C_003E4__this;

		public Action action;

		public int count;

		internal void CFOGNGCMFEH(object o)
		{
			_003C_003E4__this.KNLKJFKJEED(action, count + 1);
		}

		public NKGIKJJINLC()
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

	private static readonly int NOHCHDKMGFH = Animator.StringToHash("Boss");

	private static readonly float MHNLELMDLHI = 0.2f;

	private static readonly float NBHPGHOLNKF = 0.1f + MHNLELMDLHI;

	private static readonly float CNKIIBFLACO = 0.2f + MHNLELMDLHI;

	private bool MCNFCDHBIKG;

	private bool OHKPLNDFPPC;

	private bool GJBFALGEICP;

	private ELFHGMIKNKC ILMNAOIDGIL;

	private PNNLADICLEM NEEBPPIPBBP;

	private Action LCFOKDFLPPJ;

	private List<AKJCBLLPJKL> GCEBILNKABO = new List<AKJCBLLPJKL>();

	private UIGuildWarWorldQuestPanelAnimParam OKECOHOBLHN;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private RectTransform HDNOCBKKKCH;

	private RectTransform HCCCMKBBEIF;

	private Animator FLEIPGGKKJL;

	private GFButton FIBJMEGKNOA;

	private Image GBPKIOJKBPO;

	private Text FNBKGMBHIEG;

	private UICountdown JPGBCPLJBAD;

	private Text NMKAEOOJCOO;

	private ScrollListChild AOGDPBKHKLH;

	private RectTransform JEBCEHIOMLB;

	private Text DJOMEDIMLFC;

	private RectTransform NFKIDPLLFGA;

	private RectTransform ICFOGKGLKPA;

	private GFButton CLGCPGOHAND;

	public bool PCPFALMGEFF => Singleton<DJPFBGFCPHG>.Instance.NKJAMLPNIJL(EIPLMDGPOJH());

	public void AGHHMENBCAK(bool JMIBAFKJDJF)
	{
		IIOABMACGMK.KJKHOEOBEPE(JMIBAFKJDJF);
	}

	public bool OEEANKAJDLH()
	{
		return !FIBJMEGKNOA.interactable;
	}

	public bool HIIEBPJCGFN()
	{
		return GJBFALGEICP;
	}

	public void IHPGHGFIOJE(bool JMIBAFKJDJF)
	{
		OHKPLNDFPPC = JMIBAFKJDJF;
		ICFOGKGLKPA.KJKHOEOBEPE(OHKPLNDFPPC && !OEEANKAJDLH());
	}

	public void AOACLKENCMK(bool PFHIENGBDJC)
	{
		KDKMLECEMLP CS_0024_003C_003E8__locals4 = new KDKMLECEMLP();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.isBoss = PFHIENGBDJC;
		KNLKJFKJEED(() =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.FLEIPGGKKJL.SetBool(NOHCHDKMGFH, CS_0024_003C_003E8__locals4.isBoss);
		});
	}

	public void BNGNMFOBNLC(bool HPACDJGFHPC)
	{
		MCNFCDHBIKG = HPACDJGFHPC;
		NFKIDPLLFGA.KJKHOEOBEPE(MCNFCDHBIKG);
		DJOMEDIMLFC.KJKHOEOBEPE(!MCNFCDHBIKG);
		FIBJMEGKNOA.transition = ((!HPACDJGFHPC) ? Selectable.Transition.Animation : Selectable.Transition.None);
		FIBJMEGKNOA.interactable = !MCNFCDHBIKG;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
		{
			FLEIPGGKKJL.SetTrigger("Normal");
		});
	}

	[CompilerGenerated]
	private void FACLGMHFLKB(GameObject BPHHALPPCME)
	{
		LCFOKDFLPPJ?.Invoke();
	}

	public void OOBMAFNFHCM()
	{
		if (NEEBPPIPBBP == null)
		{
			IHPGHGFIOJE(JMIBAFKJDJF: false);
			MKHOMKGKKHK(JMIBAFKJDJF: false);
			return;
		}
		PNNLADICLEM pNNLADICLEM = Singleton<DJPFBGFCPHG>.Instance.LCKFIFJKEGD();
		IHPGHGFIOJE(NEEBPPIPBBP.IHCHOJFOAAJ == (pNNLADICLEM?.IHCHOJFOAAJ ?? 0));
		ODCGBBDLNKE();
		if (FLEIPGGKKJL.gameObject.activeInHierarchy)
		{
			AOACLKENCMK(NEEBPPIPBBP.PAPJDGEPNMB == 2);
		}
		List<uint> list = Singleton<DJPFBGFCPHG>.Instance.MLCLIOEOJMB(NEEBPPIPBBP.IHCHOJFOAAJ);
		MKHOMKGKKHK(!OEEANKAJDLH() && list.Count > 0);
	}

	public FDOOCNLHKAD(Transform IIHMKDNGOAA, UIGuildWarWorldQuestPanelAnimParam HAPPCPPFGPE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		AGHHMENBCAK(JMIBAFKJDJF: true);
		OKECOHOBLHN = HAPPCPPFGPE;
		FLEIPGGKKJL.keepAnimatorControllerStateOnDisable = true;
		AOACLKENCMK(PFHIENGBDJC: false);
		JKNLCEFKOAF(KAINCCDPAMN: false);
		MKHOMKGKKHK(JMIBAFKJDJF: false);
		NACJGPJCCJF(null);
		ButtonEventTriggerListener.GMBACJEEACH(FIBJMEGKNOA).onClick = (GameObject BPHHALPPCME) =>
		{
			LCFOKDFLPPJ?.Invoke();
		};
		ButtonEventTriggerListener.GMBACJEEACH(CLGCPGOHAND).onClick = (GameObject BPHHALPPCME) =>
		{
			List<uint> list = NEEBPPIPBBP.DOKDIDPJEKI.ToList();
			list.Sort();
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBuffDetailsDialog, new OLHAJGINKGM.CPIIIGMNIJM
			{
				LODKKHBKNBE = list
			});
		};
	}

	public void PKBKGFGNFBL(int JFDBEBMJNEE, PNNLADICLEM DMLAAAJAFLL)
	{
		NEEBPPIPBBP = DMLAAAJAFLL;
		FNBKGMBHIEG.text = $"{JFDBEBMJNEE:D2}.";
		DJOMEDIMLFC.text = $"{JFDBEBMJNEE:D2}.";
		AOACLKENCMK(NEEBPPIPBBP.PAPJDGEPNMB == 2);
		GBPKIOJKBPO.sprite = APCFNMEIDEM.GNJPECGNGKP(NEEBPPIPBBP.GMMOMGEMNBG);
		ODCGBBDLNKE();
	}

	public uint EIPLMDGPOJH()
	{
		return NEEBPPIPBBP?.IHCHOJFOAAJ ?? 0;
	}

	public void NACJGPJCCJF(Action JJKNCOLEFOO)
	{
		LCFOKDFLPPJ = JJKNCOLEFOO;
	}

	public void MKHOMKGKKHK(bool JMIBAFKJDJF)
	{
		GJBFALGEICP = JMIBAFKJDJF;
		HDNOCBKKKCH.KJKHOEOBEPE(GJBFALGEICP);
		HCCCMKBBEIF.KJKHOEOBEPE(GJBFALGEICP);
	}

	[CompilerGenerated]
	private void KGNLODAJEEO(GameObject BPHHALPPCME)
	{
		List<uint> list = NEEBPPIPBBP.DOKDIDPJEKI.ToList();
		list.Sort();
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuildWarBuffDetailsDialog, new OLHAJGINKGM.CPIIIGMNIJM
		{
			LODKKHBKNBE = list
		});
	}

	public AJKNCHEJGEA JKNLCEFKOAF(bool KAINCCDPAMN, Action JJKNCOLEFOO = null)
	{
		BGMLNOJLMOL CS_0024_003C_003E8__locals2 = new BGMLNOJLMOL();
		CS_0024_003C_003E8__locals2.callback = JJKNCOLEFOO;
		FIBJMEGKNOA.interactable = !KAINCCDPAMN;
		OOBMAFNFHCM();
		ICFOGKGLKPA.KJKHOEOBEPE(OHKPLNDFPPC && !OEEANKAJDLH());
		float num = OKECOHOBLHN?.WQExpandTime ?? CNKIIBFLACO;
		float num2 = OKECOHOBLHN?.WQShrinkTime ?? NBHPGHOLNKF;
		return Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(KAINCCDPAMN ? num : num2, (object o) =>
		{
			CS_0024_003C_003E8__locals2.callback?.Invoke();
		});
	}

	[CompilerGenerated]
	private void FFCJANFLIDE(object BPHHALPPCME)
	{
		FLEIPGGKKJL.SetTrigger("Normal");
	}

	public void ODCGBBDLNKE()
	{
		JPGBCPLJBAD.FANBMNGPLKC();
		if (PCPFALMGEFF)
		{
			JPGBCPLJBAD.ONOAKCNHNOI(399334);
			JPGBCPLJBAD.GMBABDPHHIL(NEEBPPIPBBP.GINCOJIAGKC);
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: true);
			int num = 0;
			foreach (uint item in NEEBPPIPBBP.DOKDIDPJEKI)
			{
				if (num >= GCEBILNKABO.Count)
				{
					GCEBILNKABO.Add(new AKJCBLLPJKL(AOGDPBKHKLH.GHHMGPGKEBD()));
				}
				AKJCBLLPJKL aKJCBLLPJKL = GCEBILNKABO.get_Item(num);
				aKJCBLLPJKL.NEKNJFDNGGJ(item);
				aKJCBLLPJKL.AGHHMENBCAK(IDJOLHPECMD: true);
				num++;
			}
			for (int i = num; i < GCEBILNKABO.Count; i++)
			{
				GCEBILNKABO.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
			}
			DCLHIBHKHKB.text = NEEBPPIPBBP.LOFOELMBDBM.EFBNCCHMFCE;
		}
		else
		{
			NMKAEOOJCOO.text = HOMJKCMHFCE.OEFJKLGKDEC(399331);
			JEBCEHIOMLB.KJKHOEOBEPE(JLDANEKNAAH: false);
			DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(399332);
		}
	}

	public Transform IBJLGPDJCPN()
	{
		return HDNOCBKKKCH;
	}

	private void KNLKJFKJEED(Action EKKHGACDHMG, int CCFNJIAIHMB = 0)
	{
		NKGIKJJINLC CS_0024_003C_003E8__locals8 = new NKGIKJJINLC();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.action = EKKHGACDHMG;
		CS_0024_003C_003E8__locals8.count = CCFNJIAIHMB;
		ILMNAOIDGIL?.OFCHJEBIIKP();
		ILMNAOIDGIL = null;
		if (FLEIPGGKKJL.gameObject.activeInHierarchy)
		{
			CS_0024_003C_003E8__locals8.action?.Invoke();
		}
		else if (CS_0024_003C_003E8__locals8.count < 5)
		{
			ILMNAOIDGIL = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.KNLKJFKJEED(CS_0024_003C_003E8__locals8.action, CS_0024_003C_003E8__locals8.count + 1);
			});
		}
	}

	public void MHEEICBDOEE()
	{
		ILMNAOIDGIL?.OFCHJEBIIKP();
		ILMNAOIDGIL = null;
		if ((bool)IIOABMACGMK)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		HCCCMKBBEIF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		FLEIPGGKKJL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GuildWarWorldQuestItem");
		FIBJMEGKNOA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_GuildWarWorldQuestItem");
		GBPKIOJKBPO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bg");
		FNBKGMBHIEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SeqCode");
		JPGBCPLJBAD = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Countdown");
		NMKAEOOJCOO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Countdown");
		AOGDPBKHKLH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpBuffList");
		JEBCEHIOMLB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpBuff");
		DJOMEDIMLFC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ShrinkedCode");
		NFKIDPLLFGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpEmpty");
		ICFOGKGLKPA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpQuest");
		CLGCPGOHAND = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Detail");
	}
}
