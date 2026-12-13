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

	public void UpdateView(ActorSign _1 = ActorSign.ActorSign_Unknow, bool _1 = true)
	{
		string text = (((_1 == ActorSign.ActorSign_Unknow) | _1) ? "Empty" : "Normal");
		m_stateCtrl.SetToUIStateExtra(text);
		if (_1 != ActorSign.ActorSign_Unknow)
		{
			m_propertyImage.sprite = AssetUtility.GetSprite(CommonUtility.GetPropertySignPath(_1));
		}
	}
}
