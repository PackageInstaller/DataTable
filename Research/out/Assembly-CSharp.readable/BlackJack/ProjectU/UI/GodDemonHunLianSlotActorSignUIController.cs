using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GodDemonHunLianSlotActorSignUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_propertyImage;

	public void UpdateView(ActorSign p1 = ActorSign.ActorSign_Unknow, bool p2 = true)
	{
		string p3 = (((p1 == ActorSign.ActorSign_Unknow) | p2) ? "Empty" : "Normal");
		m_stateCtrl.SetToUIStateExtra(p3);
		if (p1 != ActorSign.ActorSign_Unknow)
		{
			m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(p1));
		}
	}
}
