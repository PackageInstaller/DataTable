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
public class CriManaMovieCharacterForUI : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class IEFGHAKAGON : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CriManaMovieCharacterForUI _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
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
				/*Error near IL_0002: Unknown opcode: 0xEE*/;
			}
		}

		[DebuggerHidden]
		public IEFGHAKAGON(int _003C_003E1__state)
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
			CriManaMovieCharacterForUI criManaMovieCharacterForUI = _003C_003E4__this;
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
				criManaMovieCharacterForUI.PADJHECFOCO();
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

	private CriManaMovieControllerForUI EGNHGMIPEKK;

	private static readonly WaitForEndOfFrame IOIHOKNBJDJ = new WaitForEndOfFrame();

	private uint[] LJEOPJBBCPO;

	private float FFMHBPLEHJO;

	private AJKNCHEJGEA ALFJGNBLCGA;

	public void MADCBNCFEGO()
	{
		if (LJEOPJBBCPO != null)
		{
			uint[] lJEOPJBBCPO = LJEOPJBBCPO;
			for (int i = 0; i < lJEOPJBBCPO.Length; i++)
			{
				CGBMGEDJEOK.BGDBJAEOCMN((int)lJEOPJBBCPO[i]);
			}
			LJEOPJBBCPO = null;
		}
	}

	public bool CCFNNJKFNIC()
	{
		if (EGNHGMIPEKK == null || EGNHGMIPEKK.player == null)
		{
			return true;
		}
		bool flag = EGNHGMIPEKK.player.status == Player.Status.Error;
		bool num = (EGNHGMIPEKK.player.status == Player.Status.PlayEnd) | flag;
		if (num)
		{
			EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
		}
		if (flag)
		{
			MADCBNCFEGO();
		}
		return num;
	}

	public void BOCLKFPEKMF(float GMLNMKJCLGK)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.SetSpeed(GMLNMKJCLGK);
		}
	}

	private void Update()
	{
		if ((object)EGNHGMIPEKK == null || EGNHGMIPEKK.player == null)
		{
			return;
		}
		Player.Status status = EGNHGMIPEKK.player.status;
		if (status == Player.Status.Prep)
		{
			LoggerHelper.Info("[CriWare Video] CriManaMovieCharacterForUI prepare.");
			if (FFMHBPLEHJO > 5f)
			{
				LoggerHelper.Error("[CriWare Video] CriManaMovieCharacterForUI prepare timeout!");
				OFCHJEBIIKP();
				MADCBNCFEGO();
			}
			else
			{
				FFMHBPLEHJO += Time.deltaTime;
			}
		}
	}

	[IteratorStateMachine(typeof(IEFGHAKAGON))]
	private IEnumerator LKFHGPFLFLI()
	{
		//yield-return decompiler failed: Could not find currentField
		return new IEFGHAKAGON(0)
		{
			_003C_003E4__this = this
		};
	}

	public void FANBMNGPLKC(bool MPPODPFAKAE)
	{
		if (!(EGNHGMIPEKK == null))
		{
			EGNHGMIPEKK.Pause(MPPODPFAKAE);
		}
	}

	public void CBDJJOKGKHC(float NGIIIJKBPKB)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.SetVolume(NGIIIJKBPKB);
		}
	}

	public CriManaMovieCharacterForUI()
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

	private void Awake()
	{
		EGNHGMIPEKK = gameObject.GGIKAPJFCNL<CriManaMovieControllerForUI>();
	}

	[CompilerGenerated]
	private void JBFOGJJHEAI(object BPHHALPPCME)
	{
		EGNHGMIPEKK.Play();
	}

	public void PADJHECFOCO()
	{
		if (EGNHGMIPEKK == null)
		{
			return;
		}
		FFMHBPLEHJO = 0f;
		EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: true);
		if (LJEOPJBBCPO != null)
		{
			uint[] lJEOPJBBCPO = LJEOPJBBCPO;
			for (int i = 0; i < lJEOPJBBCPO.Length; i++)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)lJEOPJBBCPO[i]);
			}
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

	public void FHPIIEHCGHG(bool ABIFNFEAIOP)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			EGNHGMIPEKK.player.Loop(ABIFNFEAIOP);
		}
	}

	public void DILIONCMCDL()
	{
		StartCoroutine(LKFHGPFLFLI());
	}

	public void GBNLBHNLAFO(string CFJOPLKBKLE, uint[] BCFDNPMHKHE = null)
	{
		if (!(EGNHGMIPEKK == null) && EGNHGMIPEKK.player != null)
		{
			string text = HELFGLHNOHE(CFJOPLKBKLE);
			if (string.IsNullOrEmpty(text))
			{
				LoggerHelper.Error("未找到视频" + text);
				return;
			}
			EGNHGMIPEKK.player.SetFile(null, text);
			EGNHGMIPEKK.player.Prepare();
			EGNHGMIPEKK.maxFrameDrop = CriManaMovieMaterialBase.MaxFrameDrop.Two;
			LJEOPJBBCPO = BCFDNPMHKHE;
		}
	}

	public void OFCHJEBIIKP()
	{
		EBCJIPKAPGO.NAFICIOGPPL(ECACABAAFDJ: false);
		ALFJGNBLCGA?.OFCHJEBIIKP();
		if (!(EGNHGMIPEKK == null))
		{
			EGNHGMIPEKK.Stop();
		}
	}
}
