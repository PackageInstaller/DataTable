using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SweepResultApproachController : UIControllerBase
{
	[AutoBind("./ProgressGroup/ProgressBar", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_fillImage;

	[AutoBind("./ProgressGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_valueText;

	[AutoBind("./ItemNameText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./EnoughImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_Enough;

	[AutoBind("./ItemIconDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemIconDummy;

	private CommonItemIconUIController m_itemCtrl;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject p = GameObjectUtility.CreateObject(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_itemIconDummy);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p);
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateView(ItemGetApproachData p1)
	{
		int num = p1.bagCount();
		m_nameText.text = UIUtility.GetItemName(p1.NeedItemId, p1.NeedItemType);
		string format = ((num >= p1.NeedCount) ? "<color=#00FF00FF>{0}</color><size=32>/{1}</size>" : "<color=#F29148FF>{0}</color><size=32>/{1}</size>");
		m_valueText.text = string.Format(format, num, p1.NeedCount);
		m_fillImage.fillAmount = (float)p1.bagCount() / ((float)p1.NeedCount * 1f);
		m_Enough.SetActiveSafely(p1.bagCount() >= p1.NeedCount);
		m_itemCtrl.SetItemInfo(p1.NeedItemType, p1.NeedItemId, string.Empty, p4: false);
	}
}
