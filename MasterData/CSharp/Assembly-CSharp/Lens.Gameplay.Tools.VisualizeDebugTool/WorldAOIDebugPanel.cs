using System;
using System.Collections.Generic;
using BestHTTP.Extensions;
using Gameplay.Utility;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.Tools.VisualizeDebugTool;

public class WorldAOIDebugPanel : MonoBehaviour, IPanelProvider
{
	[Serializable]
	public class ParamItem
	{
		public string desc;

		public EAOICheckType checkType;

		[HideInInspector]
		public TextMeshProUGUI curCountLabel;

		[HideInInspector]
		public TextMeshProUGUI ignoreCountLabel;

		[HideInInspector]
		public LToggle toggleRemove;

		private string m_VisibleRangeKey;

		private string m_VisibleHeightKey;

		private string m_SpecialRangeKey;

		private string m_SpecialCountKey;

		private string m_IsOnKey;

		private int m_VisibleRange;

		private int m_VisibleHeight;

		private int m_SpecialRange;

		private int m_SpecialCount = 1;

		private bool m_IsOn;

		public int VisibleRange
		{
			get
			{
				return m_VisibleRange;
			}
			set
			{
				m_VisibleRange = value;
				PlayerPrefsUtility.SetInt(m_VisibleRangeKey, m_VisibleRange, forceNoEncrypt: true);
			}
		}

		public int VisibleHeight
		{
			get
			{
				return m_VisibleHeight;
			}
			set
			{
				m_VisibleHeight = value;
				PlayerPrefsUtility.SetInt(m_VisibleHeightKey, m_VisibleHeight, forceNoEncrypt: true);
			}
		}

		public int SpecialRange
		{
			get
			{
				return m_SpecialRange;
			}
			set
			{
				m_SpecialRange = value;
				PlayerPrefsUtility.SetInt(m_SpecialRangeKey, m_SpecialRange, forceNoEncrypt: true);
			}
		}

		public int SpecialCount
		{
			get
			{
				return m_SpecialCount;
			}
			set
			{
				m_SpecialCount = value;
				PlayerPrefsUtility.SetInt(m_SpecialCountKey, m_SpecialCount, forceNoEncrypt: true);
			}
		}

		public bool IsOn
		{
			get
			{
				return m_IsOn;
			}
			set
			{
				m_IsOn = value;
				PlayerPrefsUtility.SetInt(m_IsOnKey, m_IsOn ? 1 : 0, forceNoEncrypt: true);
			}
		}

		public void Init(string mainKey)
		{
			m_VisibleRangeKey = GetKeyName(mainKey, "_Range");
			m_VisibleHeightKey = GetKeyName(mainKey, "_Height");
			m_SpecialRangeKey = GetKeyName(mainKey, "_SpecialRange");
			m_SpecialCountKey = GetKeyName(mainKey, "_SpecialCount");
			m_IsOnKey = GetKeyName(mainKey, "_IsOn");
			if (ClearParamOnInit)
			{
				ClearPrefs();
			}
			ResetParam();
		}

		public void ClearParam()
		{
			ClearPrefs();
			ResetParam();
		}

		private void ClearPrefs()
		{
			PlayerPrefsUtility.DeleteKey(m_VisibleRangeKey);
			PlayerPrefsUtility.DeleteKey(m_VisibleHeightKey);
			PlayerPrefsUtility.DeleteKey(m_SpecialRangeKey);
			PlayerPrefsUtility.DeleteKey(m_SpecialCountKey);
			PlayerPrefsUtility.DeleteKey(m_IsOnKey);
		}

		private void ResetParam()
		{
			m_VisibleRange = PlayerPrefsUtility.GetInt(m_VisibleRangeKey, -1, forceNoEncrypt: true);
			m_VisibleHeight = PlayerPrefsUtility.GetInt(m_VisibleHeightKey, -1, forceNoEncrypt: true);
			m_SpecialRange = PlayerPrefsUtility.GetInt(m_SpecialRangeKey, -1, forceNoEncrypt: true);
			m_SpecialCount = PlayerPrefsUtility.GetInt(m_SpecialCountKey, 1, forceNoEncrypt: true);
			m_IsOn = PlayerPrefsUtility.GetInt(m_IsOnKey, 0, forceNoEncrypt: true) == 1;
		}

		private string GetKeyName(string mainKey, string suffix)
		{
			return mainKey + Enum.GetName(typeof(EAOICheckType), checkType) + suffix;
		}
	}

	public static WorldAOIDebugPanel instance;

	public static bool ClearParamOnInit = true;

	private static Dictionary<EAOICheckType, bool> s_CheckTypeDict = new Dictionary<EAOICheckType, bool>();

	private static bool? m_OpenSwitch;

	[SerializeField]
	private InputField m_AOIVisibleRange;

	[SerializeField]
	private InputField m_AOIHeight;

	[SerializeField]
	private InputField m_EnemyVisibleRange;

	[SerializeField]
	private Transform m_ParamItemTemplate;

	[SerializeField]
	private Transform m_MonsterRoot;

	[SerializeField]
	private Transform m_NpcRoot;

	[SerializeField]
	private Transform m_ItemRoot;

	[SerializeField]
	private LToggle m_ForceSyncToggle;

	[SerializeField]
	private TextMeshProUGUI m_MonsterCount;

	[SerializeField]
	private TextMeshProUGUI m_NpcCount;

	[SerializeField]
	private TextMeshProUGUI m_ItemCount;

	[SerializeField]
	private List<ParamItem> m_MonsterParamList = new List<ParamItem>();

	[SerializeField]
	private List<ParamItem> m_NpcParamList = new List<ParamItem>();

	[SerializeField]
	private List<ParamItem> m_ItemParamList = new List<ParamItem>();

	[SerializeField]
	private LToggle m_OpenDebugToggle;

	[SerializeField]
	private LButton m_ShowParamBtn;

	[SerializeField]
	private LButton m_BtnClearCache;

	[SerializeField]
	private LToggle m_RemoveMonsterToggle;

	[SerializeField]
	private LToggle m_RemoveNPCToggle;

	[SerializeField]
	private LToggle m_RemoveItemToggle;

	private bool m_Init;

	private DefAOIRangeGetter m_BackupDefRangeGetter;

	private static string[] m_PrefKeys = new string[1] { "WorldAOIDebugPanel_OpenSwitch" };

	public static bool OpenSwitch
	{
		get
		{
			_ = m_OpenSwitch.HasValue;
			return m_OpenSwitch == true;
		}
		internal set
		{
			m_OpenSwitch = value;
		}
	}

	private static void SaveData(string key, bool enable)
	{
		PlayerPrefsUtility.SetInt(key, enable ? 1 : 0, forceNoEncrypt: true);
	}

	private void Awake()
	{
		instance = this;
		InitParamItemListKey(m_MonsterParamList, "WorldAOIPanel_Param");
		InitParamItemListKey(m_NpcParamList, "WorldAOIPanel_Param");
		InitParamItemListKey(m_ItemParamList, "WorldAOIPanel_Param");
		ClearParamOnInit = false;
		m_BtnClearCache.onClick.RemoveAllListeners();
		m_BtnClearCache.onClick.AddListener(OnClickClearCache);
		m_OpenDebugToggle.SetIsOnWithoutNotify(value: false);
		m_OpenDebugToggle.onValueChanged.RemoveAllListeners();
		m_OpenDebugToggle.onValueChanged.AddListener(OnDebugSwitchChange);
		m_RemoveMonsterToggle.SetIsOnWithoutNotify(value: false);
		m_RemoveMonsterToggle.onValueChanged.RemoveAllListeners();
		m_RemoveMonsterToggle.onValueChanged.AddListener(OnRemoveMonsterChange);
		m_RemoveNPCToggle.SetIsOnWithoutNotify(value: false);
		m_RemoveNPCToggle.onValueChanged.RemoveAllListeners();
		m_RemoveNPCToggle.onValueChanged.AddListener(OnRemoveNPCChange);
		m_RemoveItemToggle.SetIsOnWithoutNotify(value: false);
		m_RemoveItemToggle.onValueChanged.RemoveAllListeners();
		m_RemoveItemToggle.onValueChanged.AddListener(OnRemoveItemChange);
		m_ShowParamBtn.onClick.RemoveAllListeners();
		m_ShowParamBtn.onClick.AddListener(OnShowDebugParam);
		m_ForceSyncToggle.SetIsOnWithoutNotify(value: false);
		m_ForceSyncToggle.onValueChanged.RemoveAllListeners();
		m_ForceSyncToggle.onValueChanged.AddListener(OnForceSyncToggle);
		ShowCurrentParam(!OpenSwitch);
		Init();
	}

	private void OnClickClearCache()
	{
		ClearItemListParam(m_MonsterParamList);
		ClearItemListParam(m_NpcParamList);
		ClearItemListParam(m_ItemParamList);
		ShowCurrentParam(showCurParam: true);
	}

	public static void UseDebugParam(bool use)
	{
		if (instance == null)
		{
			InitParamWithoutInstance();
		}
		else
		{
			instance.OnDebugSwitchChange(use);
		}
	}

	private static void InitParamWithoutInstance()
	{
		if (AzurWorld.AOI == null)
		{
			return;
		}
		foreach (KeyValuePair<EAOICheckType, bool> item in s_CheckTypeDict)
		{
			AzurWorld.AOI?.CondMgr?.SetCheckTypeDisable(item.Value, item.Key, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
		}
	}

	private void OnDebugSwitchChange(bool open)
	{
		OpenSwitch = open;
		if (AzurWorld.AOI != null)
		{
			if (open)
			{
				m_BackupDefRangeGetter = AzurWorld.AOI.DefRangeGetter;
				AzurWorld.AOI.DefRangeGetter = new DefAOIRangeGetter(m_BackupDefRangeGetter);
			}
			else if (m_BackupDefRangeGetter != null)
			{
				AzurWorld.AOI.DefRangeGetter = m_BackupDefRangeGetter;
			}
			AzurWorld.AOI.RangeGetter = null;
			InitParamValue(m_MonsterParamList);
			InitParamValue(m_NpcParamList);
			InitParamValue(m_ItemParamList);
			InitCurrentParamItemList(m_MonsterRoot, m_MonsterParamList);
			InitCurrentParamItemList(m_NpcRoot, m_NpcParamList);
			InitCurrentParamItemList(m_ItemRoot, m_ItemParamList);
			RefreshParamText();
		}
	}

	private void InitParamValue(List<ParamItem> paramList)
	{
		for (int i = 0; i < paramList.Count; i++)
		{
			ParamItem paramItem = paramList.get_Item(i);
			paramItem.VisibleRange = WorldAOIMgr.GetCreateRange(paramItem.checkType);
			paramItem.VisibleHeight = WorldAOIMgr.GetCreateHeight(paramItem.checkType);
		}
	}

	private void OnRemoveMonsterChange(bool open)
	{
		for (int i = 0; i < m_MonsterParamList.Count; i++)
		{
			ParamItem paramItem = m_MonsterParamList.get_Item(i);
			AzurWorld.AOI?.CondMgr?.SetCheckTypeDisable(open, paramItem.checkType, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			s_CheckTypeDict.set_Item(paramItem.checkType, open);
			paramItem.IsOn = open;
			paramItem.toggleRemove.isOn = open;
		}
	}

	private void OnRemoveNPCChange(bool open)
	{
		for (int i = 0; i < m_NpcParamList.Count; i++)
		{
			ParamItem paramItem = m_NpcParamList.get_Item(i);
			AzurWorld.AOI?.CondMgr?.SetCheckTypeDisable(open, paramItem.checkType, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			s_CheckTypeDict.set_Item(paramItem.checkType, open);
			paramItem.IsOn = open;
			paramItem.toggleRemove.isOn = open;
		}
	}

	private void OnRemoveItemChange(bool open)
	{
		for (int i = 0; i < m_ItemParamList.Count; i++)
		{
			ParamItem paramItem = m_ItemParamList.get_Item(i);
			AzurWorld.AOI?.CondMgr?.SetCheckTypeDisable(open, paramItem.checkType, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
			s_CheckTypeDict.set_Item(paramItem.checkType, open);
			paramItem.IsOn = open;
			paramItem.toggleRemove.isOn = open;
		}
	}

	private void OnShowDebugParam()
	{
		ShowCurrentParam(showCurParam: true);
	}

	private void ShowCurrentParam(bool showCurParam = false)
	{
		InitCurrentParamItemList(m_MonsterRoot, m_MonsterParamList, showCurParam);
		InitCurrentParamItemList(m_NpcRoot, m_NpcParamList, showCurParam);
		InitCurrentParamItemList(m_ItemRoot, m_ItemParamList, showCurParam);
		RefreshParamText();
	}

	private void OnForceSyncToggle(bool open)
	{
		if (open)
		{
			Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, int.MinValue);
		}
		else
		{
			Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, int.MinValue);
		}
	}

	public static void RefreshParamShow()
	{
		if (!(null == instance))
		{
			instance.RefreshParamText();
		}
	}

	private void RefreshParamText()
	{
		if (AzurWorld.AOI != null)
		{
			m_AOIVisibleRange.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetAOIVisibleRange().ToString());
			m_EnemyVisibleRange.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetEnemyVisibleRange().ToString());
			m_AOIHeight.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetQualityData().invisibleHeight.ToString());
		}
	}

	public void Init()
	{
		if (AzurWorld.AOI == null)
		{
			m_Init = false;
		}
		else if (!m_Init)
		{
			m_Init = true;
			m_ForceSyncToggle.isOn = OpenSwitch;
			m_OpenDebugToggle.isOn = OpenSwitch;
			m_AOIVisibleRange.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetAOIVisibleRange().ToString());
			m_AOIVisibleRange.onValueChanged.RemoveAllListeners();
			m_AOIVisibleRange.onValueChanged.AddListener(OnVisibleRangeChange);
			m_EnemyVisibleRange.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetEnemyVisibleRange().ToString());
			m_EnemyVisibleRange.onValueChanged.RemoveAllListeners();
			m_EnemyVisibleRange.onValueChanged.AddListener(OnEnemyVisibleRangeChange);
			m_AOIHeight.SetTextWithoutNotify(AzurWorld.AOI.RangeGetter.GetQualityData().invisibleHeight.ToString());
			m_AOIHeight.onValueChanged.RemoveAllListeners();
			m_AOIHeight.onValueChanged.AddListener(OnAOIHeightChange);
			if (!OpenSwitch)
			{
				ShowCurrentParam(showCurParam: true);
			}
		}
	}

	private void InitParamItemListKey(List<ParamItem> paramList, string key)
	{
		for (int i = 0; i < paramList.Count; i++)
		{
			paramList.get_Item(i).Init(key);
		}
	}

	private void ClearItemListParam(List<ParamItem> paramList)
	{
		for (int i = 0; i < paramList.Count; i++)
		{
			paramList.get_Item(i).ClearParam();
		}
	}

	private void InitCurrentParamItemList(Transform paramRoot, List<ParamItem> paramList, bool showCurParam = false)
	{
		if (null == paramRoot)
		{
			return;
		}
		while (paramRoot.childCount > 0)
		{
			Transform child = paramRoot.GetChild(0);
			child.SetParent(null);
			UnityEngine.Object.Destroy(child.gameObject);
		}
		for (int i = 0; i < paramList.Count; i++)
		{
			ParamItem param = paramList.get_Item(i);
			Transform transform = UnityEngine.Object.Instantiate(m_ParamItemTemplate, paramRoot);
			transform.gameObject.SetActive(value: true);
			TextMeshProUGUI component = transform.Find("name").GetComponent<TextMeshProUGUI>();
			component.text = param.desc;
			component.SetAllDirty();
			param.curCountLabel = transform.Find("curCount").GetComponent<TextMeshProUGUI>();
			InputField component2 = transform.Find("Input_range").GetComponent<InputField>();
			string text = (showCurParam ? WorldAOIMgr.GetCreateRange(param.checkType).ToString() : param.VisibleRange.ToString());
			component2.text = text;
			if (OpenSwitch)
			{
				SetSingleQualityData(param.checkType, param.VisibleRange, param.VisibleHeight);
			}
			component2.onValueChanged.RemoveAllListeners();
			component2.onValueChanged.AddListener((string value) =>
			{
				if (OpenSwitch)
				{
					param.VisibleRange = value.ToInt32();
					SetSingleQualityData(param.checkType, param.VisibleRange, param.VisibleHeight);
				}
			});
			InputField component3 = transform.Find("Input_height").GetComponent<InputField>();
			text = (showCurParam ? WorldAOIMgr.GetCreateHeight(param.checkType).ToString() : param.VisibleHeight.ToString());
			component3.text = text;
			if (OpenSwitch)
			{
				SetSingleQualityData(param.checkType, param.VisibleRange, param.VisibleHeight);
			}
			component3.onValueChanged.RemoveAllListeners();
			component3.onValueChanged.AddListener((string value) =>
			{
				if (OpenSwitch)
				{
					param.VisibleHeight = value.ToInt32();
					SetSingleQualityData(param.checkType, param.VisibleRange, param.VisibleHeight);
				}
			});
			param.ignoreCountLabel = transform.Find("ignoreCount").GetComponent<TextMeshProUGUI>();
			LToggle component4 = transform.Find("toggle_remove").GetComponent<LToggle>();
			param.toggleRemove = component4;
			component4.onValueChanged.RemoveAllListeners();
			bool? flag = AzurWorld.AOI?.CondMgr?.IsCheckTypeDisableAll(param.checkType);
			component4.onValueChanged.AddListener(OnRemoveToggleValueChange);
			bool disableFlag = (component4.isOn = (showCurParam ? (flag == true) : param.IsOn));
			OnRemoveToggleValueChange(disableFlag);
			void OnRemoveToggleValueChange(bool flag3)
			{
				AzurWorld.AOI?.CondMgr?.SetCheckTypeDisable(flag3, param.checkType, EAOIDisableType.DisableAll, EAOIDisableReason.GM);
				s_CheckTypeDict.set_Item(param.checkType, flag3);
				param.IsOn = flag3;
			}
		}
	}

	private void SetSingleQualityData(EAOICheckType checkType, int range, int height)
	{
		AzurWorld.AOI?.SetSingleQualityData(checkType, new SingleQualityData
		{
			range = range,
			height = height
		});
	}

	private void OnEnable()
	{
		ShowCurrentParam(!OpenSwitch);
		Init();
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void OnEnemyVisibleRangeChange(string arg0)
	{
		if (int.TryParse(arg0, out var result))
		{
			WorldAOIMgr.ChangeSpecialRange(result);
		}
	}

	private void OnAOIHeightChange(string arg0)
	{
		if (int.TryParse(arg0, out var result))
		{
			AzurWorld.AOI.SetDefVisibleHeight(result);
		}
	}

	private void Update()
	{
		Init();
		if (m_Init && AzurWorld.AOI != null && AzurWorld.AOI.CondMgr != null)
		{
			int curCreateCount = AzurWorld.AOI.CondMgr.GetCurCreateCount(EAOILogicType.Enemy);
			int curCreateCount2 = AzurWorld.AOI.CondMgr.GetCurCreateCount(EAOILogicType.Npc);
			int curCreateCount3 = AzurWorld.AOI.CondMgr.GetCurCreateCount(EAOILogicType.Item);
			m_MonsterCount.text = curCreateCount.ToString();
			m_NpcCount.text = curCreateCount2.ToString();
			m_ItemCount.text = curCreateCount3.ToString();
			UpdateIgnoreCount(m_MonsterParamList);
			UpdateIgnoreCount(m_NpcParamList);
			UpdateIgnoreCount(m_ItemParamList);
		}
	}

	private void UpdateIgnoreCount(List<ParamItem> paramList)
	{
		if (paramList == null)
		{
			return;
		}
		for (int i = 0; i < paramList.Count; i++)
		{
			ParamItem paramItem = paramList.get_Item(i);
			if (!(null == paramItem.curCountLabel) && !(null == paramItem.ignoreCountLabel))
			{
				paramItem.curCountLabel.text = WorldAOIMgr.GetCurCreateCount(paramItem.checkType).ToString();
				paramItem.ignoreCountLabel.text = WorldAOIMgr.GetIgnoreCount(paramItem.checkType).ToString();
			}
		}
	}

	private void OnVisibleRangeChange(string arg0)
	{
		if (int.TryParse(arg0, out var result))
		{
			AzurWorld.AOI.SetDefaultVisibleRange(result);
		}
	}

	public void SetTitle(string title)
	{
	}

	public void SetText(string msg)
	{
	}
}
