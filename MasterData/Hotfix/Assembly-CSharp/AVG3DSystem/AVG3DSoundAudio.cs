using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CriWare;
using LogEngine;
using UnityEngine;

namespace AVG3DSystem;

public class AVG3DSoundAudio : MonoBehaviour
{
	private class EGDHLLPAIHN
	{
		[CompilerGenerated]
		private bool PFGJFAMGNLL__BackingField;

		[CompilerGenerated]
		private float CEHLBOLBODL__BackingField;

		[CompilerGenerated]
		private float BPMFPIHFCPI__BackingField;

		[CompilerGenerated]
		private float OGIKMMLFLHP__BackingField;

		[CompilerGenerated]
		private float AFLKGPCMMBH__BackingField;

		[CompilerGenerated]
		private float NEEBBMGPBFL__BackingField;

		[CompilerGenerated]
		private bool HBFMIKLJELA__BackingField;

		public bool JHPBPHNNDNB
		{
			[CompilerGenerated]
			get
			{
				return PFGJFAMGNLL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				PFGJFAMGNLL__BackingField = value;
			}
		}

		public float JIGEFNHJBBE
		{
			[CompilerGenerated]
			get
			{
				return CEHLBOLBODL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				CEHLBOLBODL__BackingField = value;
			}
		}

		public float KHCFIGIJBHG
		{
			[CompilerGenerated]
			get
			{
				return BPMFPIHFCPI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BPMFPIHFCPI__BackingField = value;
			}
		}

		public float FJGEBJEBPJG
		{
			[CompilerGenerated]
			get
			{
				return OGIKMMLFLHP__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OGIKMMLFLHP__BackingField = value;
			}
		}

		public float FHGFCABIMMN
		{
			[CompilerGenerated]
			get
			{
				return AFLKGPCMMBH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				AFLKGPCMMBH__BackingField = value;
			}
		}

		public float DNKINNAGKKE
		{
			[CompilerGenerated]
			get
			{
				return NEEBBMGPBFL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NEEBBMGPBFL__BackingField = value;
			}
		}

		public bool GABIINNFGKN
		{
			[CompilerGenerated]
			get
			{
				return HBFMIKLJELA__BackingField;
			}
			[CompilerGenerated]
			set
			{
				HBFMIKLJELA__BackingField = value;
			}
		}

		public void Start(float FEJNILNCPEL, float BHPNAHLMIHE, float MKLGCENPBKL)
		{
			JHPBPHNNDNB = true;
			float iMBDBDFDNLH = (JIGEFNHJBBE = FEJNILNCPEL);
			DNKINNAGKKE = iMBDBDFDNLH;
			KHCFIGIJBHG = BHPNAHLMIHE;
			FHGFCABIMMN = MKLGCENPBKL;
			FJGEBJEBPJG = 0f;
		}

		public EGDHLLPAIHN()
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

		public bool Update()
		{
			if (!JHPBPHNNDNB)
			{
				return false;
			}
			if (!GABIINNFGKN)
			{
				FJGEBJEBPJG += Time.deltaTime;
			}
			if (FJGEBJEBPJG >= FHGFCABIMMN)
			{
				DNKINNAGKKE = KHCFIGIJBHG;
				JHPBPHNNDNB = false;
			}
			else
			{
				DNKINNAGKKE = Mathf.Lerp(JIGEFNHJBBE, KHCFIGIJBHG, FJGEBJEBPJG / FHGFCABIMMN);
			}
			return true;
		}
	}

	[CompilerGenerated]
	private sealed class KPLOEDJCOBA : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DSoundAudio _003C_003E4__this;

		public float delay;

		public float fadeTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KPLOEDJCOBA(int _003C_003E1__state)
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
			AVG3DSoundAudio aVG3DSoundAudio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (!aVG3DSoundAudio.GABIINNFGKN)
				{
					aVG3DSoundAudio.CBJMBGJMGIC -= PDEDHBDBNJL.IMMHABCMKEK(JEBDHBBOHPO: true);
				}
			}
			else
			{
				_003C_003E1__state = -1;
				aVG3DSoundAudio.CLDDINLHJBC = false;
				aVG3DSoundAudio.FOGGPDJOKBP.volume = 0f;
				aVG3DSoundAudio.FOGGPDJOKBP.loop = aVG3DSoundAudio.MDOEPDEILIN.ILJAGGEBBPE;
				aVG3DSoundAudio.FOGGPDJOKBP.player?.Loop(aVG3DSoundAudio.MDOEPDEILIN.ILJAGGEBBPE);
				aVG3DSoundAudio.FOGGPDJOKBP.cueSheet = aVG3DSoundAudio.MDOEPDEILIN.EMBEHNAEIKB;
				aVG3DSoundAudio.FOGGPDJOKBP.cueName = aVG3DSoundAudio.MDOEPDEILIN.BPOBEPCMNIC;
				if (!(delay > 0f))
				{
					goto IL_00e9;
				}
			}
			if (aVG3DSoundAudio.CBJMBGJMGIC > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_00e9;
			IL_00e9:
			aVG3DSoundAudio.HBBELBNAHGM = false;
			aVG3DSoundAudio.NBMEINEPCOJ?.Invoke();
			if (CriWareAudioController.JLFPOIIBFIG)
			{
				HKGGAKPKCEK.APMNKJOOCEG(aVG3DSoundAudio, ECBHPBAIALG: false);
			}
			if (fadeTime > 0f)
			{
				aVG3DSoundAudio.JNGHJIPDCJO.Start(0f, 1f, fadeTime);
				aVG3DSoundAudio.MNBJNGDIDEF = aVG3DSoundAudio.JNGHJIPDCJO.JIGEFNHJBBE;
			}
			else
			{
				aVG3DSoundAudio.JNGHJIPDCJO.Start(1f, 1f, 0f);
				aVG3DSoundAudio.MNBJNGDIDEF = aVG3DSoundAudio.JNGHJIPDCJO.JIGEFNHJBBE;
				aVG3DSoundAudio.FOGGPDJOKBP.volume = aVG3DSoundAudio.MDOEPDEILIN.EHMDIDANIGG;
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

	[CompilerGenerated]
	private sealed class JJPGCDBKHLK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public AVG3DSoundAudio _003C_003E4__this;

		public float fadeTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public JJPGCDBKHLK(int _003C_003E1__state)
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
			AVG3DSoundAudio aVG3DSoundAudio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (!aVG3DSoundAudio.GABIINNFGKN)
				{
					aVG3DSoundAudio.CBJMBGJMGIC -= PDEDHBDBNJL.IMMHABCMKEK(JEBDHBBOHPO: true);
				}
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(delay > 0f))
				{
					goto IL_007a;
				}
				aVG3DSoundAudio.HBBELBNAHGM = true;
			}
			if (aVG3DSoundAudio.CBJMBGJMGIC > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			aVG3DSoundAudio.HBBELBNAHGM = false;
			goto IL_007a;
			IL_007a:
			if (aVG3DSoundAudio.GCKEKIHDCJN())
			{
				if (fadeTime > 0f)
				{
					aVG3DSoundAudio.CLDDINLHJBC = true;
					aVG3DSoundAudio.JNGHJIPDCJO.Start(aVG3DSoundAudio.FOGGPDJOKBP.volume, 0f, fadeTime);
				}
				else
				{
					aVG3DSoundAudio.FOGGPDJOKBP.Stop();
					UnityEngine.Object.Destroy(aVG3DSoundAudio.gameObject);
				}
			}
			else
			{
				UnityEngine.Object.Destroy(aVG3DSoundAudio.gameObject);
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

	[CompilerGenerated]
	private sealed class NHIMKNJLKCI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public AVG3DSoundAudio _003C_003E4__this;

		public float to;

		public float fadeTime;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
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
				if (/*Error near IL_0007: Stack underflow*/ == /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NHIMKNJLKCI(int _003C_003E1__state)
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
			AVG3DSoundAudio aVG3DSoundAudio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				aVG3DSoundAudio.LENPDJDPJAN -= PDEDHBDBNJL.IMMHABCMKEK(JEBDHBBOHPO: true);
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(delay > 0f))
				{
					goto IL_0064;
				}
			}
			if (aVG3DSoundAudio.LENPDJDPJAN > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0064;
			IL_0064:
			if (Math.Abs(aVG3DSoundAudio.MDOEPDEILIN.NGNIIALIDBC - 1f) > float.Epsilon)
			{
				aVG3DSoundAudio.MNBJNGDIDEF = aVG3DSoundAudio.MDOEPDEILIN.EHMDIDANIGG;
				aVG3DSoundAudio.MDOEPDEILIN.NGNIIALIDBC = 1f;
			}
			aVG3DSoundAudio.JNGHJIPDCJO.Start(aVG3DSoundAudio.MNBJNGDIDEF, to, fadeTime);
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
	private AVG3DSoundPlayer COGAOJPJOCG__BackingField;

	[CompilerGenerated]
	private JLBBEPHMIJN IGFACIHNPMN__BackingField;

	[CompilerGenerated]
	private bool HBFMIKLJELA__BackingField;

	private CriAtomSource IMJEPJKHLDA;

	private bool CLDDINLHJBC;

	private bool HBBELBNAHGM;

	private float CBJMBGJMGIC;

	private float LENPDJDPJAN;

	private float MNBJNGDIDEF = 1f;

	private EGDHLLPAIHN JNGHJIPDCJO = new EGDHLLPAIHN();

	private Action NBMEINEPCOJ;

	private AVG3DSoundPlayer NEPGIDBICHN
	{
		[CompilerGenerated]
		get
		{
			return COGAOJPJOCG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			COGAOJPJOCG__BackingField = value;
		}
	}

	internal JLBBEPHMIJN MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public bool GABIINNFGKN
	{
		[CompilerGenerated]
		get
		{
			return HBFMIKLJELA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HBFMIKLJELA__BackingField = value;
		}
	}

	public CriAtomSource FOGGPDJOKBP => IMJEPJKHLDA ?? (IMJEPJKHLDA = gameObject.AddComponent<CriAtomSource>());

	private void Update()
	{
		if (JNGHJIPDCJO.Update())
		{
			MNBJNGDIDEF = JNGHJIPDCJO.DNKINNAGKKE;
			if (!JNGHJIPDCJO.JHPBPHNNDNB)
			{
				MNBJNGDIDEF = JNGHJIPDCJO.KHCFIGIJBHG;
			}
		}
		else
		{
			if (CLDDINLHJBC)
			{
				FOGGPDJOKBP.Stop();
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			MNBJNGDIDEF = JNGHJIPDCJO?.KHCFIGIJBHG ?? 1f;
		}
		if (HBBELBNAHGM)
		{
			return;
		}
		switch (FOGGPDJOKBP.status)
		{
		case CriAtomSourceBase.Status.Error:
			UnityEngine.Object.Destroy(gameObject);
			break;
		case CriAtomSourceBase.Status.Stop:
			if (!FOGGPDJOKBP.loop)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else if (CriWareAudioController.JLFPOIIBFIG)
			{
				HKGGAKPKCEK.APMNKJOOCEG(this, ECBHPBAIALG: true);
			}
			break;
		case CriAtomSourceBase.Status.PlayEnd:
			if (!FOGGPDJOKBP.loop)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			break;
		case CriAtomSourceBase.Status.Prep:
		case CriAtomSourceBase.Status.Playing:
			break;
		}
	}

	internal void PADJHECFOCO(float CCKHCDELPPB, float LDFDKFBCNIF, Action NBMEINEPCOJ)
	{
		this.NBMEINEPCOJ = NBMEINEPCOJ;
		if (MDOEPDEILIN == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DSoundAudio Not Support Audio Clip");
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			CBJMBGJMGIC = LDFDKFBCNIF;
			HBBELBNAHGM = true;
			StartCoroutine(LKIOCJMLLPB(CCKHCDELPPB, LDFDKFBCNIF));
		}
	}

	internal void FANBMNGPLKC()
	{
		if (HBBELBNAHGM)
		{
			GABIINNFGKN = true;
		}
		if (JNGHJIPDCJO.JHPBPHNNDNB)
		{
			JNGHJIPDCJO.GABIINNFGKN = true;
		}
		if (FOGGPDJOKBP.status == CriAtomSourceBase.Status.Playing)
		{
			FOGGPDJOKBP.Pause(sw: true);
		}
	}

	[IteratorStateMachine(typeof(KPLOEDJCOBA))]
	private IEnumerator LKIOCJMLLPB(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KPLOEDJCOBA(0)
		{
			_003C_003E4__this = this,
			fadeTime = CCKHCDELPPB,
			delay = LDFDKFBCNIF
		};
	}

	public bool HFPDBGLJOMM()
	{
		return HBBELBNAHGM;
	}

	private void OnDestroy()
	{
		NEPGIDBICHN.BPHECINOEEH(this);
	}

	private float PBIPNFIGHIA()
	{
		return MNBJNGDIDEF * MDOEPDEILIN.EHMDIDANIGG * NEPGIDBICHN.BJHCINKIEBB.PBIPNFIGHIA(MDOEPDEILIN.OBMPCABEPHF);
	}

	public bool AGLPLKEPPKO()
	{
		if (CLDDINLHJBC)
		{
			return false;
		}
		if (FOGGPDJOKBP.status == CriAtomSourceBase.Status.Prep)
		{
			return true;
		}
		return false;
	}

	internal float DELKICJBCGD()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	[IteratorStateMachine(typeof(JJPGCDBKHLK))]
	private IEnumerator IEEOCFPMKOO(float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new JJPGCDBKHLK(0)
		{
			_003C_003E4__this = this,
			fadeTime = CCKHCDELPPB,
			delay = LDFDKFBCNIF
		};
	}

	internal void EKELMLFAEFL()
	{
		if (HBBELBNAHGM)
		{
			GABIINNFGKN = false;
		}
		if (JNGHJIPDCJO.JHPBPHNNDNB)
		{
			JNGHJIPDCJO.GABIINNFGKN = false;
		}
		if (FOGGPDJOKBP.IsPaused())
		{
			FOGGPDJOKBP.Pause(sw: false);
		}
	}

	internal void LPGHBBNLIFA(AVG3DSoundPlayer FOKCCMBPPMC, JLBBEPHMIJN NLGDJMBOBMP)
	{
		NEPGIDBICHN = FOKCCMBPPMC;
		MDOEPDEILIN = NLGDJMBOBMP;
		if (FOKCCMBPPMC.BJHCINKIEBB.MJCCJIAMGLI == "Voice")
		{
			AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.IOPMAIBIDCI(FOGGPDJOKBP);
		}
	}

	public bool GCKEKIHDCJN(JLBBEPHMIJN DMLAAAJAFLL)
	{
		if (HCDPCCKGNNO(DMLAAAJAFLL))
		{
			return GCKEKIHDCJN();
		}
		return false;
	}

	internal bool HCDPCCKGNNO(JLBBEPHMIJN DMLAAAJAFLL)
	{
		if (MDOEPDEILIN == null || DMLAAAJAFLL == null)
		{
			return false;
		}
		if (MDOEPDEILIN.EMBEHNAEIKB == DMLAAAJAFLL.EMBEHNAEIKB)
		{
			return MDOEPDEILIN.BPOBEPCMNIC == DMLAAAJAFLL.BPOBEPCMNIC;
		}
		return false;
	}

	private void LateUpdate()
	{
		if (!(FOGGPDJOKBP == null))
		{
			FOGGPDJOKBP.volume = PBIPNFIGHIA();
		}
	}

	public bool OKFDBJHGNAO()
	{
		if (GCKEKIHDCJN())
		{
			return FOGGPDJOKBP.loop;
		}
		return false;
	}

	internal void JFDGPGHLCKL(float CCKHCDELPPB = 0f, float LDFDKFBCNIF = 0f)
	{
		StopAllCoroutines();
		NBMEINEPCOJ?.Invoke();
		if (HBBELBNAHGM)
		{
			HBBELBNAHGM = false;
		}
		CBJMBGJMGIC = LDFDKFBCNIF;
		StartCoroutine(IEEOCFPMKOO(CCKHCDELPPB, LDFDKFBCNIF));
	}

	public void DMMOAJKCDHA()
	{
		CBJMBGJMGIC = 0f;
	}

	[IteratorStateMachine(typeof(NHIMKNJLKCI))]
	private IEnumerator KCFHLFIPICN(float BHPNAHLMIHE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NHIMKNJLKCI(0)
		{
			_003C_003E4__this = this,
			to = BHPNAHLMIHE,
			fadeTime = CCKHCDELPPB,
			delay = LDFDKFBCNIF
		};
	}

	internal void BMAMFLLFNLP(float BHPNAHLMIHE, float CCKHCDELPPB, float LDFDKFBCNIF)
	{
		LENPDJDPJAN = LDFDKFBCNIF;
		StopAllCoroutines();
		StartCoroutine(KCFHLFIPICN(BHPNAHLMIHE, CCKHCDELPPB, LDFDKFBCNIF));
	}

	public bool GCKEKIHDCJN()
	{
		if (CLDDINLHJBC)
		{
			return false;
		}
		if (FOGGPDJOKBP.status == CriAtomSourceBase.Status.Playing || HBBELBNAHGM)
		{
			return true;
		}
		return false;
	}
}
