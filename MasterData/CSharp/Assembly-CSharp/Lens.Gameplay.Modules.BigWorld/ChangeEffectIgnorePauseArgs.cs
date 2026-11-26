using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeEffectIgnorePauseArgs : BaseTransmitArgs, IClass
{
	public bool isIgnore;

	public new uint objIndex { get; set; }

	public new int version { get; set; }

	public new void OnReset()
	{
		isIgnore = false;
	}
}
