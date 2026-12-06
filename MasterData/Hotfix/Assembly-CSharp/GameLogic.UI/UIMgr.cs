using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using GameLogic.WorldModule;
using UnityEngine;
using UnityEngine.Rendering;

namespace GameLogic.UI;

public class UIMgr : MonoBehaviour
{
	private class UICmdInfo
	{
		public string FuncName = string.Empty;

		public object[] Args;

		public CallBack_UICmdEndCallBack EndCallBack;

		public float CommandReceiveSeconds;

		public float CommandDelaySeconds;

		public bool Same(UICmdInfo in_other)
		{
			if (FuncName == in_other.FuncName)
			{
				return Args == in_other.Args;
			}
			return false;
		}
	}

	public static readonly string PATH_UI_PREFAB = "Prefab/UI/";

	public static readonly string NAME_UI_LAYER_BACK = "BackUI";

	public static readonly string NAME_UI_LAYER_Model = "ModelUI";

	public static readonly string NAME_UI_LAYER_MIDDLE = "MiddleUI";

	public static readonly string NAME_UI_LAYER_FRONT = "FrontUI";

	public static readonly string NAME_UI_LAYER_FRONTMOST = "FrontmostUI";

	private static readonly int _UI_DEPTH_MODITY_TO_LAST_UI = 20;

	public Transform uiTrans_Back;

	public Transform uiTrans_Middle;

	public Transform uiTrans_Front;

	public Transform uiTrans_Frontmost;

	public Transform uiTrans_AnchorTL;

	public Transform uiTrans_AnchorTC;

	public Transform uiTrans_AnchorTR;

	public Transform uiTrans_AnchorML;

	public Transform uiTrans_AnchorMC;

	public Transform uiTrans_AnchorMR;

	public Transform uiTrans_AnchorBL;

	public Transform uiTrans_AnchorBC;

	public Transform uiTrans_AnchorBR;

	public Transform uiTrans_Prohibit;

	public UIWidget uiWidget_2dUIBackMost;

	public GameObject uiObj_2dUIBackMost;

	public GameObject uiObj_2dUIBack;

	public GameObject uiObj_2dUIFront;

	public GameObject uiObj_3dUI;

	public GameObject uiObj_font;

	public GameObject uiObj_fontBreak;

	public VolumeProfile uiProfile;

	private string _root = string.Empty;

	private List<string> _listWindow = new List<string>();

	private Dictionary<string, List<string>> _dictOverlay = new Dictionary<string, List<string>>();

	private string _major = string.Empty;

	private List<string> _listMinor = new List<string>();

	private List<VecStr2> _listSlide = new List<VecStr2>();

	private List<string> _listFloat = new List<string>();

	private List<string> _listTranst = new List<string>();

	private string _top = string.Empty;

	private Dictionary<string, UIBase> _dictUIs = new Dictionary<string, UIBase>();

	private List<UICmdInfo> _listUICmdInfo = new List<UICmdInfo>();

	private int _prohibitCount;

	private Dictionary<string, List<Texture2D>> _dictUiWebTexture = new Dictionary<string, List<Texture2D>>();

	private Action _gotoAction;

	private bool _update;

	private GameSceneManager _sceneManager;

	private Dictionary<WaitPipe, List<WaitAction>> _dictWaitDeal = new Dictionary<WaitPipe, List<WaitAction>>();

	private bool _loading;

	private Dictionary<string, List<VecStrAction>> _dictBindPop = new Dictionary<string, List<VecStrAction>>();

	private List<UIBase> _listNowShownUI = new List<UIBase>();

	public static Vector3 UiScaleRatio { get; private set; } = new Vector3(0.001851852f, 0.001851852f, 0.001851852f);

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadBegin>(Callback_WorldLoadBegin);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_World__LoadEndLoadUI>(Callback_WorldLoadUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_Setting__OrientationChange>(Callback_OrientationChange);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI_EnableWorldUI>(Callback_EnableWorldUI);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadBegin>(Callback_LoadingStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_SceneTaskLoadEnd>(Callback_LoadingEnd);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadBegin>(Callback_WorldLoadBegin);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEnd>(Callback_WorldLoadEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_World__LoadEndLoadUI>(Callback_WorldLoadUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Setting__OrientationChange>(Callback_OrientationChange);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI_EnableWorldUI>(Callback_EnableWorldUI);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadBegin>(Callback_LoadingStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_SceneTaskLoadEnd>(Callback_LoadingEnd);
		ClearAllUI();
		foreach (KeyValuePair<WaitPipe, List<WaitAction>> item in _dictWaitDeal)
		{
			if (item.Value != null)
			{
				item.Value.Clear();
			}
		}
		_dictWaitDeal.Clear();
		_listWindow.Clear();
		foreach (KeyValuePair<string, List<string>> item2 in _dictOverlay)
		{
			if (item2.Value != null)
			{
				item2.Value.Clear();
			}
		}
		_dictOverlay.Clear();
		_listMinor.Clear();
		_listFloat.Clear();
		_listTranst.Clear();
		_listSlide.Clear();
		foreach (KeyValuePair<string, List<VecStrAction>> item3 in _dictBindPop)
		{
			if (item3.Value != null)
			{
				item3.Value.Clear();
			}
		}
		_dictBindPop.Clear();
	}

	private void Update()
	{
		UpdateWaitAction();
		UpdateUICmd(flushAll: true);
		UpdateProgress();
	}

	private void LateUpdate()
	{
		UiScaleRatio = transform.localScale;
	}

	public void RegisterWaitAction(WaitPipe pipe, string key, WaitActionSort priority, Action action)
	{
		if (!_dictWaitDeal.ContainsKey(pipe))
		{
			_dictWaitDeal.Add(pipe, new List<WaitAction>());
		}
		if (_dictWaitDeal.get_Item(pipe) == null)
		{
			_dictWaitDeal.set_Item(pipe, new List<WaitAction>());
		}
		_dictWaitDeal.get_Item(pipe).Add(new WaitAction(key, priority, action));
		_dictWaitDeal.get_Item(pipe).Sort((WaitAction x, WaitAction y) => (x.Status == y.Status) ? (y.Priority - x.Priority) : (y.Status - x.Status));
	}

	public bool IsWaitActionKey(WaitPipe pipe, string key)
	{
		if (!key.IsNullOrEmpty() && _dictWaitDeal.ContainsKey(pipe))
		{
			List<WaitAction> list = _dictWaitDeal.get_Item(pipe);
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i) != null && !list.get_Item(i).Key.IsNullOrEmpty() && list.get_Item(i).Key == key)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public bool IsWaitActionStage(WaitPipe pipe, WaitActionSort priority)
	{
		if (!_dictWaitDeal.ContainsKey(pipe) || _dictWaitDeal.get_Item(pipe) == null)
		{
			return true;
		}
		List<WaitAction> list = _dictWaitDeal.get_Item(pipe);
		if (list.Count != 0)
		{
			if (list.get_Item(0).Priority == priority)
			{
				return list.get_Item(0).Status == WaitActionStatus.Dealing;
			}
			return false;
		}
		return true;
	}

	private void UpdateWaitAction()
	{
		if (_loading || IsUIOpenedOrPrepareOpen(Name_UI.UI_Loading) || MonoSingleton<UITransitionMgr>.Get().InFading || Singleton<TutorialManager>.Get().IsAnyShowing())
		{
			return;
		}
		bool flag = false;
		if (_listMinor != null)
		{
			for (int i = 0; i < _listMinor.Count; i++)
			{
				if (_dictUIs.TryGetValue(_listMinor.get_Item(i), out var value) && value.IsVisible)
				{
					flag = true;
					break;
				}
			}
		}
		UIBase topUI = GetTopUI(UIType.Window);
		foreach (KeyValuePair<WaitPipe, List<WaitAction>> item in _dictWaitDeal)
		{
			switch (item.Key)
			{
			case WaitPipe.Main:
			{
				UI_Main uI = GetUI<UI_Main>(Name_UI.UI_Main);
				List<WaitAction> value2 = item.Value;
				if (value2.Count > 0 && value2.get_Item(0).Key == string.Empty)
				{
					if (topUI != null || uI == null || uI.Page == UI_Main.PageLabel.Gacha)
					{
						continue;
					}
				}
				else if (topUI != null || uI == null || uI.Page != UI_Main.PageLabel.Club || flag)
				{
					continue;
				}
				break;
			}
			case WaitPipe.DungeonEntrance:
				if (topUI == null || topUI.PrefabName != Name_UI.UI_DungeonEntrance)
				{
					continue;
				}
				break;
			case WaitPipe.CityOnly:
				if (!GLMisc.InCity())
				{
					continue;
				}
				break;
			case WaitPipe.Achieve:
				if (!GLMisc.InCity())
				{
					continue;
				}
				break;
			case WaitPipe.DungeonOnly:
				if (GLMisc.InCity())
				{
					continue;
				}
				break;
			}
			List<WaitAction> value3 = item.Value;
			if (value3 == null || value3.Count <= 0)
			{
				continue;
			}
			WaitAction waitAction = value3.get_Item(0);
			if (waitAction.Status == WaitActionStatus.Idle)
			{
				bool flag2 = false;
				for (int j = 0; j < value3.Count; j++)
				{
					if (_major == value3.get_Item(j).Key && value3.get_Item(j).Key != string.Empty)
					{
						flag2 = true;
						break;
					}
				}
				if (!flag2)
				{
					waitAction.Excute();
				}
			}
			else if (waitAction.Status == WaitActionStatus.Finish)
			{
				value3.RemoveAt(0);
			}
			else
			{
				waitAction.CheckSuccess();
			}
		}
	}

	public void FinishWaitAction(string key)
	{
		foreach (List<WaitAction> value in _dictWaitDeal.Values)
		{
			if (value != null && value.Count != 0 && value.get_Item(0).Status == WaitActionStatus.Dealing)
			{
				value.get_Item(0).Finish(key);
			}
		}
	}

	public void ClearWaitAction(string key)
	{
		foreach (List<WaitAction> value in _dictWaitDeal.Values)
		{
			if (value == null || value.Count == 0)
			{
				continue;
			}
			foreach (WaitAction item in value)
			{
				if (item.Key == key)
				{
					item.Finish(key);
				}
			}
		}
	}

	private void ClearActionPipe(WaitPipe pipe)
	{
		if (!_dictWaitDeal.ContainsKey(pipe) || _dictWaitDeal.get_Item(pipe) == null)
		{
			return;
		}
		for (int i = 0; i < _dictWaitDeal.get_Item(pipe).Count; i++)
		{
			if (_dictWaitDeal.get_Item(pipe).get_Item(i).Status != WaitActionStatus.Finish)
			{
				_dictWaitDeal.get_Item(pipe).get_Item(i).Finish(string.Empty, force: true);
			}
		}
		_dictWaitDeal.get_Item(pipe).Clear();
	}

	public VecInt2 GetScreenSize(int in_extend = 4)
	{
		VecInt2 result = new VecInt2(1, 1);
		result.x = Mathf.RoundToInt(uiTrans_AnchorTR.localPosition.x * 2f) + in_extend;
		result.y = Mathf.RoundToInt(uiTrans_AnchorTR.localPosition.y * 2f) + in_extend;
		return result;
	}

	public void CmdUI<T>(params object[] in_args)
	{
		CmdUI<T>(null, in_args);
	}

	public void CmdUI<T>(CallBack_UICmdEndCallBack in_endCallBack, params object[] in_args)
	{
		CmdUI_delay<T>(0f, in_endCallBack, in_args);
	}

	public void CmdUI_delay<T>(float in_delaySec, CallBack_UICmdEndCallBack in_endCallBack, params object[] in_args)
	{
		string funcName = typeof(T).Name;
		UICmdInfo uICmdInfo = new UICmdInfo();
		uICmdInfo.FuncName = funcName;
		uICmdInfo.Args = in_args;
		uICmdInfo.EndCallBack = in_endCallBack;
		uICmdInfo.CommandDelaySeconds = in_delaySec;
		uICmdInfo.CommandReceiveSeconds = Time.realtimeSinceStartup;
		if (_listUICmdInfo.Count > 0)
		{
			int index = _listUICmdInfo.Count - 1;
			if (_listUICmdInfo.get_Item(index).Same(uICmdInfo))
			{
				_listUICmdInfo.RemoveAt(index);
			}
		}
		_listUICmdInfo.Add(uICmdInfo);
		UpdateUICmd(flushAll: true);
	}

	public T GetUI<T>(string in_uiName) where T : UIBase
	{
		if (!_dictUIs.ContainsKey(in_uiName))
		{
			return null;
		}
		return _dictUIs.get_Item(in_uiName) as T;
	}

	public List<string> GetUIOpenedOrPrepareOpen()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.IsVisible)
			{
				list.Add(dictUI.Key);
			}
		}
		for (int i = 0; i < _listUICmdInfo.Count; i++)
		{
			UICmdInfo uICmdInfo = _listUICmdInfo.get_Item(i);
			if ((uICmdInfo.FuncName == "UICmd_OpenUI" || uICmdInfo.FuncName == "UICmd_OpenUIWithOption") && uICmdInfo.Args != null && uICmdInfo.Args.Length != 0)
			{
				string item = uICmdInfo.Args[0].ToString();
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsUIOpenedOrPrepareOpen(string in_uiName, bool ignoreInvisible = false)
	{
		if (_dictUIs.ContainsKey(in_uiName) && (_dictUIs.get_Item(in_uiName).IsVisible | ignoreInvisible))
		{
			return true;
		}
		for (int i = 0; i < _listUICmdInfo.Count; i++)
		{
			UICmdInfo uICmdInfo = _listUICmdInfo.get_Item(i);
			if ((uICmdInfo.FuncName == "UICmd_OpenUI" || uICmdInfo.FuncName == "UICmd_OpenUIWithOption") && uICmdInfo.Args != null && uICmdInfo.Args.Length != 0 && uICmdInfo.Args[0].ToString() == in_uiName)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsOpenedUIsHasEnableBGBlur()
	{
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.IsVisible && dictUI.Value.UseBlur)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsOpenedUIsHasDisableTrigger()
	{
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.IsVisible && dictUI.Value.DisableTrigger)
			{
				return true;
			}
		}
		return false;
	}

	public Camera GetUICamera()
	{
		return MonoSingleton<GUIRoot>.Get().UICamera;
	}

	public bool IsInCityFade()
	{
		if (!GLMisc.InCity())
		{
			return false;
		}
		if (Time.timeSinceLevelLoad < 1.3f)
		{
			return true;
		}
		return false;
	}

	public void HideNowShownUI(string in_exceptionName = "", bool ignoreCamera = false)
	{
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (!(dictUI.Value.PrefabName == Name_UI.UI_Loading) && !(dictUI.Value.PrefabName == in_exceptionName) && dictUI.Value.IsVisible && dictUI.Value.IsUIContentShow() && !_listNowShownUI.Contains(dictUI.Value))
			{
				_listNowShownUI.Add(dictUI.Value);
				dictUI.Value.HideUIContent();
			}
		}
		if (IsOpenedUIsHasEnableBGBlur() && !ignoreCamera)
		{
			EnableSceneCamera(enabled: true);
		}
		Singleton<SignalManager>.Get().Find<Signal_Dungeon_ShowUI>()?.Invoke(enabled: false);
	}

	public void RecoverNowShownUI(bool ignoreCamera = false)
	{
		for (int i = 0; i < _listNowShownUI.Count; i++)
		{
			if (_listNowShownUI.get_Item(i) != null)
			{
				_listNowShownUI.get_Item(i).ShowUIContent();
			}
		}
		_listNowShownUI.Clear();
		if (IsOpenedUIsHasEnableBGBlur() && !ignoreCamera)
		{
			EnableSceneCamera(enabled: false);
		}
		Singleton<SignalManager>.Get().Find<Signal_Dungeon_ShowUI>()?.Invoke(enabled: true);
	}

	public void HideAllPop()
	{
		UIBase majorPopup = GetMajorPopup();
		if (majorPopup != null)
		{
			majorPopup.Hide();
			majorPopup.HideUIContent();
		}
		if (_listMinor == null)
		{
			return;
		}
		for (int i = 0; i < _listMinor.Count; i++)
		{
			if (!string.IsNullOrEmpty(_listMinor.get_Item(i)) && _dictUIs.ContainsKey(_listMinor.get_Item(i)))
			{
				majorPopup = _dictUIs.get_Item(_listMinor.get_Item(i));
				if (majorPopup != null)
				{
					majorPopup.Hide();
					majorPopup.HideUIContent();
				}
			}
		}
	}

	public void RecoverAllPop()
	{
		UIBase majorPopup = GetMajorPopup();
		if (majorPopup != null)
		{
			majorPopup.Show();
			majorPopup.ShowUIContent();
		}
		if (_listMinor != null)
		{
			for (int i = 0; i < _listMinor.Count; i++)
			{
				if (!string.IsNullOrEmpty(_listMinor.get_Item(i)) && _dictUIs.ContainsKey(_listMinor.get_Item(i)))
				{
					majorPopup = _dictUIs.get_Item(_listMinor.get_Item(i));
					if (majorPopup != null)
					{
						majorPopup.Show();
						majorPopup.ShowUIContent();
					}
				}
			}
		}
		ChangeBlur(null);
	}

	public void ReopenAllUI()
	{
		List<string> list = new List<string>();
		foreach (string key in _dictUIs.Keys)
		{
			list.Add(key);
		}
		string root = _root;
		List<string> list2 = new List<string>();
		for (int i = 0; i < _listWindow.Count; i++)
		{
			if (!string.IsNullOrEmpty(_listWindow.get_Item(i)))
			{
				list2.Add(_listWindow.get_Item(i));
			}
		}
		string major = _major;
		List<string> list3 = new List<string>();
		for (int j = 0; j < _listMinor.Count; j++)
		{
			if (!string.IsNullOrEmpty(_listMinor.get_Item(j)))
			{
				list3.Add(_listMinor.get_Item(j));
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			if (!string.IsNullOrEmpty(list.get_Item(k)))
			{
				cmd_closeUI(list.get_Item(k), withAnim: false);
			}
		}
		if (!string.IsNullOrEmpty(root))
		{
			cmd_openUI(root, UIOpenOption.NoAnim);
		}
		for (int l = 0; l < list2.Count; l++)
		{
			if (!string.IsNullOrEmpty(list2.get_Item(l)))
			{
				cmd_openUI(list2.get_Item(l), UIOpenOption.NoAnim);
			}
		}
		if (!string.IsNullOrEmpty(major))
		{
			cmd_openUI(major, UIOpenOption.NoStep);
		}
		for (int m = 0; m < list3.Count; m++)
		{
			if (!string.IsNullOrEmpty(list3.get_Item(m)))
			{
				cmd_openUI(list3.get_Item(m), UIOpenOption.NoStep);
			}
		}
	}

	public void UploadPopData(string uiName, Action refresh)
	{
		if (string.IsNullOrEmpty(uiName) || refresh == null || !_dictUIs.TryGetValue(uiName, out var value) || value == null || value.UIType != UIType.MinorPopup)
		{
			return;
		}
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		if (!(uIBase != null) || !_dictBindPop.ContainsKey(uIBase.PrefabName))
		{
			return;
		}
		List<VecStrAction> list = _dictBindPop.get_Item(uIBase.PrefabName);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).x == value.PrefabName)
			{
				list.get_Item(i).action = refresh;
				break;
			}
		}
	}

	public Transform GetUIAddTo(int in_layer)
	{
		if (in_layer == LayerMask.NameToLayer(NAME_UI_LAYER_BACK))
		{
			return uiTrans_Back;
		}
		if (in_layer == LayerMask.NameToLayer(NAME_UI_LAYER_MIDDLE))
		{
			return uiTrans_Middle;
		}
		if (in_layer == LayerMask.NameToLayer(NAME_UI_LAYER_FRONT))
		{
			return uiTrans_Front;
		}
		if (in_layer == LayerMask.NameToLayer(NAME_UI_LAYER_FRONTMOST))
		{
			return uiTrans_Frontmost;
		}
		return uiTrans_Middle;
	}

	public float GetNGUIBaseScaleChange()
	{
		return MonoSingleton<UIRoot>.Get().transform.localScale.x / 0.001041667f;
	}

	public float GetNGUIBaseScale()
	{
		if (MonoSingleton<UIRoot>.Get().transform.localScale.x > 0f)
		{
			return 1f / MonoSingleton<UIRoot>.Get().transform.localScale.x;
		}
		return 1f;
	}

	public Vector3 GetUISafeAreaOffset(UISafeAreaAlign in_align)
	{
		Vector3 vector = Vector3.zero;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		switch (in_align)
		{
		case UISafeAreaAlign.Top:
			vector = new Vector3(0f, num, 0f);
			break;
		case UISafeAreaAlign.Bottom:
			vector = new Vector3(0f, num2, 0f);
			break;
		case UISafeAreaAlign.Left:
			vector = new Vector3(num3, 0f, 0f);
			break;
		case UISafeAreaAlign.Right:
			vector = new Vector3(num4, 0f, 0f);
			break;
		}
		return vector * GetNGUIBaseScaleChange();
	}

	public Vector3 GetUIAnchorPosition(UIAnchorPosition in_anchor)
	{
		return in_anchor switch
		{
			UIAnchorPosition.TopLeft => uiTrans_AnchorTL.position, 
			UIAnchorPosition.TopCenter => uiTrans_AnchorTC.position, 
			UIAnchorPosition.TopRight => uiTrans_AnchorTR.position, 
			UIAnchorPosition.MiddleLeft => uiTrans_AnchorML.position, 
			UIAnchorPosition.MiddleCenter => uiTrans_AnchorMC.position, 
			UIAnchorPosition.MiddleRight => uiTrans_AnchorMR.position, 
			UIAnchorPosition.BottomLeft => uiTrans_AnchorBL.position, 
			UIAnchorPosition.BottomCenter => uiTrans_AnchorBC.position, 
			UIAnchorPosition.BottomRight => uiTrans_AnchorBR.position, 
			UIAnchorPosition.TopMiddleMiddle => (uiTrans_AnchorTC.position + uiTrans_AnchorMC.position) / 2f, 
			UIAnchorPosition.BottomMiddleMiddle => (uiTrans_AnchorBC.position + uiTrans_AnchorMC.position) / 2f, 
			_ => uiTrans_AnchorMC.position, 
		};
	}

	public void SetJoyStick(bool in_enable)
	{
		Character target = Singleton<CharacterManager>.Get().Target;
		if (in_enable)
		{
			Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: true);
			Singleton<SignalManager>.Get().Find<Signal_Input__VirtualControlEnable>()?.Invoke(enable: true);
			Singleton<SignalManager>.Get().Find<Signal_Flush_SystemEnableAllControlUI>()?.Invoke(enabled: true);
			return;
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__TargetBindEnable>()?.Invoke(0, enable: false);
		if (GLMisc.InCity() && target != null)
		{
			target.Stop();
		}
		Singleton<SignalManager>.Get().Find<Signal_Input__VirtualControlEnable>()?.Invoke(enable: false);
		Singleton<SignalManager>.Get().Find<Signal_Flush_SystemEnableAllControlUI>()?.Invoke(enabled: false);
	}

	private void Callback_EnableWorldUI(bool enable)
	{
		uiObj_2dUIBackMost.transform.localScale = (enable ? Vector3.one : Vector3.zero);
		GLMisc.SetActive(uiObj_2dUIBack, enable);
		GLMisc.SetActive(uiObj_3dUI, enable);
	}

	private void Callback_LoadingStart(int id)
	{
		_update = true;
	}

	private void Callback_LoadingEnd(int id)
	{
		_update = false;
	}

	public void SwitchSceneUI(int in_worldType)
	{
		ClearAllUI();
		Callback_EnableWorldUI(enable: true);
		if (MonoSingleton<WorldTargetInput>.Valid())
		{
			MonoSingleton<WorldTargetInput>.Get().ShowVirtualInput(value: true);
		}
		switch (in_worldType)
		{
		case 3:
			ClearActionPipe(WaitPipe.Main);
			ClearActionPipe(WaitPipe.DungeonEntrance);
			ClearActionPipe(WaitPipe.CityOnly);
			ClearActionPipe(WaitPipe.Achieve);
			ClearActionPipe(WaitPipe.DungeonOnly);
			cmd_openUI(Name_UI.UI_Login, UIOpenOption.NoAnim);
			break;
		case 1:
			ClearActionPipe(WaitPipe.DungeonOnly);
			cmd_openUI(Name_UI.UI_Main, UIOpenOption.NoAnim);
			_gotoAction?.Invoke();
			_gotoAction = null;
			if (PackageSystem.NewBuddyInfo)
			{
				PackageSystem.Proto_regetPlayerBuddyInfo(null);
			}
			break;
		case 2:
		case 1005:
			ClearActionPipe(WaitPipe.Main);
			ClearActionPipe(WaitPipe.DungeonEntrance);
			ClearActionPipe(WaitPipe.CityOnly);
			cmd_openUI(Name_UI.UI_Dungeon, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_ExploreReward, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_LevelControl, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_DungeonPlayer, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_DungeonEnemy, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_CombatSkill, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_CombatRank, UIOpenOption.NoAnim);
			cmd_openUI(Name_UI.UI_DungeonTip, UIOpenOption.NoAnim);
			break;
		}
	}

	public void SetEnterBefore(BeforeWorldDungeon beforeDungeon, Action action = null)
	{
		switch (beforeDungeon)
		{
		case BeforeWorldDungeon.MainDungeon:
			_gotoAction = () =>
			{
				Singleton<DataModelManager>.Get().GetModel<DungeonEntranceModel>().SetDefaultCurrent();
				int num = -1;
				if (MonoSingleton<DungeonSwitchMgr>.Valid())
				{
					DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
					if (dungeonContext != null && dungeonContext.DungeonGameData != null)
					{
						GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(dungeonContext.DungeonGameData);
						if (nextDungeon != null)
						{
							GameData_DungeonDrama data = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(dungeonContext.DungeonGameData.ID);
							GameData_DungeonDrama data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDrama>(nextDungeon.ID);
							if (data != null && data2 != null && data.autoNextTeam == 1 && (nextDungeon.subType == 1 || nextDungeon.subType == 2) && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(nextDungeon.ID))
							{
								num = nextDungeon.ID;
							}
						}
					}
				}
				if (num == -1)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						null,
						new string[2]
						{
							Name_UI.UI_ChapterChoose,
							Name_UI.UI_DungeonEntrance
						}
					});
				}
				else
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						null,
						new string[2]
						{
							Name_UI.UI_ChapterChoose,
							Name_UI.UI_DungeonEntrance
						}
					});
					HelperGotoUI.Go("11;" + num + ";0;1");
				}
			};
			break;
		case BeforeWorldDungeon.DailyDungeon:
			_gotoAction = () =>
			{
				Ctrl_DailyDungeon ctrlDailyDungeon = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_DailyDungeon>();
				if (ctrlDailyDungeon.GetDailyDungeonType() == 4)
				{
					int career = ctrlDailyDungeon.GetDailyDungeonCareer();
					Action action2 = () =>
					{
						ctrlDailyDungeon.RP_EnterCareerDungeon(career);
					};
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						action2,
						new string[1] { Name_UI.UI_CareerDungeon }
					});
				}
				else
				{
					Action action3 = () =>
					{
						ctrlDailyDungeon.RP_EnterActivity((int)MonoSingleton<WorldSceneMgr>.Get().beforeDailyType);
					};
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						action3,
						new string[1] { Name_UI.UI_DailyDungeon }
					});
				}
			};
			break;
		case BeforeWorldDungeon.TowerDungeon:
			_gotoAction = () =>
			{
				Action action2 = () =>
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_Train });
				};
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.NoAnim,
					action2,
					new string[1] { Name_UI.UI_Tower }
				});
			};
			break;
		case BeforeWorldDungeon.BossDungeon:
			_gotoAction = () =>
			{
				int type = (int)MonoSingleton<WorldSceneMgr>.Get().beforeDailyType;
				if (GLMisc.IsDailyBossDifficulty(type))
				{
					Action action2 = () =>
					{
						MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DailyBossEntrance });
						Singleton<SignalManager>.Get().Find<Signal_DialyBoss_Enter>()?.Invoke(type, -1);
					};
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						action2,
						new string[1] { Name_UI.UI_DailyBoss }
					});
				}
				else
				{
					Action action3 = () =>
					{
						Singleton<SignalManager>.Get().Find<Signal_DialyBoss_EnterType>()?.Invoke(type);
					};
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						action3,
						new string[1] { Name_UI.UI_DailyBoss }
					});
				}
			};
			break;
		case BeforeWorldDungeon.RogueDungeon:
			_gotoAction = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>().SwitchRogueEvent();
				Singleton<RogueManager>.Get().DoBattleEndAction();
			};
			break;
		case BeforeWorldDungeon.AbyssDungeon:
			_gotoAction = () =>
			{
				Action action2 = () =>
				{
					MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>().ResumeAbyssArea();
				};
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.NoAnim,
					action2,
					new string[2]
					{
						Name_UI.UI_Abyss,
						Name_UI.UI_AbyssArea
					}
				});
			};
			break;
		case BeforeWorldDungeon.ActivityDungeon:
			_gotoAction = () =>
			{
				ActivityCharacterModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterModel>();
				CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(model.ActivityId);
				if (commonActivityData == null || commonActivityData.IsExpired)
				{
					model.Reset();
					CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
					{
						if (MonoSingleton<UIMgr>.Valid() && GLMisc.InCity())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
						}
					});
				}
				else
				{
					model.SetDefaultCurrent();
					int num = -1;
					if (MonoSingleton<DungeonSwitchMgr>.Valid())
					{
						DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
						if (dungeonContext != null && dungeonContext.DungeonGameData != null)
						{
							GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(dungeonContext.DungeonGameData);
							if (nextDungeon != null)
							{
								GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(dungeonContext.DungeonGameData.ID);
								GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(nextDungeon.ID);
								if (data != null && data2 != null && data.autoNextTeam == 1 && (nextDungeon.subType == 1 || nextDungeon.subType == 2) && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(nextDungeon.ID))
								{
									num = nextDungeon.ID;
								}
							}
						}
					}
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						null,
						new string[2]
						{
							Name_UI.UI_ActivityCharacter,
							Name_UI.UI_ActivityDungeonEntrance
						}
					});
					if (num != -1)
					{
						HelperGotoUI.Go("11;" + num + ";0;1");
					}
				}
			};
			break;
		case BeforeWorldDungeon.BountyEventDungeon:
			_gotoAction = () =>
			{
				UI_Main uI = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
				if (uI != null)
				{
					if (uI.CurrentPage == 3)
					{
						return;
					}
					uI.CB_GotoPlayPage();
				}
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
				{
					UIOpenOption.NoAnim,
					null,
					new string[1] { Name_UI.UI_BountyEvent }
				});
			};
			break;
		case BeforeWorldDungeon.BuddyPlayDungeon:
			_gotoAction = () =>
			{
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_BuddyPlay });
			};
			break;
		case BeforeWorldDungeon.RotationDungeon:
			_gotoAction = () =>
			{
				CommonActivityData activatedData = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_ActivityEntrance>().GetActivatedData(EnumActivitySubType.Rotation);
				if (activatedData != null && activatedData.csvData != null)
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RotateActivity });
				}
			};
			break;
		case BeforeWorldDungeon.ActivityDungeonSup:
			_gotoAction = () =>
			{
				ActivityCharacterSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>();
				CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(model.ActivityId);
				if (commonActivityData == null || commonActivityData.IsExpired)
				{
					model.Reset();
					CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
					{
						if (MonoSingleton<UIMgr>.Valid() && GLMisc.InCity())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
						}
					});
				}
				else
				{
					model.SetDefaultCurrent();
					int num = -1;
					if (MonoSingleton<DungeonSwitchMgr>.Valid())
					{
						DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
						if (dungeonContext != null && dungeonContext.DungeonGameData != null)
						{
							GameData_Dungeon nextDungeon = DataMisc.GetNextDungeon(dungeonContext.DungeonGameData);
							if (nextDungeon != null)
							{
								GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(dungeonContext.DungeonGameData.ID);
								GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(nextDungeon.ID);
								if (data != null && data2 != null && data.autoNextTeam == 1 && (nextDungeon.subType == 1 || nextDungeon.subType == 2) && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(nextDungeon.ID))
								{
									num = nextDungeon.ID;
								}
							}
						}
					}
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_GotoUI>(new object[3]
					{
						UIOpenOption.NoAnim,
						null,
						new string[2]
						{
							Name_UI.UI_ActivityCharacterSup,
							Name_UI.UI_ActivityDungeonEntranceSup
						}
					});
					if (num != -1)
					{
						HelperGotoUI.Go("11;" + num + ";0;1");
					}
				}
			};
			break;
		case BeforeWorldDungeon.BossChallenge:
			_gotoAction = () =>
			{
				DungeonContext dungeonContext = MonoSingleton<DungeonSwitchMgr>.Get().GetDungeonContext();
				if (dungeonContext != null)
				{
					GameData_DungeonGeneralActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonGeneralActivity>(dungeonContext.DungeonId);
					if (data != null)
					{
						CommonActivityData mainActivity = Singleton<ActivityCharacterManager>.Get().GetMainActivity(data.activityId);
						if (mainActivity == null || mainActivity.IsExpired)
						{
							CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
							{
								if (MonoSingleton<UIMgr>.Valid() && GLMisc.InCity())
								{
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
								}
							});
						}
						else if (mainActivity.csvData.subType == 1001)
						{
							HelperGotoUI.Go($"{41};{mainActivity.csvData.ID};7");
						}
						else if (mainActivity.csvData.subType == 1002)
						{
							HelperGotoUI.Go($"{42};{mainActivity.csvData.ID};7");
						}
					}
				}
			};
			break;
		case BeforeWorldDungeon.Explore:
			_gotoAction = () =>
			{
				ActivityCharacterSupModel model = Singleton<DataModelManager>.Get().GetModel<ActivityCharacterSupModel>();
				CommonActivityData commonActivityData = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(model.ActivityId);
				if (commonActivityData == null || commonActivityData.IsExpired)
				{
					model.Reset();
					CommonUI.ShowConfirmTips(Localization.Get("UI_Activity_End"), Localization.Get("FloatText__serverCommonError"), () =>
					{
						if (MonoSingleton<UIMgr>.Valid() && GLMisc.InCity())
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
						}
					});
				}
				else
				{
					HelperGotoUI.Go($"{42};{model.ActivityId};8");
				}
			};
			break;
		case BeforeWorldDungeon.Eclipse:
			_gotoAction = () =>
			{
				MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_EclipseEntrance>();
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_EclipseEntrance });
			};
			break;
		default:
			_gotoAction = null;
			break;
		}
	}

	public void RetainProhibit()
	{
		_prohibitCount++;
		uiTrans_Prohibit.gameObject.SetActive(IsProhibit());
	}

	public void ReleaseProhibit()
	{
		_prohibitCount--;
		uiTrans_Prohibit.gameObject.SetActive(IsProhibit());
	}

	public bool IsProhibit()
	{
		return _prohibitCount > 0;
	}

	private void resetProhibit()
	{
		_prohibitCount = 0;
		uiTrans_Prohibit.gameObject.SetActive(value: false);
	}

	public void UIOpenCompleted()
	{
		UIBase topUI = GetTopUI(UIType.Window);
		if (topUI == null || topUI.PrefabName == Name_UI.UI_ShowGirl)
		{
			EnableSceneCamera(enabled: true);
		}
		else
		{
			EnableSceneCamera(enabled: false);
		}
	}

	public void UICloseCompleted(UIBase current, bool withAnim)
	{
		ProcessUIFeatureWhenClose(current, withAnim);
	}

	public void SetGotoAction(Action action)
	{
		_gotoAction = action;
	}

	public void UpUIDepth(UIBase in_ub)
	{
		if (!(in_ub == null))
		{
			UIPanel[] componentsInChildren = in_ub.GetComponentsInChildren<UIPanel>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].transform.localPosition -= new Vector3(0f, 0f, _UI_DEPTH_MODITY_TO_LAST_UI);
				componentsInChildren[i].depth += _UI_DEPTH_MODITY_TO_LAST_UI;
			}
		}
	}

	public void DownUIDepth(UIBase in_ub)
	{
		if (!(in_ub == null))
		{
			UIPanel[] componentsInChildren = in_ub.GetComponentsInChildren<UIPanel>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].transform.localPosition += new Vector3(0f, 0f, _UI_DEPTH_MODITY_TO_LAST_UI);
				componentsInChildren[i].depth -= _UI_DEPTH_MODITY_TO_LAST_UI;
			}
		}
	}

	public void LoadUITextureFromWeb(string in_uiname, string absPath, UITexture uiTex, bool b_isOverride = true)
	{
		if (string.IsNullOrEmpty(absPath))
		{
			return;
		}
		string uri = MonoSingleton<VGMain>.Get().CdnDomain + "/image/Vgame-R/" + absPath;
		Singleton<AssetsManager>.Get().LoadTextureFromWebOrCache(uri, (Texture2D tex) =>
		{
			if (tex != null)
			{
				if (!_dictUiWebTexture.ContainsKey(in_uiname))
				{
					List<Texture2D> value = new List<Texture2D> { tex };
					_dictUiWebTexture.Add(in_uiname, value);
				}
				else
				{
					List<Texture2D> list = _dictUiWebTexture.get_Item(in_uiname);
					if (!list.Contains(tex))
					{
						list.Add(tex);
					}
				}
				if (b_isOverride || uiTex.mainTexture == null)
				{
					uiTex.mainTexture = tex;
				}
				Singleton<SignalManager>.Get()?.Find<Signal_Net__DownLoadTextureResult>()?.Invoke(in_success: true, absPath, uiTex);
			}
			else
			{
				Singleton<SignalManager>.Get()?.Find<Signal_Net__DownLoadTextureResult>()?.Invoke(in_success: false, absPath, uiTex);
			}
		});
	}

	public void UpdateUISortiongLayer(UIBase mo_ub)
	{
		if (!(mo_ub == null))
		{
			string sortingLayerName = GetUISortingLayer(mo_ub.UIType).ToString();
			UIPanel component = mo_ub.GetComponent<UIPanel>();
			List<UIPanel> list = new List<UIPanel>();
			if (component != null)
			{
				component.useSortingOrder = true;
				component.sortingLayerName = sortingLayerName;
				UIPanel[] componentsInChildren = mo_ub.GetComponentsInChildren<UIPanel>(includeInactive: true);
				list.AddRange(componentsInChildren);
			}
			for (int i = 0; i < list.Count; i++)
			{
				list.get_Item(i).sortingLayerName = sortingLayerName;
			}
		}
	}

	public void UpdateUIDepth(UIBase mo_ub)
	{
		if (mo_ub == null)
		{
			return;
		}
		List<UIBase> list = new List<UIBase>();
		foreach (UIBase value in _dictUIs.Values)
		{
			list.Add(value);
		}
		list.Sort((UIBase x, UIBase y) =>
		{
			int uISortingLayer = (int)GetUISortingLayer(x.UIType);
			int uISortingLayer2 = (int)GetUISortingLayer(y.UIType);
			if (uISortingLayer != uISortingLayer2)
			{
				return uISortingLayer - uISortingLayer2;
			}
			if (x == mo_ub)
			{
				return 1;
			}
			return (y == mo_ub) ? (-1) : (x.DepthModifyNumber - y.DepthModifyNumber);
		});
		List<UIPanel> list2 = new List<UIPanel>();
		int num = 0;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			num += _UI_DEPTH_MODITY_TO_LAST_UI;
			list.get_Item(num2).DepthModifyNumber = num;
			list2.Clear();
			UIPanel component = list.get_Item(num2).GetComponent<UIPanel>();
			if (component != null)
			{
				component.transform.localPosition = new Vector3(0f, 0f, -list.get_Item(num2).DepthModifyNumber);
				UIPanel[] componentsInChildren = list.get_Item(num2).GetComponentsInChildren<UIPanel>(includeInactive: true);
				list2.AddRange(componentsInChildren);
			}
			if (list2.Count > 0)
			{
				list2.Sort((UIPanel x, UIPanel y) => x.depth - y.depth);
				for (int num3 = list2.Count - 1; num3 >= 0; num3--)
				{
					list2.get_Item(num3).depth -= list2.get_Item(0).depth;
					list2.get_Item(num3).depth += list.get_Item(num2).DepthModifyNumber;
				}
			}
		}
	}

	public void HideAttachedOverlay(UIBase ub, bool withAnim)
	{
		if (ub == null || !_dictOverlay.ContainsKey(ub.PrefabName))
		{
			return;
		}
		List<string> list = _dictOverlay.get_Item(ub.PrefabName);
		if (list != null)
		{
			for (int i = 0; i < list.Count; i++)
			{
				cmd_closeUI(list.get_Item(i), withAnim);
			}
		}
	}

	public void CloseUIUntil(string uiName)
	{
		if (_listWindow != null && !string.IsNullOrEmpty(uiName))
		{
			int num = _listWindow.Count - 1;
			while (num >= 0 && !(_listWindow.get_Item(num) == uiName))
			{
				cmd_closeUIAndSkipAnim(_listWindow.get_Item(num));
				num--;
			}
		}
	}

	private UIBase GetUI(string in_uiName)
	{
		if (_dictUIs.ContainsKey(in_uiName))
		{
			return _dictUIs.get_Item(in_uiName);
		}
		return null;
	}

	private CustomSortingLayer GetUISortingLayer(UIType uiType)
	{
		CustomSortingLayer result = CustomSortingLayer.Default;
		switch (uiType)
		{
		case UIType.Root:
		case UIType.Window:
			result = CustomSortingLayer.MainUI;
			break;
		case UIType.Overlay:
			result = CustomSortingLayer.OverlayUI;
			break;
		case UIType.Slide:
			result = CustomSortingLayer.SlideUI;
			break;
		case UIType.Float:
			result = CustomSortingLayer.FloatUI;
			break;
		case UIType.MajorPopup:
		case UIType.MinorPopup:
			result = CustomSortingLayer.PopupUI;
			break;
		case UIType.Transition:
			result = CustomSortingLayer.TransitionUI;
			break;
		case UIType.TopPopup:
			result = CustomSortingLayer.TopPopupUI;
			break;
		case UIType.MostTop:
			result = CustomSortingLayer.MostTopUI;
			break;
		}
		return result;
	}

	private void Callback_WorldLoadBegin(int id)
	{
		_loading = true;
		UIDrawCall.ReleaseInactive();
		ClearAllUI();
	}

	private void Callback_WorldLoadEnd(int id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		SetJoyStick(in_enable: false);
	}

	private void Callback_WorldLoadUI(int in_id, WorldSceneMgr.WorldSceneInitParam initParam)
	{
		_loading = false;
		resetProhibit();
		GameData_World data = Singleton<DataHub>.Get().GetData<GameData_World>(in_id);
		if (data != null)
		{
			SetJoyStick(in_enable: true);
			SwitchSceneUI(data.type);
		}
	}

	private void Callback_OrientationChange(DeviceOrientation orientation)
	{
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.IsVisible)
			{
				SafeAreaAlign[] componentsInChildren = dictUI.Value.gameObject.GetComponentsInChildren<SafeAreaAlign>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].SetSafeAreaAlign();
				}
			}
		}
	}

	private void cmd_openUIWithAnim(string in_uiName)
	{
		cmd_openUI(in_uiName, UIOpenOption.Complete, null);
	}

	private void cmd_openUIWithAnim(string in_uiName, string[] options)
	{
		cmd_openUI(in_uiName, UIOpenOption.Complete, options);
	}

	private void cmd_openUI(string in_uiName, UIOpenOption anim)
	{
		cmd_openUI(in_uiName, anim, null);
	}

	private void cmd_openUI(string uiName, UIOpenOption anim, string[] options)
	{
		GameTimer.ClearOnce(uiName + "Close", ignoreAction: false);
		if (_dictUIs.ContainsKey(uiName))
		{
			UIBase uIBase = _dictUIs.get_Item(uiName);
			if (uIBase != null)
			{
				if (uIBase.IsVisible)
				{
					ShowUI(uIBase, UIOpenOption.NoAnim, options);
					return;
				}
				cmd_uiCloseComplete(uiName);
			}
			else
			{
				_dictUIs.Remove(uiName);
			}
		}
		UIBase uIBase2 = LoadUI(uiName);
		if (uIBase2 != null)
		{
			_dictUIs.Add(uiName, uIBase2);
			UpdateUISortiongLayer(uIBase2);
			UpdateUIDepth(uIBase2);
			ShowUI(_dictUIs.get_Item(uiName), anim, options);
			Singleton<SignalManager>.Get().Find<Signal_World__LoadAndUnloadUI>()?.Invoke(uiName, in_load: true);
		}
	}

	private void cmd_closeUIWithAnim(string uiName)
	{
		cmd_closeUI(uiName, withAnim: true);
	}

	private void cmd_closeUIAndSkipAnim(string uiName)
	{
		cmd_closeUI(uiName, withAnim: false);
	}

	private void cmd_closeUI(string uiName, bool withAnim)
	{
		if (_dictUIs.ContainsKey(uiName))
		{
			UIBase mo_ui = _dictUIs.get_Item(uiName);
			HideUI(mo_ui, withAnim);
		}
	}

	public bool CloseTopUI()
	{
		if (GetTopUI(UIType.Window) != null)
		{
			CloseWindow();
			return true;
		}
		return false;
	}

	public bool IsInCityNoOtherOpenUI()
	{
		if (GetTopUI(UIType.Window) == null && _root == Name_UI.UI_Main)
		{
			return true;
		}
		return false;
	}

	public UIBase GetTopUI(UIType uiType, UIBase apart = null)
	{
		UIBase result = null;
		switch (uiType)
		{
		case UIType.Root:
			result = GetRootUI();
			break;
		case UIType.Window:
			result = GetTopWindow(apart);
			break;
		case UIType.MajorPopup:
			result = GetMajorPopup();
			break;
		case UIType.MinorPopup:
			result = GetTopMinorPopup(apart);
			break;
		}
		return result;
	}

	public UIBase GetTopOperableUI()
	{
		UIBase topUI = GetTopUI(UIType.MinorPopup);
		if (topUI == null)
		{
			topUI = GetTopUI(UIType.MajorPopup);
		}
		if (topUI == null)
		{
			topUI = GetTopUI(UIType.Window);
		}
		return topUI;
	}

	public UIBase GetTopUI()
	{
		UIBase result = null;
		List<UIBase> list = new List<UIBase>();
		foreach (UIBase value in _dictUIs.Values)
		{
			if (value != null && value.IsVisible)
			{
				list.Add(value);
			}
		}
		list.Sort((UIBase x, UIBase y) => (x.UIType == y.UIType) ? (y.DepthModifyNumber - x.DepthModifyNumber) : (y.UIType - x.UIType));
		if (list.Count > 0)
		{
			result = list.get_Item(0);
		}
		return result;
	}

	public void EnableCurrentSlide(bool enabled, bool withAnim)
	{
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (string.IsNullOrEmpty(_listSlide.get_Item(i).y) || !_dictUIs.ContainsKey(_listSlide.get_Item(i).y))
			{
				continue;
			}
			UIBase uIBase2 = _dictUIs.get_Item(_listSlide.get_Item(i).y);
			if (!(uIBase2 != null))
			{
				continue;
			}
			if (_listSlide.get_Item(i).x == uIBase.PrefabName)
			{
				if (enabled)
				{
					uIBase2.BackRefreshUI();
					uIBase2.ShowUIContent();
				}
				else
				{
					cmd_closeUI(_listSlide.get_Item(i).y, withAnim: false);
				}
			}
			else
			{
				uIBase2.HideUIContent();
			}
		}
	}

	private void AddUI(UIType uiType, string uiName)
	{
		switch (uiType)
		{
		case UIType.Root:
			ReplaceRoot(uiName);
			break;
		case UIType.Window:
			AddWindow(uiName);
			break;
		case UIType.MajorPopup:
			ReplaceMajorPopup(uiName);
			break;
		case UIType.MinorPopup:
			AddMinorPopup(uiName);
			break;
		case UIType.Overlay:
			AddOverlay(uiName);
			break;
		case UIType.Float:
			AddFloat(uiName);
			break;
		case UIType.Slide:
			ReplaceSlide(uiName);
			break;
		case UIType.Transition:
			AddTranst(uiName);
			break;
		case UIType.TopPopup:
			ReplaceTop(uiName);
			break;
		case UIType.MostTop:
			break;
		}
	}

	private void RemoveUI(UIType uiType, string uiName)
	{
		switch (uiType)
		{
		case UIType.Root:
			RemoveFromRoot(uiName);
			break;
		case UIType.Window:
			RemoveFromWindowList(uiName);
			break;
		case UIType.MajorPopup:
			RemoveFromMajorPopup(uiName);
			break;
		case UIType.MinorPopup:
			RemoveFromMinorPopupList(uiName);
			break;
		case UIType.Overlay:
			RemoveFromOverlayList(uiName);
			break;
		case UIType.Float:
			RemoveFromFloatList(uiName);
			break;
		case UIType.Slide:
			RemoveFromSlide(uiName);
			break;
		case UIType.Transition:
			RemoveFromTranstList(uiName);
			break;
		case UIType.TopPopup:
			RemoveFromTop(uiName);
			break;
		case UIType.MostTop:
			break;
		}
	}

	private void RemoveAllUI()
	{
		_root = string.Empty;
		_listWindow.Clear();
		_major = string.Empty;
		_listMinor.Clear();
		_listSlide.Clear();
		_listFloat.Clear();
		_listTranst.Clear();
		_top = string.Empty;
		foreach (KeyValuePair<string, List<string>> item in _dictOverlay)
		{
			if (item.Value != null)
			{
				item.Value.Clear();
			}
		}
		_dictOverlay.Clear();
		foreach (KeyValuePair<string, List<VecStrAction>> item2 in _dictBindPop)
		{
			if (item2.Value != null)
			{
				item2.Value.Clear();
			}
		}
		_dictBindPop.Clear();
	}

	private UIBase GetRootUI()
	{
		UIBase result = null;
		if (!string.IsNullOrEmpty(_root) && _dictUIs.ContainsKey(_root))
		{
			result = _dictUIs.get_Item(_root);
		}
		return result;
	}

	private UIBase GetTopWindow(UIBase apart = null)
	{
		UIBase result = null;
		if (_listWindow.Count > 0)
		{
			for (int i = 0; i < _listWindow.Count; i++)
			{
				string text = _listWindow.get_Item(i);
				if (apart != null && text == apart.PrefabName && i > 0)
				{
					string key = _listWindow.get_Item(i - 1);
					if (_dictUIs.ContainsKey(key))
					{
						result = _dictUIs.get_Item(key);
						break;
					}
				}
				if (i == _listWindow.Count - 1 && (apart == null || text != apart.PrefabName) && _dictUIs.ContainsKey(text))
				{
					result = _dictUIs.get_Item(text);
					break;
				}
			}
		}
		return result;
	}

	private UIBase GetMajorPopup()
	{
		UIBase result = null;
		if (!string.IsNullOrEmpty(_major) && _dictUIs.ContainsKey(_major))
		{
			result = _dictUIs.get_Item(_major);
		}
		return result;
	}

	private UIBase GetTopMinorPopup(UIBase apart = null)
	{
		UIBase result = null;
		if (_listMinor.Count > 0)
		{
			for (int num = _listMinor.Count - 1; num >= 0; num--)
			{
				string text = _listMinor.get_Item(num);
				if (_dictUIs.ContainsKey(text) && (apart == null || text != apart.PrefabName))
				{
					result = _dictUIs.get_Item(text);
					break;
				}
			}
		}
		return result;
	}

	private UIBase GetCurrentSlide()
	{
		UIBase result = null;
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (_listSlide.get_Item(i).x == uIBase.PrefabName && !string.IsNullOrEmpty(_listSlide.get_Item(i).y) && _dictUIs.ContainsKey(_listSlide.get_Item(i).y))
			{
				result = _dictUIs.get_Item(_listSlide.get_Item(i).y);
				break;
			}
		}
		return result;
	}

	private UIBase GetTopPopup()
	{
		UIBase result = null;
		if (!string.IsNullOrEmpty(_top) && _dictUIs.ContainsKey(_top))
		{
			result = _dictUIs.get_Item(_top);
		}
		return result;
	}

	private void ReplaceRoot(string uiName)
	{
		_root = uiName;
	}

	private void AddWindow(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			return;
		}
		for (int i = 0; i < _listWindow.Count; i++)
		{
			if (_listWindow.get_Item(i) == uiName)
			{
				_listWindow.RemoveAt(i);
				break;
			}
		}
		_listWindow.Add(uiName);
	}

	private void AddOverlay(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			return;
		}
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		if (uIBase != null)
		{
			if (!_dictOverlay.ContainsKey(uIBase.PrefabName))
			{
				_dictOverlay.Add(uIBase.PrefabName, new List<string>());
			}
			List<string> list = _dictOverlay.get_Item(uIBase.PrefabName);
			if (!list.Contains(uiName))
			{
				list.Add(uiName);
			}
		}
	}

	private void ReplaceMajorPopup(string uiName)
	{
		_major = uiName;
	}

	private void AddMinorPopup(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			return;
		}
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		if (uIBase != null)
		{
			if (!_dictBindPop.ContainsKey(uIBase.PrefabName))
			{
				_dictBindPop.Add(uIBase.PrefabName, new List<VecStrAction>());
			}
			List<VecStrAction> list = _dictBindPop.get_Item(uIBase.PrefabName);
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				if (list.get_Item(i).x == uiName)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Add(new VecStrAction(uiName, null));
			}
		}
		for (int j = 0; j < _listMinor.Count; j++)
		{
			if (_listMinor.get_Item(j) == uiName)
			{
				_listMinor.RemoveAt(j);
				break;
			}
		}
		_listMinor.Add(uiName);
	}

	private void ReplaceSlide(string uiName)
	{
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		if (uIBase != null)
		{
			bool flag = false;
			for (int i = 0; i < _listSlide.Count; i++)
			{
				if (_listSlide.get_Item(i).x == uIBase.PrefabName)
				{
					_listSlide.get_Item(i).y = uiName;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				_listSlide.Add(new VecStr2(uIBase.PrefabName, uiName));
			}
		}
		else
		{
			_listSlide.Add(new VecStr2(string.Empty, uiName));
		}
	}

	private void AddFloat(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			return;
		}
		for (int i = 0; i < _listFloat.Count; i++)
		{
			if (_listFloat.get_Item(i) == uiName)
			{
				_listFloat.RemoveAt(i);
				break;
			}
		}
		_listFloat.Add(uiName);
	}

	private void AddTranst(string uiName)
	{
		if (string.IsNullOrEmpty(uiName))
		{
			return;
		}
		for (int i = 0; i < _listTranst.Count; i++)
		{
			if (_listTranst.get_Item(i) == uiName)
			{
				_listTranst.RemoveAt(i);
				break;
			}
		}
		_listTranst.Add(uiName);
	}

	private void ReplaceTop(string uiName)
	{
		_top = uiName;
	}

	private void RemoveFromRoot(string uiName)
	{
		if (!string.IsNullOrEmpty(uiName) && _root == uiName)
		{
			_root = string.Empty;
		}
	}

	private void RemoveFromWindowList(string uiName)
	{
		for (int num = _listWindow.Count - 1; num >= 0; num--)
		{
			if (_listWindow.get_Item(num) == uiName)
			{
				_listWindow.RemoveAt(num);
				break;
			}
		}
	}

	private void RemoveFromMajorPopup(string uiName)
	{
		if (!string.IsNullOrEmpty(uiName) && _major == uiName)
		{
			_major = string.Empty;
		}
	}

	private void RemoveFromMinorPopupList(string uiName)
	{
		for (int num = _listMinor.Count - 1; num >= 0; num--)
		{
			if (_listMinor.get_Item(num) == uiName)
			{
				_listMinor.RemoveAt(num);
				break;
			}
		}
		UIBase uIBase = GetTopWindow();
		if (uIBase == null)
		{
			uIBase = GetRootUI();
		}
		if (!(uIBase != null) || !_dictBindPop.ContainsKey(uIBase.PrefabName))
		{
			return;
		}
		List<VecStrAction> list = _dictBindPop.get_Item(uIBase.PrefabName);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).x == uiName)
			{
				list.RemoveAt(i);
				break;
			}
		}
	}

	private void RemoveFromOverlayList(string uiName)
	{
		if (!string.IsNullOrEmpty(uiName))
		{
			UIBase uIBase = GetTopWindow();
			if (uIBase == null)
			{
				uIBase = GetRootUI();
			}
			if (uIBase != null && _dictOverlay.ContainsKey(uIBase.PrefabName))
			{
				_dictOverlay.get_Item(uIBase.PrefabName).Remove(uiName);
			}
		}
	}

	private void RemoveFromSlide(string uiName)
	{
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (!string.IsNullOrEmpty(uiName) && _listSlide.get_Item(i).y == uiName)
			{
				_listSlide.RemoveAt(i);
				break;
			}
		}
	}

	private void RemoveFromFloatList(string uiName)
	{
		for (int num = _listFloat.Count - 1; num >= 0; num--)
		{
			if (_listFloat.get_Item(num) == uiName)
			{
				_listFloat.RemoveAt(num);
				break;
			}
		}
	}

	private void RemoveFromTranstList(string uiName)
	{
		for (int num = _listTranst.Count - 1; num >= 0; num--)
		{
			if (_listTranst.get_Item(num) == uiName)
			{
				_listTranst.RemoveAt(num);
				break;
			}
		}
	}

	private void RemoveFromTop(string uiName)
	{
		if (!string.IsNullOrEmpty(uiName) && _top == uiName)
		{
			_top = string.Empty;
		}
	}

	private void OpenRootProcess(UIBase ub, UIOpenOption anim)
	{
		if (GetRootUI() != null)
		{
			CloseRoot();
		}
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenWindowProcess(UIBase ub, UIOpenOption anim)
	{
		AddUI(ub.UIType, ub.PrefabName);
		HideAllPop();
		bool withAnim = true;
		switch (anim)
		{
		case UIOpenOption.Complete:
		case UIOpenOption.NoStep:
			withAnim = true;
			RemoveOriMinorPop(ub);
			HideOriTopOverlay(ub, withAnim);
			ub.ShowBegin(withAnim: true, invisible: false, () =>
			{
				HideOriTopUI(ub);
			});
			break;
		case UIOpenOption.NoAnim:
			withAnim = false;
			RemoveOriMinorPop(ub);
			HideOriTopOverlay(ub, withAnim);
			ub.ShowBegin(withAnim: false, invisible: false, () =>
			{
				HideOriTopUI(ub);
			});
			break;
		case UIOpenOption.Ignore:
			withAnim = false;
			RemoveOriMinorPop(ub);
			HideOriTopOverlay(ub, withAnim);
			ub.ShowBegin(withAnim: false, invisible: true, () =>
			{
				HideOriTopUI(ub);
			});
			break;
		}
		EnableCurrentSlide(enabled: false, withAnim);
	}

	private void HideOriTopOverlay(UIBase ub, bool withAnim)
	{
		UIBase topWindow = GetTopWindow(ub);
		if (topWindow != null)
		{
			HideAttachedOverlay(topWindow, withAnim);
			return;
		}
		UIBase rootUI = GetRootUI();
		if (rootUI != null)
		{
			HideAttachedOverlay(rootUI, withAnim);
		}
	}

	private void HideOriTopUI(UIBase ub)
	{
		UIBase topWindow = GetTopWindow(ub);
		if (topWindow != null)
		{
			topWindow.HideUIContent();
			topWindow.Hide();
			return;
		}
		UIBase rootUI = GetRootUI();
		if (rootUI != null)
		{
			rootUI.HideUIContent();
			rootUI.Hide();
		}
	}

	private void RemoveOriMinorPop(UIBase ub)
	{
		if (!(ub == null) && _dictBindPop.ContainsKey(ub.PrefabName))
		{
			List<VecStrAction> list = _dictBindPop.get_Item(ub.PrefabName);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				cmd_closeUIAndSkipAnim(list.get_Item(num).x);
			}
			_dictBindPop.Remove(ub.PrefabName);
		}
	}

	private void OpenMajorPopupProcess(UIBase ub, UIOpenOption anim)
	{
		if (GetMajorPopup() != null)
		{
			CloseMajorPopup();
		}
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenMinorPopupProcess(UIBase ub, UIOpenOption anim)
	{
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenOverlayProcess(UIBase ub, UIOpenOption anim)
	{
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenSlideProcess(UIBase ub, UIOpenOption anim)
	{
		if (GetCurrentSlide() != null)
		{
			CloseSlide();
		}
		UIBase topWindow = GetTopWindow();
		if (topWindow != null)
		{
			topWindow.AttachSlide();
		}
		else
		{
			UIBase rootUI = GetRootUI();
			if (rootUI != null)
			{
				rootUI.AttachSlide();
			}
		}
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenFloatProcess(UIBase ub, UIOpenOption anim)
	{
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenTranstProcess(UIBase ub, UIOpenOption anim)
	{
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenTopProcess(UIBase ub, UIOpenOption anim)
	{
		UIBase topPopup = GetTopPopup();
		if (topPopup != null && topPopup != ub)
		{
			CloseTopPopup();
		}
		AddUI(ub.UIType, ub.PrefabName);
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void OpenMostTopProcess(UIBase ub, UIOpenOption anim)
	{
		switch (anim)
		{
		case UIOpenOption.NoAnim:
			ub.ShowBegin(withAnim: false);
			break;
		case UIOpenOption.Ignore:
			ub.ShowBegin(withAnim: false, invisible: true);
			break;
		default:
			ub.ShowBegin(withAnim: true);
			break;
		}
	}

	private void CloseRootProcess(UIBase ub, bool withAnim)
	{
		if (ub == null)
		{
			return;
		}
		RemoveUI(ub.UIType, ub.PrefabName);
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (_listSlide.get_Item(i).x == ub.PrefabName)
			{
				cmd_closeUI(_listSlide.get_Item(i).y, withAnim);
			}
		}
		if (!_dictBindPop.ContainsKey(ub.PrefabName))
		{
			return;
		}
		List<VecStrAction> list = _dictBindPop.get_Item(ub.PrefabName);
		for (int j = 0; j < list.Count; j++)
		{
			if (IsUIOpenedOrPrepareOpen(list.get_Item(j).x))
			{
				cmd_closeUI(list.get_Item(j).x, withAnim: false);
			}
		}
		list.Clear();
		_dictBindPop.Remove(ub.PrefabName);
	}

	private void CloseWindowProcess(UIBase ub, bool withAnim)
	{
		if (ub == null)
		{
			return;
		}
		RemoveUI(ub.UIType, ub.PrefabName);
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (_listSlide.get_Item(i).x == ub.PrefabName)
			{
				cmd_closeUI(_listSlide.get_Item(i).y, withAnim);
			}
		}
		if (_dictBindPop.ContainsKey(ub.PrefabName))
		{
			List<VecStrAction> list = _dictBindPop.get_Item(ub.PrefabName);
			for (int j = 0; j < list.Count; j++)
			{
				if (IsUIOpenedOrPrepareOpen(list.get_Item(j).x))
				{
					cmd_closeUI(list.get_Item(j).x, withAnim: false);
				}
			}
			list.Clear();
			_dictBindPop.Remove(ub.PrefabName);
		}
		UIBase topWindow = GetTopWindow(ub);
		if (topWindow != null)
		{
			if (_dictBindPop.ContainsKey(topWindow.PrefabName))
			{
				List<VecStrAction> list2 = _dictBindPop.get_Item(topWindow.PrefabName);
				for (int num = list2.Count - 1; num >= 0; num--)
				{
					if (_dictUIs.TryGetValue(list2.get_Item(num).x, out var value))
					{
						value.BackRefreshUI();
						value.Show();
						value.ShowBegin(withAnim);
						list2.get_Item(num).action?.Invoke();
					}
					else if (list2.get_Item(num).action != null)
					{
						cmd_openUI(list2.get_Item(num).x, (!withAnim) ? UIOpenOption.NoAnim : UIOpenOption.Complete);
						list2.get_Item(num).action?.Invoke();
					}
				}
			}
			topWindow.Show();
			topWindow.ShowBegin(withAnim);
		}
		else
		{
			UIBase rootUI = GetRootUI();
			if (rootUI != null)
			{
				if (_dictBindPop.ContainsKey(rootUI.PrefabName))
				{
					List<VecStrAction> list3 = _dictBindPop.get_Item(rootUI.PrefabName);
					for (int num2 = list3.Count - 1; num2 >= 0; num2--)
					{
						if (_dictUIs.TryGetValue(list3.get_Item(num2).x, out var value2))
						{
							value2.BackRefreshUI();
							value2.Show();
							value2.ShowBegin(withAnim);
							list3.get_Item(num2).action?.Invoke();
						}
						else if (list3.get_Item(num2).action != null)
						{
							cmd_openUI(list3.get_Item(num2).x, (!withAnim) ? UIOpenOption.NoAnim : UIOpenOption.Complete);
							list3.get_Item(num2).action?.Invoke();
						}
					}
				}
				rootUI.Show();
				rootUI.ShowBegin(withAnim);
			}
		}
		EnableCurrentSlide(enabled: true, withAnim);
		BackRefreshUI(ub);
		ChangeBlur(null);
	}

	private void CloseMajorPopupProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
		BackRefreshUI(ub);
	}

	private void CloseMinorPopupProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
		BackRefreshUI(ub);
	}

	private void CloseOverlayProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
	}

	private void CloseSlideProcess(UIBase ub, bool withAnim)
	{
		if (ub == null)
		{
			return;
		}
		string key = string.Empty;
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (_listSlide.get_Item(i).y == ub.PrefabName)
			{
				key = _listSlide.get_Item(i).x;
				break;
			}
		}
		RemoveUI(ub.UIType, ub.PrefabName);
		UIBase uIBase = _dictUIs.get_Item(key);
		if (uIBase != null)
		{
			uIBase.DiscardSlide();
		}
		BackRefreshUI(ub);
	}

	private void CloseFloatProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
	}

	private void CloseTranstProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
	}

	private void CloseTopProcess(UIBase ub, bool withAnim)
	{
		RemoveUI(ub.UIType, ub.PrefabName);
	}

	private void BackRefreshUI(UIBase ub, UIBase target = null)
	{
		UIBase topMinorPopup = GetTopMinorPopup(ub);
		if (topMinorPopup != null && topMinorPopup.IsVisible)
		{
			if (target == null || topMinorPopup == target)
			{
				topMinorPopup.BackRefreshUI();
			}
			return;
		}
		UIBase topWindow = GetTopWindow(ub);
		if (topWindow != null)
		{
			if (target == null || topWindow == target)
			{
				topWindow.BackRefreshUI();
				UIBase currentSlide = GetCurrentSlide();
				if (currentSlide != null)
				{
					currentSlide.BackRefreshUI();
				}
			}
			return;
		}
		UIBase rootUI = GetRootUI();
		if (rootUI != null && (target == null || rootUI == target))
		{
			rootUI.BackRefreshUI();
			UIBase currentSlide2 = GetCurrentSlide();
			if (currentSlide2 != null)
			{
				currentSlide2.BackRefreshUI();
			}
		}
	}

	private void CloseRoot()
	{
		UIBase rootUI = GetRootUI();
		if (rootUI != null)
		{
			cmd_closeUI(rootUI.PrefabName, withAnim: true);
		}
	}

	private void CloseWindow()
	{
		UIBase topUI = GetTopUI(UIType.Window);
		if (topUI != null)
		{
			cmd_closeUI(topUI.PrefabName, withAnim: true);
		}
	}

	private void CloseMajorPopup()
	{
		UIBase majorPopup = GetMajorPopup();
		if (majorPopup != null)
		{
			cmd_closeUI(majorPopup.PrefabName, withAnim: true);
		}
	}

	private void CloseSlide()
	{
		UIBase currentSlide = GetCurrentSlide();
		if (currentSlide != null)
		{
			cmd_closeUI(currentSlide.PrefabName, withAnim: true);
		}
	}

	private void CloseTopPopup()
	{
		UIBase topPopup = GetTopPopup();
		if (topPopup != null)
		{
			cmd_closeUI(topPopup.PrefabName, withAnim: true);
		}
	}

	private void cmd_closeOtherPop(string current)
	{
		for (int num = _listMinor.Count - 1; num >= 0; num--)
		{
			if (_listMinor.get_Item(num) != current && _dictUIs.ContainsKey(_listMinor.get_Item(num)))
			{
				cmd_closeUI(_listMinor.get_Item(num), withAnim: false);
			}
		}
		for (int num2 = _listFloat.Count - 1; num2 >= 0; num2--)
		{
			if (_listFloat.get_Item(num2) != current && _dictUIs.ContainsKey(_listFloat.get_Item(num2)))
			{
				cmd_closeUI(_listFloat.get_Item(num2), withAnim: false);
			}
		}
		for (int i = 0; i < _listSlide.Count; i++)
		{
			if (!string.IsNullOrEmpty(_listSlide.get_Item(i).y) && _listSlide.get_Item(i).y != current)
			{
				cmd_closeUI(_listSlide.get_Item(i).y, withAnim: false);
			}
		}
		if (!string.IsNullOrEmpty(_major) && _major != current)
		{
			cmd_closeUI(_major, withAnim: false);
		}
		if (!string.IsNullOrEmpty(_top) && _top != current)
		{
			cmd_closeUI(_top, withAnim: false);
		}
	}

	private void cmd_backHome()
	{
		if (_listWindow.Count > 0)
		{
			UIBase topUI = GetTopUI(UIType.Window);
			if (topUI != null)
			{
				cmd_closeUI(topUI.PrefabName, withAnim: false);
				cmd_backHome();
			}
			else
			{
				_listWindow.Clear();
			}
		}
	}

	public void cmd_hideNowShownUI()
	{
		HideNowShownUI();
		Callback_EnableWorldUI(enable: false);
		Singleton<SignalManager>.Get()?.Find<Signal_Flush_SystemEnableAllControlUI>()?.Invoke(enabled: false);
	}

	private void cmd_gotoUI(UIOpenOption option, Action finish, string[] uiList)
	{
		if (uiList == null || uiList.Length == 0)
		{
			return;
		}
		for (int i = 0; i < uiList.Length - 1; i++)
		{
			if (!string.IsNullOrEmpty(uiList[i]))
			{
				cmd_openUI(uiList[i], UIOpenOption.Ignore);
			}
		}
		cmd_openUI(uiList[uiList.Length - 1], option);
		finish?.Invoke();
	}

	private void cmd_uiCloseComplete(string uiName)
	{
		if (_dictUIs.ContainsKey(uiName))
		{
			UIBase uIBase = _dictUIs.get_Item(uiName);
			if (!(uIBase == null))
			{
				UnloadUI(uIBase);
				_dictUIs.Remove(uiName);
				FinishWaitAction(uiName);
				Singleton<SignalManager>.Get().Find<Signal_UI__CloseUICompletely>()?.Invoke(uIBase);
			}
		}
	}

	private void ClearAllUI()
	{
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.PrefabName != Name_UI.UI_Loading)
			{
				UnloadUI(dictUI.Value);
				list.Add(dictUI.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			_dictUIs.Remove(list.get_Item(i));
		}
		RemoveAllUI();
	}

	private void ClearAllUICmd()
	{
		_listUICmdInfo.Clear();
	}

	private UIBase LoadUI(string in_uiName)
	{
		UIBase uIBase = null;
		string uIPath_resource = GetUIPath_resource(in_uiName);
		UIBase uIBase2 = Singleton<AssetsManager>.Get().Load<GameObject>(uIPath_resource)?.GetComponent<UIBase>();
		if (uIBase2 != null)
		{
			uIBase = UnityEngine.Object.Instantiate(uIBase2);
			if (uIBase != null)
			{
				Vector3 localPosition = uIBase.transform.localPosition;
				Vector3 localScale = uIBase.transform.localScale;
				Quaternion localRotation = uIBase.transform.localRotation;
				uIBase.transform.parent = GetUIAddTo(uIBase.gameObject.layer);
				uIBase.transform.localRotation = localRotation;
				uIBase.transform.localScale = localScale;
				uIBase.transform.position = GetUIAnchorPosition(uIBase.AnchorPositon);
				uIBase.transform.localPosition += localPosition;
			}
		}
		return uIBase;
	}

	private void UnloadUI(UIBase mo_ui)
	{
		string prefabName = mo_ui.PrefabName;
		mo_ui.Term();
		UnityEngine.Object.Destroy(mo_ui.gameObject);
		if (_dictUiWebTexture.ContainsKey(prefabName))
		{
			List<Texture2D> list = _dictUiWebTexture.get_Item(prefabName);
			for (int i = 0; i < list.Count; i++)
			{
				if (!(list.get_Item(i) == null))
				{
					Singleton<AssetsManager>.Get().RemoveCacheTexture(list.get_Item(i).name);
					UnityEngine.Object.Destroy(list.get_Item(i));
				}
			}
			_dictUiWebTexture.Remove(prefabName);
		}
		Singleton<SignalManager>.Get().Find<Signal_World__LoadAndUnloadUI>()?.Invoke(mo_ui.PrefabName, in_load: false);
	}

	private void ShowUI(UIBase mo_ui, UIOpenOption anim, string[] options)
	{
		if (mo_ui != null)
		{
			if (mo_ui.IsVisible)
			{
				mo_ui.ParseOptions(options);
				mo_ui.RequestData();
				ProcessUIFeatureWhenOpen(mo_ui, anim);
				ChangeBlur(null);
			}
			else
			{
				mo_ui.Init();
				mo_ui.InitPage();
				mo_ui.ParseOptions(options);
				mo_ui.RequestData();
				mo_ui.Show();
				ProcessUIFeatureWhenOpen(mo_ui, anim);
				ChangeBlur(null);
			}
		}
	}

	private void HideUI(UIBase mo_ui, bool withAnim)
	{
		if (!(mo_ui == null))
		{
			if (mo_ui.CurrentPage >= 0 && mo_ui.CurrentPage < mo_ui.arrUIPage.Length)
			{
				mo_ui.arrUIPage[mo_ui.CurrentPage]?.Quit();
			}
			mo_ui.Hide();
			ChangeBlur(mo_ui);
			UIBase topUI = GetTopUI(UIType.Window, mo_ui);
			if (topUI == null || topUI.PrefabName == Name_UI.UI_ShowGirl)
			{
				EnableSceneCamera(enabled: true);
			}
			else
			{
				EnableSceneCamera(enabled: false);
			}
			mo_ui.ShowEnd(withAnim, clear: true);
		}
	}

	private void ProcessUIFeatureWhenOpen(UIBase ub, UIOpenOption anim)
	{
		if (!(ub == null))
		{
			switch (ub.UIType)
			{
			case UIType.Root:
				OpenRootProcess(ub, anim);
				break;
			case UIType.Window:
				OpenWindowProcess(ub, anim);
				break;
			case UIType.MajorPopup:
				OpenMajorPopupProcess(ub, anim);
				break;
			case UIType.MinorPopup:
				OpenMinorPopupProcess(ub, anim);
				break;
			case UIType.Overlay:
				OpenOverlayProcess(ub, anim);
				break;
			case UIType.Slide:
				OpenSlideProcess(ub, anim);
				break;
			case UIType.Float:
				OpenFloatProcess(ub, anim);
				break;
			case UIType.Transition:
				OpenTranstProcess(ub, anim);
				break;
			case UIType.TopPopup:
				OpenTopProcess(ub, anim);
				break;
			case UIType.MostTop:
				OpenMostTopProcess(ub, anim);
				break;
			}
		}
	}

	private void ProcessUIFeatureWhenClose(UIBase ub, bool withAnim)
	{
		if (!(ub == null))
		{
			switch (ub.UIType)
			{
			case UIType.Root:
				CloseRootProcess(ub, withAnim);
				break;
			case UIType.Window:
				CloseWindowProcess(ub, withAnim);
				break;
			case UIType.MajorPopup:
				CloseMajorPopupProcess(ub, withAnim);
				break;
			case UIType.MinorPopup:
				CloseMinorPopupProcess(ub, withAnim);
				break;
			case UIType.Overlay:
				CloseOverlayProcess(ub, withAnim);
				break;
			case UIType.Slide:
				CloseSlideProcess(ub, withAnim);
				break;
			case UIType.Float:
				CloseFloatProcess(ub, withAnim);
				break;
			case UIType.Transition:
				CloseTranstProcess(ub, withAnim);
				break;
			case UIType.TopPopup:
				CloseTopProcess(ub, withAnim);
				break;
			case UIType.MostTop:
				break;
			}
		}
	}

	private void AttachOverlay()
	{
	}

	private void ChangeBlur(UIBase apart)
	{
		List<UIBase> list = new List<UIBase>();
		foreach (UIBase value2 in _dictUIs.Values)
		{
			if (value2 != null && value2 != apart && value2.IsVisible && value2.gameObject.layer != 31 && value2.UIType != UIType.Slide && value2.UIType != UIType.Overlay)
			{
				list.Add(value2);
			}
		}
		list.Sort((UIBase x, UIBase y) => (x.UIType == y.UIType) ? (y.DepthModifyNumber - x.DepthModifyNumber) : (y.UIType - x.UIType));
		int num = -1;
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list.get_Item(num2).UseBlur)
			{
				num = num2;
				break;
			}
		}
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			int layer = ((num3 <= num) ? 7 : 8);
			Misc.SetLayer(list.get_Item(num3).gameObject, layer);
			UIBase currentSlide = GetCurrentSlide();
			if (currentSlide != null && currentSlide.gameObject.layer != 31)
			{
				Misc.SetLayer(currentSlide.gameObject, layer);
			}
			if (!_dictOverlay.ContainsKey(list.get_Item(num3).PrefabName))
			{
				continue;
			}
			List<string> list2 = _dictOverlay.get_Item(list.get_Item(num3).PrefabName);
			for (int num4 = 0; num4 < list2.Count; num4++)
			{
				if (_dictUIs.TryGetValue(list2.get_Item(num4), out var value) && value.gameObject.layer != 31)
				{
					Misc.SetLayer(value.gameObject, layer);
				}
			}
		}
		Camera uICamera = GetUICamera();
		if (uICamera != null)
		{
			uICamera.SetRenderFeatureActive("PPAfterRenderingTransparentsGaussianBlur", num >= 0);
			uICamera.SetRenderFeatureActive("FNAfterRenderingTransparentsClearDepth", num >= 0);
		}
	}

	private string GetUIPath_resource(string in_uiName)
	{
		return PATH_UI_PREFAB + in_uiName;
	}

	private void UpdateUICmd(bool flushAll)
	{
		if (_listUICmdInfo.Count == 0)
		{
			return;
		}
		int count = _listUICmdInfo.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			UICmdInfo uICmdInfo = _listUICmdInfo.get_Item(num);
			if (Time.realtimeSinceStartup - uICmdInfo.CommandReceiveSeconds < uICmdInfo.CommandDelaySeconds)
			{
				num++;
				continue;
			}
			_listUICmdInfo.RemoveAt(num);
			Delegate delegateFunc = GetDelegateFunc(uICmdInfo.FuncName);
			if ((object)delegateFunc != null)
			{
				try
				{
					delegateFunc.DynamicInvoke(uICmdInfo.Args);
				}
				catch (Exception ex)
				{
					Debug.LogError(ex.ToString() + " | " + uICmdInfo.FuncName);
				}
				if (uICmdInfo.EndCallBack != null)
				{
					uICmdInfo.EndCallBack();
				}
			}
			if (!flushAll)
			{
				break;
			}
		}
	}

	private void UpdateProgress()
	{
		if (_update)
		{
			if (_sceneManager == null)
			{
				_sceneManager = Singleton<GameSceneManager>.Get();
			}
			Singleton<SignalManager>.Get().Find<Signal_UI__ManualLoadingProg>()?.Invoke(_sceneManager.Progress);
		}
	}

	public void EnableSceneCamera(bool enabled)
	{
		if (MonoSingleton<VGMain>.Valid() && MonoSingleton<VGMain>.Get().MainCamera != null)
		{
			MonoSingleton<VGMain>.Get().MainCamera.enabled = enabled;
			Camera uICamera = GetUICamera();
			if (uICamera != null)
			{
				uICamera.SetRenderFeatureActive("PPBeforeRenderingOpaquesMain", enabled);
			}
		}
	}

	public void PlayBlurEffect()
	{
		int num = 0;
		foreach (KeyValuePair<string, UIBase> dictUI in _dictUIs)
		{
			if (dictUI.Value.UseBlur)
			{
				num++;
			}
		}
		if (num != 1 || !(uiProfile != null))
		{
			return;
		}
		for (int i = 0; i < uiProfile.components.Count; i++)
		{
			if (!(uiProfile.components.get_Item(i) is RFVolGaussianBlur))
			{
				continue;
			}
			RFVolGaussianBlur _radialBlurItem = (RFVolGaussianBlur)uiProfile.components.get_Item(i);
			float reduce = 0.25f;
			if (_radialBlurItem != null)
			{
				_radialBlurItem.blurRadius.value = 5f;
			}
			GameTimer.CreateOnce("PlayBlurEffect", 0.4f, (float delta, float total) =>
			{
				if (_radialBlurItem != null)
				{
					_radialBlurItem.blurRadius.value -= reduce;
				}
			}, () =>
			{
				if (_radialBlurItem != null)
				{
					_radialBlurItem.blurRadius.value = 5f;
				}
			});
		}
	}

	private Delegate GetDelegateFunc(string in_funcName)
	{
		switch (in_funcName)
		{
		case "UICmd_OpenUI":
			return new UICmd_OpenUI(cmd_openUIWithAnim);
		case "UICmd_OpenUIWithOption":
			return new UICmd_OpenUIWithOption(cmd_openUIWithAnim);
		case "UICmd_CloseUI":
			return new UICmd_CloseUI(cmd_closeUIWithAnim);
		case "UICmd_CloseUIAndSkipAnim":
			return new UICmd_CloseUIAndSkipAnim(cmd_closeUIAndSkipAnim);
		case "UICmd_UICloseComplete":
			return new UICmd_UICloseComplete(cmd_uiCloseComplete);
		case "UICmd_BackHome":
			return new UICmd_BackHome(cmd_backHome);
		case "UICmd_CloseOtherPop":
			return new UICmd_CloseOtherPop(cmd_closeOtherPop);
		case "UICmd_HideNowShownUI":
			return new UICmd_HideNowShownUI(cmd_hideNowShownUI);
		case "UICmd_GotoUI":
			return new UICmd_GotoUI(cmd_gotoUI);
		default:
		{
			UIBase uI = GetUI(UIBase.GetDelegateFuncUI(in_funcName));
			if (uI != null)
			{
				return uI.GetDelegateFunc(in_funcName);
			}
			return null;
		}
		}
	}
}
