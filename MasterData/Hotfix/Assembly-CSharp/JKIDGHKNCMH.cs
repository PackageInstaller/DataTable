using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class JKIDGHKNCMH : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	[CompilerGenerated]
	private sealed class BENGJKCEJKL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public JKIDGHKNCMH _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public BENGJKCEJKL(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			JKIDGHKNCMH jKIDGHKNCMH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (Singleton<POIKMNKBCAF>.Instance.BHHFPHLABHD(PAOIJNAMCPC.SlgPrefight, jKIDGHKNCMH.JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP))
				{
					jKIDGHKNCMH.EOBHELMIIEL.gameObject.SetActive(value: false);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				return false;
			case 1:
				_003C_003E1__state = -1;
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public LuaBindingNew LFGBCHKLDHE;

	public LuaBindingNew EFDJHBOMALO;

	public Dictionary<uint, LuaBindingNew> IIHKEDFFOMI = new Dictionary<uint, LuaBindingNew>();

	public Dictionary<uint, LuaBindingNew> NFHHKBDIOOA = new Dictionary<uint, LuaBindingNew>();

	public GFButton OMBLGEKENFA;

	public Button CELCJNLKPAD;

	public Button LHOBHINFLFO;

	public Button NMCOAEOMIOA;

	public Transform AEJKHIPKDNJ;

	public Transform OBOEPKHJEBJ;

	public Transform NGHFEJFPHEP;

	public Transform DDKJEHBNIIB;

	public Transform HDPPNBLHHMN;

	public GFButton OEHJLLOGEEN;

	public Transform HJIOGPKFKNA;

	public Transform AFHCNLDEAHA;

	public Transform FGPPPHHFMNE;

	public Text BDINMGKOCFC;

	public Button KFNECCDOIIK;

	public Transform INKOJINOKNI;

	public Text FPCKHFEHENJ;

	public InputField MNJNEDFMCBG;

	public RectTransform NGJGHCCLJDH;

	public SuperGridScrollerController OLKIHNNIILJ;

	public Animator EOBHELMIIEL;

	public CanvasGroup KPBFJPDCEGC;

	private BABLHINEDMD JMCIPLKBBGP;

	public void FJCKNDEFDKB(bool JLDANEKNAAH)
	{
		EOBHELMIIEL.gameObject.SetActive(value: true);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeOut);
		EOBHELMIIEL.ResetTrigger(UIFadeOutHelper.FadeIn);
		if (!JLDANEKNAAH)
		{
			EOBHELMIIEL.Play(UIFadeOutHelper.FadeIn, 0, 0f);
		}
		else
		{
			EOBHELMIIEL.Play(UIFadeOutHelper.FadeIn, 0, 1f);
		}
	}

	public void FPNPPHIPMGF(bool JMIBAFKJDJF)
	{
		if (JMIBAFKJDJF)
		{
			KPBFJPDCEGC.alpha = 1f;
			KPBFJPDCEGC.blocksRaycasts = true;
		}
		else
		{
			KPBFJPDCEGC.alpha = 0f;
			KPBFJPDCEGC.blocksRaycasts = false;
		}
	}

	private void OOELCLALIBH(Transform KMJIHGABOMM)
	{
		LFGBCHKLDHE = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		HJIOGPKFKNA = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_TabBtn") as Transform;
		AFHCNLDEAHA = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_ObjectTab") as Transform;
		Transform transform = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_BtnScreen") as Transform;
		GameObject gameObject = UnityEngine.Object.Instantiate(transform.GetComponent<ScrollListChild>().childItem.gameObject, transform);
		EFDJHBOMALO = gameObject.GetComponent<LuaBindingNew>();
		KFNECCDOIIK = EFDJHBOMALO.JOKJKBCBJAG("mBtn_TypeScreen") as Button;
		NGHFEJFPHEP = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_ScreenList") as Transform;
		DDKJEHBNIIB = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_Root") as Transform;
		FGPPPHHFMNE = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_Screen") as Transform;
		HDPPNBLHHMN = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_TypeInfo") as Transform;
		OEHJLLOGEEN = LFGBCHKLDHE.JOKJKBCBJAG("mBtn_Close") as GFButton;
		EOBHELMIIEL = LFGBCHKLDHE.JOKJKBCBJAG("mAnimator_Root") as Animator;
		INKOJINOKNI = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_ChrNone") as Transform;
		MNJNEDFMCBG = LFGBCHKLDHE.JOKJKBCBJAG("mInput_Search") as InputField;
		KPBFJPDCEGC = LFGBCHKLDHE.JOKJKBCBJAG("mCanvasGroup") as CanvasGroup;
		NGJGHCCLJDH = LFGBCHKLDHE.JOKJKBCBJAG("mGrpListRobot") as RectTransform;
		OLKIHNNIILJ = LFGBCHKLDHE.JOKJKBCBJAG("RobotList") as SuperGridScrollerController;
		LuaBindingNew component = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_ChrChangeDutyTabItem.prefab"), HJIOGPKFKNA).GetComponent<LuaBindingNew>();
		IIHKEDFFOMI.Add(0u, component);
		for (int i = 0; i < LKPKEOCIFAI.POFLOCECNIK.Count; i++)
		{
			NJEACMNLNFB nJEACMNLNFB = LKPKEOCIFAI.POFLOCECNIK[i];
			component = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_ChrChangeDutyTabItem.prefab"), HJIOGPKFKNA).GetComponent<LuaBindingNew>();
			(component.JOKJKBCBJAG("mTrans_Icon") as Image).sprite = APCFNMEIDEM.NICJEEFJIAD(nJEACMNLNFB.HJANMMINPGN);
			IIHKEDFFOMI.Add(nJEACMNLNFB.IHCHOJFOAAJ, component);
		}
		for (uint num = 0u; num < 2; num++)
		{
			component = UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.AIENFCKDMCG("Btn_OfflineChangeTypeTabItem.prefab"), AFHCNLDEAHA).GetComponent<LuaBindingNew>();
			Text text = component.GMBACJEEACH<Text>("mText_Type");
			if (num == 0)
			{
				text.text = "人型";
			}
			else
			{
				text.text = "敌人";
			}
			NFHHKBDIOOA.Add(num, component);
		}
		CELCJNLKPAD = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.JOKJKBCBJAG("mTrans_BtnConfirm") as Transform);
		LHOBHINFLFO = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.JOKJKBCBJAG("mTrans_BtnChange") as Transform);
		NMCOAEOMIOA = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.JOKJKBCBJAG("mTrans_BtnRemove") as Transform);
		OMBLGEKENFA = MHCKECCEIAH.LAHMENLJLNI(LFGBCHKLDHE.JOKJKBCBJAG("mTrans_BtnBack") as Transform) as GFButton;
		AEJKHIPKDNJ = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_Action") as Transform;
		OBOEPKHJEBJ = LFGBCHKLDHE.JOKJKBCBJAG("mTrans_None") as Transform;
		FPCKHFEHENJ = LFGBCHKLDHE.JOKJKBCBJAG("mTxt_Tips") as Text;
		JMCIPLKBBGP.IEHMBOJDDEJ(this);
	}

	public bool JMPMDLNJKKJ()
	{
		return KPBFJPDCEGC.blocksRaycasts;
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		JIMBEGHOAAG = true;
		Singleton<MessageSystemEx>.Instance.SendMessage(101139u, this);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		OOELCLALIBH(MLLNNPOCEDM.transform);
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Escape, JMCIPLKBBGP.MFAEDABLJDB.FKBOJPFHIBN);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.Return, JMCIPLKBBGP.MFAEDABLJDB.HBPIKJMNGKL);
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.KeypadEnter, JMCIPLKBBGP.MFAEDABLJDB.HBPIKJMNGKL);
		GameRoot.Instance.StartCoroutineSys(IMNJICCKGHC());
	}

	public JKIDGHKNCMH(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		JMCIPLKBBGP = (BABLHINEDMD)BLBAOLKJKLI.CEGOMBCLFEM;
	}

	[IteratorStateMachine(typeof(BENGJKCEJKL))]
	private IEnumerator IMNJICCKGHC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BENGJKCEJKL(0)
		{
			_003C_003E4__this = this
		};
	}

	public void BNMIMODLHDJ()
	{
		EOBHELMIIEL.SetTrigger(UIFadeOutHelper.FadeOut);
	}
}
