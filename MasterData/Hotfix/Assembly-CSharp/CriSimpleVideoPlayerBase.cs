using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CriWare;
using CriWare.CriMana;
using LogEngine;
using UnityEngine;

public class CriSimpleVideoPlayerBase : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class PMNFGHLKLFI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public CriSimpleVideoPlayerBase _003C_003E4__this;

		private int _003CframeCounter_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public PMNFGHLKLFI(int _003C_003E1__state)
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
			CriSimpleVideoPlayerBase criSimpleVideoPlayerBase = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CframeCounter_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (criSimpleVideoPlayerBase.mPlayer.player.status != Player.Status.Stop)
			{
				_003CframeCounter_003E5__2++;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			}
			criSimpleVideoPlayerBase.PADJHECFOCO();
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

	public const int DEBUG_MODE_NOT_PLAY_VIDEO = 1;

	[HideInInspector]
	public CriManaMovieMaterial mPlayer;

	[HideInInspector]
	public bool bStartPlay;

	public string mClipPath;

	public bool useStreamingAssets;

	[HideInInspector]
	public string mSubTitle;

	private string LCMNEOJLGGK;

	private string FFMBMOILKAJ;

	private const string CJCFDHFKJFL = "movie_003.usm";

	public CriSimpleVideoPlayerBase()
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

	private void Update()
	{
		if (bStartPlay)
		{
			PADJHECFOCO();
			bStartPlay = false;
		}
		else if (mPlayer != null && mPlayer.player != null && mPlayer.player.status == Player.Status.Playing)
		{
			string text = Marshal.PtrToStringAnsi(mPlayer.player.subtitleBuffer);
			if (!string.IsNullOrEmpty(text) && !text.Equals(mSubTitle))
			{
				LoggerHelper.Info(text);
				mSubTitle = text;
			}
		}
	}

	private void Start()
	{
		LoggerHelper.Info($"[CriWare Video] CriSimpleVideoPlayerBase Start, bStartPlay:{bStartPlay}.");
		if (!string.IsNullOrEmpty(mClipPath))
		{
			FFMBMOILKAJ = JLLAEBLODEK(mClipPath);
			bStartPlay = true;
		}
		else
		{
			LoggerHelper.Info("[CriWare Video] mClipPath为空");
		}
	}

	public virtual void LPGHBBNLIFA()
	{
	}

	public void OEPFMFBLPKH(string LJOKKHADJFE)
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			LoggerHelper.Info("[CriWare Video] mClipPath为空");
			return;
		}
		mClipPath = LJOKKHADJFE;
		FFMBMOILKAJ = JLLAEBLODEK(mClipPath);
		bStartPlay = true;
	}

	public virtual void PADJHECFOCO()
	{
		if (!(mPlayer == null) && mPlayer.player != null)
		{
			if (string.IsNullOrEmpty(FFMBMOILKAJ))
			{
				LoggerHelper.Error("[CriWare Video] 视频路径不存在或者播放时传入了空路径，跳过播放逻辑");
				return;
			}
			LoggerHelper.Info($"[CriWare Video] Play CriSimpleVideoPlayerBase, Status:{mPlayer.player.status}, Path:{FFMBMOILKAJ}");
			mPlayer.player.SetFile(null, FFMBMOILKAJ);
			mPlayer.player.Prepare();
			mPlayer.player.SetVolume(DOIAAKIFOEE.OHMCGEGGBBE);
			mPlayer.player.SetSubtitleChannel(1);
			mPlayer.maxFrameDrop = CriManaMovieMaterialBase.MaxFrameDrop.One;
			PBFFJGGCJIH.LKCBHKKIPLI(mPlayer.player);
			mPlayer.Play();
		}
	}

	private void OnDisable()
	{
		if (mPlayer != null && mPlayer.player != null)
		{
			LoggerHelper.Info("[CriWare Video] CriSimpleVideoPlayerBase OnDisbale.");
			PBFFJGGCJIH.EJNKPKMMPMK(mPlayer.player);
			mPlayer.Stop();
		}
	}

	private void Awake()
	{
		LPGHBBNLIFA();
	}

	protected virtual string JLLAEBLODEK(string AKNDKFHDPIL)
	{
		string empty = string.Empty;
		if (AKNDKFHDPIL == "movie_003.usm" && PlayerPrefs.HasKey("LoadingMovie"))
		{
			string text = PlayerPrefs.GetString("LoadingMovie");
			empty = FFHMEDHDOCG.HJOCGHEADNO(text);
			if (!string.IsNullOrEmpty(empty))
			{
				LCMNEOJLGGK = text;
				return empty;
			}
		}
		LCMNEOJLGGK = AKNDKFHDPIL;
		if (!useStreamingAssets)
		{
			return FFHMEDHDOCG.HJOCGHEADNO(AKNDKFHDPIL);
		}
		return "PC/" + AKNDKFHDPIL;
	}

	public string DDBEIDNCDON()
	{
		return LCMNEOJLGGK;
	}

	[IteratorStateMachine(typeof(PMNFGHLKLFI))]
	private IEnumerator MDAEMGHOEGA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PMNFGHLKLFI(0)
		{
			_003C_003E4__this = this
		};
	}

	public void OFCHJEBIIKP()
	{
		LoggerHelper.Info("[CriWare Video] CriSimpleVideoPlayerBase Stop.");
		mPlayer?.Stop();
	}

	public void ODCNFLOPNOL()
	{
		FFMBMOILKAJ = JLLAEBLODEK(mClipPath);
		if (!(mPlayer == null) && mPlayer.player != null)
		{
			if (mPlayer.player.status != Player.Status.Stop)
			{
				mPlayer.Stop();
				StartCoroutine(MDAEMGHOEGA());
			}
			else
			{
				PADJHECFOCO();
			}
		}
	}
}
