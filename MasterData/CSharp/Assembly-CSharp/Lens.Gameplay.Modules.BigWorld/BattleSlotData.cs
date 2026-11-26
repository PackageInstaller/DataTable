using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BattleSlotData
{
	public int id;

	public int tag;

	public string name;

	public MyVector3 position;

	public MyQuaternion rotation;
}
