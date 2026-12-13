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

		public DynamicEntryItem(ConfigDataUnchartedEntryInfo _1)
		{
			config = _1;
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

	private UnchartedTrainItemUIController InitItem(GameObject _1)
	{
		if (_1 == null)
		{
			return null;
		}
		UnchartedTrainItemConfig component = _1.GetComponent<UnchartedTrainItemConfig>();
		UnchartedActivityButtonConfig component2 = _1.GetComponent<UnchartedActivityButtonConfig>();
		UnchartedOtherActivityButtonConfig component3 = _1.GetComponent<UnchartedOtherActivityButtonConfig>();
		if (component != null)
		{
			if (component.copyType == SecretsCopyType.SecretsCopyType_CaveRaid)
			{
				return InitItem<CaveRaidTrainItemUIController>(_1);
			}
			if (component3 != null)
			{
				return InitItem<UnchartedTrainOtherActivityItemUIController>(_1);
			}
			if (component2 != null)
			{
				return InitItem<UnchartedTrainActivityItemUIController>(_1);
			}
			if (_1.GetComponent<UnchartedSpecialActivityButtonConfig>() != null)
			{
				return InitItem<UnchartedTrainSpecialActivityItemUIController>(_1);
			}
			return InitItem<UnchartedTrainItemUIController>(_1);
		}
		return null;
	}

	private T InitItem<T>(GameObject _1) where T : UnchartedTrainItemUIController
	{
		if (_1 != null)
		{
			T val = GameObjectUtility.AddControllerToGameObject<T>(_1);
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

	private void OnPastActivityUnlock(int _1)
	{
		if (actionOnPastActivityUnlock != null)
		{
			actionOnPastActivityUnlock(_1);
		}
	}

	private void OnActivityBtnClicked(int _1)
	{
		if (actionOnActivityBtnClicked != null)
		{
			actionOnActivityBtnClicked(_1);
		}
	}

	private void OnOtherActivityBtnClicked(GameFunctionType _1)
	{
		if (actionOnOtherActivityBtnClicked != null)
		{
			actionOnOtherActivityBtnClicked(_1);
		}
	}

	private void OnSecretsBtnClicked(SecretsCopyType _1, List<int> _1)
	{
		if (actionOnSecretsBtnClicked != null)
		{
			actionOnSecretsBtnClicked(_1, _1);
		}
	}

	public void UpdateView(SecretsTopType _1, bool _1)
	{
		UpdateDynamicView(_1, _1);
	}

	private void UpdateDynamicView(SecretsTopType _1, bool _1)
	{
		int num = 0;
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			DynamicEntryItem dynamicEntryItem = m_dynamicEntryList.get_Item(i);
			if (NeedShowEntry(dynamicEntryItem.config, _1))
			{
				UnchartedTrainItemUIController orCreateDynamicItemCtrl = GetOrCreateDynamicItemCtrl(dynamicEntryItem);
				if (!(orCreateDynamicItemCtrl == null))
				{
					orCreateDynamicItemCtrl.transform.SetSiblingIndex(num++);
					orCreateDynamicItemCtrl.UpdateView(GetSecretsInfo(dynamicEntryItem.config));
					orCreateDynamicItemCtrl.UpdateRedMark();
					orCreateDynamicItemCtrl.SetActiveSafely(_1: true);
					m_playingCtrlList.Add(orCreateDynamicItemCtrl);
				}
			}
			else if (dynamicEntryItem.ctrl != null)
			{
				dynamicEntryItem.ctrl.SetActiveSafely(_1: false);
			}
		}
		m_playingCtrlList.Sort(SortByIndex);
		for (int j = 0; j < m_playingCtrlList.Count; j++)
		{
			float num2 = m_showInterval * (float)j;
			if (_1)
			{
				num2 += m_showStartDelayTime;
			}
			m_playingCtrlList.get_Item(j).PlayShow(num2);
		}
		m_playingCtrlList.Clear();
		m_scrollRect.horizontalNormalizedPosition = 0f;
	}

	public bool CheckActive(SecretsTopType _1)
	{
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			ConfigDataUnchartedEntryInfo config = m_dynamicEntryList.get_Item(i).config;
			if (CheckEntryTopType(config, _1) && CheckEntryActive(config))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckRedMark(SecretsTopType _1)
	{
		for (int i = 0; i < m_dynamicEntryList.Count; i++)
		{
			ConfigDataUnchartedEntryInfo config = m_dynamicEntryList.get_Item(i).config;
			if (NeedShowEntry(config, _1) && CheckEntryRedMark(config))
			{
				return true;
			}
		}
		return false;
	}

	private int SortByIndex(UnchartedTrainItemUIController _1, UnchartedTrainItemUIController _1)
	{
		return _1.transform.GetSiblingIndex().CompareTo(_1.transform.GetSiblingIndex());
	}

	private ConfigDataSecretsInfo GetSecretsInfo(ConfigDataUnchartedEntryInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		if (_1.SecretsId > 0)
		{
			ConfigDataSecretsInfo configDataSecretsInfo = ConfigDataLoader.Instance.GetConfigDataSecretsInfo(_1.SecretsId);
			if (configDataSecretsInfo != null)
			{
				return configDataSecretsInfo;
			}
		}
		foreach (KeyValuePair<int, ConfigDataSecretsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSecretsInfo())
		{
			if (item.Value.CopyType == _1.CopyType)
			{
				return item.Value;
			}
		}
		return null;
	}

	private bool NeedShowEntry(ConfigDataUnchartedEntryInfo _1, SecretsTopType _1)
	{
		if (CheckEntryTopType(_1, _1))
		{
			return CheckEntryActive(_1);
		}
		return false;
	}

	private bool CheckEntryTopType(ConfigDataUnchartedEntryInfo _1, SecretsTopType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.EntryType != _1)
		{
			return false;
		}
		switch (_1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			return !OperateActivityUIUtil.IsPastActivity(GetActivityId(_1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Past:
		case SecretsTopType.SecretsTopType_Special:
			return _1 == _1.EntryType;
		default:
		{
			ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(_1);
			if (secretsInfo != null)
			{
				return _1 == secretsInfo.TopType;
			}
			return false;
		}
		}
	}

	private bool CheckEntryActive(ConfigDataUnchartedEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (_1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			if (_1.GameFuncType == GameFunctionType.GameFunctionType_OldRegionBattle)
			{
				if (OldWorldClassicUtil.OldWorldClassicOpen)
				{
					return false;
				}
				return GameStaticVar.gamePlayer._0024ETd().HasValue;
			}
			return UnchartedUIUtility.NeedShowUnchartedItemByActivity(GetActivityId(_1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Past:
			if (_1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				return GameStaticVar.gamePlayer._0024LpD(_1.GameFuncType);
			}
			return UnchartedUIUtility.NeedShowUnchartedItemByActivity(GetActivityId(_1.ActivityButtonId));
		case SecretsTopType.SecretsTopType_Special:
			return GameStaticVar.gamePlayer._0024LpD(_1.GameFuncType);
		default:
			return CheckSecretsEntryActive(_1);
		}
	}

	private bool CheckEntryRedMark(ConfigDataUnchartedEntryInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		switch (_1.EntryType)
		{
		case SecretsTopType.SecretsTopType_DailyLimit:
			if (_1.ActivityButtonId > 0)
			{
				return CheckActivityEntryRedMark(_1, _1: false);
			}
			if (_1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				return UnchartedUIUtility.NeedShowRedMarkByGameFunction(_1.GameFuncType);
			}
			return false;
		case SecretsTopType.SecretsTopType_Past:
			if (_1.ActivityButtonId > 0)
			{
				return CheckActivityEntryRedMark(_1, _1: true);
			}
			return CheckSpecialEntryRedMark(_1);
		case SecretsTopType.SecretsTopType_Special:
			return CheckSpecialEntryRedMark(_1);
		default:
			return false;
		}
	}

	private bool CheckActivityEntryRedMark(ConfigDataUnchartedEntryInfo _1, bool _1)
	{
		int activityId = GetActivityId(_1.ActivityButtonId);
		if (activityId <= 0)
		{
			return false;
		}
		if (!UnchartedUIUtility.NeedShowRootRedMarkByActivity(ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(activityId)?.ActivityType ?? OperationalActivityType.OperationalActivityType_None, activityId, _1))
		{
			return UnchartedUIUtility.IsNewPastActivity(activityId);
		}
		return true;
	}

	private bool CheckSpecialEntryRedMark(ConfigDataUnchartedEntryInfo _1)
	{
		ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(_1);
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

	private bool CheckSecretsEntryActive(ConfigDataUnchartedEntryInfo _1)
	{
		ConfigDataSecretsInfo secretsInfo = GetSecretsInfo(_1);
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
				return SoulAbyssUITask.IsSoulAbyssLevelsOpen(-1, _1: false);
			}
			return true;
		}
	}

	private bool CheckOtherActivityActive(GameFunctionType _1)
	{
		if (_1 == GameFunctionType.GameFunctionType_OldRegionBattle)
		{
			if (OldWorldClassicUtil.OldWorldClassicOpen)
			{
				return false;
			}
			return GameStaticVar.gamePlayer._0024ETd().HasValue;
		}
		return false;
	}

	private int GetActivityId(int _1)
	{
		return ConfigDataLoader.Instance.GetConfigDataOperationalActivityButtonInfo(_1)?.ActivityId ?? 0;
	}

	private UnchartedTrainItemUIController GetOrCreateDynamicItemCtrl(DynamicEntryItem _1)
	{
		if (_1 == null || _1.config == null)
		{
			return null;
		}
		if (_1.ctrl != null)
		{
			return _1.ctrl;
		}
		GameObject gameObject = CreateDynamicEntryObject(_1.config);
		if (gameObject == null)
		{
			return null;
		}
		ApplyEntryConfig(gameObject, _1.config);
		_1.ctrl = InitItem(gameObject);
		return _1.ctrl;
	}

	private GameObject CreateDynamicEntryObject(ConfigDataUnchartedEntryInfo _1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(_1.PrefabPath);
		if (asset != null)
		{
			GameObject gameObject = GameObjectInstanteUtil.Instantiate(asset, m_contentRoot.transform, _1: false);
			gameObject.name = asset.name;
			gameObject.SetActiveSafely(_1: true);
			return gameObject;
		}
		Debug.LogError("UnchartedTrainListUIController.CreateDynamicEntryObject failed, prefab path: " + _1.PrefabPath);
		return null;
	}

	private void ApplyEntryConfig(GameObject _1, ConfigDataUnchartedEntryInfo _1)
	{
		if (!(_1 == null) && _1 != null)
		{
			UnchartedTrainItemConfig component = _1.GetComponent<UnchartedTrainItemConfig>();
			if (component != null)
			{
				component.copyType = _1.CopyType;
				component.SecretsId = _1.SecretsId;
			}
			UnchartedActivityButtonConfig component2 = _1.GetComponent<UnchartedActivityButtonConfig>();
			if (component2 != null && _1.ActivityButtonId > 0)
			{
				component2.SetActivityButtonId(_1.ActivityButtonId);
			}
			UnchartedOtherActivityButtonConfig component3 = _1.GetComponent<UnchartedOtherActivityButtonConfig>();
			if (component3 != null && _1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				component3.SetGameFuncType(_1.GameFuncType);
			}
			UnchartedSpecialActivityButtonConfig component4 = _1.GetComponent<UnchartedSpecialActivityButtonConfig>();
			if (component4 != null && _1.GameFuncType != GameFunctionType.GameFunctionType_None)
			{
				component4.SetGameFuncType(_1.GameFuncType);
			}
		}
	}

	private int SortEntryInfo(DynamicEntryItem _1, DynamicEntryItem _1)
	{
		int num = _1.config.SortOrder.CompareTo(_1.config.SortOrder);
		if (num != 0)
		{
			return num;
		}
		return _1.config.ID.CompareTo(_1.config.ID);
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
