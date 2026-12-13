using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public class RewardToastUIManager : UIControllerBase
{
	public const string PrefabPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/RewardTipsPanel.prefab";

	public GameObjectPool<RewardToastLayout> m_pool;

	[AutoBind("./RewardTipsLayoutPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_layoutPrefab;

	public static RewardToastUIManager Create(Transform _1, string _1 = "")
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/RewardTipsPanel.prefab");
		if (resource == null)
		{
			Debug.LogError("Not find prefab! Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/RewardTipsPanel.prefab");
			return null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(resource, _1);
		if (!string.IsNullOrEmpty(_1))
		{
			gameObject.name = _1;
		}
		RewardToastUIManager rewardToastUIManager = GameObjectUtility.AddControllerToGameObject<RewardToastUIManager>(gameObject);
		rewardToastUIManager.Initlize(typeof(RewardToastUIManager).Name, _1: true);
		return rewardToastUIManager;
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitViews();
	}

	public void InitViews()
	{
		m_pool = new GameObjectPool<RewardToastLayout>();
		m_pool.Setup(m_layoutPrefab, gameObject);
		m_layoutPrefab.SetActiveSafely(_1: false);
	}

	public void ShowRewards(Vector3 _1, List<BagItem> _1, string _1 = null)
	{
		if (m_pool != null && !_1.IsNullOrEmpty())
		{
			List<IToastData> list = _1.ConvertAll((Converter<BagItem, IToastData>)((BagItem bagItem) => new RewardToastData(bagItem)));
			RewardToastLayout rewardToastLayout = AllocateToastLayout(_1);
			rewardToastLayout.SetWorldPosition(_1);
			rewardToastLayout.ShowToastViews(list);
		}
	}

	public void ShowRewards(Vector3 _1, List<ItemInfo> _1, string _1 = null)
	{
		if (m_pool != null && !_1.IsNullOrEmpty())
		{
			List<IToastData> list = _1.ConvertAll((Converter<ItemInfo, IToastData>)((ItemInfo itemInfo) => new RewardToastData(itemInfo)));
			RewardToastLayout rewardToastLayout = AllocateToastLayout(_1);
			rewardToastLayout.SetWorldPosition(_1);
			rewardToastLayout.ShowToastViews(list);
		}
	}

	public void ShowFatigue(Vector3 _1, int _1, M_FatigueType _1 = M_FatigueType.Fatigue, string _1 = null)
	{
		if (m_pool != null)
		{
			List<IToastData> list = new List<IToastData>
			{
				new FatigueToastData(_1, _1)
			};
			RewardToastLayout rewardToastLayout = AllocateToastLayout(_1);
			rewardToastLayout.SetWorldPosition(_1);
			rewardToastLayout.ShowToastViews(list);
		}
	}

	private RewardToastLayout AllocateToastLayout(string _1)
	{
		RewardToastLayout rewardToastLayout;
		if (string.IsNullOrEmpty(_1))
		{
			rewardToastLayout = m_pool.Allocate();
		}
		else
		{
			rewardToastLayout = m_pool.GetList().Find((RewardToastLayout rewardToastLayout2) => rewardToastLayout2.Id == _1);
			if (rewardToastLayout == null)
			{
				rewardToastLayout = m_pool.Allocate();
			}
			else if (!rewardToastLayout.gameObject.activeSelf)
			{
				rewardToastLayout.gameObject.SetActiveSafely(_1: true);
			}
		}
		rewardToastLayout.SetId(_1);
		return rewardToastLayout;
	}
}
