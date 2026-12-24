namespace Animancer
{
	public class ClipState : AnimancerState
	{
		private AnimationClip _Clip;

		private byte[] _AnimBytes;

		private byte[] _CurveBytes;

		private AnimationClipPlayable clipPlayable;

		private AnimationScriptPlayable scriptPlayable;

		private float _Length;

		private bool _IsLooping;

		public override AnimationClip Clip
		{
			get
			{
				return _Clip;
			}
			set
			{
				if (ChangeMainObject(ref _Clip, value))
				{
					_Length = value.length;
					bool isLooping = value.isLooping;
					if (_IsLooping != isLooping)
					{
						_IsLooping = isLooping;
						OnIsLoopingChangedRecursive(isLooping);
					}
				}
			}
		}

		public override UnityEngine.Object MainObject
		{
			get
			{
				return _Clip;
			}
			set
			{
				Clip = (AnimationClip)value;
			}
		}

		public override float Length => _Length;

		public override bool IsLooping => _IsLooping;

		public override Vector3 AverageVelocity => _Clip.averageSpeed;

		public override bool ApplyAnimatorIK
		{
			get
			{
				if (clipPlayable.IsValid())
				{
					AnimationClipPlayable animationClipPlayable = clipPlayable;
					return animationClipPlayable.GetApplyPlayableIK();
				}
				return false;
			}
			set
			{
				AnimationClipPlayable animationClipPlayable = clipPlayable;
				animationClipPlayable.SetApplyPlayableIK(value);
			}
		}

		public override bool ApplyFootIK
		{
			get
			{
				if (clipPlayable.IsValid())
				{
					AnimationClipPlayable animationClipPlayable = clipPlayable;
					return animationClipPlayable.GetApplyFootIK();
				}
				return false;
			}
			set
			{
				AnimationClipPlayable animationClipPlayable = clipPlayable;
				animationClipPlayable.SetApplyFootIK(value);
			}
		}

		public override void GetEventDispatchInfo(out float length, out float normalizedTime, out bool isLooping)
		{
			length = _Length;
			normalizedTime = ((length != 0f) ? (Time / length) : 0f);
			isLooping = _IsLooping;
		}

		public ClipState(AnimationClip clip, byte[] animBytes = null, byte[] curveBytes = null)
		{
			_Clip = clip;
			_Length = clip.length;
			_IsLooping = clip.isLooping;
			if (animBytes != null)
			{
				_AnimBytes = animBytes;
			}
			if (curveBytes != null)
			{
				_CurveBytes = curveBytes;
			}
		}

		protected override void CreatePlayable(out Playable playable)
		{
			_ = _AnimBytes;
			clipPlayable = AnimationClipPlayable.Create(Graph._PlayableGraph, _Clip);
			playable = clipPlayable;
		}

		public override void RecreatePlayable()
		{
			AnimationClipPlayable animationClipPlayable = clipPlayable;
			bool applyFootIK = animationClipPlayable.GetApplyFootIK();
			bool applyPlayableIK = animationClipPlayable.GetApplyPlayableIK();
			base.RecreatePlayable();
			animationClipPlayable.SetApplyFootIK(applyFootIK);
			animationClipPlayable.SetApplyPlayableIK(applyPlayableIK);
		}

		public override void Destroy()
		{
			_Clip = null;
			_AnimBytes = null;
			_CurveBytes = null;
			base.Destroy();
		}

		public override AnimancerState Clone(CloneContext context)
		{
			ClipState clipState = new ClipState(context.GetCloneOrOriginal(_Clip), _AnimBytes, _CurveBytes);
			clipState.CopyFrom(this, context);
			return clipState;
		}
	}
}
