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

	public static void Log(string _1, bool _1 = false)
	{
		if (_1)
		{
			Debug.Log($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] <color=#FF3535>{_1}</color>");
		}
		else
		{
			Debug.Log($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {_1}");
		}
	}

	public static void LogWarning(string _1)
	{
		Debug.LogWarning($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {_1}");
	}

	public static void LogError(string _1)
	{
		Debug.LogError($"[UnRealSeaCatalogUICtrl_ZhongQiuOB33] {_1}");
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
			m_PrefabItem.SetActiveSafely(_1: false);
		}
		GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_ZhongQiuOB33>(m_PrefabItem);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void SetRootControl(UnRealSeaUICtrl_ZhongQiuOB33 _1)
	{
		m_RootCtrl = _1;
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

	public int FindLatestUnlockUnrealSeaCfg(List<ConfigDataUnrealSeaInfo> _1, int _1)
	{
		int result = -1;
		if (_1.IsNullOrEmpty())
		{
			return result;
		}
		foreach (ConfigDataUnrealSeaInfo item in _1)
		{
			if (PlayerContext.GamePlayer._0024PzD(_1, item.ID, out var _))
			{
				result = item.ID;
				continue;
			}
			break;
		}
		return result;
	}

	public void Show(int _1 = 0)
	{
		ClearItem();
		ConfigDataUnrealSeaSetting settingCfg = m_RootCtrl.m_belongTask.m_SettingCfg;
		List<ConfigDataUnrealSeaInfo> unrealSeaConfigs = MidAutumnActivityUtils.GetUnrealSeaConfigs(settingCfg);
		int activityID = settingCfg.ActivityID;
		Log($"Show: {settingCfg.ID}, {activityID}, {_1}");
		int num = FindLatestUnlockUnrealSeaCfg(unrealSeaConfigs, activityID);
		float num2 = 0f;
		float num3 = 0f;
		UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB = null;
		for (int i = 0; i < unrealSeaConfigs.Count; i++)
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = unrealSeaConfigs.get_Item(i);
			int iD = configDataUnrealSeaInfo.ID;
			UnRealSeaItemContainer_ZhongQiuOB33 unRealSeaItemContainer_ZhongQiuOB2 = CreateItem();
			bool flag = iD != _1;
			bool flag2 = PlayerContext.GamePlayer._0024PzD(activityID, iD, out var _);
			bool flag3 = false;
			bool flag4 = true;
			if (configDataUnrealSeaInfo.DialogSectionId > 0)
			{
				flag4 = PlayerContext.GamePlayer._0024OzD(iD);
				flag3 = flag4;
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
						bool flag5 = PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID);
						bool flag6 = configDataBattleSceneInfo.BattleAchievementIds.Count == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						bool flag7 = configDataBattleSceneInfo.BattleAchievementIds.Count > 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						if (num4 == 0)
						{
							if (flag6)
							{
								flag4 &= flag5;
							}
							else
							{
								num4++;
							}
						}
						if (num4 == 1)
						{
							if (!flag7)
							{
								break;
							}
							flag4 &= flag5;
							num5 += configDataBattleSceneInfo.BattleAchievementIds.Count;
							if (flag5)
							{
								int[] array = PlayerContext.GamePlayer._0024rzD(configDataUnrealSeaLevelInfo.ID).ToArray();
								num6 += array.Length;
							}
						}
					}
					flag3 = flag4 && num6 >= num5;
				}
			}
			if (num == iD)
			{
				if (flag4)
				{
					num = -1;
				}
			}
			else if (flag2 && num < 0)
			{
				num = iD;
			}
			bool flag8 = num == iD;
			unRealSeaItemContainer_ZhongQiuOB2.ShowBookCover(configDataUnrealSeaInfo, i, !flag2, flag3, flag4, flag8);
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
				unRealSeaItemContainer_ZhongQiuOB2.SetExpand(_1: false);
				num3 += unRealSeaItemContainer_ZhongQiuOB2.m_CollapseWidth;
			}
		}
		m_RootCtrl.m_detailAnimator.Rebind();
		if (unRealSeaItemContainer_ZhongQiuOB != null)
		{
			unRealSeaItemContainer_ZhongQiuOB.SetExpand(_1: true);
		}
		num3 -= (m_ScrollRect.transform as RectTransform).rect.width;
		float num7 = ((num2 == 0f || num3 == 0f) ? 0f : Mathf.Clamp01(num2 / num3));
		StartCoroutine(StartScrollFit(num7));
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

	public bool CheckWhenItemSelect(ConfigDataUnrealSeaInfo _1)
	{
		int activityID = m_RootCtrl.m_belongTask.m_SettingCfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024PzD(activityID, _1.ID, out var _2))
		{
			if (_2 == 7310 && _1.DaysSinceFuncOpen > 0)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024VYD(activityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					int days = (iLBOperationalActivityBase._0024RIe().AddDays(_1.DaysSinceFuncOpen).Date - currServerTime.Date).Days;
					if (days > 0)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
						return false;
					}
				}
			}
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return false;
		}
		return true;
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo _1)
	{
		if (!CheckWhenItemSelect(_1))
		{
			return;
		}
		if (m_Cfg == _1)
		{
			m_Cfg = null;
		}
		else
		{
			m_Cfg = _1;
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
				unRealSeaItemContainer_ZhongQiuOB2.SetExpand(_1: false);
				num2 += unRealSeaItemContainer_ZhongQiuOB2.m_CollapseWidth;
			}
		}
		num2 -= (m_ScrollRect.transform as RectTransform).rect.width;
		if (unRealSeaItemContainer_ZhongQiuOB != null)
		{
			unRealSeaItemContainer_ZhongQiuOB.SetExpand(_1: true);
			float num3 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
			StartCoroutine(StartScrollFit(num3));
		}
	}

	private IEnumerator StartScrollFit(float _1)
	{
		yield return null;
		DOTween.To(() => m_ScrollRect.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_ScrollRect.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, _1, 0.4f);
	}
}
