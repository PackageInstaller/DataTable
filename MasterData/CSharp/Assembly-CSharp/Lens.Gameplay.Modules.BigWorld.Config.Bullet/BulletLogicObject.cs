using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.Config.Bullet;

[Serializable]
public class BulletLogicObject
{
	public List<BulletConditionObject> conditionObjects;

	public EBulletLogicOperatorType operatorType;

	public List<BulletActionObject> actionObjects;

	public void GetEffect(List<string> effects)
	{
		if (actionObjects != null)
		{
			for (int i = 0; i < actionObjects.Count; i++)
			{
				actionObjects.get_Item(i).GetEffect(effects);
			}
		}
	}

	public void GetElements(HashSet<TElementParams> elements)
	{
		if (actionObjects != null && actionObjects.Count > 0)
		{
			for (int i = 0; i < actionObjects.Count; i++)
			{
				actionObjects.get_Item(i).GetElements(elements);
			}
		}
	}
}
