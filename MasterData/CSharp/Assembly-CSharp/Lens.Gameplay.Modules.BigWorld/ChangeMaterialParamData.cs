using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class ChangeMaterialParamData : ITransmitArgs, IClass
{
	public bool isOpen;

	public string cfgPath;

	public float lerpTime;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		isOpen = false;
		cfgPath = string.Empty;
		lerpTime = 0f;
	}
}
