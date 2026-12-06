using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using Live2D.Cubism.Framework.Motion;
using Live2D.Cubism.Rendering;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using Utage;
using XLua.LuaUiBind;

public class AJNKEGJEDCL : EHKDLBMHLFP
{
	private JPMAEMHFPPK FJOHFBDLKDH;

	private List<uint> MJBEIBBKNIN = new List<uint>();

	private NDFIBDDCFNE KGJIBHDGOIH;

	private List<uint> OPGAFIFPKPC = new List<uint>();

	private AJKNCHEJGEA MLEJECGPGKJ;

	private AJKNCHEJGEA EOBIIBIACGF;

	private uint AHNPJPCHCPF;

	private float MFBGBGLAPDI;

	private TweenerCore<float, float, FloatOptions> NPCHHNHDMCO;

	private TweenerCore<float, float, FloatOptions> JLFJJJPOFGJ;

	private TweenerCore<float, float, FloatOptions> KFDLLIFOLJN;

	private GameObject JPPCHAJEDOD;

	private GameObject OCOLHJEPGLG;

	private static readonly int DIFIPINDMIF = Animator.StringToHash("LevelUp");

	private static readonly int JFDGPGHLCKL = Animator.StringToHash("FadeOut");

	private List<LEICAIHPCBN> AHAOPIFDPAL = new List<LEICAIHPCBN>();

	private LuaBindingNew EBPOFLJGDIC;

	private Text LALKKEHDAJD;

	private UICountdown IEDAMBOBOGE;

	private Button PJDEIBNPIJN;

	private Text ALECGJNLLNK;

	private SmoothMask MDGEMPAAABJ;

	private Button GGMOOAPGDEF;

	private Text DHKGDMHEPCC;

	private Text OCFMCDBPDCE;

	private ScrollListChild FAALMOIFKAC;

	private SuperGridScrollerController CMKMNMPAKDE;

	private Button NLHEFBAELJH;

	private Button MKFMPMFFOLA;

	private RectTransform DBMJNNELMOI;

	private GFButton JGOCBFBIGHK;

	private RectTransform DHHDLIMMEOJ;

	private Animator JGMKNEHIPKC;

	private Animator ODHINADKDIE;

	private Text INHJIBPFNFH;

	private CubismRenderController NINMDEEAPOC;

	private Live2DMotions GBMMGPLJLPK;

	private CubismMotionController ACAAAHOPDAG;

	private void HINIMEIOMNB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint lOLCHHKOLIP = (uint)DKMPBDOFJNA.NGKDJOAJPGD;
		DACOPGBOEAB(lOLCHHKOLIP);
		uint num = Singleton<LPLPFHDNJHM>.Instance.FOOABGGIKON(FJOHFBDLKDH.HADLJHNHFNC);
		float num2 = Singleton<LPLPFHDNJHM>.Instance.IBCPLGENMOM(FJOHFBDLKDH.HADLJHNHFNC);
		if (num != AHNPJPCHCPF)
		{
			AFDPDAMINDP aFDPDAMINDP = new AFDPDAMINDP
			{
				HADLJHNHFNC = FJOHFBDLKDH.HADLJHNHFNC,
				COALPCGFHHG = AHNPJPCHCPF,
				CDDNEHGMLHK = num,
				GNLIIJEOFDC = MFBGBGLAPDI,
				EIMBCFIAHEL = num2
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRubyStoreLvUpDialog, aFDPDAMINDP);
		}
		else
		{
			float duration = Mathf.Min(num2 - MFBGBGLAPDI, 0.5f);
			NPCHHNHDMCO = DOTween.To(() =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xE9*/;
			}, (float IMBDBDFDNLH) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEC*/;
			}, num2, duration);
			bool flag = Singleton<LPLPFHDNJHM>.Instance.PNJMLOEBPNM(FJOHFBDLKDH.HADLJHNHFNC, out var JOCLPKEJGPM, out var HIDMHKCBMGC);
			INHJIBPFNFH.text = (flag ? HOMJKCMHFCE.OEFJKLGKDEC(260245) : $"{JOCLPKEJGPM}/{HIDMHKCBMGC}");
		}
		AHNPJPCHCPF = num;
		MFBGBGLAPDI = num2;
	}

	private void CFGCMHLILLK(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	[CompilerGenerated]
	private void MOJKFJNBJHD(object BPHHALPPCME)
	{
		JGMKNEHIPKC.SetTrigger(JFDGPGHLCKL);
		ACAAAHOPDAG.AOGJLPCPFGJ();
	}

	private void DEEKLAOIBLO()
	{
		Canvas component = EANLGNOHIBE.GetComponent<Canvas>();
		UISortingOrderController component2 = NINMDEEAPOC.GetComponent<UISortingOrderController>();
		NINMDEEAPOC.GGGMNGFNPJH = component.sortingOrder + component2.PrefabRelativeSortingOrder;
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void DHIAAJDBJLA()
	{
		if (MLEJECGPGKJ != null)
		{
			MLEJECGPGKJ.OFCHJEBIIKP();
			MLEJECGPGKJ = null;
		}
		if (EOBIIBIACGF != null)
		{
			EOBIIBIACGF.OFCHJEBIIKP();
			EOBIIBIACGF = null;
		}
		if (NPCHHNHDMCO != null)
		{
			NPCHHNHDMCO.Kill();
			NPCHHNHDMCO = null;
		}
	}

	private void LENPJBIJAKI()
	{
		if (EOBIIBIACGF != null)
		{
			EOBIIBIACGF.OFCHJEBIIKP();
			EOBIIBIACGF = null;
		}
		DHHDLIMMEOJ.gameObject.SetActive(value: false);
		ACAAAHOPDAG.AOGJLPCPFGJ();
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		JMIMJLGFKGJ();
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void CAJLOOPEAJI()
	{
		uint num = Singleton<LPLPFHDNJHM>.Instance.FOOABGGIKON(FJOHFBDLKDH.HADLJHNHFNC);
		bool flag = Singleton<LPLPFHDNJHM>.Instance.PNJMLOEBPNM(FJOHFBDLKDH.HADLJHNHFNC, out var JOCLPKEJGPM, out var HIDMHKCBMGC);
		float num2 = Singleton<LPLPFHDNJHM>.Instance.IBCPLGENMOM(FJOHFBDLKDH.HADLJHNHFNC);
		ALECGJNLLNK.text = Singleton<LPLPFHDNJHM>.Instance.EDKBABOPDHN(FJOHFBDLKDH.HADLJHNHFNC, num);
		INHJIBPFNFH.text = (flag ? HOMJKCMHFCE.OEFJKLGKDEC(260245) : $"{JOCLPKEJGPM}/{HIDMHKCBMGC}");
		MDGEMPAAABJ.FillAmount = num2;
		AHNPJPCHCPF = num;
		MFBGBGLAPDI = num2;
	}

	protected override long DMOHGDOLALP()
	{
		return FJOHFBDLKDH.ONICPOLHFEP;
	}

	private void MAHEPPBEEHC()
	{
		OPGAFIFPKPC.Clear();
		List<JPAAKEKGGFK> list = LKPKEOCIFAI.KMNDGMNJPLH.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			OPGAFIFPKPC.Add(list.get_Item(i).IHCHOJFOAAJ);
		}
	}

	private void MDEOHDGLICJ()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Combine(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		Singleton<MessageSystemEx>.Instance.AddListener(1901u, HINIMEIOMNB);
		Singleton<MessageSystemEx>.Instance.AddListener(1903u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.AddListener(1902u, JMGCBEMBNAB);
		Singleton<MessageSystemEx>.Instance.AddListener(5000u, GKHIABNLNHG);
	}

	private void IBKHNIKNMJB(int AJHOHMNKFJH, LoopGridViewItem MHKAFCPGLBK)
	{
		uint iKFDAONOKLM = MJBEIBBKNIN.get_Item(AJHOHMNKFJH);
		((LEICAIHPCBN)MHKAFCPGLBK.DMLAAAJAFLL).PKBKGFGNFBL(AJHOHMNKFJH + 1, iKFDAONOKLM, FJOHFBDLKDH.HADLJHNHFNC);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		JEJJJOPFHML();
		KMALLIFKEPN();
		DHIAAJDBJLA();
		MODICEEOPPK();
	}

	[CompilerGenerated]
	private void BMFGBLOOGCJ(float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	private void PPLLHILLAJP()
	{
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(FJOHFBDLKDH.HADLJHNHFNC);
		LALKKEHDAJD.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		IEDAMBOBOGE.GMBABDPHHIL(FJOHFBDLKDH.ONICPOLHFEP);
		DHHDLIMMEOJ.gameObject.SetActive(value: false);
		DBMJNNELMOI.gameObject.SetActive(value: false);
		JPPCHAJEDOD.SetActive(Singleton<LPLPFHDNJHM>.Instance.GJOKJFIDEND(FJOHFBDLKDH.HADLJHNHFNC));
		OCOLHJEPGLG.SetActive(Singleton<LPLPFHDNJHM>.Instance.FGGHDEDMANB(FJOHFBDLKDH.HADLJHNHFNC));
	}

	private void DPOFJKEEDCD()
	{
		JPPCHAJEDOD = PJDEIBNPIJN.transform.Find("Root/Trans_RedPoint").gameObject;
		OCOLHJEPGLG = GGMOOAPGDEF.transform.Find("Root/Trans_RedPoint").gameObject;
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		LALKKEHDAJD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextAcName");
		IEDAMBOBOGE = EBPOFLJGDIC.GMBACJEEACH<UICountdown>("mUICountdown_Text_Time");
		PJDEIBNPIJN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnMission");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		MDGEMPAAABJ = EBPOFLJGDIC.GMBACJEEACH<SmoothMask>("mSlider_ProgressBar");
		GGMOOAPGDEF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Reward");
		DHKGDMHEPCC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe_Favorability");
		OCFMCDBPDCE = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Describe_Dialog");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		MKFMPMFFOLA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnHome");
		DBMJNNELMOI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Favorability");
		JGOCBFBIGHK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ImgCat");
		DHHDLIMMEOJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dialog");
		JGMKNEHIPKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Dialog");
		ODHINADKDIE = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpExp");
		INHJIBPFNFH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_LvNum");
		NINMDEEAPOC = EBPOFLJGDIC.GMBACJEEACH<CubismRenderController>("mCubismRenderController_greencat");
		GBMMGPLJLPK = EBPOFLJGDIC.GMBACJEEACH<Live2DMotions>("mLive2DMotions_greencat");
		ACAAAHOPDAG = EBPOFLJGDIC.GMBACJEEACH<CubismMotionController>("mCubismMotionController_greencat");
	}

	private void MODICEEOPPK()
	{
		SuperGridScrollerController cMKMNMPAKDE = CMKMNMPAKDE;
		cMKMNMPAKDE.FNDPOPNPFMI = (Action<LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE.FNDPOPNPFMI, new Action<LoopGridViewItem>(KFPHNKPNIPP));
		SuperGridScrollerController cMKMNMPAKDE2 = CMKMNMPAKDE;
		cMKMNMPAKDE2.PLPAJEHLGFB = (Action<int, LoopGridViewItem>)Delegate.Remove(cMKMNMPAKDE2.PLPAJEHLGFB, new Action<int, LoopGridViewItem>(IBKHNIKNMJB));
		Singleton<MessageSystemEx>.Instance.RemoveListener(1901u, HINIMEIOMNB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1903u, JBGFNIKMEJL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1902u, JMGCBEMBNAB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(5000u, GKHIABNLNHG);
	}

	private void KFPHNKPNIPP(LoopGridViewItem BPNAMLNEDMJ)
	{
		LEICAIHPCBN item = (LEICAIHPCBN)(BPNAMLNEDMJ.DMLAAAJAFLL = new LEICAIHPCBN(BPNAMLNEDMJ.transform));
		AHAOPIFDPAL.Add(item);
	}

	[CompilerGenerated]
	private void EKMLOKODAKF(object BPHHALPPCME)
	{
		DBMJNNELMOI.gameObject.SetActive(value: false);
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}

	private void EHPKIDDDNID(GameObject PJIBLJBPEAO)
	{
		JPMAEMHFPPK jPMAEMHFPPK = new JPMAEMHFPPK
		{
			HADLJHNHFNC = FJOHFBDLKDH.HADLJHNHFNC,
			ONICPOLHFEP = FJOHFBDLKDH.ONICPOLHFEP
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRubyStoreMissionDialog, jPMAEMHFPPK);
	}

	private void NNCDDILDEHO()
	{
		if (KGJIBHDGOIH != null)
		{
			KGJIBHDGOIH.MHEEICBDOEE();
		}
		Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(MJNHLHOIFMD, "TopResourceBarRoot(Clone)");
		if (transform == null)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object BPNAMLNEDMJ) =>
			{
				NNCDDILDEHO();
			});
			return;
		}
		IBGJMHOLCHI dataById = LKPKEOCIFAI.BLBJPKKNLEP.GetDataById(FJOHFBDLKDH.HADLJHNHFNC);
		KGJIBHDGOIH = new NDFIBDDCFNE(transform.transform, MDBOOEDJLKF: true);
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.set_Item("id", (int)dataById.HFECNFHCGGM);
		dictionary.set_Item("param", 0);
		KGJIBHDGOIH.PKBKGFGNFBL(dictionary);
	}

	protected override void HEIOIBOCHLK()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected I4, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)(/*Error near IL_0003: Stack underflow*/ + /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private float AHEMCLCHAMC()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE9*/;
	}

	private void JBGFNIKMEJL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		for (int i = 0; i < AHAOPIFDPAL.Count; i++)
		{
			AHAOPIFDPAL.get_Item(i).JBGFNIKMEJL();
		}
	}

	private void DACOPGBOEAB(uint LOLCHHKOLIP)
	{
		DBMJNNELMOI.gameObject.SetActive(value: true);
		DHKGDMHEPCC.text = $"+{LOLCHHKOLIP}";
		MLEJECGPGKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2.33f, (object BPHHALPPCME) =>
		{
			DBMJNNELMOI.gameObject.SetActive(value: false);
		});
	}

	private void GKHIABNLNHG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (KGJIBHDGOIH != null)
		{
			KGJIBHDGOIH.CNOJEBGJKCK();
		}
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		JMIMJLGFKGJ();
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	private void GGOCFLDOGHF()
	{
		MJBEIBBKNIN.Clear();
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.IPOBONLDKIP.GetDataById(FJOHFBDLKDH.HADLJHNHFNC).BJHIGAPDGBP;
		for (int i = 0; i < repeatedField.Count; i++)
		{
			MJBEIBBKNIN.Add(repeatedField[i]);
		}
		CMKMNMPAKDE.NDHGHLJMJKB = MJBEIBBKNIN.Count;
	}

	[CompilerGenerated]
	private void FAPFMAIFMCO(object BPNAMLNEDMJ)
	{
		NNCDDILDEHO();
	}

	private void JMIMJLGFKGJ()
	{
		JPPCHAJEDOD.SetActive(Singleton<LPLPFHDNJHM>.Instance.GJOKJFIDEND(FJOHFBDLKDH.HADLJHNHFNC));
		OCOLHJEPGLG.SetActive(Singleton<LPLPFHDNJHM>.Instance.FGGHDEDMANB(FJOHFBDLKDH.HADLJHNHFNC));
	}

	private void JMGCBEMBNAB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OOCBIHBMDFA();
		AFDPDAMINDP aFDPDAMINDP = (AFDPDAMINDP)DKMPBDOFJNA.NGKDJOAJPGD;
		MDGEMPAAABJ.FillAmount = 0f;
		float mFBGBGLAPDI = MFBGBGLAPDI;
		ALECGJNLLNK.text = Singleton<LPLPFHDNJHM>.Instance.EDKBABOPDHN(FJOHFBDLKDH.HADLJHNHFNC, AHNPJPCHCPF);
		NPCHHNHDMCO = DOTween.To(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE9*/;
		}, (float IMBDBDFDNLH) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xEC*/;
		}, MFBGBGLAPDI, mFBGBGLAPDI);
		bool flag = Singleton<LPLPFHDNJHM>.Instance.PNJMLOEBPNM(FJOHFBDLKDH.HADLJHNHFNC, out var JOCLPKEJGPM, out var HIDMHKCBMGC);
		INHJIBPFNFH.text = (flag ? HOMJKCMHFCE.OEFJKLGKDEC(260245) : $"{JOCLPKEJGPM}/{HIDMHKCBMGC}");
		NPCHHNHDMCO.onComplete = NBGDMGDLJHG;
		ODHINADKDIE.SetTrigger(DIFIPINDMIF);
		for (int num = 0; num < AHAOPIFDPAL.Count; num++)
		{
			AHAOPIFDPAL.get_Item(num).JMGCBEMBNAB(aFDPDAMINDP.COALPCGFHHG, aFDPDAMINDP.CDDNEHGMLHK);
		}
		HFCOPCABLDN(null);
	}

	private void KKMPJEBJDMC()
	{
		if (OPGAFIFPKPC.Count <= 0)
		{
			MAHEPPBEEHC();
		}
		int index = UnityEngine.Random.Range(0, OPGAFIFPKPC.Count);
		uint num = OPGAFIFPKPC.get_Item(index);
		JPAAKEKGGFK dataById = LKPKEOCIFAI.KMNDGMNJPLH.GetDataById(num);
		DHHDLIMMEOJ.gameObject.SetActive(value: true);
		OCFMCDBPDCE.text = dataById.NMBKOAHJKPN.EFBNCCHMFCE;
		AnimationClip clip = GBMMGPLJLPK.animationData[0].clip;
		ACAAAHOPDAG.GGDJNBLADFD(clip, 0, 3);
		EOBIIBIACGF = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(2f, (object BPHHALPPCME) =>
		{
			JGMKNEHIPKC.SetTrigger(JFDGPGHLCKL);
			ACAAAHOPDAG.AOGJLPCPFGJ();
		});
		OPGAFIFPKPC.RemoveAt(index);
	}

	private void KMALLIFKEPN()
	{
		if (KGJIBHDGOIH != null)
		{
			KGJIBHDGOIH.MHEEICBDOEE();
			KGJIBHDGOIH = null;
		}
	}

	private void JEJJJOPFHML()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		CMKMNMPAKDE.NBMOCKPCHGI();
		AHAOPIFDPAL.Clear();
	}

	private void OJEBPCEDGBL()
	{
		MHCKECCEIAH.DCCGIKDBLPO(GGMOOAPGDEF).onClick = GEDELEIGCHC;
		MHCKECCEIAH.DCCGIKDBLPO(PJDEIBNPIJN).onClick = EHPKIDDDNID;
		MHCKECCEIAH.DCCGIKDBLPO(MKFMPMFFOLA).onClick = FGNAEAMHKMI;
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = CFGCMHLILLK;
		MHCKECCEIAH.DCCGIKDBLPO(JGOCBFBIGHK).onClick = HFCOPCABLDN;
	}

	private void FGNAEAMHKMI(GameObject PJIBLJBPEAO)
	{
		_ = 3;
		/*Error near IL_0001: Unknown opcode: 0xEC*/;
	}

	public AJNKEGJEDCL(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null)
		{
			FJOHFBDLKDH = (JPMAEMHFPPK)BLBAOLKJKLI.CEGOMBCLFEM;
		}
	}

	private void GEDELEIGCHC(GameObject PJIBLJBPEAO)
	{
		JPMAEMHFPPK jPMAEMHFPPK = new JPMAEMHFPPK
		{
			HADLJHNHFNC = FJOHFBDLKDH.HADLJHNHFNC,
			ONICPOLHFEP = FJOHFBDLKDH.ONICPOLHFEP
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIRubyStoreRewardPreviewDialog, jPMAEMHFPPK);
	}

	[CompilerGenerated]
	private void FLGEICCOHKL(float IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xEC*/;
	}

	[CompilerGenerated]
	private float PIGOLIPOGCK()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xE9*/;
	}

	private void HFCOPCABLDN(GameObject PJIBLJBPEAO)
	{
		LENPJBIJAKI();
		KKMPJEBJDMC();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		DPOFJKEEDCD();
		DEEKLAOIBLO();
		PPLLHILLAJP();
		CAJLOOPEAJI();
		MAHEPPBEEHC();
		OJEBPCEDGBL();
		GGOCFLDOGHF();
		IEFJJDIPBFP.JPCFHINBFMJ.LPGHBBNLIFA(MDBOOEDJLKF: true);
		NNCDDILDEHO();
		MDEOHDGLICJ();
	}
}
