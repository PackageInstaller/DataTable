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
		GameObject p = GameObjectInstanteUtil.Instantiate(asset, m_rewardItemRoot.transform);
		m_rewardItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p);
	}

	public void UpdateView(IDamageAchievementItemData p1)
	{
		if (p1 == null)
		{
			gameObject.SetActiveSafely(p2: false);
			return;
		}
		gameObject.SetActiveSafely(p2: true);
		m_achievementNumText.SetTextSafely(p1.DamageText);
		UpdateLevelState(p1.LevelStateName);
		UpdateRewardItem(p1);
	}

	private void UpdateLevelState(string p1)
	{
		bool flag = !string.IsNullOrEmpty(p1);
		m_levelGroup.SetActiveSafely(flag);
		if (flag)
		{
			m_levelGroup.SetToUIStateExtra(p1);
		}
	}

	private void UpdateRewardItem(IDamageAchievementItemData p1)
	{
		if (m_rewardItemCtrl == null || p1.RewardItem == null)
		{
			if (m_rewardItemCtrl != null)
			{
				m_rewardItemCtrl.gameObject.SetActiveSafely(p2: false);
			}
			return;
		}
		m_rewardItemCtrl.gameObject.SetActiveSafely(p2: true);
		m_rewardItemCtrl.RegisterDefaultItemClick();
		m_rewardItemCtrl.SetItemInfo(p1.RewardItem, p1.ShowRewardCount);
		if (p1.IsComplete)
		{
			m_rewardItemCtrl.ShowCompleteState();
		}
	}
}
