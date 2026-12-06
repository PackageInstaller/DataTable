using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using CriWare;
using CriWare.CriMana;
using LogEngine;
using UnityEngine;

[RequireComponent(typeof(CriManaMovieControllerForUI))]
public class CriManaMoviePlayerForUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class KHECGEJGLKC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CriManaMoviePlayerForUI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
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
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public KHECGEJGLKC(int _003C_003E1__state)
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
			CriManaMoviePlayerForUI criManaMoviePlayerForUI = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				criManaMoviePlayerForUI.PADJHECFOCO();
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

	[CompilerGenerated]
	private sealed class IEOCEFKNABD : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CriManaMoviePlayerForUI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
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
				/*Error near IL_0002: ldarg 3 (out-of-bounds)*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public IEOCEFKNABD(int _003C_003E1__state)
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
			CriManaMoviePlayerForUI criManaMoviePlayerForUI = _003C_003E4__this;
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
			if (criManaMoviePlayerForUI.EGNHGMIPEKK != null && criManaMoviePlayerForUI.EGNHGMIPEKK.player != null && criManaMoviePlayerForUI.EGNHGMIPEKK.player.status != Player.Status.Stop)
			{
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			if (criManaMoviePlayerForUI.EGNHGMIPEKK != null && criManaMoviePlayerForUI.EGNHGMIPEKK.player != null)
			{
				criManaMoviePlayerForUI.EGNHGMIPEKK.Play();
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

	public bool AutoPlayOnEnable;

	private CriManaMovieControllerForUI EGNHGMIPEKK;

	private string AKEFNLIMOGJ;

	private AJKNCHEJGEA ALFJGNBLCGA;

	[CompilerGenerated]
	private void HJNOLGNANFM(object BPHHALPPCME)
	{
		EGNHGMIPEKK.Play();
	}

	private void OnEnable()
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null && AutoPlayOnEnable && !string.IsNullOrEmpty(AKEFNLIMOGJ) && EGNHGMIPEKK.player != null && EGNHGMIPEKK.player.status != Player.Status.Playing)
		{
			if (EGNHGMIPEKK.player.status == Player.Status.Stop)
			{
				EGNHGMIPEKK.Play();
				return;
			}
			EGNHGMIPEKK.Stop();
			GameRoot.Instance.StartCoroutine(MDAEMGHOEGA());
		}
	}

	public void PADJHECFOCO()
	{
		if (EGNHGMIPEKK == null)
		{
			return;
		}
		if (GameSettingConfig.CheckHasAttribute("CriWareVideoPlayerDelayTime"))
		{
			ALFJGNBLCGA?.OFCHJEBIIKP();
			float pBJNMIALFIJ = GameSettingConfig.GetFloat("CriWareVideoPlayerDelayTime");
			ALFJGNBLCGA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(pBJNMIALFIJ, (object BPHHALPPCME) =>
			{
				EGNHGMIPEKK.Play();
			});
		}
		else
		{
			EGNHGMIPEKK.Play();
		}
	}

	[IteratorStateMachine(typeof(KHECGEJGLKC))]
	private IEnumerator LKFHGPFLFLI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KHECGEJGLKC(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Awake()
	{
		EGNHGMIPEKK = gameObject.GGIKAPJFCNL<CriManaMovieControllerForUI>();
	}

	public void PDHKMCGAFGI(string OICLNGFHCKK)
	{
		if (EGNHGMIPEKK == null || EGNHGMIPEKK.player == null)
		{
			return;
		}
		if (string.IsNullOrEmpty(OICLNGFHCKK))
		{
			if (EGNHGMIPEKK.player.status == Player.Status.Playing)
			{
				EGNHGMIPEKK.Stop();
			}
			return;
		}
		string text = HELFGLHNOHE(OICLNGFHCKK);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("未找到视频" + OICLNGFHCKK);
			return;
		}
		AKEFNLIMOGJ = text;
		EGNHGMIPEKK.player.SetFile(null, text);
		EGNHGMIPEKK.player.Prepare();
		if (EGNHGMIPEKK.player.status != Player.Status.Stop)
		{
			EGNHGMIPEKK.Stop();
			GameRoot.Instance.StartCoroutine(MDAEMGHOEGA());
		}
		else
		{
			EGNHGMIPEKK.Play();
		}
	}

	public void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.SetSpeed(GMLNMKJCLGK);
		}
	}

	private unsafe string HELFGLHNOHE(string CFJOPLKBKLE)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ >= (int)(*(short*)(long)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void DILIONCMCDL()
	{
		GameRoot.Instance.StartCoroutine(LKFHGPFLFLI());
	}

	public CriManaMoviePlayerForUI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void FHPIIEHCGHG(bool ABIFNFEAIOP)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.Loop(ABIFNFEAIOP);
		}
	}

	public void FANBMNGPLKC(bool MPPODPFAKAE)
	{
		if (!(EGNHGMIPEKK == null))
		{
			EGNHGMIPEKK.Pause(MPPODPFAKAE);
		}
	}

	public void GBNLBHNLAFO(string CFJOPLKBKLE)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			string text = HELFGLHNOHE(CFJOPLKBKLE);
			if (string.IsNullOrEmpty(text))
			{
				LoggerHelper.Error("未找到视频" + CFJOPLKBKLE);
				return;
			}
			EGNHGMIPEKK.player.SetFile(null, text);
			EGNHGMIPEKK.player.Prepare();
		}
	}

	private void OnDestroy()
	{
		GameRoot.Instance.StopCoroutine(MDAEMGHOEGA());
		GameRoot.Instance.StopCoroutine(LKFHGPFLFLI());
	}

	public void CBDJJOKGKHC(float NGIIIJKBPKB)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.SetVolume(NGIIIJKBPKB);
		}
	}

	public void OFCHJEBIIKP()
	{
		if (!(EGNHGMIPEKK == null))
		{
			ALFJGNBLCGA?.OFCHJEBIIKP();
			EGNHGMIPEKK.Stop();
		}
	}

	[IteratorStateMachine(typeof(IEOCEFKNABD))]
	private IEnumerator MDAEMGHOEGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IEOCEFKNABD(0)
		{
			_003C_003E4__this = this
		};
	}
}
