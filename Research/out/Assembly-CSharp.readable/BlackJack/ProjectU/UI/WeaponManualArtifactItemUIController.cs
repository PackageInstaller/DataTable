using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class WeaponManualArtifactItemUIController : WeaponManualItemUIController
{
	[AutoBind("./DetailGroup/TagImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_tagImage;

	protected override void ShowItemInternal()
	{
		base.ShowItemInternal();
	}
}
