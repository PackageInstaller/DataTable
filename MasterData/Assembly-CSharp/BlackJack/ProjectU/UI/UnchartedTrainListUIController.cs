using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnchartedTrainListUIController : UIControllerBase
{
	private class DynamicEntryItem
	{
		public ConfigDataUnchartedEntryInfo config;

		public UnchartedTrainItemUIController ctrl;

		public DynamicEntryItem(ConfigDataUnchartedEntryInfo p1)
		{
			config = p1;
		}
	}

	public Action<SecretsCopyType, List<int>> actionOnSecretsBtnClicked;

	public Action<int> actionOnActivityBtnClicked;

	public Action<int> actionOnPastActivityUnlock;

	public Action<GameFunctionType> actionOnOtherActivityBtnClicked;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private ScrollRect m_scrollRect;

	[AutoBind("./Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_contentRoot;

	private List<UnchartedTrainItemUIController> m_itemList = new List<UnchartedTrainItemUIController>();

	private List<UnchartedTrainItemUIController> m_playingCtrlList = new List<UnchartedTrainItemUIController>();

	private List<DynamicEntryItem> m_dynamicEntryList = new List<DynamicEntryItem>();

	private float m_showStartDelayTime = 0.5f;

	private float m_showInterval = 0.1f;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		InitDynamicEntryList();
	}

	private void InitDynamicEntryList()
	{
		Dictionary<int, ConfigDataUnchartedEntryInfo> allConfigDataUnchartedEntryInfo = ConfigDataLoader.Instance.GetAllConfigDataUnchartedEntryInfo();
		if (allConfigDataUnchartedEntryInfo == null || allConfigDataUnchartedEntryInfo.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<int, ConfigDataUnchartedEntryInfo> item in allConfigDataUnchartedEntryInfo)
		{
			if (item.Value != null && !string.IsNullOrEmpty(item.Value.PrefabPath))
			{
				m_dynamicEntryList.Add(new DynamicEntryItem(item.Value));
			}
		}
		if (m_dynamicEntryList.Count != 0)
		{
			m_dynamicEntryList.Sort(SortEntryInfo);
		}
	}

	private UnchartedTrainItemUIController InitItem(GameObject p1)
	{
		if (p1 == null)
		{
			return null;
		}
		UnchartedTrainItemConfig component = p1.GetComponent<UnchartedTrainItemConfig>();
		UnchartedActivityButtonConfig component2 = p1.GetComponent<UnchartedActivityButtonConfig>();
		UnchartedOtherActivityButtonConfig component3 = p1.GetComponent<UnchartedOtherActivityButtonConfig>();
		if (component != null)
		{
			if (component.copyType == SecretsCopyType.SecretsCopyType_CaveRaid)
			{
				return InitItem<CaveRaidTrainItemUIController>(p1);
			}
			if (component3 != null)
			{
				return InitItem<UnchartedTrainOtherActivityItemUIController>(p1);
			}
			if (component2 != null)
			{
				return InitItem<UnchartedTrainActivityItemUIController>(p1);
			}
			if (p1.GetComponent<UnchartedSpecialActivityButtonConfig>() != null)
			{
				return InitItem<UnchartedTrainSpecialActivityItemUIController>(p1);
			}
			return InitItem<UnchartedTrainItemUIController>(p1);
		}
		return null;
	}

	private T InitItem<T>(GameObject p1) where T : UnchartedTrainItemUIController
	{
		if (p1 != null)
		{
			T val = GameObjectUtility.AddControllerToGameObject<T>(p1);
			val.actionOnActivityBtnClicked = OnActivityBtnClicked;
			val.actionOnSecretsBtnClicked = OnSecretsBtnClicked;
			val.actionOnOtherActivityBtnClicked = OnOtherActivityBtnClicked;
			m_itemList.Add(val);
			UnchartedTrainActivityItemUIController unchartedTrainActivityItemUIController = val as UnchartedTrainActivityItemUIController;
			if (unchartedTrainActivityItemUIController != null)
			{
				unchartedTrainActivityItemUIController.actionOnPastActivityUnlock = OnPastActivityUnlock;
			}
			return val;
		}
		return null;
	}

	private void OnPastActivityUnlock(int p1)
	{
		if (actionOnPastActivityUnlock != null)
		{
			actionOnPastActivityUnlock(p1);
		}
	}

	private void OnActivityBtnClicked(int p1)
	{
		if (actionOnActivityBtnClicked != null)
		{
			actionOnActivityBtnClicked(p1);
		}
	}

	private void OnOtherActivityBtnClicked(GameFunctionType p1)
	{
		if (actionOnOtherActivityBtnClicked != null)
		{
			actionOnOtherActivityBtnClicked(p1);
		}
	}

	private void OnSecretsBtnClicked(SecretsCopyType p1, List<int> p2)
	{
		if (actionOnSecretsBtnClicked != null)
		{
			actionOnSecretsBtnClicked(p1, p2);
		}
	}

	public void UpdateView(SecretsTopType p1, bool p2)
	{
		UpdateDynamicView(p1, p2);
	}

	private void UpdateDynamicView(SecretsTopType p1, bool p2)
	{
		int num = 0;
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			DynamicEntryItem dynamicEntryItem = m_dynamicEntryList.get_Item(i);
			if (NeedShowEntry(dynamicEntryItem.config, p1))
			{
				UnchartedTrainItemUIController orCreateDynamicItemCtrl = GetOrCreateDynamicItemCtrl(dynamicEntryItem);
				if (!(orCreateDynamicItemCtrl == null))
				{
					orCreateDynamicItemCtrl.transform.SetSiblingIndex(num++);
					orCreateDynamicItemCtrl.UpdateView(GetSecretsInfo(dynamicEntryItem.config));
					orCreateDynamicItemCtrl.UpdateRedMark();
					orCreateDynamicItemCtrl.SetActiveSafely(p2: true);
					m_playingCtrlList.Add(orCreateDynamicItemCtrl);
				}
			}
			else if (dynamicEntryItem.ctrl != null)
			{
				dynamicEntryItem.ctrl.SetActiveSafely(p2: false);
			}
		}
		m_playingCtrlList.Sort(SortByIndex);
		for (int j = 0; j < m_playingCtrlList.Count; j++)
		{
			float num2 = m_showInterval * (float)j;
			if (p2)
			{
				num2 += m_showStartDelayTime;
			}
			m_playingCtrlList.get_Item(j).PlayShow(num2);
		}
		m_playingCtrlList.Clear();
		m_scrollRect.horizontalNormalizedPosition = 0f;
	}

	public bool CheckActive(SecretsTopType p1)
	{
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			ConfigDataUnchartedEntryInfo config = m_dynamicEntryList.get_Item(i).config;
			if (CheckEntryTopType(config, p1) && CheckEntryActive(config))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckRedMark(SecretsTopType p1)
	{
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			ConfigDataUnchartedEntryInfo config = m_dynamicEntryList.get_Item(i).config;
			if (NeedShowEntry(config, p1) && CheckEntryRedMark(config))
			{
				return true;
			}
		}
		return false;
	}

	private int SortByIndex(UnchartedTrainItemUIController p1, UnchartedTrainItemUIController p2)
	{
		return p1.transform.GetSiblingIndex().CompareTo(p2.transform.GetSiblingIndex());
	}

	private ConfigDataSecretsInfo GetSecretsInfo(ConfigDataUnchartedEntryInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		if (p1.SecretsId > 0)
		{
			ConfigDataSecretsInfo configDataSecretsInfo = ConfigDataLoader.Instance.GetConfigDataSecretsInfo(p1.SecretsId);
			if (configDataSecretsInfo != null)
			{
				return configDataSecretsInfo;
			}
		}
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo())
		{
			if (item.Value.CopyType == p1.CopyType)
			{
				return item.Value;
			}
		}
		return null;
	}

	private bool NeedShowEntry(ConfigDataUnchartedEntryInfo p1, SecretsTopType p2)
	{
		if (CheckEntryTopType(p1, p2))
		{
			return CheckEntryActive(p1);
		}
		return false;
	}

	private bool CheckEntryTopType(ConfigDataUnchartedEntryInfo p1, SecretsTopType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.EntryType != p2)
		{
			return false;
		}
		switch (p1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			return !OperateActivityUIUtil.IsPastActivity(GetActivityId(p1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Past:
		case SecretsTopType.SecretsTopType_Special:
			return p2 == p1.EntryType;
		default:
		{
			ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(p1);
			if (secretsInfo != null)
			{
				return p2 == secretsInfo.TopType;
			}
			return false;
		}
		}
	}

	private bool CheckEntryActive(ConfigDataUnchartedEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		switch (p1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			if (p1.GameFuncType == GameFunctionType.GameFunctionType_OldRegionBattle)
			{
				if (OldWorldClassicUtil.OldWorldClassicOpen)
				{
					return false;
				}
				return GameStaticVar.gamePlayer._0024Qzd().HasValue;
			}
			return UnchartedUIUtility.NeedShowUnchartedItemByActivity(GetActivityId(p1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Past:
			if (p1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				return GameStaticVar.gamePlayer._0024DVD(p1.GameFuncType);
			}
			return UnchartedUIUtility.NeedShowUnchartedItemByActivity(GetActivityId(p1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Special:
			return GameStaticVar.gamePlayer._0024DVD(p1.GameFuncType);
		default:
			return CheckSecretsEntryActive(p1);
		}
	}

	private bool CheckEntryRedMark(ConfigDataUnchartedEntryInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		switch (p1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			if (p1.ActivityButtonId > 0)
			{
				return CheckActivityEntryRedMark(p1, p2: false);
			}
			if (p1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				return UnchartedUIUtility.NeedShowRedMarkByGameFunction(p1.GameFuncType);
			}
			return false;
		case SecretsTopType.SecretsTopType_Past:
			if (p1.ActivityButtonId > 0)
			{
				return CheckActivityEntryRedMark(p1, p2: true);
			}
			return CheckSpecialEntryRedMark(p1);
		case SecretsTopType.SecretsTopType_Special:
			return CheckSpecialEntryRedMark(p1);
		default:
			return false;
		}
	}

	private bool CheckActivityEntryRedMark(ConfigDataUnchartedEntryInfo p1, bool p2)
	{
		int activityId = GetActivityId(p1.ActivityButtonId);
		if (activityId <= 0)
		{
			return false;
		}
		if (!UnchartedUIUtility.NeedShowRootRedMarkByActivity(ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId)?.ActivityType ?? OperationalActivityType.OperationalActivityType_None, activityId, p2))
		{
			return UnchartedUIUtility.IsNewPastActivity(activityId);
		}
		return true;
	}

	private bool CheckSpecialEntryRedMark(ConfigDataUnchartedEntryInfo p1)
	{
		ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(p1);
		if (secretsInfo == null)
		{
			return false;
		}
		if (secretsInfo.CopyType == SecretsCopyType.SecretsCopyType_SouShen)
		{
			return SouShenEntryUITask.HasRootRedPoint();
		}
		if (secretsInfo.CopyType == SecretsCopyType.SecretsCopyType_GDTribulation)
		{
			return GDTribulationMainUtil.UpdateRedPoint(secretsInfo.Params.GetValueSafely(0, 0));
		}
		return UnchartedUIUtility.NeedShowRedMarkOnSpecialTopType(secretsInfo.ID);
	}

	private bool CheckSecretsEntryActive(ConfigDataUnchartedEntryInfo p1)
	{
		ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(p1);
		if (secretsInfo == null)
		{
			return false;
		}
		switch (secretsInfo.CopyType)
		{
		case SecretsCopyType.SecretsCopyType_SpiritLight:
		case SecretsCopyType.SecretsCopyType_ArrestWarrant:
		case SecretsCopyType.SecretsCopyType_ExpInstance:
		case SecretsCopyType.SecretsCopyType_CaveRaid:
			return !OldWorldClassicUtil.OldWorldClassicOpen;
		case SecretsCopyType.SecretsCopyType_JiuRuTower:
			return false;
		default:
			if (UnchartedUIUtility.AdaptGameFunctionType(secretsInfo.CopyType) == GameFunctionType.GameFunctionType_AbysslChallenge)
			{
				return SoulAbyssUITask.IsSoulAbyssLevelsOpen(-1, p2: false);
			}
			return true;
		}
	}

	private bool CheckOtherActivityActive(GameFunctionType p1)
	{
		if (p1 == GameFunctionType.GameFunctionType_OldRegionBattle)
		{
			if (OldWorldClassicUtil.OldWorldClassicOpen)
			{
				return false;
			}
			return GameStaticVar.gamePlayer._0024Qzd().HasValue;
		}
		return false;
	}

	private int GetActivityId(int p1)
	{
		return ConfigDataLoader.Instance.GetConfigDataOperationalActivityButtonInfo(p1)?.ActivityId ?? 0;
	}

	private UnchartedTrainItemUIController GetOrCreateDynamicItemCtrl(DynamicEntryItem p1)
	{
		if (p1 == null || p1.config == null)
		{
			return null;
		}
		if (p1.ctrl != null)
		{
			return p1.ctrl;
		}
		GameObject gameObject = CreateDynamicEntryObject(p1.config);
		if (gameObject == null)
		{
			return null;
		}
		ApplyEntryConfig(gameObject, p1.config);
		p1.ctrl = InitItem(gameObject);
		return p1.ctrl;
	}

	private GameObject CreateDynamicEntryObject(ConfigDataUnchartedEntryInfo p1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1.PrefabPath);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_contentRoot.transform, p3: false);
			gameObject.name = asset.name;
			gameObject.SetActiveSafely(p2: true);
			return gameObject;
		}
		Debug.LogError("UnchartedTrainListUIController.CreateDynamicEntryObject failed, prefab path: " + p1.PrefabPath);
		return null;
	}

	private void ApplyEntryConfig(GameObject p1, ConfigDataUnchartedEntryInfo p2)
	{
		if (!(p1 == null) && p2 != null)
		{
			UnchartedTrainItemConfig component = p1.GetComponent<UnchartedTrainItemConfig>();
			if (component != null)
			{
				component.copyType = p2.CopyType;
				component.SecretsId = p2.SecretsId;
			}
			UnchartedActivityButtonConfig component2 = p1.GetComponent<UnchartedActivityButtonConfig>();
			if (component2 != null && p2.ActivityButtonId > 0)
			{
				component2.SetActivityButtonId(p2.ActivityButtonId);
			}
			UnchartedOtherActivityButtonConfig component3 = p1.GetComponent<UnchartedOtherActivityButtonConfig>();
			if (component3 != null && p2.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				component3.SetGameFuncType(p2.GameFuncType);
			}
			UnchartedSpecialActivityButtonConfig component4 = p1.GetComponent<UnchartedSpecialActivityButtonConfig>();
			if (component4 != null && p2.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				component4.SetGameFuncType(p2.GameFuncType);
			}
		}
	}

	private int SortEntryInfo(DynamicEntryItem p1, DynamicEntryItem p2)
	{
		int num = p1.config.SortOrder.CompareTo(p2.config.SortOrder);
		if (num != 0)
		{
			return num;
		}
		return p1.config.ID.CompareTo(p2.config.ID);
	}

	public void UpdateRewardCountText()
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			if (m_itemList.get_Item(i) != null)
			{
				m_itemList.get_Item(i).UpdateRewardCountText();
			}
		}
	}

	public void UpdateRedMark()
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			m_itemList.get_Item(i).UpdateRedMark();
		}
	}

	public void UpdateMultiDropMark()
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			m_itemList.get_Item(i).UpdateMultiDropMark();
		}
	}

	public void UpdateDaily()
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			m_itemList.get_Item(i).UpdateDaily();
		}
	}

	public void OnTick()
	{
		for (int i = 0; i < m_itemList.Count; i++)
		{
			m_itemList.get_Item(i).OnTick();
		}
	}
}
