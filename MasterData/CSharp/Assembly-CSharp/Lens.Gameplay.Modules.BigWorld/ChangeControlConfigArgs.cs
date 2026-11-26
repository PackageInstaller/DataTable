using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeControlConfigArgs : IClass, ITransmitArgs
{
	public enum ControlConfigType
	{
		None,
		Character,
		MountFly
	}

	public ControlConfigType configType = ControlConfigType.Character;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
	}
}
