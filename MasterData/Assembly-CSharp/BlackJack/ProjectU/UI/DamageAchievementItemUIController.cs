using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class DamageAchievementItemUIController : UIControllerBase
{
	private CommonItemIconUIController m_rewardItemCtrl;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rewardItemRoot;

	[AutoBind("./LevelGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_levelGroup;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_achievementNumText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObject asset = AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		if (asset == null)
		{
			Debug.LogWarning("SixXuanXuDamageAchievementItemUIController icon asset is null.");
			return;
		}
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_rewardItemRoot.transform);
		m_rewardItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(gameObject);
	}

	public void UpdateView(IDamageAchievementItemData _1)
	{
		if (_1 == null)
		{
			gameObject.SetActiveSafely(_1: false);
			return;
		}
		gameObject.SetActiveSafely(_1: true);
		m_achievementNumText.SetTextSafely(_1.DamageText);
		UpdateLevelState(_1.LevelStateName);
		UpdateRewardItem(_1);
	}

	private void UpdateLevelState(string _1)
	{
		bool flag = !string.IsNullOrEmpty(_1);
		m_levelGroup.SetActiveSafely(flag);
		if (flag)
		{
			m_levelGroup.SetToUIStateExtra(_1);
		}
	}

	private void UpdateRewardItem(IDamageAchievementItemData _1)
	{
		if (m_rewardItemCtrl == null || _1.RewardItem == null)
		{
			if (m_rewardItemCtrl != null)
			{
				m_rewardItemCtrl.gameObject.SetActiveSafely(_1: false);
			}
			return;
		}
		m_rewardItemCtrl.gameObject.SetActiveSafely(_1: true);
		m_rewardItemCtrl.RegisterDefaultItemClick();
		m_rewardItemCtrl.SetItemInfo(_1.RewardItem, _1.ShowRewardCount);
		if (_1.IsComplete)
		{
			m_rewardItemCtrl.ShowCompleteState();
		}
	}
}
