using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Managers.I18NManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.HUD2;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.UI;
using Lens.Gameplay.UI;
using Runtime;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

[Serializable]
public class AzurUnitHUDComponent : AzurUnitComponent, IHUDContainer, IHUDVisibilityMixin, IHUDMixin, IHUDAttachmentMixin
{
	[Serializable]
	public sealed class InteractHUDControl : IClass, IHUDAttachmentControl
	{
		private const string kDefaultIconPath = "UI/Icon/BSHud/tex_world_icon_npc_shop.png";

		private string m_OverrideParam;

		private TDWorldHud m_Config;

		private LImage m_Icon;

		private TextMeshProUGUI m_Title;

		private HudDataHandler m_LegacyData;

		private HudSysView m_LegacyView;

		private KiBoDuelStore m_petDuelStore;

		private AzurUnitHUDComponent m_OwnerHUDComponent;

		private int m_KiboDuelGroupId;

		private bool m_IsKiboDuelGroupVisible = true;

		private bool m_IsListeningKiboDuelEvents;

		[SerializeField]
		[Readonly]
		private int m_ConfigId = -1;

		[SerializeField]
		[Readonly]
		private int m_OwnerInteractSid;

		[SerializeField]
		[Readonly]
		private int m_InteractConfigId;

		private bool m_IsPresentationVisible;

		private bool m_IsPresentationAvailable;

		public HUDAttachmentElement m_Element { get; set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		internal int ConfigId => m_ConfigId;

		internal int HudSlot => m_Config.slots;

		internal void SetRequest(int configId, int ownerInteractSid)
		{
			m_ConfigId = configId;
			m_OwnerInteractSid = ownerInteractSid;
			m_Config = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(m_ConfigId, showErrorTips: false);
		}

		public void OnAttach()
		{
			CacheReferences();
			m_petDuelStore = StoreManager.GetStore<KiBoDuelStore>();
		}

		internal void Configure(int _configId, WorldInteractPresentationSnapshot snapshot, AzurUnitHUDComponent ownerHUDComponent)
		{
			SetRequest(_configId, snapshot.InteractSid);
			m_OwnerHUDComponent = ownerHUDComponent;
			UpdateAttachment(snapshot);
			ApplyConfiguration();
		}

		internal void Configure(WorldInteractPresentationSnapshot snapshot, AzurUnitHUDComponent ownerHUDComponent)
		{
			m_OwnerHUDComponent = ownerHUDComponent;
			UpdateAttachment(snapshot);
			ApplyConfiguration();
		}

		private void ApplyConfiguration()
		{
			ConfigureKiboDuelGroupVisibility();
			I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
			if (!TryRefreshLegacyHUD())
			{
				switch ((WorldHudDefine.EWorldHudType)((m_Config != null) ? m_Config.hudType : 0))
				{
				case WorldHudDefine.EWorldHudType.BubbleIcon:
					RefreshBubbleIcon();
					return;
				case WorldHudDefine.EWorldHudType.Special:
					RefreshSpecial();
					return;
				}
				I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
				RefreshIcon();
				RefreshText();
			}
		}

		private void RefreshSpecial()
		{
			GameObject gameObject = m_Element?.m_Instance;
			if (!(gameObject == null))
			{
				string[] paths = SplitImagePath(m_Config);
				LImage lImage = gameObject.transform.Find("node/bg")?.GetComponent<LImage>();
				LImage lImage2 = gameObject.transform.Find("node/questionBtn")?.GetComponent<LImage>();
				string path = GetPath(paths, 0);
				if (lImage != null && !string.IsNullOrEmpty(path))
				{
					lImage.LoadSprite(path);
				}
				string path2 = GetPath(paths, 1);
				if (lImage2 != null && !string.IsNullOrEmpty(path2))
				{
					lImage2.LoadSprite(path2);
				}
			}
		}

		public void OnDetach()
		{
			I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
			SetKiboDuelEventListening(listening: false);
			m_ConfigId = -1;
			m_OwnerInteractSid = 0;
			m_InteractConfigId = 0;
			m_KiboDuelGroupId = 0;
			m_OverrideParam = null;
			m_OwnerHUDComponent = null;
			m_IsPresentationVisible = false;
			m_IsPresentationAvailable = false;
			m_IsKiboDuelGroupVisible = true;
			m_Config = default;
			m_Icon = null;
			m_Title = null;
			if (m_LegacyView != null)
			{
				ClassManager.Free(m_LegacyView);
				m_LegacyView = null;
			}
			if (m_LegacyData != null)
			{
				ClassManager.Free(m_LegacyData);
				m_LegacyData = null;
			}
		}

		public bool IsFor(int ownerInteractSid, int configId)
		{
			if (m_OwnerInteractSid == ownerInteractSid)
			{
				return m_ConfigId == configId;
			}
			return false;
		}

		public bool HasConfig(int configId)
		{
			return m_ConfigId == configId;
		}

		public bool IsOwnedByInteract(int ownerInteractSid)
		{
			return m_OwnerInteractSid == ownerInteractSid;
		}

		internal void UpdateAttachment(WorldInteractPresentationSnapshot snapshot)
		{
			m_OwnerInteractSid = snapshot.InteractSid;
			m_InteractConfigId = snapshot.InteractConfigId;
			m_OverrideParam = snapshot.OverrideParam;
			m_IsPresentationVisible = snapshot.IsVisible;
			m_IsPresentationAvailable = snapshot.IsAvailable;
			if (m_IsListeningKiboDuelEvents)
			{
				m_KiboDuelGroupId = ParseKiboDuelGroupId(m_OverrideParam);
				RefreshKiboDuelGroupVisibility();
			}
		}

		public bool IsVisible()
		{
			if (m_OwnerInteractSid <= 0 || m_InteractConfigId == 0)
			{
				return true;
			}
			if (m_IsPresentationVisible && m_IsPresentationAvailable && (m_LegacyData == null || m_LegacyData.IsActiveExceptAoi) && m_IsKiboDuelGroupVisible && (!ShouldHideWhenTaskTip(m_Config) || m_OwnerHUDComponent == null || !m_OwnerHUDComponent.HasTaskTip))
			{
				return WorldAdapter.CheckCanInteract(m_InteractConfigId);
			}
			return false;
		}

		private static bool ShouldHideWhenTaskTip(TDWorldHud config)
		{
			if (config == null)
			{
				return false;
			}
			WorldHudDefine.EWorldHudType hudType = (WorldHudDefine.EWorldHudType)config.hudType;
			return hudType == WorldHudDefine.EWorldHudType.KiboDuel || hudType == WorldHudDefine.EWorldHudType.KiboDuelGroup || hudType == WorldHudDefine.EWorldHudType.KiboDuelPvpCenter;
		}

		private void ConfigureKiboDuelGroupVisibility()
		{
			bool flag = m_Config != null && m_Config.hudType == 20041;
			m_KiboDuelGroupId = (flag ? ParseKiboDuelGroupId(m_OverrideParam) : 0);
			SetKiboDuelEventListening(flag);
			RefreshKiboDuelGroupVisibility();
		}

		private void RefreshKiboDuelGroupVisibility()
		{
			if (!m_IsListeningKiboDuelEvents)
			{
				m_IsKiboDuelGroupVisible = true;
				return;
			}
			if (m_petDuelStore == null)
			{
				m_petDuelStore = StoreManager.GetStore<KiBoDuelStore>();
			}
			m_IsKiboDuelGroupVisible = m_petDuelStore != null && m_petDuelStore.IsLevelGroupUnlock(m_KiboDuelGroupId);
		}

		private void SetKiboDuelEventListening(bool listening)
		{
			if (m_IsListeningKiboDuelEvents != listening)
			{
				if (listening)
				{
					EventAdapter<EKiboDuelStoreEvent>.instance.Listen(EKiboDuelStoreEvent.areaLevelChanged, OnKiboDuelStoreChanged);
					EventAdapter<EKiboDuelStoreEvent>.instance.Listen(EKiboDuelStoreEvent.refreshMapNodeState, OnKiboDuelStoreChanged);
				}
				else
				{
					EventAdapter<EKiboDuelStoreEvent>.instance.Cancel(EKiboDuelStoreEvent.areaLevelChanged, OnKiboDuelStoreChanged);
					EventAdapter<EKiboDuelStoreEvent>.instance.Cancel(EKiboDuelStoreEvent.refreshMapNodeState, OnKiboDuelStoreChanged);
				}
				m_IsListeningKiboDuelEvents = listening;
			}
		}

		private void OnKiboDuelStoreChanged(EKiboDuelStoreEvent _, VarList __)
		{
			RefreshKiboDuelGroupVisibility();
		}

		public void OnReset()
		{
			OnDetach();
		}

		private void CacheReferences()
		{
			GameObject gameObject = m_Element?.m_Instance;
			if (gameObject == null)
			{
				return;
			}
			HudFunctionTypeComponent componentInChildren = gameObject.GetComponentInChildren<HudFunctionTypeComponent>(includeInactive: true);
			if (componentInChildren != null)
			{
				m_Icon = componentInChildren.functionTypeImage;
				m_Title = componentInChildren.functionTitleText;
				return;
			}
			if ((object)m_Icon == null)
			{
				m_Icon = gameObject.GetComponentInChildren<LImage>(includeInactive: true);
			}
			if ((object)m_Title == null)
			{
				m_Title = gameObject.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
			}
		}

		private void RefreshIcon()
		{
			CacheReferences();
			if (!(m_Icon == null))
			{
				string text = "UI/Icon/BSHud/tex_world_icon_npc_shop.png";
				if (m_Config != null && !string.IsNullOrEmpty(m_Config.imagePath))
				{
					text = m_Config.imagePath.Split('|')[0];
				}
				if (!string.IsNullOrEmpty(text))
				{
					m_Icon.LoadSprite(text);
				}
			}
		}

		private void RefreshBubbleIcon()
		{
			GameObject gameObject = m_Element?.m_Instance;
			if (!(gameObject == null) && !(m_Config == null))
			{
				string[] paths = SplitImagePath(m_Config);
				LImage lImage = gameObject.transform.Find("Background")?.GetComponent<LImage>();
				LImage lImage2 = gameObject.transform.Find("Icon")?.GetComponent<LImage>();
				string path = GetPath(paths, 0);
				if (lImage != null && !string.IsNullOrEmpty(path))
				{
					lImage.LoadSprite(path, isAtlas: true, ELImageLoadType.ForceSync);
					lImage.SetNativeSize();
				}
				string path2 = GetPath(paths, 1);
				if (lImage2 != null && !string.IsNullOrEmpty(path2))
				{
					lImage2.LoadSprite(path2);
				}
				RectTransform rectTransform = gameObject.transform as RectTransform;
				if (rectTransform != null && lImage != null)
				{
					rectTransform.SetUISize(lImage.rectTransform.sizeDelta.x, lImage.rectTransform.sizeDelta.y);
				}
			}
		}

		private void RefreshText()
		{
			CacheReferences();
			if (!(m_Title == null) && m_Config != null)
			{
				m_Title.text = m_Config.text.value;
			}
		}

		private void OnLanguageChanged(EI18NEvent evt, object param)
		{
			RefreshText();
		}

		private bool TryRefreshLegacyHUD()
		{
			GameObject gameObject = m_Element?.m_Instance;
			if (gameObject == null)
			{
				return false;
			}
			WorldHudDefine.EWorldHudType eWorldHudType = ((m_Config != null) ? ((WorldHudDefine.EWorldHudType)m_Config.hudType) : WorldHudDefine.EWorldHudType.None);
			if (eWorldHudType != WorldHudDefine.EWorldHudType.BubbleIconRestoration && gameObject.GetComponentInChildren<HudSubBaseComponent>(includeInactive: true) == null)
			{
				return false;
			}
			gameObject.transform.localScale = Vector3.one;
			WorldHudDefine.IUserTokenData userTokenData = BuildLegacyToken(eWorldHudType, m_OverrideParam, m_Config);
			if (userTokenData == null && eWorldHudType != WorldHudDefine.EWorldHudType.FunctionType)
			{
				return false;
			}
			if (m_LegacyData == null)
			{
				m_LegacyData = ClassManager.Get<HudDataHandler>();
				m_LegacyData.Init(0, eWorldHudType, userTokenData);
				m_LegacyData.SetConfigId(m_ConfigId);
				m_LegacyView = ((eWorldHudType == WorldHudDefine.EWorldHudType.BubbleIconRestoration) ? ClassManager.Get<BubbleIconRestoration>() : ClassManager.Get<HudSysView>());
				m_LegacyView.Init(m_LegacyData);
				m_LegacyView.OnGameObjectLoadDone(gameObject);
				m_LegacyView.AfterGameObjectLoadDone();
			}
			else
			{
				m_LegacyData.SetUserToken(userTokenData);
				m_LegacyData.SetConfigId(m_ConfigId);
			}
			m_LegacyView.RefreshView();
			return true;
		}

		private static WorldHudDefine.IUserTokenData BuildLegacyToken(WorldHudDefine.EWorldHudType hudType, string overrideParam, TDWorldHud config)
		{
			return hudType switch
			{
				WorldHudDefine.EWorldHudType.BubbleIconRestoration => (WorldHudDefine.IUserTokenData)BuildBubbleIconRestorationToken(overrideParam, config), 
				WorldHudDefine.EWorldHudType.KiboDuel => BuildKiboDuelToken(overrideParam, config), 
				WorldHudDefine.EWorldHudType.KiboDuelGroup => BuildKiboDuelGroupToken(overrideParam, config), 
				WorldHudDefine.EWorldHudType.KiboDuelPvpCenter => BuildKiboDuelPvpCenterToken(config), 
				_ => null, 
			};
		}

		private static ExtendedBubbleIconToken BuildBubbleIconRestorationToken(string overrideParam, TDWorldHud config)
		{
			if (string.IsNullOrEmpty(overrideParam))
			{
				return null;
			}
			string[] array = overrideParam.Split(',');
			if (array.Length < 2 || !int.TryParse(array[1], out var result))
			{
				return null;
			}
			string[] paths = SplitImagePath(config);
			return new ExtendedBubbleIconToken
			{
				m_Guid = result,
				backgroundPath = GetPath(paths, 0),
				iconPath = GetPath(paths, 1),
				iconRestorationPath = GetPath(paths, 2)
			};
		}

		private static KiboDuelToken BuildKiboDuelToken(string overrideParam, TDWorldHud config)
		{
			string[] paths = SplitImagePath(config);
			return new KiboDuelToken
			{
				levelId = ParseKiboDuelLevelId(overrideParam),
				backgroundPath = GetPath(paths, 0),
				iconPath = GetPath(paths, 1)
			};
		}

		private static KiboDuelGroupToken BuildKiboDuelGroupToken(string overrideParam, TDWorldHud config)
		{
			string[] paths = SplitImagePath(config);
			return new KiboDuelGroupToken
			{
				groupId = ParseKiboDuelGroupId(overrideParam),
				iconPath = GetPath(paths, 0),
				backgroundPath = GetPath(paths, 1),
				iconPathStar = GetPath(paths, 2),
				backgroundPathStar = GetPath(paths, 3)
			};
		}

		private static KiboDuelPvpCenterToken BuildKiboDuelPvpCenterToken(TDWorldHud config)
		{
			string[] paths = SplitImagePath(config);
			return new KiboDuelPvpCenterToken
			{
				iconPath = GetPath(paths, 0)
			};
		}

		private static int ParseKiboDuelGroupId(string overrideParam)
		{
			if (string.IsNullOrEmpty(overrideParam))
			{
				return 0;
			}
			string[] array = overrideParam.Split('|');
			if (!int.TryParse((array.Length != 0) ? array[0] : null, out var result))
			{
				return 0;
			}
			return result;
		}

		private static int ParseKiboDuelLevelId(string overrideParam)
		{
			if (string.IsNullOrEmpty(overrideParam))
			{
				return 0;
			}
			string[] array = overrideParam.Split(',');
			if (array.Length > 1 && int.TryParse(array[1], out var result))
			{
				return result;
			}
			string[] array2 = overrideParam.Split('|');
			if (!int.TryParse((array2.Length != 0) ? array2[0] : null, out var result2))
			{
				return 0;
			}
			return result2;
		}

		private static string[] SplitImagePath(TDWorldHud config)
		{
			if (!(config == null) && !string.IsNullOrEmpty(config.imagePath))
			{
				return config.imagePath.Split('|');
			}
			return null;
		}

		private static string GetPath(string[] paths, int index)
		{
			if (paths == null || index < 0 || index >= paths.Length)
			{
				return null;
			}
			return paths[index];
		}
	}

	[Serializable]
	public sealed class HUD2NamePlateControl : IClass, IHUDAttachmentControl
	{
		private FormatLangString m_Text;

		private TextMeshProUGUI m_TextComponent;

		public HUDAttachmentElement m_Element { get; set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnAttach()
		{
			CacheReferences();
			I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
			I18NManager.RegisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
		}

		public void Configure(FormatLangString text)
		{
			if (m_Text != text)
			{
				FreeText();
				m_Text = text;
			}
			RefreshText();
		}

		public void OnDetach()
		{
			I18NManager.UnregisterI18NEvent(EI18NEvent.ChangeLanguage, OnLanguageChanged);
			FreeText();
			m_TextComponent = null;
		}

		public void OnReset()
		{
			OnDetach();
		}

		private void CacheReferences()
		{
			GameObject gameObject = m_Element?.m_Instance;
			if (!(gameObject == null) && (object)m_TextComponent == null)
			{
				m_TextComponent = gameObject.GetComponentInChildren<TextMeshProUGUI>(includeInactive: true);
			}
		}

		private void RefreshText()
		{
			CacheReferences();
			if (!(m_TextComponent == null))
			{
				m_TextComponent.text = m_Text?.Value;
				m_TextComponent.gameObject.SetActive(!string.IsNullOrEmpty(m_TextComponent.text));
			}
		}

		private void OnLanguageChanged(EI18NEvent evt, object param)
		{
			RefreshText();
		}

		private void FreeText()
		{
			if (m_Text != null)
			{
				FormatLangString.Free(m_Text);
				m_Text = null;
			}
		}
	}

	[Serializable]
	public sealed class HUD2TaskTipControl : IClass, IHUDAttachmentControl
	{
		private int m_TaskId;

		private LImage m_TaskTypeImage;

		public HUDAttachmentElement m_Element { get; set; }

		public uint objIndex { get; set; }

		public int version { get; set; }

		public void OnAttach()
		{
			m_TaskTypeImage = m_Element?.m_Instance?.GetComponentInChildren<LImage>(includeInactive: true);
		}

		public void Configure(int taskId, TDTaskType type, AzurUnit owner)
		{
			m_TaskId = taskId;
			bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(m_TaskId);
			bool optional = false;
			if (owner is WorldNpc { WorldInstance: WorldEntity worldInstance })
			{
				TaskNpcObject taskObjectByEntityId = AzurWorld.TaskMgr.GetTaskObjectByEntityId(worldInstance.data.entityId);
				List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(m_TaskId);
				for (int i = 0; i < taskTraceInfos.Count; i++)
				{
					if (taskTraceInfos.get_Item(i).TriggerData.targetId == taskObjectByEntityId.createNpcId)
					{
						optional = taskTraceInfos.get_Item(i).GetTaskInfoData().isUnneed;
						break;
					}
				}
			}
			string mapIcon = type.GetMapIcon(optional, isPending);
			if (m_TaskTypeImage != null && !string.IsNullOrEmpty(mapIcon))
			{
				m_TaskTypeImage.LoadSprite(mapIcon);
			}
		}

		public void OnDetach()
		{
			m_TaskId = 0;
			m_TaskTypeImage = null;
		}

		public void OnReset()
		{
			OnDetach();
		}
	}

	private new AzurUnit m_Target;

	[SerializeField]
	private HUDContainerRuntimeAdapter m_Adapter;

	private const int kNamePlateAttachmentOrder = 0;

	private const int kInteractAttachmentOrderBase = 1000;

	private const int kTaskTipAttachmentOrder = 2000;

	private const int kMessageAttachmentOrder = 3000;

	private int m_PendingUITraceHideReleaseFrame = -1;

	private const string kMessagePrefab = "Program/HUD2/hud_message.prefab";

	private const string kNamePlatePrefab = "Program/HUD2/hud_namePlate.prefab";

	private const string kTaskTipPrefab = "Program/HudMsg/pre_hudMsgRoot_taskTip.prefab";

	public Transform transform => m_Adapter.Transform;

	[field: SerializeField]
	public List<HUDAttachmentElement> m_Attachments { get; set; } = new List<HUDAttachmentElement>();

	[field: SerializeField]
	[field: Readonly]
	public CanvasGroup m_AttachmentRoot { get; set; }

	[field: SerializeField]
	[field: Readonly]
	public float m_Visibility { get; set; } = 1f;

	public uint m_ContainerId { get; set; }

	public HUDDispatchContext m_HUDContext { get; set; }

	[field: SerializeField]
	[field: Readonly]
	public List<WorldHudDefine.EHudHideReason> hideReasons { get; set; }

	public bool HasTaskTip
	{
		get
		{
			if (m_Attachments == null)
			{
				return false;
			}
			for (int i = 0; i < m_Attachments.Count; i++)
			{
				HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(i);
				if (hUDAttachmentElement != null && !hUDAttachmentElement.m_RecycleRequested && hUDAttachmentElement.m_Control is HUD2TaskTipControl)
				{
					return true;
				}
			}
			return false;
		}
	}

	internal bool ShowInteractHUDConfigs(WorldInteractPresentationSnapshot snapshot)
	{
		IReadOnlyList<int> readOnlyList = ResolveInteractHUDConfigs(snapshot.InteractConfigId);
		if (readOnlyList == null || readOnlyList.Count == 0)
		{
			return false;
		}
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			ShowInteractHUDConfig(readOnlyList.get_Item(i), snapshot);
		}
		return true;
	}

	private bool ShowInteractHUDConfig(int hudCfg, WorldInteractPresentationSnapshot snapshot)
	{
		if (!TryGetWorldHUDConfigInfo(hudCfg, out var _, out var prefabPath, out var hudSlot))
		{
			return false;
		}
		int ownerInteractSid = snapshot.InteractSid;
		Action<InteractHUDControl> onLoadedAction = (InteractHUDControl control) =>
		{
			control.Configure(hudCfg, snapshot, this);
		};
		this.GetOrAddAttachment(prefabPath, onLoadedAction, GetHUDAttachmentInsertIndex(hudSlot), (InteractHUDControl existing) => existing.IsFor(ownerInteractSid, hudCfg))?.SetRequest(hudCfg, ownerInteractSid);
		return true;
	}

	private int GetHUDAttachmentInsertIndex(int hudSlot)
	{
		return GetHUD2AttachmentInsertIndex(1000 + Mathf.Clamp(hudSlot, 0, 999));
	}

	internal void UpdateInteractHUDAttachment(WorldInteractPresentationSnapshot snapshot)
	{
		if (m_Attachments == null)
		{
			return;
		}
		for (int i = 0; i < m_Attachments.Count; i++)
		{
			if (m_Attachments.get_Item(i).m_Control is InteractHUDControl interactHUDControl && interactHUDControl.IsOwnedByInteract(snapshot.InteractSid))
			{
				ShowInteractHUDConfig(interactHUDControl.ConfigId, snapshot);
			}
		}
	}

	public bool TryGetInteractHUDVisible(int configId, out bool visible)
	{
		visible = false;
		if (configId <= 0 || m_Attachments == null)
		{
			return false;
		}
		bool result = false;
		for (int i = 0; i < m_Attachments.Count; i++)
		{
			HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(i);
			if (!hUDAttachmentElement.m_RecycleRequested && hUDAttachmentElement.m_Control is InteractHUDControl interactHUDControl && interactHUDControl.HasConfig(configId))
			{
				result = true;
				visible = hUDAttachmentElement.IsVisible();
				if (visible)
				{
					return true;
				}
			}
		}
		return result;
	}

	internal bool TryGetInteractHUDVisible(int ownerInteractSid, int configId, out bool visible)
	{
		visible = false;
		if (ownerInteractSid <= 0 || configId <= 0 || m_Attachments == null)
		{
			return false;
		}
		for (int i = 0; i < m_Attachments.Count; i++)
		{
			HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(i);
			if (!hUDAttachmentElement.m_RecycleRequested && hUDAttachmentElement.m_Control is InteractHUDControl interactHUDControl && interactHUDControl.IsFor(ownerInteractSid, configId))
			{
				visible = hUDAttachmentElement.IsVisible();
				return true;
			}
		}
		return false;
	}

	public void RemoveInteractHUDAttachments(int ownerInteractSid)
	{
		if (ownerInteractSid <= 0 || m_Attachments == null)
		{
			return;
		}
		for (int num = m_Attachments.Count - 1; num >= 0; num--)
		{
			if (m_Attachments.get_Item(num).m_Control is InteractHUDControl interactHUDControl && interactHUDControl.IsOwnedByInteract(ownerInteractSid))
			{
				interactHUDControl.RequestRecycle();
			}
		}
	}

	private static IReadOnlyList<int> ResolveInteractHUDConfigs(int interactConfigId)
	{
		if (interactConfigId == 0)
		{
			return null;
		}
		TDWorldInteract data = TDBaseTable<TDWorldInteractTable, TDWorldInteract, int>.GetData(interactConfigId, showErrorTips: false);
		if (!(data == null))
		{
			return data.relatedHuds;
		}
		return null;
	}

	private static bool TryGetWorldHUDConfigInfo(int hudCfg, out WorldHudDefine.EWorldHudType hudType, out string prefabPath, out int hudSlot)
	{
		hudType = WorldHudDefine.EWorldHudType.None;
		prefabPath = null;
		hudSlot = 0;
		TDWorldHud data = TDBaseTable<TDWorldHudTable, TDWorldHud, int>.GetData(hudCfg, showErrorTips: false);
		if (data == null)
		{
			return false;
		}
		hudType = (WorldHudDefine.EWorldHudType)data.hudType;
		prefabPath = data.resource;
		hudSlot = data.slots;
		if (!string.IsNullOrEmpty(prefabPath))
		{
			return true;
		}
		if (WorldHudDefine.ResourcePath.TryGetValue(hudType, out prefabPath) && !string.IsNullOrEmpty(prefabPath))
		{
			return true;
		}
		Debug.LogError(string.Format("[{0}] WorldHud config has no HUD2 prefab path. Hud:{1}, Type:{2}", "AzurUnitHUDComponent", hudCfg, hudType));
		return false;
	}

	protected override void OnCreate()
	{
		m_Target = base.m_Target;
		m_PendingUITraceHideReleaseFrame = -1;
		OnHUDTick(0f);
		this.Register();
	}

	public void OnHUDTick(float _deltaTime)
	{
		m_Adapter.Tick(m_Target);
	}

	protected override void OnDispose()
	{
		m_Target = null;
		m_Adapter.Clear();
		this.Unregister();
	}

	public Transform GetBone(string _bone)
	{
		return m_Adapter.GetBone(_bone);
	}

	public override string ToString()
	{
		return m_Target?.ToString() ?? "HUDComponent(disposed)";
	}

	public bool TryGetAnchorInfo(out HUDAnchorInfo anchorInfo)
	{
		return m_Adapter.TryGetAnchorInfo(out anchorInfo);
	}

	private int GetHUD2AttachmentInsertIndex(int order)
	{
		if (m_Attachments == null)
		{
			return 0;
		}
		for (int i = 0; i < m_Attachments.Count; i++)
		{
			HUDAttachmentElement hUDAttachmentElement = m_Attachments.get_Item(i);
			if (hUDAttachmentElement != null && !hUDAttachmentElement.m_RecycleRequested && GetHUD2AttachmentOrder(hUDAttachmentElement.m_Control) > order)
			{
				return i;
			}
		}
		return m_Attachments.Count;
	}

	private static int GetHUD2AttachmentOrder(IHUDAttachmentControl control)
	{
		if (!(control is HUD2NamePlateControl))
		{
			if (!(control is InteractHUDControl interactHUDControl))
			{
				if (!(control is HUD2TaskTipControl))
				{
					if (control is BubbleMsgControl)
					{
						return 3000;
					}
					return int.MaxValue;
				}
				return 2000;
			}
			return 1000 + Mathf.Clamp(interactHUDControl.HudSlot, 0, 999);
		}
		return 0;
	}

	[InspectorButton(false, "")]
	public void SetVisible(bool visible, WorldHudDefine.EHudHideReason reason)
	{
		if (reason == WorldHudDefine.EHudHideReason.EntityInvalid)
		{
			return;
		}
		if (hideReasons == null)
		{
			List<WorldHudDefine.EHudHideReason> list = (hideReasons = new List<WorldHudDefine.EHudHideReason>());
		}
		if (visible)
		{
			if (reason == WorldHudDefine.EHudHideReason.UITraceHide && hideReasons.Contains(reason))
			{
				if (m_PendingUITraceHideReleaseFrame < 0)
				{
					m_PendingUITraceHideReleaseFrame = Time.frameCount + 1;
				}
			}
			else
			{
				hideReasons.Remove(reason);
			}
			return;
		}
		if (reason == WorldHudDefine.EHudHideReason.UITraceHide)
		{
			m_PendingUITraceHideReleaseFrame = -1;
		}
		if (!hideReasons.Contains(reason))
		{
			hideReasons.Add(reason);
		}
	}

	public float EvaluateVisibility(float3 cameraPosition)
	{
		if (m_PendingUITraceHideReleaseFrame >= 0 && Time.frameCount >= m_PendingUITraceHideReleaseFrame)
		{
			hideReasons?.Remove(WorldHudDefine.EHudHideReason.UITraceHide);
			m_PendingUITraceHideReleaseFrame = -1;
		}
		List<WorldHudDefine.EHudHideReason> list = hideReasons;
		if (list != null && list.Count > 0)
		{
			return 0f;
		}
		return m_Adapter.EvaluateVisibility(cameraPosition);
	}

	[InspectorButton(false, "")]
	public bool PlayMessage(string message = "说话说话", float duration = 3f)
	{
		return PlayMessage(new HUD2MessageOptions(message, _forceReplace: true, -1, duration));
	}

	public bool PlayMessage(HUD2MessageOptions options)
	{
		if (string.IsNullOrEmpty(options.message))
		{
			Debug.LogError(string.Format("[{0}] PlayMessage skipped: message is empty. Container:{1}", "AzurUnitHUDComponent", this));
			return false;
		}
		if (!options.forceReplace && this.HasAttachment("Program/HUD2/hud_message.prefab"))
		{
			return true;
		}
		this.RecycleAttachment("Program/HUD2/hud_message.prefab");
		this.AddAttachment("Program/HUD2/hud_message.prefab", (BubbleMsgControl control) =>
		{
			control.Configure(options.message, options.backgroundPath, options.iconPath, options.duration);
		}, GetHUD2AttachmentInsertIndex(3000));
		return true;
	}

	public void StopMessage()
	{
		this.RecycleAttachment("Program/HUD2/hud_message.prefab");
	}

	public bool EnsureNamePlate()
	{
		AzurUnit target = m_Target;
		int num = ((target is WorldUnit worldUnit) ? worldUnit.SpawnerId : ((target is PlayableObject playableObject) ? playableObject.SpawnerID : 0));
		int key = num;
		TDWorldSpawner spawner = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(key, showErrorTips: false);
		if (spawner == null)
		{
			return false;
		}
		this.GetOrAddAttachment("Program/HUD2/hud_namePlate.prefab", (HUD2NamePlateControl control) =>
		{
			control.Configure(FormatLangString.Get(spawner.name));
		}, GetHUD2AttachmentInsertIndex(0));
		return true;
	}

	[InspectorButton(false, "")]
	public bool SetTaskTip(int taskId = 106001)
	{
		if (taskId <= 0)
		{
			ClearTaskTip();
			return false;
		}
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (data == null)
		{
			return false;
		}
		TDTaskType taskType = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
		if (taskType == null)
		{
			return false;
		}
		this.GetOrAddAttachment("Program/HudMsg/pre_hudMsgRoot_taskTip.prefab", (HUD2TaskTipControl control) =>
		{
			control.Configure(taskId, taskType, m_Target);
		}, GetHUD2AttachmentInsertIndex(2000));
		return true;
	}

	public void ClearTaskTip()
	{
		this.RecycleAttachment("Program/HudMsg/pre_hudMsgRoot_taskTip.prefab");
	}
}
