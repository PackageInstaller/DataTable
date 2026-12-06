using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DarKov.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JDOEBBAABDG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class DAEIMMBLJIC
	{
		public DFBCCPBCCKC levelType;

		public DAEIMMBLJIC()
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

		internal bool OPJFKFPCCKD(OEJACKPCJAB tabType)
		{
			if (ANKLBJFKOBJ.BNFDENEGMCN((int)tabType, out var GGFKMNJJDLE) && GGFKMNJJDLE == tabType)
			{
				return !ANKLBJFKOBJ.BEEBPIJDOAM(tabType, levelType);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class NMMHENHAANF
	{
		public JMONJFCHFJH task;

		public long taskId;

		public JDOEBBAABDG _003C_003E4__this;

		public object userData;

		public NMMHENHAANF()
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

		internal void FJCHMHLNNGC(ADJIAMLDHGO bag)
		{
			if (task.IKGLCCPIDLH() == taskId && task.AFFJPPPMDLD())
			{
				if (bag == null)
				{
					ICGIBJMKKJL.HCACLDKOOCC("Cannot open player details without resident bag content.");
					_003C_003E4__this.NBGDMGDLJHG();
					task.OFCHJEBIIKP();
				}
				else
				{
					_003C_003E4__this.DBFGLLOALDJ = bag;
					((KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)_003C_003E4__this).CBBBACEDFIK(task, userData);
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class OBCMPIJKEAA
	{
		public OEJACKPCJAB tabType;

		public JDOEBBAABDG _003C_003E4__this;

		internal void OADPFCCCEDM()
		{
			_003C_003E4__this.AEAKKCBILAD(tabType);
		}

		public OBCMPIJKEAA()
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
	private sealed class MAOGIJKMDAN
	{
		public JDOEBBAABDG _003C_003E4__this;

		public Action onCloseCompleted;

		internal void MAOOCIEFNFI(JMONJFCHFJH task, object userData)
		{
			Action action = onCloseCompleted;
			onCloseCompleted = null;
			action?.Invoke();
		}

		internal JMONJFCHFJH MKJLIKGJNGI()
		{
			return _003C_003E4__this.LIAFHLEDHLB.NLDOADIGHNG(_003C_003E4__this);
		}

		public MAOGIJKMDAN()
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
	private sealed class OHOACBPOEHB
	{
		public JDOEBBAABDG _003C_003E4__this;

		public AMGPMBCLBIO inputKey;

		public OEJACKPCJAB tabType;

		public OHOACBPOEHB()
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

		internal void JCHNEEIEINJ(KeyCode keyCode)
		{
			_003C_003E4__this.JKPNKOIJNHJ(inputKey, keyCode, tabType);
		}
	}

	[CompilerGenerated]
	private sealed class LGONBAIPNKI
	{
		public JDOEBBAABDG _003C_003E4__this;

		public OEJACKPCJAB tabType;

		internal void GAJPBOPMAOJ()
		{
			_003C_003E4__this.KHPHOOEGDJB(tabType);
		}

		public LGONBAIPNKI()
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
	private sealed class FLLCGBDMDGK
	{
		public JDOEBBAABDG _003C_003E4__this;

		public Action action;

		internal void GIHKFEBMAGJ()
		{
			if (_003C_003E4__this.AIKMPMJHOKM())
			{
				action?.Invoke();
			}
		}

		public FLLCGBDMDGK()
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
	private sealed class HIEPNALINHL
	{
		public Transform root;

		public HIEPNALINHL()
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

		internal bool FDFPKOFKPLI(Animator animator)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: starg 199 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}

		internal bool FCIEIHMALIC(AniTime timer)
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: starg 199 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		}
	}

	private OFKHFHKCAHN CIKOALEJIPD;

	private OEJACKPCJAB FDEAOKMFMFH;

	private readonly List<FHEGKCMDNKO> KDDOAEJBHLA = new List<FHEGKCMDNKO>(5);

	private readonly List<OEJACKPCJAB> JBOCIOAOCLJ = new List<OEJACKPCJAB>(5);

	private JLAOALIBKFD MHEILDAKNGF;

	private JLAOALIBKFD DBHCAGDMCNI;

	private IEFEMBDAAII BNBNLAPKEGP;

	private readonly Dictionary<AMGPMBCLBIO, Action<KeyCode>> FALHEFIFKIO = new Dictionary<AMGPMBCLBIO, Action<KeyCode>>(4);

	private readonly Dictionary<AMGPMBCLBIO, KeyCode> OMBBPLJLIGK = new Dictionary<AMGPMBCLBIO, KeyCode>(4);

	private bool FDOGICPHHKL;

	private bool GEGNCIHGJDM;

	private ADJIAMLDHGO DBFGLLOALDJ;

	private PEGBFOAECNI CCKLECPNLPP;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild ONJCKEIBCIO;

	private Button NLHEFBAELJH;

	private ScrollListChild DPLOALJKPON;

	private ScrollListChild HNDHEIJPBOP;

	private ScrollListChild KJMALOBOEPM;

	private ScrollListChild FGNAABAKDHE;

	private ScrollListChild FIGAMJNCPPF;

	private PCKeyComponent ILCMGPGPMPH;

	private PCKeyComponent LGPNECMCPOC;

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		OGEJONLHHBJ();
	}

	public bool AIKMPMJHOKM()
	{
		if (BFNMHCFDELN == APPKLJPNHMB.Show && MKCMKDOOEJJ && PDOHBMDKNGL && !BDMIKEEGEHP && !GEGNCIHGJDM && Singleton<KOOODOBOGBA>.Instance != null)
		{
			return Singleton<KOOODOBOGBA>.Instance.JIIIBLICHJO(HFAKLOGEFPC) == this;
		}
		return false;
	}

	private void CFJPEJPFAOH()
	{
		if (CIKOALEJIPD == null)
		{
			CIKOALEJIPD = new OFKHFHKCAHN();
			PNEHINGOMOJ lBAGFFMFJLC = new PNEHINGOMOJ(this, MMCIMBBDCPD, EBPOFLJGDIC, FGNAABAKDHE, MLLNNPOCEDM.transform, NLDOADIGHNG);
			ScrollListChild pACCLPBDBLF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChrState");
			PNEHINGOMOJ lBAGFFMFJLC2 = new PNEHINGOMOJ(this, MMCIMBBDCPD, EBPOFLJGDIC, pACCLPBDBLF, MLLNNPOCEDM.transform, NLDOADIGHNG);
			PNEHINGOMOJ lBAGFFMFJLC3 = new PNEHINGOMOJ(this, MMCIMBBDCPD, EBPOFLJGDIC, KJMALOBOEPM, MLLNNPOCEDM.transform, NLDOADIGHNG);
			PNEHINGOMOJ lBAGFFMFJLC4 = new PNEHINGOMOJ(this, MMCIMBBDCPD, EBPOFLJGDIC, FIGAMJNCPPF, MLLNNPOCEDM.transform, NLDOADIGHNG);
			CIKOALEJIPD.HBADCEFODGB(DBFGLLOALDJ, AALHICFNJCF: false);
			FPLLMLABPEC(new NLNHKJLEALG(), lBAGFFMFJLC);
			FPLLMLABPEC(new EKMHEBOOBIG(), lBAGFFMFJLC2);
			FPLLMLABPEC(new HLCGPJDFDID(), lBAGFFMFJLC3);
			FPLLMLABPEC(new PHHGIIMAEMF(), lBAGFFMFJLC4);
		}
	}

	private void AEAKKCBILAD(OEJACKPCJAB GGFKMNJJDLE)
	{
		if (DBFGLLOALDJ != null && !BDMIKEEGEHP && !GEGNCIHGJDM && JBOCIOAOCLJ.Contains(GGFKMNJJDLE) && CIKOALEJIPD != null && CIKOALEJIPD.CPOEGDGBKNB(GGFKMNJJDLE))
		{
			BPFNGDLFPPH();
			Transform iIHMKDNGOAA = BLLHJFANDPH(GGFKMNJJDLE);
			if (GGFKMNJJDLE != OEJACKPCJAB.Bag)
			{
				MBHHPIFAMFB(iIHMKDNGOAA);
			}
			bool flag = FDEAOKMFMFH != GGFKMNJJDLE;
			FDEAOKMFMFH = GGFKMNJJDLE;
			if (AIKMPMJHOKM() && GGFKMNJJDLE != OEJACKPCJAB.Bag)
			{
				EIDPDFOLFJB();
			}
			DBFGLLOALDJ?.BEJNLEGCBEL();
			ACEMNCBCCAD();
			if (flag)
			{
				KFEGKAKEPDH(iIHMKDNGOAA);
			}
		}
	}

	private void MBHHPIFAMFB(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA == null)
		{
			return;
		}
		DKBEAICPIBB(IIHMKDNGOAA);
		AniTime[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<AniTime>(includeInactive: true);
		foreach (AniTime item in componentsInChildren)
		{
			if (!KONOFHHMBJO.Contains(item))
			{
				KONOFHHMBJO.Add(item);
			}
		}
		for (int num = FLHJBPEPDLF.Count - 1; num >= 0; num--)
		{
			if (FLHJBPEPDLF.IndexOf(FLHJBPEPDLF.get_Item(num)) < num)
			{
				FLHJBPEPDLF.RemoveAt(num);
			}
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		DBFGLLOALDJ?.BEJNLEGCBEL();
	}

	internal void KNNPLOMBCOE(bool KOKKONFAHHP)
	{
		if (AIKMPMJHOKM() && LHDDJDPHNAC())
		{
			GGKJCGLJEKO(KOKKONFAHHP);
		}
	}

	private void ACEMNCBCCAD()
	{
		for (int i = 0; i < KDDOAEJBHLA.Count; i++)
		{
			KDDOAEJBHLA.get_Item(i).OCJHPGDFPFE(JBOCIOAOCLJ.get_Item(i) == FDEAOKMFMFH);
		}
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		ONJCKEIBCIO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Package");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		DPLOALJKPON = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentMobile");
		HNDHEIJPBOP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ContentPc");
		KJMALOBOEPM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Quest");
		FGNAABAKDHE = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Map");
		FIGAMJNCPPF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_End");
		ILCMGPGPMPH = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnTabL_PC");
		LGPNECMCPOC = EBPOFLJGDIC.GMBACJEEACH<PCKeyComponent>("mPCKeyComponent_BtnTabR_PC");
	}

	private Transform BLLHJFANDPH(OEJACKPCJAB GGFKMNJJDLE)
	{
		return GGFKMNJJDLE switch
		{
			OEJACKPCJAB.Bag => DBFGLLOALDJ?.NGJEELJBNFN, 
			OEJACKPCJAB.Map => FGNAABAKDHE?.transform, 
			OEJACKPCJAB.Health => EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_ChrState")?.transform, 
			OEJACKPCJAB.Quest => KJMALOBOEPM?.transform, 
			OEJACKPCJAB.End => EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_End")?.transform, 
			_ => null, 
		};
	}

	private bool IALMNFEFAHK()
	{
		if (DBFGLLOALDJ?.NGJEELJBNFN != null)
		{
			return false;
		}
		NLDOADIGHNG();
		return true;
	}

	private void HDLJJGPGDMA()
	{
		CGBMGEDJEOK.GIHGGCIHBLK(1020103);
		GGKJCGLJEKO(FMMBNIDCIAG: false);
	}

	private void GGKJCGLJEKO(bool FMMBNIDCIAG)
	{
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		if (gameObject != null)
		{
			InputField componentInParent = gameObject.GetComponentInParent<InputField>();
			if ((object)componentInParent != null && componentInParent.isFocused)
			{
				return;
			}
		}
		if (JBOCIOAOCLJ.Count > 1)
		{
			int num = JBOCIOAOCLJ.IndexOf(FDEAOKMFMFH);
			if (num < 0)
			{
				num = 0;
			}
			int num2 = (FMMBNIDCIAG ? 1 : (-1));
			int index = (num + num2 + JBOCIOAOCLJ.Count) % JBOCIOAOCLJ.Count;
			AEAKKCBILAD(JBOCIOAOCLJ.get_Item(index));
		}
	}

	public JDOEBBAABDG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		EIJFLKEIEOB = false;
	}

	private bool APICHKEMMNA(OEJACKPCJAB GGFKMNJJDLE)
	{
		return ANKLBJFKOBJ.BEEBPIJDOAM(GGFKMNJJDLE, LBKIEKEGODH.JIJMPHDCPLJ());
	}

	private void AHDIMEAMMOP()
	{
		if (BNBNLAPKEGP == null && DMAIBPDOCDD.LCCKJLDEKND != null)
		{
			BNBNLAPKEGP = DMAIBPDOCDD.LCCKJLDEKND;
			DNHHDEKHCIK(AMGPMBCLBIO.Map, OEJACKPCJAB.Map);
			DNHHDEKHCIK(AMGPMBCLBIO.Bag, OEJACKPCJAB.Bag);
			DNHHDEKHCIK(AMGPMBCLBIO.CharInfo, OEJACKPCJAB.Health);
			DNHHDEKHCIK(AMGPMBCLBIO.QuestInfo, OEJACKPCJAB.Quest);
		}
	}

	private void OGEJONLHHBJ()
	{
		if (!IALMNFEFAHK() && !BDMIKEEGEHP && !GEGNCIHGJDM && FDEAOKMFMFH == OEJACKPCJAB.Bag)
		{
			DBFGLLOALDJ.FJCKNDEFDKB();
			DBFGLLOALDJ.OOBMAFNFHCM();
			BPFNGDLFPPH();
			DBFGLLOALDJ.BEJNLEGCBEL();
			KFEGKAKEPDH(DBFGLLOALDJ.NGJEELJBNFN);
		}
	}

	private void EIDDIGAGJFH()
	{
		PAENKLKDEAA(KeyCode.Escape, BDMKEJFKPBO);
		PAENKLKDEAA(KeyCode.Q, HDLJJGPGDMA);
		PAENKLKDEAA(KeyCode.E, HOFJLBLOPNL);
		MHEILDAKNGF = new JLAOALIBKFD(LGPNECMCPOC.GPJCOMGOKNB().transform);
		MHEILDAKNGF.MHCBHMHCEJC("E");
		MHEILDAKNGF.NJLJPBDMGMN.ABKMCKCGHPF(HOFJLBLOPNL);
		DBHCAGDMCNI = new JLAOALIBKFD(ILCMGPGPMPH.GPJCOMGOKNB().transform);
		DBHCAGDMCNI.MHCBHMHCEJC("Q");
		DBHCAGDMCNI.NJLJPBDMGMN.ABKMCKCGHPF(HDLJJGPGDMA);
	}

	private void BPFNGDLFPPH()
	{
		MBHHPIFAMFB(DBFGLLOALDJ?.NGJEELJBNFN);
	}

	private void KFEGKAKEPDH(Transform IIHMKDNGOAA)
	{
		if (BFNMHCFDELN != APPKLJPNHMB.Show || !MKCMKDOOEJJ || BDMIKEEGEHP || GEGNCIHGJDM || IIHMKDNGOAA == null)
		{
			return;
		}
		AniTime[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<AniTime>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Animator animator = componentsInChildren[i].HOBEMOAPPDO;
			if (animator == null || animator.runtimeAnimatorController == null)
			{
				continue;
			}
			animator.enabled = true;
			int num = Animator.StringToHash("FadeIn");
			if (!animator.HasState(0, num))
			{
				num = 0;
				AnimationClip[] animationClips = animator.runtimeAnimatorController.animationClips;
				foreach (AnimationClip animationClip in animationClips)
				{
					if (animationClip.name.EndsWith("_FadeIn", StringComparison.Ordinal))
					{
						int num2 = Animator.StringToHash(animationClip.name);
						if (animator.HasState(0, num2))
						{
							num = num2;
							break;
						}
					}
				}
			}
			if (num == 0)
			{
				continue;
			}
			AnimatorControllerParameter[] parameters = animator.parameters;
			foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
			{
				if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger && (animatorControllerParameter.name.EndsWith("FadeIn", StringComparison.Ordinal) || animatorControllerParameter.name.EndsWith("FadeOut", StringComparison.Ordinal)))
				{
					animator.ResetTrigger(animatorControllerParameter.nameHash);
				}
			}
			animator.Play(num, 0, 0f);
			animator.Update(0f);
		}
	}

	private OEJACKPCJAB IJKHJKFJLAH()
	{
		if (MMCIMBBDCPD.CEGOMBCLFEM is FBDJGILKJCC fBDJGILKJCC && JBOCIOAOCLJ.Contains(fBDJGILKJCC.JCPDMFLPHHP))
		{
			return fBDJGILKJCC.JCPDMFLPHHP;
		}
		if (JBOCIOAOCLJ.Count <= 0)
		{
			return OEJACKPCJAB.Bag;
		}
		return JBOCIOAOCLJ.get_Item(0);
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		OGEJONLHHBJ();
		if (!CEHPAIFMFEJ)
		{
			DBFGLLOALDJ?.DCIHBLBDGBE();
		}
	}

	public static void PGGIPMNNIKI(OEJACKPCJAB PCHDAEBJACK, List<OEJACKPCJAB> BLBBKBHALIK)
	{
		DAEIMMBLJIC CS_0024_003C_003E8__locals5 = new DAEIMMBLJIC();
		NBIGHOPNEMG nBIGHOPNEMG = DMAIBPDOCDD.NCNAIGCOEIB;
		if (nBIGHOPNEMG != null && nBIGHOPNEMG.GFNAAIIAOCK?.AGKLHECLKBL?.FEFHBDAHJNK?.FOBPJKHOMBP == true)
		{
			return;
		}
		CS_0024_003C_003E8__locals5.levelType = LBKIEKEGODH.JIJMPHDCPLJ();
		if (!ANKLBJFKOBJ.BEEBPIJDOAM(PCHDAEBJACK, CS_0024_003C_003E8__locals5.levelType))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"PlayerDetails default tab is not available. tab={PCHDAEBJACK}, levelType={CS_0024_003C_003E8__locals5.levelType}");
			return;
		}
		if (BLBBKBHALIK == null)
		{
			BLBBKBHALIK = new List<OEJACKPCJAB>
			{
				OEJACKPCJAB.Bag,
				OEJACKPCJAB.Map,
				OEJACKPCJAB.Health,
				OEJACKPCJAB.Quest
			};
			if (CS_0024_003C_003E8__locals5.levelType == DFBCCPBCCKC.Endgame)
			{
				BLBBKBHALIK.Add(OEJACKPCJAB.End);
			}
		}
		BLBBKBHALIK.RemoveAll((OEJACKPCJAB tabType) => !ANKLBJFKOBJ.BNFDENEGMCN((int)tabType, out var GGFKMNJJDLE) || GGFKMNJJDLE != tabType || !ANKLBJFKOBJ.BEEBPIJDOAM(tabType, CS_0024_003C_003E8__locals5.levelType));
		if (!BLBBKBHALIK.Contains(PCHDAEBJACK))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"PlayerDetails default tab is not included in visible tabs. tab={PCHDAEBJACK}");
		}
		else
		{
			EIHHPPAADKL.MOEEIJKEIHH(LODPNJFOIBN.UIESPlayerDetailsPanel, new FBDJGILKJCC(PCHDAEBJACK, BLBBKBHALIK));
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (IALMNFEFAHK() || BDMIKEEGEHP || GEGNCIHGJDM)
		{
			return;
		}
		DBFGLLOALDJ.BEJNLEGCBEL();
		try
		{
			if (!FDOGICPHHKL)
			{
				EIDDIGAGJFH();
				DarKovCursor.OCFCFLOIGBC(this, HKELMGOHKCH.UI);
				PAENKLKDEAA(KeyCode.Escape, BDMKEJFKPBO);
				AHDIMEAMMOP();
				FDOGICPHHKL = true;
			}
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC(ex.StackTrace);
		}
	}

	public void IANDKCMEBIC(KeyCode ENOPGNALLNL)
	{
		KOLLBCBJPCF.HBOFFMCBFLO(ENOPGNALLNL);
	}

	public void IGHKALAGKAC(OEJACKPCJAB GGFKMNJJDLE)
	{
		AEAKKCBILAD(GGFKMNJJDLE);
	}

	[CompilerGenerated]
	private bool AICEEMDNOKM()
	{
		if (AIKMPMJHOKM())
		{
			return LHDDJDPHNAC();
		}
		return false;
	}

	private void EEBDGNBKAHC()
	{
		DPLOALJKPON.KJKHOEOBEPE(JLDANEKNAAH: false);
		HNDHEIJPBOP.KJKHOEOBEPE(JLDANEKNAAH: false);
		ScrollListChild scrollListChild = ((GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC) ? HNDHEIJPBOP : DPLOALJKPON);
		scrollListChild.KJKHOEOBEPE(JLDANEKNAAH: true);
		GLNANKIKGAP();
		scrollListChild.PNIJEOPHBEE();
		DIAILJMPKPP();
		for (int i = 0; i < JBOCIOAOCLJ.Count; i++)
		{
			OBCMPIJKEAA CS_0024_003C_003E8__locals6 = new OBCMPIJKEAA();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			Transform transform = scrollListChild.JBJILGPFMHJ();
			if (!(transform == null))
			{
				transform.KJKHOEOBEPE(JLDANEKNAAH: true);
				FHEGKCMDNKO fHEGKCMDNKO = new FHEGKCMDNKO(transform);
				CS_0024_003C_003E8__locals6.tabType = JBOCIOAOCLJ.get_Item(i);
				fHEGKCMDNKO.MHCBHMHCEJC(ANKLBJFKOBJ.NFOHNMBCPAM(CS_0024_003C_003E8__locals6.tabType));
				fHEGKCMDNKO.BIAOPJMJOEO(() =>
				{
					CS_0024_003C_003E8__locals6._003C_003E4__this.AEAKKCBILAD(CS_0024_003C_003E8__locals6.tabType);
				});
				fHEGKCMDNKO.OCJHPGDFPFE(CS_0024_003C_003E8__locals6.tabType == FDEAOKMFMFH);
				KDDOAEJBHLA.Add(fHEGKCMDNKO);
			}
		}
	}

	private void FDCEOAAKLLD()
	{
		foreach (KeyValuePair<AMGPMBCLBIO, Action<KeyCode>> item in FALHEFIFKIO)
		{
			BNBNLAPKEGP?.PDINEENNJFO(item.Key, item.Value);
		}
		FALHEFIFKIO.Clear();
		foreach (KeyValuePair<AMGPMBCLBIO, KeyCode> item2 in OMBBPLJLIGK)
		{
			IANDKCMEBIC(item2.Value);
		}
		OMBBPLJLIGK.Clear();
		BNBNLAPKEGP = null;
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object LCHDHKPOFMB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, LCHDHKPOFMB, GGFGOGAMPAF);
		if (MLLNNPOCEDM != null && !MLLNNPOCEDM.activeSelf)
		{
			MLLNNPOCEDM.SetActive(value: true);
		}
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		DBFGLLOALDJ?.LPPCEGJDNNF();
	}

	private void DIAILJMPKPP()
	{
		JBOCIOAOCLJ.Clear();
		List<OEJACKPCJAB> list = (MMCIMBBDCPD.CEGOMBCLFEM as FBDJGILKJCC)?.GGIPJAMDNBC;
		if (list == null || list.Count == 0)
		{
			PJEJMOKMBHB();
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			OEJACKPCJAB oEJACKPCJAB = list.get_Item(i);
			if (ANKLBJFKOBJ.BNFDENEGMCN((int)oEJACKPCJAB, out var GGFKMNJJDLE) && GGFKMNJJDLE == oEJACKPCJAB && APICHKEMMNA(oEJACKPCJAB) && !JBOCIOAOCLJ.Contains(oEJACKPCJAB))
			{
				JBOCIOAOCLJ.Add(oEJACKPCJAB);
			}
		}
		if (JBOCIOAOCLJ.Count == 0)
		{
			PJEJMOKMBHB();
		}
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
		DarKovCursor.DPFEIGDGFFM(this);
		DBFGLLOALDJ?.MNJGOGHDJMC();
	}

	private void FPLLMLABPEC(AKHIBLOHJJK DOOKDDOEPED, PNEHINGOMOJ LBAGFFMFJLC)
	{
		DOOKDDOEPED.CCOOIKDKIIJ(LBAGFFMFJLC);
		CIKOALEJIPD.HBADCEFODGB(DOOKDDOEPED);
	}

	private void GLNANKIKGAP()
	{
		for (int i = 0; i < KDDOAEJBHLA.Count; i++)
		{
			KDDOAEJBHLA.get_Item(i)?.MHEEICBDOEE();
		}
		KDDOAEJBHLA.Clear();
		JBOCIOAOCLJ.Clear();
	}

	private void BDMKEJFKPBO()
	{
		if (FDEAOKMFMFH == OEJACKPCJAB.Bag)
		{
			OFKHFHKCAHN cIKOALEJIPD = CIKOALEJIPD;
			if (cIKOALEJIPD != null && cIKOALEJIPD.KGDDFJHHIJE<ADJIAMLDHGO>(OEJACKPCJAB.Bag)?.DPKHFLBHPIH() == true)
			{
				return;
			}
		}
		NLDOADIGHNG();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		if (!IALMNFEFAHK())
		{
			DBFGLLOALDJ.BEJNLEGCBEL();
			KFEGKAKEPDH(BLLHJFANDPH(FDEAOKMFMFH));
		}
	}

	[DebuggerHidden]
	[CompilerGenerated]
	private void HLFGEPBBDKN(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
	{
		base.CBBBACEDFIK(CALAGKJPPDG, LCHDHKPOFMB);
	}

	private void HOFJLBLOPNL()
	{
		CGBMGEDJEOK.GIHGGCIHBLK(1020103);
		GGKJCGLJEKO(FMMBNIDCIAG: true);
	}

	public static void PGGIPMNNIKI(OEJACKPCJAB PCHDAEBJACK)
	{
		DFBCCPBCCKC dFBCCPBCCKC = LBKIEKEGODH.JIJMPHDCPLJ();
		if (!ANKLBJFKOBJ.BEEBPIJDOAM(PCHDAEBJACK, dFBCCPBCCKC))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"PlayerDetails tab is not available in current stage. tab={PCHDAEBJACK}, levelType={dFBCCPBCCKC}");
		}
		else if (!Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).IDLOKGAFPPL)
		{
			PGGIPMNNIKI(PCHDAEBJACK, null);
		}
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		NLHEFBAELJH.onClick.AddListener(NLDOADIGHNG);
		if (DBFGLLOALDJ == null || !DBFGLLOALDJ.INEOCLGPACC(this, (RectTransform)ONJCKEIBCIO.transform))
		{
			DBFGLLOALDJ = null;
			return;
		}
		CCKLECPNLPP = new PEGBFOAECNI(KFGDDBKEIMF, KNNPLOMBCOE, () => AIKMPMJHOKM() && LHDDJDPHNAC());
		try
		{
			EEBDGNBKAHC();
			CFJPEJPFAOH();
			AEAKKCBILAD(IJKHJKFJLAH());
		}
		catch (Exception aJHOHMNKFJH)
		{
			ICGIBJMKKJL.HCACLDKOOCC("玩家详情OnInit异常: {0}", aJHOHMNKFJH);
		}
	}

	public override void CBBBACEDFIK(JMONJFCHFJH CALAGKJPPDG, object LCHDHKPOFMB)
	{
		NMMHENHAANF CS_0024_003C_003E8__locals15 = new NMMHENHAANF();
		CS_0024_003C_003E8__locals15.task = CALAGKJPPDG;
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.userData = LCHDHKPOFMB;
		BFNMHCFDELN = APPKLJPNHMB.LoadResource;
		CS_0024_003C_003E8__locals15.taskId = CS_0024_003C_003E8__locals15.task.IKGLCCPIDLH();
		DHGFHPBEKHN dHGFHPBEKHN = DMAIBPDOCDD.FGBACJJCFIB;
		if (dHGFHPBEKHN == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Cannot open player details without DarKovUIManager.");
			NBGDMGDLJHG();
			CS_0024_003C_003E8__locals15.task.OFCHJEBIIKP();
			return;
		}
		dHGFHPBEKHN.JLGEINCGLAB((ADJIAMLDHGO bag) =>
		{
			if (CS_0024_003C_003E8__locals15.task.IKGLCCPIDLH() == CS_0024_003C_003E8__locals15.taskId && CS_0024_003C_003E8__locals15.task.AFFJPPPMDLD())
			{
				if (bag == null)
				{
					ICGIBJMKKJL.HCACLDKOOCC("Cannot open player details without resident bag content.");
					CS_0024_003C_003E8__locals15._003C_003E4__this.NBGDMGDLJHG();
					CS_0024_003C_003E8__locals15.task.OFCHJEBIIKP();
				}
				else
				{
					CS_0024_003C_003E8__locals15._003C_003E4__this.DBFGLLOALDJ = bag;
					((KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF)CS_0024_003C_003E8__locals15._003C_003E4__this).CBBBACEDFIK(CS_0024_003C_003E8__locals15.task, CS_0024_003C_003E8__locals15.userData);
				}
			}
		});
	}

	private void DNHHDEKHCIK(AMGPMBCLBIO BKAIJJNILGJ, OEJACKPCJAB GGFKMNJJDLE)
	{
		OHOACBPOEHB CS_0024_003C_003E8__locals8 = new OHOACBPOEHB();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.inputKey = BKAIJJNILGJ;
		CS_0024_003C_003E8__locals8.tabType = GGFKMNJJDLE;
		Action<KeyCode> action = (KeyCode keyCode) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.JKPNKOIJNHJ(CS_0024_003C_003E8__locals8.inputKey, keyCode, CS_0024_003C_003E8__locals8.tabType);
		};
		FALHEFIFKIO.set_Item(CS_0024_003C_003E8__locals8.inputKey, action);
		BNBNLAPKEGP.MFLKIGNCGGK(CS_0024_003C_003E8__locals8.inputKey, action);
	}

	private void PJEJMOKMBHB()
	{
		for (int i = 0; i < ANKLBJFKOBJ.PLOJGEPEHHL; i++)
		{
			if (ANKLBJFKOBJ.BNFDENEGMCN(i, out var GGFKMNJJDLE) && APICHKEMMNA(GGFKMNJJDLE))
			{
				JBOCIOAOCLJ.Add(GGFKMNJJDLE);
			}
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (!IALMNFEFAHK())
		{
			DBFGLLOALDJ.BEJNLEGCBEL();
			CIKOALEJIPD?.BCEKAAGLJID();
		}
	}

	public void FBFAOJABLHF(KeyCode ENOPGNALLNL, Action EKKHGACDHMG)
	{
		PAENKLKDEAA(ENOPGNALLNL, EKKHGACDHMG);
	}

	protected override void OIEOBHAPMEJ()
	{
		base.OIEOBHAPMEJ();
		DBFGLLOALDJ?.DCIHBLBDGBE();
	}

	private void PAENKLKDEAA(KeyCode ENOPGNALLNL, Action EKKHGACDHMG)
	{
		FLLCGBDMDGK CS_0024_003C_003E8__locals4 = new FLLCGBDMDGK();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.action = EKKHGACDHMG;
		KOLLBCBJPCF.CPABNECANMF(ENOPGNALLNL, () =>
		{
			if (CS_0024_003C_003E8__locals4._003C_003E4__this.AIKMPMJHOKM())
			{
				CS_0024_003C_003E8__locals4.action?.Invoke();
			}
		});
	}

	protected override void JGJOPCJFIDH()
	{
		AMPEMJFJIOK();
		BDMKEJFKPBO();
	}

	protected override void LNECCNIEEFD(bool NGADOECMJMP)
	{
		base.LNECCNIEEFD(NGADOECMJMP);
		if (NGADOECMJMP)
		{
			DBFGLLOALDJ?.BEJNLEGCBEL();
		}
		else
		{
			DBFGLLOALDJ?.DCIHBLBDGBE();
		}
	}

	internal void OPKJPIPAFGA(ADJIAMLDHGO PKLKEAKBAFM)
	{
		HIEPNALINHL CS_0024_003C_003E8__locals1 = new HIEPNALINHL();
		if (DBFGLLOALDJ != PKLKEAKBAFM)
		{
			return;
		}
		CS_0024_003C_003E8__locals1.root = PKLKEAKBAFM.NGJEELJBNFN;
		FLHJBPEPDLF.RemoveAll((Animator animator) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: starg 199 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		});
		KONOFHHMBJO.RemoveAll((AniTime timer) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: starg 199 (out-of-bounds)*/;
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0006: Invalid branch target*/;
		});
		CIKOALEJIPD?.JLDPDOKBGHD(PKLKEAKBAFM);
		DBFGLLOALDJ = null;
	}

	private void KHPHOOEGDJB(OEJACKPCJAB GGFKMNJJDLE)
	{
		if (FDEAOKMFMFH == GGFKMNJJDLE)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020379);
			NLDOADIGHNG();
		}
	}

	protected override void FALCDMCOLAO()
	{
		DBFGLLOALDJ?.AFCIKELAKHA(this);
		DBFGLLOALDJ = null;
		CCKLECPNLPP?.Dispose();
		CCKLECPNLPP = null;
		base.FALCDMCOLAO();
		DarKovCursor.DPFEIGDGFFM(this);
		FDCEOAAKLLD();
		HBOFFMCBFLO(KeyCode.Escape);
		GLNANKIKGAP();
		CIKOALEJIPD?.DFDGLBKDCCA();
		CIKOALEJIPD = null;
		FDOGICPHHKL = false;
		if (EIJFLKEIEOB && MLLNNPOCEDM != null && MLLNNPOCEDM.activeSelf)
		{
			MLLNNPOCEDM.SetActive(value: false);
		}
	}

	internal void NLDOADIGHNG()
	{
		MAOGIJKMDAN CS_0024_003C_003E8__locals7 = new MAOGIJKMDAN();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		if (GEGNCIHGJDM || !(EIHHPPAADKL.LNKGGAMBIDN(() => CS_0024_003C_003E8__locals7._003C_003E4__this.LIAFHLEDHLB.NLDOADIGHNG(CS_0024_003C_003E8__locals7._003C_003E4__this)) is NJAHFIIIBEB.CEEEABDKJKP cEEEABDKJKP))
		{
			return;
		}
		GEGNCIHGJDM = true;
		DarKovCursor.DPFEIGDGFFM(this);
		CS_0024_003C_003E8__locals7.onCloseCompleted = (MMCIMBBDCPD.CEGOMBCLFEM as FILBJFEGLHE)?.IJAFHEDABOE;
		if (CS_0024_003C_003E8__locals7.onCloseCompleted != null)
		{
			cEEEABDKJKP.LANABCFKEAD((JMONJFCHFJH task, object userData) =>
			{
				Action action = CS_0024_003C_003E8__locals7.onCloseCompleted;
				CS_0024_003C_003E8__locals7.onCloseCompleted = null;
				action?.Invoke();
			});
		}
	}

	private void JKPNKOIJNHJ(AMGPMBCLBIO BKAIJJNILGJ, KeyCode IPIGEFIKMMA, OEJACKPCJAB GGFKMNJJDLE)
	{
		LGONBAIPNKI CS_0024_003C_003E8__locals4 = new LGONBAIPNKI();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.tabType = GGFKMNJJDLE;
		if (OMBBPLJLIGK.TryGetValue(BKAIJJNILGJ, out var value))
		{
			IANDKCMEBIC(value);
			OMBBPLJLIGK.Remove(BKAIJJNILGJ);
		}
		if (IPIGEFIKMMA != KeyCode.None)
		{
			OMBBPLJLIGK.set_Item(BKAIJJNILGJ, IPIGEFIKMMA);
			PAENKLKDEAA(IPIGEFIKMMA, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.KHPHOOEGDJB(CS_0024_003C_003E8__locals4.tabType);
			});
		}
	}
}
