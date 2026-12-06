using UnityEngine;

public class UIToggleTransformChange : UIToggleBase
{
	[SerializeField]
	private GameObject toggleOnGameObject;

	[SerializeField]
	private GameObject toggleOffGameObject;

	protected override void GAKNGEACJAK()
	{
		toggleOnGameObject.KJKHOEOBEPE(JNFINIOCLBP);
		toggleOffGameObject.KJKHOEOBEPE(!JNFINIOCLBP);
	}
}
