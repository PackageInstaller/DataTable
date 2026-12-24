namespace Animancer
{
	public class AnimancerLayerMixerList : AnimancerLayerList
	{
		private static AvatarMask _DefaultMask;

		public AnimationLayerMixerPlayable LayerMixer { get; protected set; }

		public AnimancerLayerMixerList(AnimancerGraph graph)
			: base(graph)
		{
			LayerMixer = AnimationLayerMixerPlayable.Create(graph._PlayableGraph, 1);
			Playable = LayerMixer;
		}

		public override bool IsAdditive(int index)
		{
			return LayerMixer.IsLayerAdditive((uint)index);
		}

		public override void SetAdditive(int index, bool value)
		{
			SetMinCount(index + 1);
			LayerMixer.SetLayerAdditive((uint)index, value);
		}

		public override void SetMask(int index, AvatarMask mask)
		{
			AnimancerLayer animancerLayer = base[index];
			if (mask == null)
			{
				if ((object)animancerLayer._Mask == null)
				{
					return;
				}
				if ((object)_DefaultMask == null)
				{
					_DefaultMask = new AvatarMask();
				}
				mask = _DefaultMask;
			}
			animancerLayer._Mask = mask;
			LayerMixer.SetLayerMaskFromAvatarMask((uint)index, mask);
		}
	}
}
