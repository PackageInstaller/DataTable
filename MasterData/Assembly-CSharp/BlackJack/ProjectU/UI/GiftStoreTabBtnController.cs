using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GiftStoreTabBtnController : UIControllerBase
{
	[AutoBind("./NumberGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_bubbleGo;

	[AutoBind("./NumberGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bubbleText;

	public StoreId SubStoreId { get; set; }

	public void UpdateFilterBubble(bool _1, int _1 = 0)
	{
		m_bubbleText.SetTextSafely(_1);
		m_bubbleGo.SetActiveSafely(_1);
	}
}
