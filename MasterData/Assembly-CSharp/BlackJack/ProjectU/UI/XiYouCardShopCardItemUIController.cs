using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class XiYouCardShopCardItemUIController : UIControllerBase
{
	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectObj;

	[AutoBind("./Dummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_cardDummy;

	public SouShenCardSimpleItemUIController SimpleItemCtrl { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SimpleItemCtrl = SouShenCardSimpleItemUIController.CreateUIController(m_cardDummy);
	}

	public void UpdateView(int _1)
	{
		SimpleItemCtrl.UpdateItem(_1, _1: false, _1: true, XiYouRogueUIUtil.GetXiYouCardFinalCost(_1));
	}

	public void SetSelected(bool _1)
	{
		m_selectObj.SetActiveSafely(_1);
	}
}
