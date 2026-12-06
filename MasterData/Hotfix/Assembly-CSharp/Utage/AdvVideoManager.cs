using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/AdvVideoManager")]
public class AdvVideoManager : MonoBehaviour
{
	private class VideoInfo
	{
		public bool Cancel { get; set; }

		public bool Started { get; set; }

		public bool Canceled { get; set; }

		public CriWareVideoPlayer Player { get; set; }

		public VideoInfo()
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
	private sealed class _003C_003Ec__DisplayClass7_0
	{
		public AdvVideoManager _003C_003E4__this;

		public string label;

		public _003C_003Ec__DisplayClass7_0()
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

		internal void _003CPlay_003Eb__0()
		{
			_003C_003E4__this.Complete(label);
		}
	}

	[CompilerGenerated]
	private sealed class _003CSetSize_003Ed__8 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GameObject gameObject;

		public AdvVideoManager _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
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
				/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
			}
		}

		[DebuggerHidden]
		public _003CSetSize_003Ed__8(int _003C_003E1__state)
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
			AdvVideoManager advVideoManager = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForEndOfFrame();
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				gameObject.GetComponent<RectTransform>().sizeDelta = advVideoManager.GetComponent<UguiLetterBoxCanvasScaler>().CachedRectTransform.sizeDelta;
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

	private AdvEngine engine;

	private Dictionary<string, VideoInfo> videos = new Dictionary<string, VideoInfo>();

	public AdvEngine Engine => LHNGKALMHLN.NBJJBMGDNPL(this, ref engine);

	private Dictionary<string, VideoInfo> Videos => videos;

	internal void Play(string label, string cameraName, bool cancel)
	{
		_003C_003Ec__DisplayClass7_0 CS_0024_003C_003E8__locals10 = new _003C_003Ec__DisplayClass7_0();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.label = label;
		VideoInfo videoInfo = new VideoInfo
		{
			Cancel = cancel
		};
		if (string.IsNullOrEmpty(FFHMEDHDOCG.HJOCGHEADNO(CS_0024_003C_003E8__locals10.label)))
		{
			LoggerHelper.Error("[CriWare Video] AVG视频不存在！");
		}
		else if ((!videos.ContainsKey(CS_0024_003C_003E8__locals10.label) || !videos.get_Item(CS_0024_003C_003E8__locals10.label).Player.GCKEKIHDCJN()) && !videos.ContainsKey(CS_0024_003C_003E8__locals10.label))
		{
			Videos.Add(CS_0024_003C_003E8__locals10.label, videoInfo);
			videoInfo.Started = true;
			PBFFJGGCJIH.LLCFHNLCHIG(CS_0024_003C_003E8__locals10.label, DMOMGLOICFB.eAVGPath, () =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.Complete(CS_0024_003C_003E8__locals10.label);
			}, KDENJOBHODO: true, 1f, IJNGEGFKAHO: false, -1);
			Engine.SoundManager.VideoVolume = DOIAAKIFOEE.OHMCGEGGBBE;
			videoInfo.Player = PBFFJGGCJIH.OLBPLFNAEHA;
		}
	}

	[IteratorStateMachine(typeof(_003CSetSize_003Ed__8))]
	private IEnumerator SetSize(GameObject gameObject)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CSetSize_003Ed__8(0)
		{
			_003C_003E4__this = this,
			gameObject = gameObject
		};
	}

	private int GetLayerFromCamera(Camera camera)
	{
		int cullingMask = camera.cullingMask;
		for (int i = 0; i < 32; i++)
		{
			if ((cullingMask & (1 << i)) != 0)
			{
				return i;
			}
		}
		return 0;
	}

	internal void Cancel(string label)
	{
		if (Videos.get_Item(label).Cancel)
		{
			Videos.get_Item(label).Canceled = true;
			PBFFJGGCJIH.LHLLJJPBAPF();
		}
	}

	internal void Complete(string label)
	{
		if (Videos.TryGetValue(label, out var value))
		{
			value.Player = null;
			Videos.Remove(label);
		}
	}

	internal bool IsEndPlay(string label)
	{
		if (!Videos.ContainsKey(label))
		{
			return true;
		}
		if (Videos.get_Item(label).Canceled)
		{
			return true;
		}
		if (!Videos.get_Item(label).Started)
		{
			return false;
		}
		return Videos.get_Item(label).Player.AOAFMDIDJMD();
	}

	internal void Remove(string label)
	{
	}

	private void Update()
	{
		if (Videos.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<string, VideoInfo> video in Videos)
		{
			CriWareVideoPlayer player = video.Value.Player;
			if (!(player == null))
			{
				player.GCKEKIHDCJN();
			}
		}
	}
}
