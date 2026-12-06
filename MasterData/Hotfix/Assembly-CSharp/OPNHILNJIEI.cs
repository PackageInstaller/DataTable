using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.Physics;
using UnityEngine;

public abstract class OPNHILNJIEI<T> : HNNPNJICPLP where T : CCDCOAOOJIJ
{
	[CompilerGenerated]
	private sealed class KPIKBNDHHMP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delayTime;

		public global::OPNHILNJIEI<T> _003C_003E4__this;

		public float effectPlayTime;

		public string effectStr;

		public ENCNFDNCNNN model;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ > (double)(uint)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ > (double)(uint)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KPIKBNDHHMP(int _003C_003E1__state)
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
			global::OPNHILNJIEI<T> oPNHILNJIEI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0064;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0064;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0064:
				if (delayTime > effectPlayTime)
				{
					delayTime -= Time.deltaTime * oPNHILNJIEI.OGAHJJLDFAI.EELCGOKKNAE;
					_003C_003E2__current = new WaitForEndOfFrame();
					_003C_003E1__state = 1;
					return true;
				}
				if (effectPlayTime > 0f && !string.IsNullOrEmpty(effectStr))
				{
					EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(effectStr);
					FOLIEOFGDCF fOLIEOFGDCF = oPNHILNJIEI.OGAHJJLDFAI;
					eFHAFGNGNDK.PADJHECFOCO();
					eFHAFGNGNDK.JHBDBMCLKCK(Vector3.one);
					eFHAFGNGNDK.IKFEKJOELCN(fOLIEOFGDCF.BHHDFGNPJGE.DNDDFBCEICN);
				}
				break;
			}
			if (delayTime > 0f)
			{
				delayTime -= Time.deltaTime * oPNHILNJIEI.OGAHJJLDFAI.EELCGOKKNAE;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 2;
				return true;
			}
			if (model != null && model.JLJJLHALGAD != null)
			{
				model.FPNPPHIPMGF(IMBDBDFDNLH: false);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(609u, oPNHILNJIEI.OGAHJJLDFAI);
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

	[CompilerGenerated]
	private sealed class MEKJFIEGKGJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delayTime;

		public global::OPNHILNJIEI<T> _003C_003E4__this;

		public ENCNFDNCNNN model;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ > (double)(uint)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ > (double)(uint)((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MEKJFIEGKGJ(int _003C_003E1__state)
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
			global::OPNHILNJIEI<T> oPNHILNJIEI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (delayTime > 0f)
			{
				delayTime -= Time.deltaTime * oPNHILNJIEI.OGAHJJLDFAI.EELCGOKKNAE;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (model != null && model.JLJJLHALGAD != null)
			{
				model.FPNPPHIPMGF(IMBDBDFDNLH: false);
			}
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

	private ICIFKLCECDC IDCCLAMGGML;

	protected T GFKBKBMMPCO;

	[CompilerGenerated]
	private FOLIEOFGDCF MKJLCLPLDFM__BackingField;

	[CompilerGenerated]
	private DFGCIEMFOOG OBHFGHGJPJD__BackingField;

	[CompilerGenerated]
	private ENCNFDNCNNN CKDMHMNDDJI__BackingField;

	protected const int DAGOOPKAJFH = 200;

	private PJBHFIBBAGC LKKEJFJJCPI;

	private PJBHFIBBAGC IOOHBEDHGCI;

	public CCDCOAOOJIJ BHHGAOODPKH => GFKBKBMMPCO;

	protected ICIFKLCECDC ICIFKLCECDC => IDCCLAMGGML;

	protected FOLIEOFGDCF OGAHJJLDFAI
	{
		[CompilerGenerated]
		get
		{
			return MKJLCLPLDFM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKJLCLPLDFM__BackingField = value;
		}
	}

	protected DFGCIEMFOOG LFPPIPOANDF
	{
		[CompilerGenerated]
		get
		{
			return OBHFGHGJPJD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OBHFGHGJPJD__BackingField = value;
		}
	}

	protected ENCNFDNCNNN JOPHHGNACBO
	{
		[CompilerGenerated]
		get
		{
			return CKDMHMNDDJI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CKDMHMNDDJI__BackingField = value;
		}
	}

	protected void OMBEGPCJIHA()
	{
		if (!GFKBKBMMPCO.OGLKPEKPCIA && !GFKBKBMMPCO.NLMNBKMJKAG)
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
			{
				DebugCenter.BMPIGNHANKG(this, $"【OnRunInBackground】 <color=#FFFFFF>{GFKBKBMMPCO.GHLHMEDANLJ.GetType()}</color> <color=#FF8A00>{GFKBKBMMPCO.GetType()}</color> {LFPPIPOANDF.ToString()}");
			}
			FIPELAHNOLJ();
			GFKBKBMMPCO.OMBEGPCJIHA();
		}
	}

	public void GCOIBHGFMOC()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB0*/;
	}

	public void Start(CCDCOAOOJIJ ICHDKNBPALH)
	{
		GFKBKBMMPCO = ICHDKNBPALH as T;
		OGAHJJLDFAI = GFKBKBMMPCO.GIHKAGKCKEL;
		JOPHHGNACBO = OGAHJJLDFAI.JILALONNJLE;
		LFPPIPOANDF = JOPHHGNACBO.PPLFOJFOEFD;
		if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
		{
			DebugCenter.BMPIGNHANKG(this, $"【OnStart】 <color=#FFFFFF>{GFKBKBMMPCO.GHLHMEDANLJ.GetType()}</color> <color=#FF8A00>{GFKBKBMMPCO.GetType()}</color> {LFPPIPOANDF}");
		}
		HEDCNIKFCDC();
	}

	protected void MHIOJJOMPLN()
	{
		if (!GFKBKBMMPCO.OGLKPEKPCIA)
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
			{
				DebugCenter.BMPIGNHANKG(this, $"【OnFinished】 <color=#FFFFFF>{GFKBKBMMPCO.GHLHMEDANLJ.GetType()}</color> <color=#FF8A00>{GFKBKBMMPCO.GetType()}</color> {LFPPIPOANDF.ToString()}");
			}
			GFKBKBMMPCO.MHIOJJOMPLN();
			CPBMNOHGBKN();
		}
	}

	protected void BPIMPMBMEOF(Vector3 NMPEBNKCEJC, float EEJHLFAEKOB, bool IKAGEMOMDKO = false)
	{
		RagdollMonitor ragdollMonitor = JOPHHGNACBO.PJHLADMGOIM;
		if (ragdollMonitor == null)
		{
			return;
		}
		List<RagdollMonitor.BoneBind> hitableBoneBind = ragdollMonitor.HitableBoneBind;
		if (hitableBoneBind.Count <= 0)
		{
			return;
		}
		int index = UnityEngine.Random.Range(0, hitableBoneBind.Count);
		Transform boneTrans = hitableBoneBind.get_Item(index).boneTrans;
		if (boneTrans != null)
		{
			Vector3 mAFGBGEHLBJ = boneTrans.transform.position - NMPEBNKCEJC;
			if (EEJHLFAEKOB > 0f)
			{
				ragdollMonitor.BGIEPPBKOFO(boneTrans, mAFGBGEHLBJ, IKAGEMOMDKO, EEJHLFAEKOB);
			}
			else
			{
				ragdollMonitor.BGIEPPBKOFO(boneTrans, mAFGBGEHLBJ, IKAGEMOMDKO);
			}
		}
	}

	protected virtual void HPEMFOAJBLD()
	{
		if (LKKEJFJJCPI != null && !LKKEJFJJCPI.Update())
		{
			LKKEJFJJCPI = null;
		}
	}

	public void HINHCKAMEEG(ICIFKLCECDC JMPFMEIHELG)
	{
		IDCCLAMGGML = JMPFMEIHELG;
	}

	[IteratorStateMachine(typeof(global::OPNHILNJIEI<>.MEKJFIEGKGJ))]
	protected IEnumerator GDKLBIPCANJ(ENCNFDNCNNN FPGEFLMBLHH, float NEBCDGGKCNO)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MEKJFIEGKGJ(0)
		{
			_003C_003E4__this = this,
			model = FPGEFLMBLHH,
			delayTime = NEBCDGGKCNO
		};
	}

	protected virtual void FIPELAHNOLJ()
	{
	}

	public virtual void KBIEPEIGKDF()
	{
		if (IOOHBEDHGCI != null && !IOOHBEDHGCI.Update())
		{
			IOOHBEDHGCI = null;
		}
	}

	public bool DGFCIHCNDKP()
	{
		if (!GFKBKBMMPCO.OGLKPEKPCIA)
		{
			if (DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.EnableAnimationLog))
			{
				DebugCenter.BMPIGNHANKG(this, $"【OnExecute】 <color=#FFFFFF>{GFKBKBMMPCO.GHLHMEDANLJ.GetType()}</color> <color=#FF8A00>{GFKBKBMMPCO.GetType()}</color> {LFPPIPOANDF}");
			}
			HPEMFOAJBLD();
		}
		return GFKBKBMMPCO.OGLKPEKPCIA;
	}

	[IteratorStateMachine(typeof(global::OPNHILNJIEI<>.KPIKBNDHHMP))]
	protected IEnumerator FCJDEAAHIDN(ENCNFDNCNNN FPGEFLMBLHH, float NEBCDGGKCNO, float ACMICHDMFBL = 0f, string PPFLANOKOJN = null)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KPIKBNDHHMP(0)
		{
			_003C_003E4__this = this,
			model = FPGEFLMBLHH,
			delayTime = NEBCDGGKCNO,
			effectPlayTime = ACMICHDMFBL,
			effectStr = PPFLANOKOJN
		};
	}

	public Type CKDHEAJMPMI()
	{
		/*Error: Unknown opcode: 0xE1*/;
	}

	protected abstract void CPBMNOHGBKN();

	protected void GCMMGFJEGEL(List<ENCNFDNCNNN> LBHBADFGJDH, float PMJIBKBEBAJ, float KJBKEAAHJBO)
	{
		foreach (ENCNFDNCNNN item in LBHBADFGJDH)
		{
			float nEBCDGGKCNO = PMJIBKBEBAJ + KJBKEAAHJBO;
			item.KDOLFPLKILA(PMJIBKBEBAJ, KJBKEAAHJBO);
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FCJDEAAHIDN(item, nEBCDGGKCNO));
		}
		if (!(OGAHJJLDFAI is JLHMKBPLDGB jLHMKBPLDGB))
		{
			return;
		}
		foreach (GIINKEMJOJA item2 in jLHMKBPLDGB.BONNJGHCNBD)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(611u, item2);
		}
	}

	protected void MNCENHJJOHA(float PMJIBKBEBAJ, float KJBKEAAHJBO)
	{
		float nEBCDGGKCNO = PMJIBKBEBAJ + KJBKEAAHJBO;
		JOPHHGNACBO.KDOLFPLKILA(PMJIBKBEBAJ, KJBKEAAHJBO);
		Singleton<MessageSystemEx>.Instance.SendMessage(611u, OGAHJJLDFAI);
		Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(FCJDEAAHIDN(JOPHHGNACBO, nEBCDGGKCNO));
	}

	protected OPNHILNJIEI()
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

	public virtual void DEOLKPJOOIJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xB0*/;
	}

	protected void IKHAPCFFJFC(IEnumerator HCOOIDAADAF, bool ABNJEPNAJDH = false)
	{
		if (ABNJEPNAJDH)
		{
			IOOHBEDHGCI = new PJBHFIBBAGC(HCOOIDAADAF);
		}
		else
		{
			LKKEJFJJCPI = new PJBHFIBBAGC(HCOOIDAADAF);
		}
	}

	public virtual void PGOBNPCMNHA()
	{
	}

	protected abstract void HEDCNIKFCDC();
}
