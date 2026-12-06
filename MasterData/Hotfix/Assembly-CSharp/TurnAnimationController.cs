using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class TurnAnimationController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class CEFJABEJCEJ
	{
		public TurnAnimationController _003C_003E4__this;

		public DNJBEJGCEKM msg;

		internal void EPNBEBGBEKO(object o)
		{
			_003C_003E4__this.EKDOMDOGMCC(msg);
		}

		public CEFJABEJCEJ()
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
	private sealed class LAEJACHGBDN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public TurnAnimationController _003C_003E4__this;

		public DNJBEJGCEKM msg;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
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
				/*Error near IL_0002: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
		}

		[DebuggerHidden]
		public LAEJACHGBDN(int _003C_003E1__state)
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
			TurnAnimationController turnAnimationController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < 11)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			turnAnimationController.PPLPIGFMLJO(msg);
			return false;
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

	public Text roundText;

	private float GFJHLIGDJOO;

	private float DEFLMMOGHLJ = 1.6f;

	private bool KDBKFDLHFCH;

	public Text m_LeftRoundText;

	public Text m_CurRoundTxt;

	public Animator m_Animtor;

	public Transform m_CurRoundTrans;

	public Transform m_LeftRoundTrans;

	public Transform m_Root;

	public Text m_LeftRountText;

	private AJKNCHEJGEA FCNGKMBFKJA;

	public bool AJFOPBEKJPA => KDBKFDLHFCH;

	public void OCPFEPFDODC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		CEFJABEJCEJ CS_0024_003C_003E8__locals6 = new CEFJABEJCEJ();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.msg = IHIJNGMLPPK;
		StageSide stageSide = (StageSide)CS_0024_003C_003E8__locals6.msg.PGLIFEADPLM;
		Singleton<OGNDAJIEOHA>.Instance.IHJAMAJDEKL = true;
		if (stageSide == StageSide.Player1 && Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH == 1)
		{
			EKDOMDOGMCC(CS_0024_003C_003E8__locals6.msg);
			return;
		}
		FCNGKMBFKJA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EKDOMDOGMCC(CS_0024_003C_003E8__locals6.msg);
		});
	}

	private void AAOCLLBOIMM(StageSide ECPLMNIMDGH)
	{
		gameObject.SetActive(value: true);
		m_CurRoundTrans.gameObject.SetActive(value: true);
		m_LeftRoundTrans.gameObject.SetActive(value: false);
		GFJHLIGDJOO = DEFLMMOGHLJ;
		roundText.text = HOMJKCMHFCE.OEFJKLGKDEC(6026);
		m_Animtor.SetInteger("Color", 1);
		m_CurRoundTxt.text = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH.ToString();
		KDBKFDLHFCH = true;
	}

	private void Awake()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(10u, OCPFEPFDODC);
	}

	public void BBKHNPMJLLG(StageSide ECPLMNIMDGH)
	{
		gameObject.transform.SetAsLastSibling();
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB != 13)
		{
			gameObject.SetActive(value: true);
			m_CurRoundTrans.gameObject.SetActive(value: true);
			m_LeftRoundTrans.gameObject.SetActive(value: false);
			GFJHLIGDJOO = DEFLMMOGHLJ;
			int value = 0;
			string text = string.Empty;
			switch (ECPLMNIMDGH)
			{
			case StageSide.Player1:
			{
				bool flag2 = ECPLMNIMDGH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
				value = ((!flag2) ? 1 : 0);
				text = JPKBLHJDOAI.MEKONCAOKFG(flag2 ? LKPKEOCIFAI.FJHELPGOLFH(6025).NHIJNFCHPLL : LKPKEOCIFAI.FJHELPGOLFH(6026).NHIJNFCHPLL);
				break;
			}
			case StageSide.Player2:
			{
				bool flag = ECPLMNIMDGH == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB;
				value = ((ECPLMNIMDGH != Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB) ? 1 : 0);
				text = JPKBLHJDOAI.MEKONCAOKFG(flag ? LKPKEOCIFAI.FJHELPGOLFH(6025).NHIJNFCHPLL : LKPKEOCIFAI.FJHELPGOLFH(6026).NHIJNFCHPLL);
				break;
			}
			case StageSide.Player3:
				value = 2;
				text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(6027).NHIJNFCHPLL);
				break;
			case StageSide.Player4:
				value = 3;
				text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(6039).NHIJNFCHPLL);
				break;
			}
			roundText.text = text;
			m_Animtor.SetInteger("Color", value);
			m_CurRoundTxt.text = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH.ToString();
			KDBKFDLHFCH = true;
		}
		else
		{
			KDBKFDLHFCH = false;
			Singleton<OGNDAJIEOHA>.Instance.IHJAMAJDEKL = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(11u, this);
			gameObject.SetActive(value: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(1101u, this, true);
		}
	}

	public void PPLPIGFMLJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1101u, this, false);
		StageSide eCPLMNIMDGH = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
		_ = (StageSide)IHIJNGMLPPK.NGKDJOAJPGD;
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		int num = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH;
		m_LeftRoundTrans.gameObject.SetActive(value: false);
		if (hNOIJIAPLAD.OFPNIJOJJPE == 0 || (hNOIJIAPLAD.OFPNIJOJJPE != 0 && num <= hNOIJIAPLAD.OFPNIJOJJPE))
		{
			BBKHNPMJLLG(eCPLMNIMDGH);
		}
	}

	private void Update()
	{
		if (AJFOPBEKJPA && GFJHLIGDJOO > 0f)
		{
			GFJHLIGDJOO -= Time.deltaTime;
			if (GFJHLIGDJOO < 0f)
			{
				KDBKFDLHFCH = false;
				Singleton<OGNDAJIEOHA>.Instance.IHJAMAJDEKL = false;
				Singleton<MessageSystemEx>.Instance.SendMessage(11u, this);
				gameObject.SetActive(value: false);
				Singleton<MessageSystemEx>.Instance.SendMessage(1101u, this, true);
			}
		}
	}

	private void EKDOMDOGMCC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<KCNALCBOMGF>(LODPNJFOIBN.UIEmbattlePanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
		{
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(IMNJICCKGHC(IHIJNGMLPPK));
		}
		else
		{
			PPLPIGFMLJO(IHIJNGMLPPK);
		}
	}

	[IteratorStateMachine(typeof(LAEJACHGBDN))]
	private IEnumerator IMNJICCKGHC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LAEJACHGBDN(0)
		{
			_003C_003E4__this = this,
			msg = IHIJNGMLPPK
		};
	}

	public void KCBKKIELPNK(StageSide ECPLMNIMDGH)
	{
		AAOCLLBOIMM(ECPLMNIMDGH);
		gameObject.transform.SetAsLastSibling();
	}

	private void IPKOLFAAMMH(StageSide ECPLMNIMDGH)
	{
		gameObject.SetActive(value: true);
		m_CurRoundTrans.gameObject.SetActive(value: true);
		m_LeftRoundTrans.gameObject.SetActive(value: false);
		GFJHLIGDJOO = DEFLMMOGHLJ;
		roundText.text = HOMJKCMHFCE.OEFJKLGKDEC(6025);
		m_Animtor.SetInteger("Color", 0);
		m_CurRoundTxt.text = Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH.ToString();
		KDBKFDLHFCH = true;
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(10u, OCPFEPFDODC);
		if (FCNGKMBFKJA != null && !FCNGKMBFKJA.LLLONELJNAG)
		{
			FCNGKMBFKJA.OFCHJEBIIKP();
		}
	}
}
