using Lens.Framework;

namespace Lens.Gameplay.Modules.Azur;

public class PlayableObjectData : IClass
{
	public int fromId;

	public int dataInt;

	public float dataFloat;

	public string dataStr;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		fromId = 0;
		dataInt = 0;
		dataFloat = 0f;
		dataStr = "";
	}
}
