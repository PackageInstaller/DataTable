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

	public static RewardToastUIManager Create(Transform p1, string p2 = "")
	{
		GameObject resource = Singleton<LoaderManager>.Instance.GetResource<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/RewardTipsPanel.prefab");
		if (resource == null)
		{
			Debug.LogError("Not find prefab! Assets/GameProject/RuntimeAssets/UI/UIPrefab/DoorWithoutTearPrefab_ABS/RewardTipsPanel.prefab");
			return null;
		}
		GameObject gameObject = GameObjectUtility.CreateObject(resource, p1);
		if (!string.IsNullOrEmpty(p2))
		{
			gameObject.name = p2;
		}
		RewardToastUIManager rewardToastUIManager = GameObjectUtility.AddControllerToGameObject<RewardToastUIManager>(gameObject);
		rewardToastUIManager.Initlize(typeof(RewardToastUIManager).Name, p2: true);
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
		m_layoutPrefab.SetActiveSafely(p2: false);
	}

	public void ShowRewards(Vector3 p1, List<BagItem> p2, string p3 = null)
	{
		if (m_pool != null && !p2.IsNullOrEmpty())
		{
			List<IToastData> p4 = p2.ConvertAll((Converter<BagItem, IToastData>)((BagItem p5) => new RewardToastData(p5)));
			RewardToastLayout rewardToastLayout = AllocateToastLayout(p3);
			rewardToastLayout.SetWorldPosition(p1);
			rewardToastLayout.ShowToastViews(p4);
		}
	}

	public void ShowRewards(Vector3 p1, List<ItemInfo> p2, string p3 = null)
	{
		if (m_pool != null && !p2.IsNullOrEmpty())
		{
			List<IToastData> p4 = p2.ConvertAll((Converter<ItemInfo, IToastData>)((ItemInfo p5) => new RewardToastData(p5)));
			RewardToastLayout rewardToastLayout = AllocateToastLayout(p3);
			rewardToastLayout.SetWorldPosition(p1);
			rewardToastLayout.ShowToastViews(p4);
		}
	}

	public void ShowFatigue(Vector3 p1, int p2, M_FatigueType p3 = M_FatigueType.Fatigue, string p4 = null)
	{
		if (m_pool != null)
		{
			List<IToastData> p5 = new List<IToastData>
			{
				new FatigueToastData(p2, p3)
			};
			RewardToastLayout rewardToastLayout = AllocateToastLayout(p4);
			rewardToastLayout.SetWorldPosition(p1);
			rewardToastLayout.ShowToastViews(p5);
		}
	}

	private RewardToastLayout AllocateToastLayout(string p1)
	{
		RewardToastLayout rewardToastLayout;
		if (string.IsNullOrEmpty(p1))
		{
			rewardToastLayout = m_pool.Allocate();
		}
		else
		{
			rewardToastLayout = m_pool.GetList().Find((RewardToastLayout rewardToastLayout2) => rewardToastLayout2.Id == p1);
			if (rewardToastLayout == null)
			{
				rewardToastLayout = m_pool.Allocate();
			}
			else if (!rewardToastLayout.gameObject.activeSelf)
			{
				rewardToastLayout.gameObject.SetActiveSafely(p2: true);
			}
		}
		rewardToastLayout.SetId(p1);
		return rewardToastLayout;
	}
}
