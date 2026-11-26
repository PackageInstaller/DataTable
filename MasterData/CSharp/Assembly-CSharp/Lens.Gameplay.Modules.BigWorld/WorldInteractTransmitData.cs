using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldInteractTransmitData : IClass, ITransmitArgs
{
	public int sId;

	public int interactId;

	public string overrideParam;

	public bool canMultiCfgIdExist;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		sId = 0;
		interactId = 0;
		overrideParam = string.Empty;
		canMultiCfgIdExist = false;
	}
}
