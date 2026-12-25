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

	public void UpdateFilterBubble(bool p1, int p2 = 0)
	{
		m_bubbleText.SetTextSafely(p2);
		m_bubbleGo.SetActiveSafely(p1);
	}
}
