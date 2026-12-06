using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/Wrapper/WrapperMoviePlayer")]
public class WrapperMoviePlayer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CCoPlayMobileMovie_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public WrapperMoviePlayer _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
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
				/*Error near IL_0002: Unknown opcode: 0xC5*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlayMobileMovie_003Ed__35(int _003C_003E1__state)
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
			WrapperMoviePlayer wrapperMoviePlayer = _003C_003E4__this;
			if (num != 0)
			{
				return false;
			}
			_003C_003E1__state = -1;
			wrapperMoviePlayer.isPlaying = true;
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

	private static WrapperMoviePlayer instance;

	private static CriWareVideoPlayer mVideoPlayer;

	private bool isPlaying;

	private bool cancel;

	public Color bgColor = Color.black;

	public bool ignoreCancel;

	public float cancelFadeTime = 0.5f;

	[SerializeField]
	private GameObject renderTarget;

	[SerializeField]
	private bool overrideRootDirectory;

	[SerializeField]
	[Hide("NotOverrideRootDirectory")]
	private string rootDirectory;

	public GameObject Target
	{
		get
		{
			if (renderTarget == null)
			{
				return gameObject;
			}
			return renderTarget;
		}
		set
		{
			if (renderTarget != value)
			{
				renderTarget = value;
			}
		}
	}

	public bool OverrideRootDirectory
	{
		get
		{
			return overrideRootDirectory;
		}
		set
		{
			overrideRootDirectory = value;
		}
	}

	private bool NotOverrideRootDirectory => !OverrideRootDirectory;

	public string RootDirectory
	{
		get
		{
			return rootDirectory;
		}
		set
		{
			rootDirectory = value;
		}
	}

	public static WrapperMoviePlayer GetInstance()
	{
		return instance;
	}

	public static void SetRenderTarget(GameObject target)
	{
		GetInstance().Target = target;
	}

	public static void Play(string path, bool isLoop = false)
	{
		GetInstance().PlayMovie(path, isLoop);
	}

	public static void Play(string path, bool isLoop, bool cancel)
	{
		GetInstance().PlayMovie(path, isLoop, cancel);
	}

	public static void Cancel()
	{
		GetInstance().CancelMovie();
	}

	public static bool IsPlaying()
	{
		return GetInstance().isPlaying;
	}

	private void Awake()
	{
		if (null != instance)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			instance = this;
		}
	}

	public void CloseVolume(bool isClose)
	{
		Volume[] array = Singleton<MBHDLHCPHHN>.Instance.BGACNEOLCLB();
		if (array != null)
		{
			for (int i = 0; i < array.Length && array[i].enabled != isClose; i++)
			{
				array[i].enabled = isClose;
			}
		}
	}

	public void LoadCriWareVideoPlayer()
	{
		RawImage component = GetComponent<RawImage>();
		if ((bool)component)
		{
			component.enabled = true;
		}
		mVideoPlayer = GetComponent<CriWareVideoPlayer>();
		if (mVideoPlayer == null)
		{
			mVideoPlayer = gameObject.AddComponent<CriWareVideoPlayer>();
		}
	}

	public void PlayMovie(string label, bool isLoop, bool cancel, float speed = 1f, int frameToStop = -1)
	{
		this.cancel = cancel && !ignoreCancel;
		CloseVolume(isClose: false);
		label = ReplaceFileAppend(label);
		if (!string.IsNullOrEmpty(FFHMEDHDOCG.HJOCGHEADNO(label)) && (!(mVideoPlayer != null) || !mVideoPlayer.GCKEKIHDCJN()))
		{
			if (mVideoPlayer == null)
			{
				LoadCriWareVideoPlayer();
			}
			if (mVideoPlayer != null)
			{
				mVideoPlayer.PKBKGFGNFBL(label);
				mVideoPlayer.EFOFNHDAKPN();
				mVideoPlayer.PADJHECFOCO(Release, speed, frameToStop);
			}
		}
	}

	public static string ReplaceFileAppend(string fileName)
	{
		string empty = string.Empty;
		string newValue = ((Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 0) ? "_Male.usm" : "_Female.usm");
		empty = fileName.Replace(".usm", newValue);
		if (!string.IsNullOrEmpty(FFHMEDHDOCG.HJOCGHEADNO(empty)))
		{
			return empty;
		}
		return fileName;
	}

	private void Release()
	{
		if (mVideoPlayer != null)
		{
			mVideoPlayer = null;
		}
		isPlaying = false;
	}

	public void PlayMovie(string path, bool isLoop)
	{
		PlayMovie(path, isLoop, cancel: true);
	}

	public void CancelMovie()
	{
		if (cancel && mVideoPlayer != null)
		{
			mVideoPlayer.OFCHJEBIIKP();
		}
	}

	[IteratorStateMachine(typeof(_003CCoPlayMobileMovie_003Ed__35))]
	private IEnumerator CoPlayMobileMovie(string path)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlayMobileMovie_003Ed__35(0)
		{
			_003C_003E4__this = this
		};
	}

	private string ToStreamingPath(string path)
	{
		return FilePathUtil.Combine((Application.platform == RuntimePlatform.Android) ? "" : "file://", Application.streamingAssetsPath, path);
	}
}
