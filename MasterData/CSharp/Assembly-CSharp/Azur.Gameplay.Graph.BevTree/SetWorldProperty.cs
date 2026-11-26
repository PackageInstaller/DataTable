using Azur.Gameplay.World.Object;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.BevTree;

[Description("设置WorldProperty")]
[Name("设置WorldProperty", 0)]
public class SetWorldProperty : CommonOneBaseAction
{
	public EPropertyValueType PValueType;

	public string propertyName;

	public BBParameter bbParameter;

	protected override bool OnPlay()
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			return false;
		}
		if (entity.entity is NpcEntity)
		{
			WorldProperty worldProperty = (entity.entity.data as NpcData).worldProperty;
			if (worldProperty != null)
			{
				switch (PValueType)
				{
				case EPropertyValueType.Int:
				{
					BBParameter<int> bBParameter6 = bbParameter as BBParameter<int>;
					worldProperty.SetProperty(propertyName, bBParameter6.value);
					break;
				}
				case EPropertyValueType.Float:
				{
					BBParameter<float> bBParameter5 = bbParameter as BBParameter<float>;
					worldProperty.SetProperty(propertyName, bBParameter5.value);
					break;
				}
				case EPropertyValueType.Bool:
				{
					BBParameter<bool> bBParameter4 = bbParameter as BBParameter<bool>;
					worldProperty.SetProperty(propertyName, bBParameter4.value);
					break;
				}
				case EPropertyValueType.Vector2:
				{
					BBParameter<Vector2> bBParameter3 = bbParameter as BBParameter<Vector2>;
					worldProperty.SetProperty(propertyName, bBParameter3.value);
					break;
				}
				case EPropertyValueType.Vector3:
				{
					BBParameter<Vector3> bBParameter2 = bbParameter as BBParameter<Vector3>;
					worldProperty.SetProperty(propertyName, bBParameter2.value);
					break;
				}
				case EPropertyValueType.String:
				{
					BBParameter<string> bBParameter = bbParameter as BBParameter<string>;
					worldProperty.SetProperty(propertyName, bBParameter.value);
					break;
				}
				}
			}
		}
		return true;
	}
}
