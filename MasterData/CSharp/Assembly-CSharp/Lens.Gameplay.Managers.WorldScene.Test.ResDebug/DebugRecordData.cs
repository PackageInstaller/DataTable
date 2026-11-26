using Unity.Mathematics;

namespace Lens.Gameplay.Managers.WorldScene.Test.ResDebug;

public class DebugRecordData
{
	public string Name;

	public int Id;

	public object CustomObj;

	public string Stack;

	public int2 Counter;

	public DebugRecordData Clone()
	{
		return MemberwiseClone() as DebugRecordData;
	}
}
