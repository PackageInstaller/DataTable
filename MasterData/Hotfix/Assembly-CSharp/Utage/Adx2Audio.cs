using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CriWare;
using UnityEngine;

namespace Utage;

public class Adx2Audio : MonoBehaviour
{
	private class FadeInfo
	{
		public bool Enable { get; private set; }

		public float From { get; set; }

		public float To { get; private set; }

		public float Time { get; private set; }

		public float Duration { get; private set; }

		public float Value { get; private set; }

		public bool IsPaused { get; set; }

		public void Start(float from, float to, float duration)
		{
			Enable = true;
			float value = (From = from);
			Value = value;
			To = to;
			Duration = duration;
			Time = 0f;
		}

		public bool Update()
		{
			if (!Enable)
			{
				return false;
			}
			if (!IsPaused)
			{
				Time += UnityEngine.Time.deltaTime;
			}
			if (Time >= Duration)
			{
				Value = To;
				Enable = false;
			}
			else
			{
				Value = Mathf.Lerp(From, To, Time / Duration);
			}
			return true;
		}

		public FadeInfo()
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
	private sealed class _003CCoWaitDelay_003Ed__39 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public Adx2Audio _003C_003E4__this;

		public float fadeTime;

		public float delay;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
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
				if (/*Error near IL_0007: Stack underflow*/ > /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoWaitDelay_003Ed__39(int _003C_003E1__state)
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
			Adx2Audio adx2Audio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (!adx2Audio.IsPaused)
				{
					adx2Audio.waitTime -= TimeUtil.GetDeltaTime(unscaled: true);
				}
			}
			else
			{
				_003C_003E1__state = -1;
				adx2Audio.isFadeOuting = false;
				Adx2AssetFile adx2AssetFile = adx2Audio.Data.File as Adx2AssetFile;
				if (adx2Audio.Adx2LeForUtage.DebugLog)
				{
					UnityEngine.Debug.Log($"Play {adx2AssetFile.CueName} FadeIn {fadeTime}");
				}
				adx2Audio.Source.volume = 0f;
				adx2Audio.Source.loop = adx2Audio.Data.IsLoop;
				adx2Audio.Source.player?.Loop(adx2Audio.Data.IsLoop);
				adx2Audio.Source.cueSheet = adx2AssetFile.CueSheet;
				adx2Audio.Source.cueName = adx2AssetFile.CueName;
				if (!(delay > 0f))
				{
					goto IL_011d;
				}
			}
			if (adx2Audio.waitTime > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_011d;
			IL_011d:
			adx2Audio.waitDelay = false;
			adx2Audio.onComplete?.Invoke();
			if (CriWareAudioController.JLFPOIIBFIG)
			{
				adx2Audio.Source.Play();
			}
			if (!adx2Audio.Adx2LeForUtage.EnableFadeOnData && fadeTime > 0f)
			{
				adx2Audio.fadeInfo.Start(0f, 1f, fadeTime);
				adx2Audio.fadeValue = adx2Audio.fadeInfo.From;
			}
			else
			{
				adx2Audio.fadeInfo.Start(1f, 1f, 0f);
				adx2Audio.fadeValue = adx2Audio.fadeInfo.From;
				adx2Audio.Source.volume = adx2Audio.Data.Volume;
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
	private sealed class _003CCoVolumeDelay_003Ed__41 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public Adx2Audio _003C_003E4__this;

		public float to;

		public float fadeTime;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= ((double[])/*Error near IL_0004: Stack underflow*/)[*(byte*)(nint)/*Error near IL_0003: Stack underflow*/])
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
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= ((double[])/*Error near IL_0004: Stack underflow*/)[*(byte*)(nint)/*Error near IL_0003: Stack underflow*/])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoVolumeDelay_003Ed__41(int _003C_003E1__state)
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
			Adx2Audio adx2Audio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				adx2Audio.waitVolumeTime -= TimeUtil.GetDeltaTime(unscaled: true);
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(delay > 0f))
				{
					goto IL_0064;
				}
			}
			if (adx2Audio.waitVolumeTime > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0064;
			IL_0064:
			if (Math.Abs(adx2Audio.Data.PlayVolume - 1f) > float.Epsilon)
			{
				adx2Audio.fadeValue = adx2Audio.Data.Volume;
				adx2Audio.Data.PlayVolume = 1f;
			}
			adx2Audio.fadeInfo.Start(adx2Audio.fadeValue, to, fadeTime);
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
	private sealed class _003CCoWaitDelayFadeOut_003Ed__45 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public Adx2Audio _003C_003E4__this;

		public float fadeTime;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= ((double[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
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
				//IL_0004: Invalid comparison between Unknown and F8
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((double)/*Error near IL_0006: Stack underflow*/ >= ((double[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CCoWaitDelayFadeOut_003Ed__45(int _003C_003E1__state)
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
			Adx2Audio adx2Audio = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				if (!adx2Audio.IsPaused)
				{
					adx2Audio.waitTime -= TimeUtil.GetDeltaTime(unscaled: true);
				}
			}
			else
			{
				_003C_003E1__state = -1;
				if (!(delay > 0f))
				{
					goto IL_007a;
				}
				adx2Audio.waitDelay = true;
			}
			if (adx2Audio.waitTime > 0f)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			adx2Audio.waitDelay = false;
			goto IL_007a;
			IL_007a:
			if (adx2Audio.IsPlaying())
			{
				if (!adx2Audio.Adx2LeForUtage.EnableFadeOnData && fadeTime > 0f)
				{
					adx2Audio.isFadeOuting = true;
					adx2Audio.fadeInfo.Start(adx2Audio.Source.volume, 0f, fadeTime);
				}
				else
				{
					if (adx2Audio.Adx2LeForUtage.DebugLog)
					{
						UnityEngine.Debug.Log($"Stop&Destroy {adx2Audio.Source.cueName} Playing:{adx2Audio.IsPlaying()} fadeTime:{fadeTime}");
					}
					adx2Audio.Source.Stop();
					UnityEngine.Object.Destroy(adx2Audio.gameObject);
				}
			}
			else
			{
				if (adx2Audio.Adx2LeForUtage.DebugLog)
				{
					UnityEngine.Debug.Log($"Destroy {adx2Audio.Source.cueName} Playing:{adx2Audio.IsPlaying()}");
				}
				UnityEngine.Object.Destroy(adx2Audio.gameObject);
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

	private Adx2AssetFile Adx2File;

	private CriAtomSource source;

	private bool isFadeOuting;

	private bool waitDelay;

	private float waitTime;

	private float waitVolumeTime;

	private float fadeValue = 1f;

	private FadeInfo fadeInfo = new FadeInfo();

	private Action onComplete;

	private Adx2Player Player { get; set; }

	private Adx2LeForUtage Adx2LeForUtage => Player.Group.SoundManagerSystem.Adx2LeForUtage;

	internal SoundData Data { get; private set; }

	public bool IsPaused { get; private set; }

	public CriAtomSource Source => source ?? (source = gameObject.AddComponent<CriAtomSource>());

	internal bool EnableSave => !isFadeOuting;

	internal void Init(Adx2Player player, SoundData soundData)
	{
		Player = player;
		Data = soundData;
		Adx2File = Data.File as Adx2AssetFile;
		if (player.Group.GroupName == "Voice")
		{
			AdvEngineController.IMEHFOJFKKB.OKCDJDLCAGH.IOPMAIBIDCI(Source);
		}
	}

	private void OnDestroy()
	{
		if (Player != null)
		{
			Player.Remove(this);
		}
		if (Player != null && Adx2LeForUtage.DebugLog)
		{
			UnityEngine.Debug.Log("OnDestroy " + gameObject.name);
		}
	}

	public bool IsPlaying()
	{
		if (Source == null)
		{
			return false;
		}
		if (isFadeOuting)
		{
			return false;
		}
		if (Source.status == CriAtomSourceBase.Status.Playing || waitDelay)
		{
			return true;
		}
		return false;
	}

	public bool IsWaitingDelay()
	{
		return waitDelay;
	}

	public void ClearWaitingTime()
	{
		waitTime = 0f;
	}

	public bool IsPreparing()
	{
		if (Source == null)
		{
			return false;
		}
		if (isFadeOuting)
		{
			return false;
		}
		if (Source.status == CriAtomSourceBase.Status.Prep)
		{
			return true;
		}
		return false;
	}

	public bool IsPlaying(SoundData data)
	{
		if (IsEqualSoundData(data))
		{
			return IsPlaying();
		}
		return false;
	}

	public bool IsPlayingLoop()
	{
		if (IsPlaying())
		{
			return Source.loop;
		}
		return false;
	}

	internal float GetSamplesVolume()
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

	internal bool IsEqualSoundData(SoundData data)
	{
		if (!(data.File is Adx2AssetFile adx2AssetFile) || Adx2File == null)
		{
			return false;
		}
		if (adx2AssetFile.CueName == Adx2File.CueName)
		{
			return adx2AssetFile.CueSheet == Adx2File.CueSheet;
		}
		return false;
	}

	internal void Play(float fadeTime, float delay, Action onComplete)
	{
		this.onComplete = onComplete;
		if (Adx2File == null)
		{
			UnityEngine.Debug.LogError("Not Support Audio Clip");
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			waitTime = delay;
			waitDelay = true;
			StartCoroutine(CoWaitDelay(fadeTime, delay));
		}
	}

	[IteratorStateMachine(typeof(_003CCoWaitDelay_003Ed__39))]
	private IEnumerator CoWaitDelay(float fadeTime, float delay)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoWaitDelay_003Ed__39(0)
		{
			_003C_003E4__this = this,
			fadeTime = fadeTime,
			delay = delay
		};
	}

	internal void ChangeVolume(float to, float fadeTime, float delay)
	{
		waitVolumeTime = delay;
		StopAllCoroutines();
		StartCoroutine(CoVolumeDelay(to, fadeTime, delay));
	}

	[IteratorStateMachine(typeof(_003CCoVolumeDelay_003Ed__41))]
	private IEnumerator CoVolumeDelay(float to, float fadeTime, float delay)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoVolumeDelay_003Ed__41(0)
		{
			_003C_003E4__this = this,
			to = to,
			fadeTime = fadeTime,
			delay = delay
		};
	}

	internal void Pause()
	{
		if (waitDelay)
		{
			IsPaused = true;
		}
		if (fadeInfo.Enable)
		{
			fadeInfo.IsPaused = true;
		}
		if (Source.status == CriAtomSourceBase.Status.Playing)
		{
			Source.Pause(sw: true);
		}
	}

	internal void Resume()
	{
		if (waitDelay)
		{
			IsPaused = false;
		}
		if (fadeInfo.Enable)
		{
			fadeInfo.IsPaused = false;
		}
		if (Source.IsPaused())
		{
			Source.Pause(sw: false);
		}
	}

	internal void FadeOut(float fadeTime = 0f, float delay = 0f)
	{
		StopAllCoroutines();
		onComplete?.Invoke();
		if (waitDelay)
		{
			waitDelay = false;
		}
		waitTime = delay;
		StartCoroutine(CoWaitDelayFadeOut(fadeTime, delay));
	}

	[IteratorStateMachine(typeof(_003CCoWaitDelayFadeOut_003Ed__45))]
	private IEnumerator CoWaitDelayFadeOut(float fadeTime, float delay)
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CCoWaitDelayFadeOut_003Ed__45(0)
		{
			_003C_003E4__this = this,
			fadeTime = fadeTime,
			delay = delay
		};
	}

	private void Update()
	{
		if (Source == null)
		{
			return;
		}
		if (fadeInfo.Update())
		{
			fadeValue = fadeInfo.Value;
			if (!fadeInfo.Enable)
			{
				fadeValue = fadeInfo.To;
			}
		}
		else
		{
			if (isFadeOuting)
			{
				if (Adx2LeForUtage.DebugLog)
				{
					UnityEngine.Debug.Log($"Stop&Destroy {Source.cueName}");
				}
				Source.Stop();
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			fadeValue = fadeInfo?.To ?? 1f;
		}
		if (waitDelay)
		{
			return;
		}
		switch (Source.status)
		{
		case CriAtomSourceBase.Status.Error:
			if (Adx2LeForUtage.DebugLog)
			{
				UnityEngine.Debug.Log($"Destroy {Source.cueName} Status:{Source.status} Loop:{Source.loop}");
			}
			UnityEngine.Object.Destroy(gameObject);
			break;
		case CriAtomSourceBase.Status.Stop:
			if (!Source.loop)
			{
				if (Adx2LeForUtage.DebugLog)
				{
					UnityEngine.Debug.Log($"Destroy {Source.cueName} Status:{Source.status} Loop:{Source.loop}");
				}
				UnityEngine.Object.Destroy(gameObject);
			}
			else if (CriWareAudioController.JLFPOIIBFIG)
			{
				Source.Play();
			}
			break;
		case CriAtomSourceBase.Status.PlayEnd:
			if (!Source.loop)
			{
				if (Adx2LeForUtage.DebugLog)
				{
					UnityEngine.Debug.Log($"Destroy {Source.cueName} Status:{Source.status} Loop:{Source.loop}");
				}
				UnityEngine.Object.Destroy(gameObject);
			}
			break;
		case CriAtomSourceBase.Status.Prep:
		case CriAtomSourceBase.Status.Playing:
			break;
		}
	}

	private void LateUpdate()
	{
		if (!(Source == null))
		{
			Source.volume = GetVolume();
		}
	}

	private float GetVolume()
	{
		return fadeValue * Data.Volume * Player.Group.GetVolume(Data.Tag);
	}
}
