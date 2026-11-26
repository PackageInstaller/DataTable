using System;

namespace Lens.Gameplay.DormProcess;

[Serializable]
public class DormProcessNpcIdData
{
	public virtual EDormProcessNpcIdType npcIdType => EDormProcessNpcIdType.Normal;
}
