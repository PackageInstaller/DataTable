using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

internal abstract class PlayableEventArgs : IClass
{
	internal int layerIndex;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public abstract void OnReset();
}
