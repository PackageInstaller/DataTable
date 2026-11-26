using System;
using System.Collections.Generic;
using System.Text;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Modules.AzurSystem;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Login;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageAnnouncement")]
public class PageAnnouncement : Page, ICheckable
{
	private sealed class RichTextRequest
	{
		public string url;

		public int pageVersion;

		public readonly List<Action<bool, string>> callbacks = new List<Action<bool, string>>();
	}

	private const string ANNOUNCEMENTMODULEBAR = "announcementModuleBar";

	private const string ANNOUNCEMENTMODULENAME = "announcementModuleName";

	private const string SCROLLANCHOREDPOSITION = "scrollAnchoredPosition";

	private const string GO_EMPTYSCROLL = "go_emptyScroll";

	private const string GO_TAB = "go_tab";

	private const string POS_MAIN = "pos_main";

	private const string YEAR_LABEL = "year_label";

	private const string YEAR_LABEL2 = "year_label2";

	private const string DAY_LABEL = "day_label";

	private const string GO_HAVEANNOUNCE = "go_haveAnnounce";

	private const string FULLSCREENBLUR = "fullScreenBlur";

	private const string PARTSCREENBLUR = "partScreenBlur";

	private const string PARTSCREENBLURRANGE = "partScreenBlurRange";

	private const string GO_YEAR_LABEL2 = "go_year_label2";

	private const string GO_SELECT = "go_select";

	private const string CLOSEBTN = "closeBtn";

	private const string ONCLOSEBTNBG = "onClick_bg";

	private LDynamicModule m_announcementModuleBar;

	private LDynamicModuleBinderWrap<string> m_announcementModuleName;

	private RectTransformBinderWrapVector2 m_scrollAnchoredPosition;

	private GameObjectBinderWrapBool m_goEmptyScroll;

	private GameObjectBinderWrapBool m_goTab;

	private RectTransformBinderWrapVector2 m_posMain;

	private LTextMeshProUGUIBinderWrap<string> m_yearLabel;

	private LTextMeshProUGUIBinderWrap<string> m_yearLabel2;

	private LTextMeshProUGUIBinderWrap<string> m_dayLabel;

	private GameObjectBinderWrapBool m_goHaveAnnounce;

	private GameObjectBinderWrapBool m_fullScreenBlur;

	private GameObjectBinderWrapBool m_partScreenBlur;

	private GameObjectBinderWrapBool m_partScreenBlurRange;

	private GameObjectBinderWrapBool m_goYearLabel2;

	private GameObjectBinderWrapBool m_goSelect;

	private LButtonBinderWrap<UnityAction> m_closeBtn;

	private LButtonBinderWrap<UnityAction> m_onClickBg;

	private const string PSONORMAL = "posNormal";

	private const string POSONLYSYSTEM = "posOnlySystem";

	private const string MODULEANNOUNCETYPELIST = "moduleAnnounceTypeList";

	private const string MODULEANNOUNCESCROLLVIEW = "moduleAnnounceScrollView";

	private RectTransform m_posNormal;

	private RectTransform m_posOnlySystem;

	private RectTransform m_moduleAnnounceTypeListRect;

	private RectTransform m_moduleAnnounceScrollViewRect;

	private readonly Dictionary<AnnouncementModuleType, string> AnnouncementModuleTypeName = new Dictionary<AnnouncementModuleType, string>
	{
		{
			AnnouncementModuleType.Empty,
			"moduleAnnouncementEmpty"
		},
		{
			AnnouncementModuleType.Poster,
			"moduleAnnouncementPoster"
		},
		{
			AnnouncementModuleType.RichText,
			"moduleAnnouncementRichText"
		},
		{
			AnnouncementModuleType.Webview,
			"moduleAnnouncementWebview"
		}
	};

	private bool m_isInitializing;

	private AnnouncementStore m_announcementStore;

	private TimerComponent m_timer;

	private AnnouncementShowType announcementShowType;

	private LuaUIOptions m_luaUIOptions;

	private ModuleAnnounceTypeList m_moduleAnnounceTypeList;

	private ModuleAnnounceScrollView m_moduleAnnounceScrollView;

	private readonly Dictionary<string, string> m_richTextCache = new Dictionary<string, string>();

	private readonly Dictionary<string, RichTextRequest> m_richTextRequests = new Dictionary<string, RichTextRequest>();

	private int m_richTextPageVersion;

	private int m_selectedAnnouncementId;

	private Action<int, int> _onSelectAnnouncementTypeHandler;

	private Action<int> _onSelectAnnouncementTitleHandler;

	private List<AnnouncementDataBase> m_tmp = new List<AnnouncementDataBase>();

	private List<AnnouncementMenuData> m_menuList = new List<AnnouncementMenuData>();

	private int m_curStaticPointAnnounceId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_scrollAnchoredPosition = new RectTransformBinderWrapVector2("scrollAnchoredPosition", bind);
		m_goEmptyScroll = new GameObjectBinderWrapBool("go_emptyScroll", bind);
		m_goTab = new GameObjectBinderWrapBool("go_tab", bind);
		m_posMain = new RectTransformBinderWrapVector2("pos_main", bind);
		m_yearLabel = new LTextMeshProUGUIBinderWrap<string>("year_label", bind);
		m_yearLabel2 = new LTextMeshProUGUIBinderWrap<string>("year_label2", bind);
		m_dayLabel = new LTextMeshProUGUIBinderWrap<string>("day_label", bind);
		m_goHaveAnnounce = new GameObjectBinderWrapBool("go_haveAnnounce", bind);
		m_fullScreenBlur = new GameObjectBinderWrapBool("fullScreenBlur", bind);
		m_partScreenBlur = new GameObjectBinderWrapBool("partScreenBlur", bind);
		m_partScreenBlurRange = new GameObjectBinderWrapBool("partScreenBlurRange", bind);
		m_goYearLabel2 = new GameObjectBinderWrapBool("go_year_label2", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_closeBtn = new LButtonBinderWrap<UnityAction>("closeBtn", bind);
		m_onClickBg = new LButtonBinderWrap<UnityAction>("onClick_bg", bind);
		m_posNormal = bind.GetComponent<RectTransform>("posNormal");
		m_posOnlySystem = bind.GetComponent<RectTransform>("posOnlySystem");
		m_announcementModuleName = new LDynamicModuleBinderWrap<string>("announcementModuleName", bind);
		m_announcementModuleBar = bind.Get<LDynamicModule>("announcementModuleBar");
		m_moduleAnnounceTypeListRect = bind.GetComponent<RectTransform>("moduleAnnounceTypeList");
		m_moduleAnnounceScrollViewRect = bind.GetComponent<RectTransform>("moduleAnnounceScrollView");
	}

	public override void Created()
	{
		m_announcementStore = Singleton<AnnouncementManager>.Instance.GetAnnouncementStore();
		m_moduleAnnounceTypeList = AddModule<ModuleAnnounceTypeList, GameObject>(this, m_moduleAnnounceTypeListRect.gameObject);
		m_moduleAnnounceScrollView = AddModule<ModuleAnnounceScrollView, GameObject>(this, m_moduleAnnounceScrollViewRect.gameObject);
		m_timer = AddComponent<TimerComponent>();
		m_announcementModuleBar.AddToggleModuleDef(AnnouncementModuleTypeName.get_Item(AnnouncementModuleType.Empty), "UI/Pages/Announcement/moduleAnnouncementEmpty");
		m_announcementModuleBar.AddToggleModuleDef(AnnouncementModuleTypeName.get_Item(AnnouncementModuleType.Poster), "UI/Pages/Announcement/moduleAnnouncementPoster");
		m_announcementModuleBar.AddToggleModuleDef(AnnouncementModuleTypeName.get_Item(AnnouncementModuleType.RichText), "UI/Pages/Announcement/moduleAnnouncementRichText");
		m_announcementModuleBar.AddToggleModuleDef(AnnouncementModuleTypeName.get_Item(AnnouncementModuleType.Webview), "UI/Pages/Announcement/moduleAnnouncementWebview");
	}

	public override void SetOptions(UIOptions options)
	{
		base.SetOptions(options);
		LuaUIOptions luaUIOptions = options as LuaUIOptions;
		m_luaUIOptions = luaUIOptions;
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		ResetRichTextRequests();
		m_selectedAnnouncementId = 0;
		m_curStaticPointAnnounceId = 0;
		m_isInitializing = true;
		announcementShowType = AnnouncementShowType.Normal;
		if (m_luaUIOptions != null)
		{
			int num = m_luaUIOptions.Get<int>("announcementShowType");
			if (num != 0)
			{
				announcementShowType = (AnnouncementShowType)num;
			}
		}
		bool value = announcementShowType == AnnouncementShowType.Normal;
		m_goTab.Value = value;
		m_fullScreenBlur.Value = true;
		m_partScreenBlur.Value = value;
		m_partScreenBlurRange.Value = value;
		_onSelectAnnouncementTypeHandler = OnSelectAnnouncementType;
		_onSelectAnnouncementTitleHandler = OnSelectAnnouncementTitle;
		RegisterEvent();
		m_posMain.Value = m_posOnlySystem.anchoredPosition;
		bool inGame = AzurWorld.Instance.inGame;
		(m_closeBtn.bindData.obj as LButton)?.gameObject.SetActive(!inGame);
		if (inGame)
		{
			LoginManager.GetGateWayData((AnnouncementRespond data, int code) =>
			{
				if (data != null)
				{
					m_announcementStore.SyncAnnouncementAndMarqueeDatas(data, code);
				}
				InitPage();
				m_isInitializing = false;
			});
		}
		else
		{
			m_announcementStore.ReqAnnouncementByCs(() =>
			{
				InitPage();
				m_isInitializing = false;
			});
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
		UnRegisterEvent();
		ResetRichTextRequests();
	}

	private void RegisterEvent()
	{
		UIManager.RegisterEvent(EUIStatus.Closed, OnOtherPageClosed);
		m_closeBtn.Add = OnClosePage;
		m_onClickBg.Add = OnClosePage;
		EventAdapter<EAnnouncementStoreEvent>.instance.Listen(EAnnouncementStoreEvent.announcementClear, OnEvent_AnnouncementClear);
		EventAdapter<EAnnouncementStoreEvent>.instance.Listen(EAnnouncementStoreEvent.announcementEnd, OnEvent_AnnouncementEnd);
		EventAdapter<EAnnouncementStoreEvent>.instance.Listen(EAnnouncementStoreEvent.announcementAdd, OnEvent_AnnouncementAdd);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EBack, OnBack);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNextTab);
	}

	private void UnRegisterEvent()
	{
		UIManager.UnregisterEvent(EUIStatus.Closed, OnOtherPageClosed);
		m_closeBtn.Remove = OnClosePage;
		m_onClickBg.Remove = OnClosePage;
		EventAdapter<EAnnouncementStoreEvent>.instance.Cancel(EAnnouncementStoreEvent.announcementClear, OnEvent_AnnouncementClear);
		EventAdapter<EAnnouncementStoreEvent>.instance.Cancel(EAnnouncementStoreEvent.announcementEnd, OnEvent_AnnouncementEnd);
		EventAdapter<EAnnouncementStoreEvent>.instance.Cancel(EAnnouncementStoreEvent.announcementAdd, OnEvent_AnnouncementAdd);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EBack, OnBack);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNextTab);
	}

	private void OnOtherPageClosed(EUIStatus id, VarList args)
	{
		if (status != EUIStatus.Showed || UIManager.GetTopPage(EUIGroup.Stack) != this || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != "Default" || !(m_announcementModuleBar.GetCurrentUIModule() is ModuleAnnouncementRichText moduleAnnouncementRichText) || !moduleAnnouncementRichText.gameObject || !moduleAnnouncementRichText.gameObject.activeInHierarchy)
		{
			return;
		}
		LRichTextMeshProUGUI[] componentsInChildren = moduleAnnouncementRichText.gameObject.GetComponentsInChildren<LRichTextMeshProUGUI>();
		foreach (LRichTextMeshProUGUI lRichTextMeshProUGUI in componentsInChildren)
		{
			if (lRichTextMeshProUGUI.isActiveAndEnabled)
			{
				lRichTextMeshProUGUI.SetNavTargetsEnabled(enabled: true);
			}
		}
	}

	private void OnClosePage()
	{
		if (m_curStaticPointAnnounceId > 0)
		{
			Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(m_curStaticPointAnnounceId, AnnouncementManager.StaticPointNewsType.Close);
			m_curStaticPointAnnounceId = 0;
		}
		UIManager.Close("pageAnnouncement");
		UIManager.Close("pageAnnouncementLogin");
	}

	private void ReportAnnounceShowStaticPoint(int id)
	{
		if (id > 0 && id != m_curStaticPointAnnounceId)
		{
			m_curStaticPointAnnounceId = id;
			Singleton<AnnouncementManager>.Instance.RedirectStaticPoint(id, AnnouncementManager.StaticPointNewsType.ManualClick);
		}
	}

	private void OnBack(bool isPress)
	{
		if (isPress || InputManager.IsEnableGamePad)
		{
			OnClosePage();
		}
	}

	private void InitPage()
	{
		InitModuleAnnounceTypeList();
		AudioManager.Play("Play_SFX_System_UI_Post_Menu_Open");
	}

	private void OnEvent_AnnouncementAdd(EAnnouncementStoreEvent id, VarList args)
	{
		if (m_isInitializing)
		{
			return;
		}
		Dictionary<int, AnnouncementDataBase> obj = args.GetObject(0) as Dictionary<int, AnnouncementDataBase>;
		object obj2 = args.GetObject(1);
		List<int> list = ((obj2 != null) ? (obj2 as List<int>) : null);
		int selectType = m_moduleAnnounceTypeList.GetSelectType();
		int selectTitleId = m_moduleAnnounceScrollView.GetSelectTitleId();
		bool flag = list?.Contains(selectTitleId) ?? false;
		foreach (AnnouncementDataBase value in obj.Values)
		{
			if (value != null && value.IsValid(force: false) && value.GetAnnouncementTab() == selectType)
			{
				flag = true;
				break;
			}
		}
		if (list != null)
		{
			foreach (int item in list)
			{
				AnnouncementDataBase announcementDataById = m_announcementStore.GetAnnouncementDataById(item);
				if (announcementDataById != null && announcementDataById.GetAnnouncementType() == 1)
				{
					ClearRichTextCache(announcementDataById.GetContent());
				}
			}
		}
		if (flag)
		{
			OnSelectAnnouncementType(selectType, selectTitleId);
			int selectTitleId2 = m_moduleAnnounceScrollView.GetSelectTitleId();
			if (list != null && list.Contains(selectTitleId2))
			{
				OnSelectAnnouncementTitle(selectTitleId2);
			}
		}
	}

	private void OnEvent_AnnouncementClear(EAnnouncementStoreEvent id, VarList args)
	{
		if (!m_isInitializing)
		{
			int selectType = m_moduleAnnounceTypeList.GetSelectType();
			int selectTitleId = m_moduleAnnounceScrollView.GetSelectTitleId();
			OnSelectAnnouncementType(selectType, selectTitleId);
		}
	}

	private void OnEvent_AnnouncementEnd(EAnnouncementStoreEvent id, VarList args)
	{
		if (m_isInitializing)
		{
			return;
		}
		List<AnnouncementDataBase> obj = args.GetObject(0) as List<AnnouncementDataBase>;
		int selectType = m_moduleAnnounceTypeList.GetSelectType();
		bool flag = false;
		foreach (AnnouncementDataBase item in obj)
		{
			if (item.GetAnnouncementTab() == selectType)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			int num = m_moduleAnnounceScrollView.GetSelectTitleId();
			AnnouncementDataBase announcementDataById = m_announcementStore.GetAnnouncementDataById(num);
			if (announcementDataById == null || !announcementDataById.IsValid(force: false))
			{
				num = GetAdjacentAnnouncementId(num, selectType);
			}
			OnSelectAnnouncementType(selectType, num);
		}
	}

	private int GetAdjacentAnnouncementId(int selectedId, int type)
	{
		int result = -1;
		bool flag = false;
		for (int i = 0; i < m_tmp.Count; i++)
		{
			int id = m_tmp.get_Item(i).id;
			if (id == selectedId)
			{
				flag = true;
				continue;
			}
			AnnouncementDataBase announcementDataById = m_announcementStore.GetAnnouncementDataById(id);
			if (announcementDataById != null && announcementDataById.GetAnnouncementTab() == type && announcementDataById.IsValid(force: false))
			{
				if (flag)
				{
					return id;
				}
				result = id;
			}
		}
		if (!flag)
		{
			return selectedId;
		}
		return result;
	}

	private void InitModuleAnnounceTypeList()
	{
		List<AnnouncementType> list = new List<AnnouncementType>
		{
			AnnouncementType.Active,
			AnnouncementType.System,
			AnnouncementType.Info
		};
		m_menuList.Clear();
		foreach (AnnouncementType item in list)
		{
			m_menuList.Add(new AnnouncementMenuData
			{
				type = (int)item
			});
		}
		m_moduleAnnounceTypeList.InitModule(m_menuList, (int)announcementShowType, _onSelectAnnouncementTypeHandler);
	}

	private void OnSelectAnnouncementType(int t, int defaultId)
	{
		m_tmp.Clear();
		Dictionary<int, AnnouncementDataBase> announcementDatas = m_announcementStore.GetAnnouncementDatas();
		bool flag = false;
		foreach (AnnouncementDataBase value in announcementDatas.Values)
		{
			if (value.GetAnnouncementTab() == t && value.IsValid(force: false))
			{
				m_tmp.Add(new AnnouncementDataBase
				{
					id = value.GetId()
				});
				if (defaultId == value.GetId())
				{
					flag = true;
				}
			}
		}
		m_tmp.Sort((AnnouncementDataBase a, AnnouncementDataBase b) => (!SortAnnouncementData(a, b)) ? 1 : (-1));
		AnnouncementDataBase announcementDataBase = null;
		if (!flag)
		{
			AnnouncementDataBase announcementDataById = m_announcementStore.GetAnnouncementDataById(defaultId);
			defaultId = -1;
			if (announcementDataById != null && announcementDataById.GetAnnouncementTab() == t)
			{
				announcementDataBase = new AnnouncementDataBase
				{
					id = announcementDataById.GetId()
				};
			}
			int num = 1;
			if (announcementDataBase != null)
			{
				for (int num2 = 0; num2 < m_tmp.Count; num2++)
				{
					if (SortAnnouncementData(m_tmp.get_Item(num2), announcementDataBase))
					{
						num = num2 + 1;
						continue;
					}
					num = num2 + 1;
					break;
				}
			}
			if (num - 1 < m_tmp.Count && num - 1 >= 0)
			{
				defaultId = m_tmp.get_Item(num - 1).id;
			}
		}
		m_moduleAnnounceScrollView.InitModule(m_tmp, defaultId, _onSelectAnnouncementTitleHandler);
		if (m_tmp.Count <= 0)
		{
			OnSelectAnnouncementTitle(defaultId);
		}
		ResetSelectObj();
		if (!flag && announcementDataBase == null)
		{
			m_scrollAnchoredPosition.Value = Vector2.zero;
		}
		bool flag2 = m_tmp.Count > 0;
		m_goEmptyScroll.Value = !flag2;
		m_goHaveAnnounce.Value = flag2;
	}

	public void ResetSelectObj()
	{
		if (m_tmp.Count == 0)
		{
			m_goSelect.Value = false;
			return;
		}
		m_goSelect.Value = true;
		m_timer.AddTimerOnce("setTitleSelect", (float _) =>
		{
			m_moduleAnnounceScrollView.SetTitleSelect();
			RefreshSelectedInNavArea();
		}, 0.1f);
	}

	private bool SortAnnouncementData(AnnouncementDataBase a, AnnouncementDataBase b)
	{
		AnnouncementDataBase announcementDataById = m_announcementStore.GetAnnouncementDataById(a.id);
		AnnouncementDataBase announcementDataById2 = m_announcementStore.GetAnnouncementDataById(b.id);
		if (announcementDataById == null)
		{
			return false;
		}
		if (announcementDataById2 == null)
		{
			return true;
		}
		if (announcementDataById.GetOrderId() != announcementDataById2.GetOrderId())
		{
			return announcementDataById.GetOrderId() > announcementDataById2.GetOrderId();
		}
		if (announcementDataById.GetPublishTime() != announcementDataById2.GetPublishTime())
		{
			return announcementDataById.GetPublishTime() > announcementDataById2.GetPublishTime();
		}
		return announcementDataById.GetId() > announcementDataById2.GetId();
	}

	private void OnSelectAnnouncementTitle(int id)
	{
		m_selectedAnnouncementId = id;
		AnnouncementDataBase data = m_announcementStore.GetAnnouncementDataById(id);
		AnnouncementModuleType announcementModuleType = AnnouncementModuleType.Empty;
		if (data != null && data.IsValid(force: false))
		{
			announcementModuleType = (AnnouncementModuleType)data.GetAnnouncementType();
		}
		if (!AnnouncementModuleTypeName.ContainsKey(announcementModuleType))
		{
			announcementModuleType = AnnouncementModuleType.Empty;
		}
		m_goYearLabel2.Value = false;
		string key = AnnouncementModuleTypeName.get_Item(announcementModuleType);
		switch (announcementModuleType)
		{
		case AnnouncementModuleType.Empty:
			m_announcementModuleBar.SetCurrentModuleByKey(this, key, ELPrefabLoadType.ForceSync, (ModuleAnnouncementEmpty module) =>
			{
				OnSetDynamicModule(data, module);
			});
			break;
		case AnnouncementModuleType.Poster:
			m_announcementModuleBar.SetCurrentModuleByKey(this, key, ELPrefabLoadType.ForceSync, (ModuleAnnouncementPoster module) =>
			{
				OnSetDynamicModule(data, module);
			});
			break;
		case AnnouncementModuleType.RichText:
			m_announcementModuleBar.SetCurrentModuleByKey(this, key, ELPrefabLoadType.ForceSync, (ModuleAnnouncementRichText module) =>
			{
				module.SetContentProvider(LoadRichText, ClearRichTextCache, IsAnnouncementSelected);
				OnSetDynamicModule(data, module);
			});
			break;
		case AnnouncementModuleType.Webview:
			m_announcementModuleBar.SetCurrentModuleByKey(this, key, ELPrefabLoadType.ForceSync, (ModuleAnnouncementWebview module) =>
			{
				OnSetDynamicModule(data, module);
			});
			break;
		}
		if (CheckShowRedDot())
		{
			m_announcementStore.SetAnnouncementIsRead(id);
			LuaTable l_ReddotManager = LuaShitManager.L_ReddotManager;
			if (l_ReddotManager != null)
			{
				l_ReddotManager.DoAction("updateNode", "Announcement_%s");
			}
		}
		ReportAnnounceShowStaticPoint(id);
	}

	private void OnSetDynamicModule<T>(AnnouncementDataBase data, T module) where T : IAnnouncementModule
	{
		module.InitData(data);
	}

	private void LoadRichText(AnnouncementDataBase data, Action<bool, string> callback)
	{
		string text = data?.GetContent() ?? string.Empty;
		if (string.IsNullOrEmpty(text))
		{
			callback?.Invoke(arg1: false, null);
			return;
		}
		if (m_richTextCache.TryGetValue(text, out var value))
		{
			MJLog.LogImportant("[临时公告诊断][普通公告缓存命中][id:{0}]", data.GetId(), ELogModule.Announcement);
			callback?.Invoke(arg1: true, value);
			return;
		}
		if (m_richTextRequests.TryGetValue(text, out var value2))
		{
			if (callback != null)
			{
				value2.callbacks.Add(callback);
			}
			return;
		}
		RichTextRequest richTextRequest = new RichTextRequest
		{
			url = text,
			pageVersion = m_richTextPageVersion
		};
		if (callback != null)
		{
			richTextRequest.callbacks.Add(callback);
		}
		m_richTextRequests.set_Item(text, richTextRequest);
		DownloadRichText(richTextRequest);
	}

	private void DownloadRichText(RichTextRequest request)
	{
		CDNManager.GetObject(request.url, (byte[] byteData) =>
		{
			if (IsRichTextRequestActive(request))
			{
				if (byteData == null || byteData.Length == 0)
				{
					CompleteRichTextRequest(request, isSuccess: false, null);
				}
				else
				{
					CompleteRichTextRequest(request, isSuccess: true, Encoding.UTF8.GetString(byteData));
				}
			}
		}, (string _) =>
		{
			if (IsRichTextRequestActive(request))
			{
				CompleteRichTextRequest(request, isSuccess: false, null);
			}
		});
	}

	private bool IsRichTextRequestActive(RichTextRequest request)
	{
		if (request.pageVersion == m_richTextPageVersion && m_richTextRequests.TryGetValue(request.url, out var value))
		{
			return request == value;
		}
		return false;
	}

	private void CompleteRichTextRequest(RichTextRequest request, bool isSuccess, string content)
	{
		m_richTextRequests.Remove(request.url);
		if (isSuccess)
		{
			m_richTextCache.set_Item(request.url, content);
		}
		Action<bool, string>[] array = request.callbacks.ToArray();
		request.callbacks.Clear();
		Action<bool, string>[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i]?.Invoke(isSuccess, content);
		}
	}

	private void ClearRichTextCache(string url)
	{
		if (!string.IsNullOrEmpty(url))
		{
			m_richTextCache.Remove(url);
		}
	}

	private bool IsAnnouncementSelected(int announcementId)
	{
		return m_selectedAnnouncementId == announcementId;
	}

	private void ResetRichTextRequests()
	{
		m_richTextPageVersion++;
		foreach (RichTextRequest value in m_richTextRequests.Values)
		{
			value.callbacks.Clear();
		}
		m_richTextRequests.Clear();
		m_richTextCache.Clear();
	}

	public bool CheckShowRedDot()
	{
		return announcementShowType == AnnouncementShowType.Normal;
	}

	public bool Check(UIOptions options)
	{
		if (options != null && (options as LuaUIOptions).Get<bool>("fromLogin"))
		{
			return true;
		}
		AnnouncementManager.CheckAnnouncementServerOpen((bool isOpen) =>
		{
			if (!isOpen)
			{
				ShowCommonTips(TDWordsTable.GetData("ui_notice_server_not_open").words.value);
			}
		});
		return true;
	}

	private void ShowCommonTips(string langStr)
	{
		PageCommonTipParams pageCommonTipParams = ClassManager.Get<PageCommonTipParams>();
		pageCommonTipParams.txtContent = TDWordsTable.GetValue(langStr);
		pageCommonTipParams.hideConfirm = true;
		pageCommonTipParams.hideCancel = true;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private void OnPrevTab(bool isPress)
	{
		SwitchTab(-1);
	}

	private void OnNextTab(bool isPress)
	{
		SwitchTab(1);
	}

	private void SwitchTab(int delta)
	{
		if (m_moduleAnnounceTypeList != null && m_menuList.Count >= 1)
		{
			int selectTitleId = (int)Mathf.Repeat(m_moduleAnnounceTypeList.GetSelectType() + delta, m_menuList.Count);
			m_moduleAnnounceTypeList.OnClick_SelectTitle(selectTitleId);
			m_moduleAnnounceTypeList.OnPlayAnim();
			AudioManager.Play("Play_SFX_System_UI_Post_Menu_Type_Click");
			ResetSelectObj();
		}
	}

	private void RefreshSelectedInNavArea()
	{
		UINavigationBinding component = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		if (component != null)
		{
			component.ResetCurrentArea();
		}
	}
}
