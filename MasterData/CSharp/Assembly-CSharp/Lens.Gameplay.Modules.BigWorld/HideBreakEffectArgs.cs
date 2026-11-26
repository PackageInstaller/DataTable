using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class HideBreakEffectArgs : BaseDriveArgs, IClass
{
	public bool hideBerak;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public override void OnReset()
	{
	}
}
