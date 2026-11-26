using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Azur.Gameplay.UI;

public class AspectComponent : UIComponent, IInitSystem<GameObject>, IUISystem
{
	public void Initialize(GameObject p1)
	{
		LAspectLayout componentOrAdd = p1.GetComponentOrAdd<LAspectLayout>();
		componentOrAdd.aspectMode = LAspectLayout.EAspectMode.Continue;
		componentOrAdd.gearList.Clear();
		componentOrAdd.gearList.Add(1.7777f);
		componentOrAdd.gearList.Add(2.3333f);
	}

	public override void OnReset()
	{
	}
}
