using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RelicBattleBattleDetailRewardUICtrl : UIControllerBase
{
	private CommonItemIconUIController m_itemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_itemDummy;

	[AutoBind("./Difficulty", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_difficulty;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_difficulty.SetToUIStateExtra("None", p2: true);
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(GameObjectInstanteUtil.Instantiate(asset, m_itemDummy));
		m_itemCtrl.RegisterDefaultItemClick();
	}

	public void UpdateView(ItemInfo p1)
	{
		m_numText.SetTextSafely(p1.Count);
		m_itemCtrl.SetItemInfo(p1, p2: false);
	}
}
