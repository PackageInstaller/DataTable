using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utage;

[RequireComponent(typeof(RawImage))]
[AddComponentMenu("Utage/Lib/UI/UguiFadeTextureStream")]
public class UguiFadeTextureStream : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	[Serializable]
	public class FadeTextureInfo
	{
		public Texture texture;

		public string moviePath;

		public float fadeInTime = 0.5f;

		public float duration = 3f;

		public float fadeOutTime = 0.5f;

		public bool allowSkip;
	}

	[CompilerGenerated]
	private sealed class _003CCoPlay_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public UguiFadeTextureStream _003C_003E4__this;

		private RawImage _003CrawImage_003E5__2;

		private FadeTextureInfo[] _003C_003E7__wrap2;

		private int _003C_003E7__wrap3;

		private FadeTextureInfo _003Cinfo_003E5__5;

		private bool _003CallSkip_003E5__6;

		private float _003Ctime_003E5__7;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(uint*)(nint)/*Error near IL_0002: ldloc 2 (out-of-bounds)*/))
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
				//IL_0004: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0006: Stack underflow*/ < (int)(*(uint*)(nint)/*Error near IL_0002: ldloc 2 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoPlay_003Ed__15(int _003C_003E1__state)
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
			UguiFadeTextureStream uguiFadeTextureStream = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				uguiFadeTextureStream.isPlaying = true;
				_003CrawImage_003E5__2 = uguiFadeTextureStream.GetComponent<RawImage>();
				_003CrawImage_003E5__2.CrossFadeAlpha(0f, 0f, ignoreTimeScale: true);
				_003C_003E7__wrap2 = uguiFadeTextureStream.fadeTextures;
				_003C_003E7__wrap3 = 0;
				goto IL_027d;
			case 1:
				_003C_003E1__state = -1;
				_003Ctime_003E5__7 += TimeUtil.GetDeltaTime(uguiFadeTextureStream.unscaledTime);
				if (!(_003Ctime_003E5__7 > _003Cinfo_003E5__5.fadeInTime))
				{
					goto IL_0126;
				}
				goto IL_0134;
			case 2:
				_003C_003E1__state = -1;
				_003Ctime_003E5__7 += TimeUtil.GetDeltaTime(uguiFadeTextureStream.unscaledTime);
				if (!(_003Ctime_003E5__7 > _003Cinfo_003E5__5.duration))
				{
					goto IL_0183;
				}
				goto IL_0191;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0249;
			case 4:
				_003C_003E1__state = -1;
				if (uguiFadeTextureStream.IsInputSkip(_003Cinfo_003E5__5))
				{
					WrapperMoviePlayer.Cancel();
				}
				_003CallSkip_003E5__6 = uguiFadeTextureStream.IsInputAllSkip;
				goto IL_0242;
			case 5:
				{
					_003C_003E1__state = -1;
					_003Cinfo_003E5__5 = null;
					_003C_003E7__wrap3++;
					goto IL_027d;
				}
				IL_0249:
				if (!_003CallSkip_003E5__6)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 5;
					return true;
				}
				break;
				IL_0191:
				_003CallSkip_003E5__6 = uguiFadeTextureStream.IsInputAllSkip;
				_003CrawImage_003E5__2.CrossFadeAlpha(0f, _003Cinfo_003E5__5.fadeOutTime, ignoreTimeScale: true);
				_003C_003E2__current = TimeUtil.WaitForSeconds(uguiFadeTextureStream.unscaledTime, _003Cinfo_003E5__5.fadeOutTime);
				_003C_003E1__state = 3;
				return true;
				IL_027d:
				if (_003C_003E7__wrap3 >= _003C_003E7__wrap2.Length)
				{
					break;
				}
				_003Cinfo_003E5__5 = _003C_003E7__wrap2[_003C_003E7__wrap3];
				_003CrawImage_003E5__2.texture = _003Cinfo_003E5__5.texture;
				_003CallSkip_003E5__6 = false;
				if ((bool)_003Cinfo_003E5__5.texture)
				{
					_003CrawImage_003E5__2.CrossFadeAlpha(1f, _003Cinfo_003E5__5.fadeInTime, ignoreTimeScale: true);
					_003Ctime_003E5__7 = 0f;
					goto IL_0126;
				}
				if (!string.IsNullOrEmpty(_003Cinfo_003E5__5.moviePath))
				{
					WrapperMoviePlayer.Play(_003Cinfo_003E5__5.moviePath);
					goto IL_0242;
				}
				goto IL_0249;
				IL_0242:
				if (WrapperMoviePlayer.IsPlaying())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				goto IL_0249;
				IL_0126:
				if (!uguiFadeTextureStream.IsInputSkip(_003Cinfo_003E5__5))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_0134;
				IL_0134:
				_003Ctime_003E5__7 = 0f;
				goto IL_0183;
				IL_0183:
				if (!uguiFadeTextureStream.IsInputSkip(_003Cinfo_003E5__5))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				goto IL_0191;
			}
			_003C_003E7__wrap2 = null;
			uguiFadeTextureStream.isPlaying = false;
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

	public bool allowSkip = true;

	public bool allowAllSkip;

	public bool unscaledTime;

	public FadeTextureInfo[] fadeTextures = new FadeTextureInfo[1];

	protected bool isInput;

	protected bool isPlaying;

	protected virtual bool IsInputAllSkip
	{
		get
		{
			if (isInput)
			{
				return allowAllSkip;
			}
			return false;
		}
	}

	public bool IsPlaying => isPlaying;

	public void OnPointerClick(PointerEventData eventData)
	{
		isInput = true;
	}

	protected virtual bool IsInputSkip(FadeTextureInfo info)
	{
		if (isInput)
		{
			if (!allowSkip)
			{
				return info.allowSkip;
			}
			return true;
		}
		return false;
	}

	protected virtual void LateUpdate()
	{
		isInput = false;
	}

	public virtual void Play()
	{
		StartCoroutine(CoPlay());
	}

	[IteratorStateMachine(typeof(_003CCoPlay_003Ed__15))]
	protected virtual IEnumerator CoPlay()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoPlay_003Ed__15(0)
		{
			_003C_003E4__this = this
		};
	}
}
