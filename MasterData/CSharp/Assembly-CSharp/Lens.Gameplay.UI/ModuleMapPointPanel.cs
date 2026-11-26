using System;
using System.Collections.Generic;
using System.Text;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.UI.Page.Map.BigMap.Module.MapNodeInfo;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.Module;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

public class ModuleMapPointPanel : UIModule
{
	private sealed class MarkItemData
	{
		public int Id;

		public string Icon = string.Empty;

		public bool Mask;
	}

	private const string CELL_MARK_ITEM = "cellMarkItem";

	private const string COUNT = "count";

	private const string ON_CLICK_INPUT = "onClick_input";

	private const string ON_CLICK_CLOSE_PANEL = "onClick_closePanel";

	private const string INPUT = "input";

	private const string SURE_BTN = "sureBtn";

	private const string GROUP = "group";

	private const string TXT_LITTLE_WINDOW_TITLE = "txtLittleWindowTitle";

	private const string ONCLICK_BG_EMPTY = "onclick_bgEmpty";

	private const string NOTE = "note";

	private const string ON_CLICK_BATCH_DELETE = "onClick_batchDelete";

	private const string ON_VALUE_CHANGED_INPUT = "onValueChanged_input";

	private const string BOTTOM = "bottom";

	private LGridViewBinderModuleWrap<CellMarkItem> m_cellMarkItem;

	private LTextMeshProUGUIBinderWrap<string> m_count;

	private LTMPInputFieldBinderWrap<UnityAction<string>> m_onClickInput;

	private LButtonBinderWrap<UnityAction> m_onClickClosePanel;

	private LTMPInputFieldBinderWrap<string> m_input;

	private GameObjectBinderWrapBool m_sureBtn;

	private GameObjectBinderWrapBool m_group;

	private LTextMeshProUGUIBinderWrap<string> m_txtLittleWindowTitle;

	private LButtonBinderWrap<UnityAction> m_onclickBgEmpty;

	private LTextMeshProUGUIBinderWrap<string> m_note;

	private LButtonBinderWrap<UnityAction> m_onClickCreateAndTrace;

	private LButtonBinderWrap<UnityAction> m_onClickBatchDelete;

	private LTMPInputFieldBinderWrap<UnityAction<string>> m_onValueChangedInput;

	private UIBindingBinderWrap<CellMapCommonFrameBottom> m_bottom;

	private const string MARK_PANEL_TRANS = "markPanelTrans";

	private const string INPUT_BINDING = "inputBinding";

	private const string NAV_BINDING = "navBinding";

	private RectTransform m_markPanelTrans;

	private UIInputActionBinding m_inputBinding;

	private UINavigationBinding m_navBinding;

	private const int MapMarkLimitFallback = 100;

	private readonly List<MarkItemData> m_markItems = new List<MarkItemData>();

	private MapStore m_mapStore;

	private PageBigMap m_page;

	private LuaTable m_sceneStore;

	private MapPointItem m_info;

	private WorldConst.bigMapModule m_curModule = WorldConst.bigMapModule.freedom;

	private bool m_ignoreInputCallback;

	private bool m_isNew;

	private bool m_bDiffMap;

	private int m_mapId;

	private int m_markId;

	private int m_initMarkId;

	private uint m_curGuid;

	private Vector3 m_markPos;

	private Vector3 m_worldPos;

	private string m_notes = string.Empty;

	private string m_lastSyncedNotes = string.Empty;

	private LTMPInputField m_inputField;

	private bool m_isSubmittingMark;

	public override void BindComponent()
	{
		base.BindComponent();
		m_navBinding = bind.GetComponent<UINavigationBinding>("navBinding");
		m_inputBinding = bind.GetComponent<UIInputActionBinding>("inputBinding");
		m_markPanelTrans = bind.GetComponent<RectTransform>("markPanelTrans");
		m_cellMarkItem = new LGridViewBinderModuleWrap<CellMarkItem>("cellMarkItem", bind, this);
		m_count = new LTextMeshProUGUIBinderWrap<string>("count", bind);
		m_onClickInput = new LTMPInputFieldBinderWrap<UnityAction<string>>("onClick_input", bind);
		m_onClickClosePanel = new LButtonBinderWrap<UnityAction>("onClick_closePanel", bind);
		m_input = new LTMPInputFieldBinderWrap<string>("input", bind);
		m_sureBtn = new GameObjectBinderWrapBool("sureBtn", bind);
		m_group = new GameObjectBinderWrapBool("group", bind);
		m_txtLittleWindowTitle = new LTextMeshProUGUIBinderWrap<string>("txtLittleWindowTitle", bind);
		m_onclickBgEmpty = new LButtonBinderWrap<UnityAction>("onclick_bgEmpty", bind);
		m_note = new LTextMeshProUGUIBinderWrap<string>("note", bind);
		m_onClickBatchDelete = new LButtonBinderWrap<UnityAction>("onClick_batchDelete", bind);
		m_onValueChangedInput = new LTMPInputFieldBinderWrap<UnityAction<string>>("onValueChanged_input", bind);
		m_bottom = new UIBindingBinderWrap<CellMapCommonFrameBottom>("bottom", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellMarkItem.Dispose();
	}

	public override void Created()
	{
		m_mapStore = StoreManager.GetStore<MapStore>();
		m_page = parent as PageBigMap;
		m_sceneStore = LuaShitManager.GetTable("L_SceneStore");
		m_inputField = bind.Get<LTMPInputField>("input") ?? bind.Get<LTMPInputField>("onClick_input");
		if (m_inputField == null)
		{
			MJLog.LogError("[ModuleMapPointPanel] LTMPInputField bind failed, keys={0},{1}", "input", "onClick_input", ELogModule.Map);
		}
		else if (!m_inputField.interactable || m_inputField.readOnly)
		{
			MJLog.LogError("[ModuleMapPointPanel] input not editable, readOnly={0}, interactable={1}", m_inputField.readOnly, m_inputField.interactable, ELogModule.Map);
		}
		m_onClickInput.Add = OnClickInput;
		m_onValueChangedInput.Add = OnValueChangedInput;
		m_onClickClosePanel.Add = CloseMarkPanel;
		m_onclickBgEmpty.Add = CloseMarkPanel;
		m_onClickBatchDelete.Add = OnClickBatchDelete;
		m_cellMarkItem.SetOnAddAction(OnAddMarkItem);
		m_page?.AddOnGamepadEscHandler(HandleGamepadEsc);
	}

	public override void OnClose()
	{
		CloseCheckPoint();
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		base.OnClose();
	}

	public override void Destroy()
	{
		m_page?.DeleteOnGamepadEscHandler(HandleGamepadEsc);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		base.Destroy();
	}

	public void InitModule(int areaId, WorldConst.bigMapModule module)
	{
		m_mapId = areaId;
		m_curModule = module;
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Cancel(EMapStoreEvent.refreshTracing, OnRefreshTracing);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.setMapMark, OnSetMapMark);
		EventAdapter<EMapStoreEvent>.instance.Listen(EMapStoreEvent.refreshTracing, OnRefreshTracing);
	}

	public void RefreshModule(WorldConst.bigMapModule module)
	{
		m_curModule = module;
	}

	public void SetMark(Vector2 pos, Vector3 worldPos)
	{
		m_markPos = new Vector3(pos.x, pos.y, 0f);
		m_worldPos = worldPos;
		m_notes = TDWordsTable.GetValue("ui_signPiont");
	}

	public void SetMarkPanelPos(bool isNew, uint guid, int markId, bool bDiffMap)
	{
		m_curGuid = guid;
		m_markId = Mathf.Max(0, markId);
		m_initMarkId = m_markId;
		m_bDiffMap = bDiffMap;
		InitMarkPanel(isNew, guid);
		OnInitGamepad();
	}

	public void RevertChange()
	{
		if (!m_isNew && m_initMarkId > 0 && m_markId != m_initMarkId)
		{
			m_markId = m_initMarkId;
			RefreshChooseMark(m_initMarkId);
		}
	}

	private void InitMarkPanel(bool isNew, uint guid)
	{
		m_isSubmittingMark = false;
		SetCreateButtonsInteractable(interactable: true);
		string value = TDWordsTable.GetValue("ui_signPiont");
		if (isNew)
		{
			SetBottomType(isNew: true, bTraceBtnActive: false, bUnTraceBtnActive: false);
		}
		m_txtLittleWindowTitle.Value = (isNew ? TDWordsTable.GetValue("ui_moduleMapPointPanel_02") : TDWordsTable.GetValue("ui_moduleMapPointPanel_03"));
		m_isNew = isNew;
		m_info = null;
		m_lastSyncedNotes = string.Empty;
		if (!isNew && guid != 0)
		{
			MapPointItem markInfo = GetMarkInfo(guid);
			string text = markInfo?.notes ?? string.Empty;
			m_info = markInfo;
			m_lastSyncedNotes = text;
			m_notes = text;
			SetInputValue(text);
			m_note.Value = (string.IsNullOrEmpty(text) ? value : text);
			m_markPos = markInfo?.pos ?? Vector3.zero;
			if (markInfo != null)
			{
				m_worldPos = new Vector3(markInfo.posX, markInfo.posY, markInfo.posZ);
				m_markId = (int)markInfo.markId;
			}
			RefreshTracing();
		}
		else
		{
			m_notes = string.Empty;
			SetInputValue(string.Empty);
			m_note.Value = value;
			if (!isNew)
			{
				SetBottomType(isNew: false, bTraceBtnActive: false, bUnTraceBtnActive: false);
			}
		}
		RefreshCount();
		BuildMarkItemList();
	}

	private void SetBottomType(bool isNew, bool bTraceBtnActive, bool bUnTraceBtnActive)
	{
		if (isNew)
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Double,
				PrimaryText = LTextStaticTextHelper.Instance.GetStaticText("80F73AEF"),
				SecondaryText = LTextStaticTextHelper.Instance.GetStaticText("D9AC9228"),
				OnClickPrimary = OnClickCreateAndTrace,
				OnClickSecondary = OnClickSure
			});
		}
		else if (bTraceBtnActive)
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Double,
				PrimaryText = TDWordsTable.GetValue("ui_pageTemplateTip_02"),
				SecondaryText = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_04"),
				OnClickPrimary = OnClickDelete,
				OnClickSecondary = OnClickTrace
			});
		}
		else if (bUnTraceBtnActive)
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Double,
				PrimaryText = TDWordsTable.GetValue("ui_pageTemplateTip_02"),
				SecondaryText = TDWordsTable.GetValue("ui_moduleMapCollectionInfo_05"),
				OnClickPrimary = OnClickDelete,
				OnClickSecondary = OnClickUntrace
			});
		}
		else
		{
			m_bottom.Value.SetData(new MapCommonFrameBottomData
			{
				Layout = MapCommonFrameBottomLayout.Single,
				PrimaryText = TDWordsTable.GetValue("ui_pageTemplateTip_02"),
				SecondaryText = string.Empty,
				OnClickPrimary = OnClickDelete,
				OnClickSecondary = null
			});
		}
	}

	private void SetInputValue(string value)
	{
		m_ignoreInputCallback = true;
		m_input.Value = value ?? string.Empty;
		m_ignoreInputCallback = false;
	}

	private void RefreshCount()
	{
		int num = m_mapStore.GetMarkByMapId((uint)m_mapId)?.Count ?? 0;
		m_count.Value = $"({num}/{GetMapMarkLimit()})";
	}

	private void BuildMarkItemList()
	{
		m_markItems.Clear();
		foreach (KeyValuePair<int, TDMapNode> item in TDBaseTable<TDMapNodeTable, TDMapNode, int>.GetInstance())
		{
			TDMapNode value = item.Value;
			if (value.rowOffset != 0 && value.id != 99999)
			{
				bool mask = value.id == m_markId;
				m_markItems.Add(new MarkItemData
				{
					Id = value.id,
					Icon = GetMapNodeBigIcon(value),
					Mask = mask
				});
			}
		}
		m_markItems.Sort((MarkItemData a, MarkItemData b) => a.Id.CompareTo(b.Id));
		bool flag = false;
		for (int num = 0; num < m_markItems.Count; num++)
		{
			if (m_markItems.get_Item(num).Mask)
			{
				flag = true;
				break;
			}
		}
		if (!flag && m_markItems.Count > 0)
		{
			m_markId = m_markItems.get_Item(0).Id;
			m_markItems.get_Item(0).Mask = true;
		}
		m_cellMarkItem.Count = m_markItems.Count;
		if (m_markId > 0)
		{
			RefreshChooseMark(m_markId);
		}
	}

	private void RefreshChooseMark(int id)
	{
		if (id <= 0)
		{
			return;
		}
		m_markId = id;
		for (int i = 0; i < m_markItems.Count; i++)
		{
			bool mask = m_markItems.get_Item(i).Id == id;
			m_markItems.get_Item(i).Mask = mask;
			if (m_cellMarkItem.ModuleTable.TryGetCell(i, out var cell))
			{
				cell.Mask = mask;
			}
		}
		m_page?.RefreshMarkIconClient(id);
	}

	private void RefreshTracing()
	{
		if (m_isNew || m_curGuid == 0)
		{
			if (m_isNew)
			{
				SetBottomType(isNew: true, bTraceBtnActive: false, bUnTraceBtnActive: false);
			}
			else
			{
				SetBottomType(isNew: false, bTraceBtnActive: false, bUnTraceBtnActive: false);
			}
		}
		else
		{
			bool tracing = m_mapStore.GetTracing(m_curGuid);
			SetBottomType(isNew: false, !tracing, tracing);
		}
	}

	private void OnRefreshTracing(EMapStoreEvent id, VarList args)
	{
		RefreshTracing();
	}

	private void OnSetMapMark(EMapStoreEvent id, VarList args)
	{
		RefreshCount();
		if (m_isNew || m_curGuid == 0)
		{
			return;
		}
		MapPointItem markInfo = GetMarkInfo(m_curGuid);
		if (markInfo != null)
		{
			string text = markInfo.notes ?? string.Empty;
			if (!string.Equals(text, m_lastSyncedNotes, StringComparison.Ordinal))
			{
				m_info = markInfo;
				m_lastSyncedNotes = text;
				m_notes = text;
				SetInputValue(text);
				m_note.Value = (string.IsNullOrEmpty(text) ? TDWordsTable.GetValue("ui_signPiont") : text);
			}
		}
	}

	private void OnClickInput(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		if (!m_ignoreInputCallback)
		{
			m_notes = value;
		}
	}

	private void OnValueChangedInput(string value)
	{
		if (value == null)
		{
			value = string.Empty;
		}
		if (!m_ignoreInputCallback)
		{
			string text = LTextMeshProUtilty.UnicodeWhiteFilter(value);
			if (!string.Equals(text, value, StringComparison.Ordinal))
			{
				MJLog.LogError("[ModuleMapPointPanel] onValueChanged_input filtered invalid chars, raw={0}, filtered={1}", value, text, ELogModule.Map);
				m_notes = text;
				SetInputValue(text);
			}
		}
	}

	private void OnAddMarkItem(GameObject go, int index, bool isReload, CellMarkItem cell)
	{
		if (index >= 0 && index < m_markItems.Count && cell != null)
		{
			MarkItemData markItemData = m_markItems.get_Item(index);
			cell.Id = markItemData.Id;
			cell.IconPath = markItemData.Icon;
			cell.Mask = markItemData.Mask;
			cell.OnChooseCallback = OnChooseMark;
		}
	}

	private void OnChooseMark(CellMarkItem cell)
	{
		if (cell != null)
		{
			RefreshChooseMark(cell.Id);
		}
	}

	private void OnClickSure()
	{
		if (m_markId > 0 && TryBeginSubmitMark())
		{
			if (!RefreshPoint(m_curGuid, (uint)m_markId, m_markPos, (MapMarkInfo _) =>
			{
				m_initMarkId = m_markId;
				m_page?.ActiveDetailPanel(show: false);
				OnCloseGamepad();
			}, ResetSubmitMarkState))
			{
				ResetSubmitMarkState();
			}
			else
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mark_Drop");
			}
		}
	}

	private void OnClickCreateAndTrace()
	{
		if (m_markId > 0 && TryBeginSubmitMark())
		{
			if (!RefreshPoint(m_curGuid, (uint)m_markId, m_markPos, (MapMarkInfo rspData) =>
			{
				m_initMarkId = m_markId;
				JudgeTraceLogic(rspData);
				m_page?.ActiveDetailPanel(show: false);
				OnCloseGamepad();
			}, ResetSubmitMarkState))
			{
				ResetSubmitMarkState();
			}
			else
			{
				GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mark_Drop");
			}
		}
	}

	private void OnClickDelete()
	{
		if (m_curGuid == 0)
		{
			return;
		}
		m_mapStore.ReqWorldMapMarkDel(new uint[1] { m_curGuid }, m_mapId, (int errorCode, object _) =>
		{
			if (errorCode == 0)
			{
				m_curGuid = 0u;
				m_page?.ActiveDetailPanel(show: false);
				OnCloseGamepad();
				GameAudioManager.PlaySound("Play_SFX_System_UI_Map_Mark_Delete");
			}
		});
	}

	private void OnClickTrace()
	{
		JudgeTraceLogic();
	}

	private void OnClickUntrace()
	{
		if (m_curGuid != 0)
		{
			m_mapStore.ReqWorldMapMarkTraceDel(m_curGuid);
		}
	}

	private void OnClickBatchDelete()
	{
		OnCloseGamepad();
		m_page?.OpenBatchDelete(gameObject.transform.parent);
	}

	private void CloseMarkPanel()
	{
		if (m_isNew)
		{
			AzurWorld.MapMgr.SetEnableMark(enable: true);
			m_page?.ClosePointPanel();
			m_page?.ActiveDetailPanel(show: false);
			OnCloseGamepad();
		}
		else if (m_curGuid != 0)
		{
			RefreshPoint(m_curGuid, (uint)Mathf.Max(m_markId, 0), m_markPos, (MapMarkInfo _) =>
			{
				m_initMarkId = m_markId;
				AzurWorld.MapMgr.SetEnableMark(enable: true);
				m_page?.ActiveDetailPanel(show: false);
				OnCloseGamepad();
			});
		}
	}

	private void CloseCheckPoint()
	{
		if (m_curGuid != 0 && !m_isNew && m_markId > 0 && m_markId != m_initMarkId)
		{
			RefreshPoint(m_curGuid, (uint)m_markId, m_markPos);
		}
	}

	private void JudgeTraceLogic(MapMarkInfo rspData = null)
	{
		if (rspData != null)
		{
			m_mapId = (int)rspData.mapId;
			m_curGuid = rspData.guid;
		}
		int sceneId = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapId).sceneId;
		MapPointItem markInfo = GetMarkInfo(m_curGuid);
		MapNodeBase nearestNode = null;
		if (markInfo != null)
		{
			nearestNode = GetNearestTransferNode(targetPos: new Vector3(markInfo.posX, markInfo.posY, markInfo.posZ), sceneId: sceneId);
		}
		if (sceneId != AzurWorld.Instance.CurWorldId && nearestNode != null)
		{
			string value = TDWordsTable.GetValue("notice_moduleMapPointPanel_01");
			PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
			pageCommonTipParams.txtContent = value;
			pageCommonTipParams.confirmCallback = () =>
			{
				LuaTable sceneStore = m_sceneStore;
				if (sceneStore != null)
				{
					sceneStore.DoAction<uint, int, uint, Action>("transferToPoint", (uint)sceneId, nearestNode.id, LoginManager.lineId, () =>
					{
						UIManager.Close("pageBigMap");
					});
				}
			};
			GameUtil.ShowCommonTip(pageCommonTipParams);
		}
		if (m_curGuid != 0)
		{
			m_mapStore.ReqWorldMapMarkTracePointSet(m_curGuid);
		}
	}

	private static MapNodeBase GetNearestTransferNode(int sceneId, Vector3 targetPos)
	{
		List<MapNodeBase> list = new List<MapNodeBase>();
		AppendTransferCandidates(list, AzurWorld.MapMgr.GetAllTransferNode(sceneId, isBigMap: true), sceneId);
		if (list.Count == 0)
		{
			AppendTransferCandidates(list, AzurWorld.MapMgr.GetAllNpcNode(sceneId, isBigMap: true), sceneId);
		}
		if (list.Count > 0)
		{
			return GetNearestNode(list, targetPos);
		}
		return null;
	}

	private static void AppendTransferCandidates(List<MapNodeBase> candidates, IEnumerable<MapNodeBase> nodes, int sceneId)
	{
		if (candidates == null || nodes == null)
		{
			return;
		}
		foreach (MapNodeBase node in nodes)
		{
			if (node != null && node.type == 2 && node.isUnlock)
			{
				TDWorldBorthpos data = TDBaseTable<TDWorldBorthposTable, TDWorldBorthpos, int>.GetData(node.id);
				if (data.id != 0 && data.cityId == sceneId)
				{
					candidates.Add(node);
				}
			}
		}
	}

	private static MapNodeBase GetNearestNode(IEnumerable<MapNodeBase> nodes, Vector3 targetPos)
	{
		if (nodes == null)
		{
			return null;
		}
		MapNodeBase result = null;
		float num = float.MaxValue;
		foreach (MapNodeBase node in nodes)
		{
			if (node != null)
			{
				float num2 = Vector3.Distance(node.configPos, targetPos);
				if (num2 < num)
				{
					num = num2;
					result = node;
				}
			}
		}
		return result;
	}

	private static int GetMapMarkLimit()
	{
		TDGame data = TDGameTable.GetData("MAP_MARK_LIMIT");
		if (data.rowOffset != 0 && int.TryParse(data.value, out var result))
		{
			return result;
		}
		return 100;
	}

	private static string GetMapNodeBigIcon(TDMapNode tpl)
	{
		if (tpl.rowOffset == 0)
		{
			return string.Empty;
		}
		string text = ResolveMapNodePath(tpl.iconBig);
		if (!string.IsNullOrEmpty(text))
		{
			return text;
		}
		return ResolveMapNodePath(tpl.icon);
	}

	private static string ResolveMapNodePath(string[] icons)
	{
		if (icons == null || icons.Length == 0)
		{
			return string.Empty;
		}
		return ResolveResourcePath(icons[0]);
	}

	private static string ResolveResourcePath(string rawPath)
	{
		if (string.IsNullOrEmpty(rawPath))
		{
			return string.Empty;
		}
		return rawPath;
	}

	private static int GetTextWidth(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return 0;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(value);
		int num = 0;
		byte b;
		for (int i = 0; i < bytes.Length; i += GetUtf8ByteCount(b))
		{
			b = bytes[i];
			num += ((b < 198 || b >= 234) ? 1 : 2);
		}
		return num;
	}

	private static int GetUtf8ByteCount(byte current)
	{
		if (current < 128)
		{
			return 1;
		}
		if (current >= 192 && current < 224)
		{
			return 2;
		}
		if (current >= 224 && current < 240)
		{
			return 3;
		}
		if (current >= 240 && current < 248)
		{
			return 4;
		}
		return 1;
	}

	private bool TryBeginSubmitMark()
	{
		if (m_isSubmittingMark)
		{
			return false;
		}
		m_isSubmittingMark = true;
		SetCreateButtonsInteractable(interactable: false);
		AzurWorld.MapMgr.SetEnableMark(enable: false);
		return true;
	}

	private void ResetSubmitMarkState()
	{
		m_isSubmittingMark = false;
		SetCreateButtonsInteractable(interactable: true);
		AzurWorld.MapMgr.SetEnableMark(enable: true);
	}

	private void SetCreateButtonsInteractable(bool interactable)
	{
		m_bottom.Value?.SetButtonsInteractable(interactable);
	}

	private bool RefreshPoint(uint guid, uint markId, Vector3 pos, Action<MapMarkInfo> callback = null, Action onFailed = null)
	{
		if ((m_mapStore.GetMarkByMapId((uint)m_mapId)?.Count ?? 0) >= GetMapMarkLimit() && GetMarkInfo(guid) == null)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notce_map_mark"));
			return false;
		}
		if (GetTextWidth(m_notes ?? string.Empty) > 20)
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notce_map_1"));
			return false;
		}
		if (string.IsNullOrEmpty(m_notes))
		{
			m_notes = TDWordsTable.GetValue("ui_signPiont");
		}
		MapMarkInfo mapMarkInfo = ProtoFactory.Get<MapMarkInfo>();
		mapMarkInfo.mapId = (uint)TDWorldAreaTable.GetRootMainAreaId(m_mapId);
		mapMarkInfo.markId = markId;
		mapMarkInfo.guid = guid;
		mapMarkInfo.pos = $"{pos.x},{pos.y},0";
		mapMarkInfo.notes = m_notes;
		mapMarkInfo.posX = Mathf.RoundToInt(m_worldPos.x);
		mapMarkInfo.posZ = Mathf.RoundToInt(m_worldPos.z);
		mapMarkInfo.isSetPosY = false;
		TDWorldArea areaData = TDBaseTable<TDWorldAreaTable, TDWorldArea, int>.GetData(m_mapId);
		if (areaData != null)
		{
			float areaHeight = TDWorldAreaTable.GetAreaHeight(in areaData);
			if (NavMeshManager.VerticalSamplePositionNavmesh(new Vector3(m_worldPos.x, 0f, m_worldPos.z), areaHeight, out var hitPosition))
			{
				m_worldPos.y = hitPosition.y;
				if (areaData.sceneId == AzurWorld.Instance.CurWorldId)
				{
					mapMarkInfo.isSetPosY = true;
				}
			}
		}
		mapMarkInfo.posY = Mathf.RoundToInt(m_worldPos.y);
		m_mapStore.ReqWorldMapMarkAdd(mapMarkInfo, callback, onFailed);
		return true;
	}

	private MapPointItem GetMarkInfo(uint guid)
	{
		if (guid == 0)
		{
			return null;
		}
		Dictionary<uint, MapPointItem> markByMapId = m_mapStore.GetMarkByMapId((uint)m_mapId);
		if (markByMapId != null && markByMapId.TryGetValue(guid, out var value))
		{
			return value;
		}
		return null;
	}

	private void OnInitGamepad()
	{
		m_page?.SetIsMapPointPanelShown(isShown: true);
		if (!m_navBinding.navigationEnabled)
		{
			m_navBinding.navigationEnabled = true;
		}
		if (!m_inputBinding.inputEnabled)
		{
			m_inputBinding.inputEnabled = true;
		}
		InputManager.GetAction("UI/Submit")?.Disable();
	}

	private void OnCloseGamepad()
	{
		m_navBinding.DisableAllArea(shouldCleanCachedSelected: true);
		m_navBinding.navigationEnabled = false;
		m_inputBinding.inputEnabled = false;
		InputManager.GetAction("UI/Submit")?.Enable();
		m_page?.SetIsMapPointPanelShown(isShown: false);
	}

	private void HandleGamepadEsc()
	{
		if (m_page != null && m_page.isMapPointPanelShown && !m_page.isMapPointPanelDeleteShown)
		{
			CloseMarkPanel();
		}
	}
}
