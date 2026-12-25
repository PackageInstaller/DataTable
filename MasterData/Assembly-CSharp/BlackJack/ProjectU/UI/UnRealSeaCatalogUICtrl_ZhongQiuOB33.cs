using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaCatalogUICtrl_ZhongQiuOB33 : UIControllerBase
{
	private const string PoolName = "ItemGroupPool";

	public ConfigDataUnrealSeaInfo m_Cfg;

	public List<UnRealSeaItemContainer_ZhongQiuOB33> m_Items = new List<UnRealSeaItemContainer_ZhongQiuOB33>(10);

	public UnRealSeaUICtrl_ZhongQiuOB33 m_RootCtrl;

	public EasyObjectPool m_ItemPool;

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ScrollRect;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_Layout;

	[AutoBind("./ListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PrefabItem;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	public static void Log(string p1, bool p2 = false)
	{
		if (p2)
		{
			Debug.Log($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] <color=#FF3535>{p1}</color>");
		}
		else
		{
			Debug.Log($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {p1}");
		}
	}

	public static void LogWarning(string p1)
	{
		Debug.LogWarning($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {p1}");
	}

	public static void LogError(string p1)
	{
		Debug.LogError($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {p1}");
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_ItemPool == null)
		{
			m_ItemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_ItemPool == null)
			{
				m_ItemPool = gameObject.AddComponent<EasyObjectPool>();
				m_ItemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 12,
						poolName = "ItemGroupPool",
						prefab = m_PrefabItem
					}
				};
			}
		}
		if (m_ItemPool != null)
		{
			m_ItemPool.CreatePools();
			m_PrefabItem.transform.SetParent(m_ItemPool.transform);
			m_PrefabItem.SetActiveSafely(p2: false);
		}
		GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_ZhongQiuOB33>(m_PrefabItem);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void SetRootControl(UnRealSeaUICtrl_ZhongQiuOB33 p1)
	{
		m_RootCtrl = p1;
	}

	public void ClearItem()
	{
		if (m_ItemPool != null)
		{
			for (int i = 0; i < m_Items.Count; i++)
			{
				m_ItemPool.ReturnObjectToPool(m_Items.get_Item(i).gameObject);
			}
		}
		m_Items.Clear();
		m_Cfg = null;
	}

	public UnRealSeaItemContainer_ZhongQiuOB33 CreateItem()
	{
		GameObject objectFromPool = m_ItemPool.GetObjectFromPool("ItemGroupPool");
		objectFromPool.transform.SetParent(m_Layout.transform);
		objectFromPool.transform.localPosition = Vector3.zero;
		objectFromPool.transform.localScale = Vector3.one;
		UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB = objectFromPool.GetComponent<UnRealSeaItemContainer_ZhongQiuOB33>();
		if (!unRealSeaItemContainer_ZhongQiuOB)
		{
			unRealSeaItemContainer_ZhongQiuOB = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_ZhongQiuOB33>(objectFromPool);
		}
		unRealSeaItemContainer_ZhongQiuOB.SetRootControl(m_RootCtrl);
		unRealSeaItemContainer_ZhongQiuOB.SetBookCoverOnSelectEvent(OnSelectItem);
		m_Items.Add(unRealSeaItemContainer_ZhongQiuOB);
		return unRealSeaItemContainer_ZhongQiuOB;
	}

	public int FindLatestUnlockUnrealSeaCfg(List<ConfigDataUnrealSeaInfo> p1, int p2)
	{
		int result = -1;
		if (p1.IsNullOrEmpty())
		{
			return result;
		}
		foreach (ConfigDataUnrealSeaInfo item in p1)
		{
			if (PlayerContext.GamePlayer._0024Rae(p2, item.ID, out var _))
			{
				result = item.ID;
				continue;
			}
			break;
		}
		return result;
	}

	public void Show(int p1 = 0)
	{
		ClearItem();
		ConfigDataUnrealSeaSetting settingCfg = m_RootCtrl.m_belongTask.m_SettingCfg;
		List<ConfigDataUnrealSeaInfo> unrealSeaConfigs = MidAutumnActivityUtils.GetUnrealSeaConfigs(settingCfg);
		int activityID = settingCfg.ActivityID;
		Log($"Show: {settingCfg.ID}, {activityID}, {p1}");
		int num = FindLatestUnlockUnrealSeaCfg(unrealSeaConfigs, activityID);
		float num2 = 0f;
		float num3 = 0f;
		UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB = null;
		for (int i = 0; i < unrealSeaConfigs.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = unrealSeaConfigs.get_Item(i);
			int iD = configDataUnrealSeaInfo.ID;
			UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB2 = CreateItem();
			bool flag = iD != p1;
			bool flag2 = PlayerContext.GamePlayer._0024Rae(activityID, iD, out var _);
			bool p3 = false;
			bool flag3 = true;
			if (configDataUnrealSeaInfo.DialogSectionId > 0)
			{
				flag3 = PlayerContext.GamePlayer._0024Qae(iD);
				p3 = flag3;
			}
			else
			{
				int battleSectionId = configDataUnrealSeaInfo.BattleSectionId;
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(battleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next) : null))
					{
						ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
						if (configDataBattleSceneInfo == null)
						{
							break;
						}
						bool flag4 = PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
						bool flag5 = configDataBattleSceneInfo.BattleAchievementIds.Count == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						bool flag6 = configDataBattleSceneInfo.BattleAchievementIds.Count > 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						if (num4 == 0)
						{
							if (flag5)
							{
								flag3 &= flag4;
							}
							else
							{
								num4++;
							}
						}
						if (num4 == 1)
						{
							if (!flag6)
							{
								break;
							}
							flag3 &= flag4;
							num5 += configDataBattleSceneInfo.BattleAchievementIds.Count;
							if (flag4)
							{
								int[] array = PlayerContext.GamePlayer._0024tae(configDataUnrealSeaLevelInfo.ID).ToArray();
								num6 += array.Length;
							}
						}
					}
					p3 = flag3 && num6 >= num5;
				}
			}
			if (num == iD)
			{
				if (flag3)
				{
					num = -1;
				}
			}
			else if (flag2 && num < 0)
			{
				num = iD;
			}
			bool p4 = num == iD;
			unRealSeaItemContainer_ZhongQiuOB2.ShowBookCover(configDataUnrealSeaInfo, i, !flag2, p3, flag3, p4);
			if (!flag)
			{
				unRealSeaItemContainer_ZhongQiuOB2.ShowDetail(configDataUnrealSeaInfo, settingCfg);
				unRealSeaItemContainer_ZhongQiuOB = unRealSeaItemContainer_ZhongQiuOB2;
				m_Cfg = configDataUnrealSeaInfo;
				num2 = num3;
				num3 += unRealSeaItemContainer_ZhongQiuOB2.m_ExpandWidth;
			}
			else
			{
				unRealSeaItemContainer_ZhongQiuOB2.SetExpand(p1: false);
				num3 += unRealSeaItemContainer_ZhongQiuOB2.m_CollapseWidth;
			}
		}
		m_RootCtrl.m_detailAnimator.Rebind();
		if (unRealSeaItemContainer_ZhongQiuOB != null)
		{
			unRealSeaItemContainer_ZhongQiuOB.SetExpand(p1: true);
		}
		num3 -= (m_ScrollRect.transform as RectTransform).rect.width;
		float p5 = ((num2 == 0f || num3 == 0f) ? 0f : Mathf.Clamp01(num2 / num3));
		StartCoroutine(StartScrollFit(p5));
	}

	public void PlayFadeInAnim()
	{
		for (int i = 0; i < m_Items.Count; i++)
		{
			m_Items.get_Item(i).PlayFadeInAnim(0.1f * (float)i);
		}
	}

	public void Refresh()
	{
		Show((m_Cfg != null) ? m_Cfg.ID : 0);
	}

	public bool CheckWhenItemSelect(ConfigDataUnrealSeaInfo p1)
	{
		int activityID = m_RootCtrl.m_belongTask.m_SettingCfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024Rae(activityID, p1.ID, out var p2))
		{
			if (p2 == 7310 && p1.DaysSinceFuncOpen > 0)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(activityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					int days = (iLBOperationalActivityBase._0024Gke().AddDays(p1.DaysSinceFuncOpen).Date - currServerTime.Date).Days;
					if (days > 0)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
						return false;
					}
				}
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return false;
		}
		return true;
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo p1)
	{
		if (!CheckWhenItemSelect(p1))
		{
			return;
		}
		if (m_Cfg == p1)
		{
			m_Cfg = null;
		}
		else
		{
			m_Cfg = p1;
		}
		float num = 0f;
		float num2 = 0f;
		UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB = null;
		for (int i = 0; i < m_Items.Count; i++)
		{
			UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB2 = m_Items.get_Item(i);
			if (unRealSeaItemContainer_ZhongQiuOB2.m_BookCoverCtrl.UnrealSeaCfg == m_Cfg)
			{
				unRealSeaItemContainer_ZhongQiuOB2.ShowDetail(m_Cfg, m_RootCtrl.m_belongTask.m_SettingCfg);
				unRealSeaItemContainer_ZhongQiuOB = unRealSeaItemContainer_ZhongQiuOB2;
				num = num2;
				num2 += unRealSeaItemContainer_ZhongQiuOB2.m_ExpandWidth;
			}
			else
			{
				unRealSeaItemContainer_ZhongQiuOB2.SetExpand(p1: false);
				num2 += unRealSeaItemContainer_ZhongQiuOB2.m_CollapseWidth;
			}
		}
		num2 -= (m_ScrollRect.transform as RectTransform).rect.width;
		if (unRealSeaItemContainer_ZhongQiuOB != null)
		{
			unRealSeaItemContainer_ZhongQiuOB.SetExpand(p1: true);
			float p2 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
			StartCoroutine(StartScrollFit(p2));
		}
	}

	private IEnumerator StartScrollFit(float p1)
	{
		yield return null;
		DOTween.To(() => m_ScrollRect.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_ScrollRect.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, p1, 0.4f);
	}
}
