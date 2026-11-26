using System;

namespace Lens.Gameplay.Modules.BigWorld;

[Serializable]
public class BattleItemData
{
	public int configID;

	public string name;

	public MyVector3 position;

	public MyQuaternion rotation;
}
