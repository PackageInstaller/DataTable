namespace UnityEngine.Playables
{
	[NativeHeader("Modules/Director/PlayableDirector.h")]
	[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
	[RequiredByNativeCode]
	public class PlayableDirector : Behaviour, IExposedPropertyTable
	{
		public PlayState state => GetPlayState();

		public DirectorWrapMode extrapolationMode
		{
			get
			{
				return GetWrapMode();
			}
			set
			{
				SetWrapMode(value);
			}
		}

		public PlayableAsset playableAsset
		{
			get
			{
				return Internal_GetPlayableAsset() as PlayableAsset;
			}
			set
			{
				SetPlayableAsset(value);
			}
		}

		public PlayableGraph playableGraph => GetGraphHandle();

		public bool playOnAwake
		{
			get
			{
				return GetPlayOnAwake();
			}
			set
			{
				SetPlayOnAwake(value);
			}
		}

		public extern DirectorUpdateMode timeUpdateMode
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern double time
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern double initialTime
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
			[MethodImpl((MethodImplOptions)4096)]
			set;
		}

		public extern double duration
		{
			[MethodImpl((MethodImplOptions)4096)]
			get;
		}

		public event Action<PlayableDirector> played;

		public event Action<PlayableDirector> paused;

		public event Action<PlayableDirector> stopped;

		public void DeferredEvaluate()
		{
			EvaluateNextFrame();
		}

		internal void Play(FrameRate frameRate)
		{
			PlayOnFrame(frameRate);
		}

		public void Play(PlayableAsset asset)
		{
			if (asset == null)
			{
				throw new ArgumentNullException("asset");
			}
			Play(asset, extrapolationMode);
		}

		public void Play(PlayableAsset asset, DirectorWrapMode mode)
		{
			if (asset == null)
			{
				throw new ArgumentNullException("asset");
			}
			playableAsset = asset;
			extrapolationMode = mode;
			Play();
		}

		public void SetGenericBinding(Object key, Object value)
		{
			Internal_SetGenericBinding(key, value);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		public extern void Evaluate();

		[NativeThrows]
		private void PlayOnFrame(FrameRate frameRate)
		{
			PlayOnFrame_Injected(ref frameRate);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		public extern void Play();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Stop();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Pause();

		[MethodImpl((MethodImplOptions)4096)]
		public extern void Resume();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		public extern void RebuildGraph();

		public void ClearReferenceValue(PropertyName id)
		{
			ClearReferenceValue_Injected(ref id);
		}

		public void SetReferenceValue(PropertyName id, Object value)
		{
			SetReferenceValue_Injected(ref id, value);
		}

		public Object GetReferenceValue(PropertyName id, out bool idValid)
		{
			return GetReferenceValue_Injected(ref id, out idValid);
		}

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("GetBindingFor")]
		public extern Object GetGenericBinding(Object key);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("ClearBindingFor")]
		public extern void ClearGenericBinding(Object key);

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		public extern void RebindPlayableGraphOutputs();

		[MethodImpl((MethodImplOptions)4096)]
		internal extern void ProcessPendingGraphChanges();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeMethod("HasBinding")]
		internal extern bool HasGenericBinding(Object key);

		[MethodImpl((MethodImplOptions)4096)]
		private extern PlayState GetPlayState();

		[MethodImpl((MethodImplOptions)4096)]
		private extern void SetWrapMode(DirectorWrapMode mode);

		[MethodImpl((MethodImplOptions)4096)]
		private extern DirectorWrapMode GetWrapMode();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		private extern void EvaluateNextFrame();

		private PlayableGraph GetGraphHandle()
		{
			GetGraphHandle_Injected(out var ret);
			return ret;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern void SetPlayOnAwake(bool on);

		[MethodImpl((MethodImplOptions)4096)]
		private extern bool GetPlayOnAwake();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeThrows]
		private extern void Internal_SetGenericBinding(Object key, Object value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void SetPlayableAsset(ScriptableObject asset);

		[MethodImpl((MethodImplOptions)4096)]
		private extern ScriptableObject Internal_GetPlayableAsset();

		[MethodImpl((MethodImplOptions)4096)]
		[NativeHeader("Runtime/Director/Core/DirectorManager.h")]
		[StaticAccessor("GetDirectorManager()", StaticAccessorType.Dot)]
		internal static extern void ResetFrameTiming();

		[RequiredByNativeCode]
		private void SendOnPlayableDirectorPlay()
		{
			if (played != null)
			{
				played(this);
			}
		}

		[RequiredByNativeCode]
		private void SendOnPlayableDirectorPause()
		{
			if (paused != null)
			{
				paused(this);
			}
		}

		[RequiredByNativeCode]
		private void SendOnPlayableDirectorStop()
		{
			if (stopped != null)
			{
				stopped(this);
			}
		}

		[MethodImpl((MethodImplOptions)4096)]
		private extern void PlayOnFrame_Injected(ref FrameRate frameRate);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void ClearReferenceValue_Injected(ref PropertyName id);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void SetReferenceValue_Injected(ref PropertyName id, Object value);

		[MethodImpl((MethodImplOptions)4096)]
		private extern Object GetReferenceValue_Injected(ref PropertyName id, out bool idValid);

		[MethodImpl((MethodImplOptions)4096)]
		private extern void GetGraphHandle_Injected(out PlayableGraph ret);
	}
}
