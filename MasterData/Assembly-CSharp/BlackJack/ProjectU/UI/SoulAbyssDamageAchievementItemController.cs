using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssDamageAchievementItemController : UIControllerBase
{
	private CommonItemIconUIController m_rewardItemCtrl;

	private CommonUIStateController m_rewardState;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_rewardItemRoot;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_levelGroup;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_achievementNumText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_rewardItemRoot.transform);
		m_rewardItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
		m_rewardState = gameObject.GetComponent<CommonUIStateController>();
	}

	public void FillItem(List<BagItem> _1, bool _1, int _1, string _1, bool _1 = false)
	{
		m_rewardItemCtrl.RegisterDefaultItemClick();
		string formatDamageNum = SoulAbyssUtility.GetFormatDamageNum(_1);
		m_achievementNumText.SetTextSafely(formatDamageNum);
		m_levelGroup.SetToUIStateExtra(_1);
		if (_1.Count == 0 || _1.Count > 1)
		{
			Debug.LogWarning("rewardItems.Count is 0 or larger than 1!");
		}
		m_rewardItemCtrl.SetItemInfo(_1.get_Item(0), _1);
		m_rewardState.SetToUIStateExtra(_1 ? "Complete" : "Normal");
	}
}
