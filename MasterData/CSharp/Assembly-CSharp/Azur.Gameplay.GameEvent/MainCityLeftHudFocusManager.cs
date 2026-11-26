using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Framework.Core;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Azur.Gameplay.GameEvent;

public class MainCityLeftHudFocusManager : BasePlay<EMainCityLeftHudFocusEvent>
{
	private Dictionary<EGamepadFocusTaskUI, bool> m_focusTaskUIIsActive = new Dictionary<EGamepadFocusTaskUI, bool>
	{
		{
			EGamepadFocusTaskUI.Task,
			false
		},
		{
			EGamepadFocusTaskUI.Achieve,
			false
		},
		{
			EGamepadFocusTaskUI.Journey,
			false
		},
		{
			EGamepadFocusTaskUI.Wish,
			false
		}
	};

	private bool m_isGamepadFocusTaskHUD;

	private GameObject m_previousFocusTaskUISelected;

	private List<LSelectable> m_focusTaskSelectables = new List<LSelectable>();

	private static readonly IReadOnlyDictionary<string, EGamepadFocusTaskUI> taskHudFocusModuleNames = new Dictionary<string, EGamepadFocusTaskUI>
	{
		{
			"moduleTask",
			EGamepadFocusTaskUI.Task
		},
		{
			"dungeonTask",
			EGamepadFocusTaskUI.Task
		},
		{
			"moduleJourney",
			EGamepadFocusTaskUI.Journey
		},
		{
			"moduleAchieve",
			EGamepadFocusTaskUI.Achieve
		},
		{
			"moduleWishTrace",
			EGamepadFocusTaskUI.Wish
		}
	};

	private bool m_isNewTaskActive;

	private RectTransform m_currentBackRect;

	public bool isNewTaskActive
	{
		get
		{
			return m_isNewTaskActive;
		}
		set
		{
			if (m_isNewTaskActive != value)
			{
				m_isNewTaskActive = value;
				EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
				if (activeFocusTaskUI != EGamepadFocusTaskUI.Max)
				{
					VarList varList = VarList.Get();
					varList.AddInt((int)activeFocusTaskUI);
					Dispatch(m_isNewTaskActive ? EMainCityLeftHudFocusEvent.DeActive : EMainCityLeftHudFocusEvent.Active, varList);
				}
			}
		}
	}

	protected override void OnCreate()
	{
		base.OnCreate();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.AddKeyListener(EInputKeyType.EMainInputFocusTaskHUD, OnFocusTaskHUD);
		InputManager.AddKeyListener(EInputKeyType.EBack, OnBack);
		AzurWorld.QuickItemMgr?.RegisterEvent(EQuickItemEvent.QuickItemBarShowOrHide, OnQuickItemBarUpdate);
	}

	protected override void OnDispose()
	{
		InputManager.ReleaseMouseControl(MouseControlSource.Gameplay, this);
		base.OnDispose();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		InputManager.RemoveKeyListener(EInputKeyType.EMainInputFocusTaskHUD, OnFocusTaskHUD);
		InputManager.RemoveKeyListener(EInputKeyType.EBack, OnBack);
		AzurWorld.QuickItemMgr?.UnregisterEvent(EQuickItemEvent.QuickItemBarShowOrHide, OnQuickItemBarUpdate);
	}

	public void TryActivateFocusTaskUI(EGamepadFocusTaskUI focusTaskUI)
	{
		if (!InputManager.IsEnableGamePad)
		{
			return;
		}
		EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
		m_focusTaskUIIsActive.set_Item(focusTaskUI, true);
		EGamepadFocusTaskUI activeFocusTaskUI2 = GetActiveFocusTaskUI();
		if (activeFocusTaskUI2 != EGamepadFocusTaskUI.Max && activeFocusTaskUI2 >= focusTaskUI)
		{
			if (activeFocusTaskUI != EGamepadFocusTaskUI.Max && activeFocusTaskUI != activeFocusTaskUI2)
			{
				VarList varList = VarList.Get();
				varList.AddInt((int)activeFocusTaskUI);
				Dispatch(EMainCityLeftHudFocusEvent.DeActive, varList);
			}
			VarList varList2 = VarList.Get();
			varList2.AddInt((int)activeFocusTaskUI2);
			Dispatch(EMainCityLeftHudFocusEvent.Active, varList2);
		}
	}

	public void DeactivateFocusTaskUI(EGamepadFocusTaskUI focusTaskUI)
	{
		EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
		m_focusTaskUIIsActive.set_Item(focusTaskUI, false);
		if (activeFocusTaskUI == focusTaskUI)
		{
			VarList varList = VarList.Get();
			varList.AddInt((int)activeFocusTaskUI);
			Dispatch(EMainCityLeftHudFocusEvent.DeActive, varList);
			EGamepadFocusTaskUI activeFocusTaskUI2 = GetActiveFocusTaskUI();
			if (activeFocusTaskUI2 != EGamepadFocusTaskUI.Max)
			{
				VarList varList2 = VarList.Get();
				varList2.AddInt((int)activeFocusTaskUI2);
				Dispatch(EMainCityLeftHudFocusEvent.Active, varList2);
			}
		}
	}

	private void OnFocusTaskHUD(bool _)
	{
		if (!InputManager.IsEnableGamePad || m_isGamepadFocusTaskHUD || AzurWorld.QuickItemMgr.isShowQuickItemBar || m_isNewTaskActive)
		{
			return;
		}
		CollectGamepadTaskHUDFocus(out var taskHUDFocusList);
		m_focusTaskSelectables.Clear();
		foreach (IGamepadTaskHUDFocus item in taskHUDFocusList)
		{
			item.GetNavigationSelectable(out var selectables);
			m_focusTaskSelectables.AddRange(selectables);
		}
		if (m_focusTaskSelectables.Count <= 0)
		{
			return;
		}
		int count = m_focusTaskSelectables.Count;
		if (count <= 0)
		{
			return;
		}
		if (count == 1)
		{
			m_focusTaskSelectables.get_Item(0).navigation = new Navigation
			{
				mode = Navigation.Mode.Explicit,
				selectOnUp = m_focusTaskSelectables.get_Item(0),
				selectOnDown = m_focusTaskSelectables.get_Item(0),
				selectOnLeft = null,
				selectOnRight = null
			};
		}
		else
		{
			for (int i = 0; i < m_focusTaskSelectables.Count; i++)
			{
				int index = (i - 1 + m_focusTaskSelectables.Count) % m_focusTaskSelectables.Count;
				int index2 = (i + 1) % m_focusTaskSelectables.Count;
				m_focusTaskSelectables.get_Item(i).navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnUp = m_focusTaskSelectables.get_Item(index),
					selectOnDown = m_focusTaskSelectables.get_Item(index2),
					selectOnLeft = null,
					selectOnRight = null
				};
			}
		}
		m_previousFocusTaskUISelected = EventSystem.current?.currentSelectedGameObject;
		EventSystem.current?.SetSelectedGameObject(m_focusTaskSelectables.get_Item(0)?.gameObject);
		if (UIManager.IsPageShowed("pageShortcutGuidePc"))
		{
			UIManager.ShowOrHide("pageShortcutGuidePc", showOrHide: false);
		}
		InputManager.OnUITriggerAxis(InputManager.EInputAxisType.EMainMoveMent, Vector2.zero);
		SingletonMono<InputManager>.Instance.IsGamepadFocus = true;
		m_isGamepadFocusTaskHUD = true;
		InputManager.SetCameraFollowMouse(isFollow: false, MouseControlSource.Gameplay, this);
		EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
		VarList varList = VarList.Get();
		varList.AddInt((int)activeFocusTaskUI);
		Dispatch(EMainCityLeftHudFocusEvent.OnFocus, varList);
	}

	private void OnBack(bool _)
	{
		UnFocusTaskHUD();
	}

	public void UnFocusTaskHUD()
	{
		if (!m_isGamepadFocusTaskHUD)
		{
			return;
		}
		if (UIManager.GetPage("pageShortcutGuidePc") != null && UIManager.IsPageHidden("pageShortcutGuidePc"))
		{
			UIManager.ShowOrHide("pageShortcutGuidePc", showOrHide: true);
		}
		SingletonMono<InputManager>.Instance.IsGamepadFocus = false;
		m_isGamepadFocusTaskHUD = false;
		InputManager.SetCameraFollowMouse(isFollow: true, MouseControlSource.Gameplay, this);
		foreach (LSelectable focusTaskSelectable in m_focusTaskSelectables)
		{
			focusTaskSelectable.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
		m_focusTaskSelectables.Clear();
		m_currentBackRect?.gameObject.SetActive(value: false);
		m_currentBackRect = null;
		EventSystem.current?.SetSelectedGameObject(m_previousFocusTaskUISelected);
		EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
		VarList varList = VarList.Get();
		varList.AddInt((int)activeFocusTaskUI);
		Dispatch(EMainCityLeftHudFocusEvent.OnUnFocus, varList);
	}

	private void CollectGamepadTaskHUDFocus(out List<IGamepadTaskHUDFocus> taskHUDFocusList)
	{
		taskHUDFocusList = new List<IGamepadTaskHUDFocus>();
		if (!(UIManager.GetPage("pageMainCity") is PageMainCity pageMainCity))
		{
			return;
		}
		foreach (KeyValuePair<string, EGamepadFocusTaskUI> taskHudFocusModuleName in taskHudFocusModuleNames)
		{
			UIModule uIModule = pageMainCity.moduleCtrl?.GetSubModule(taskHudFocusModuleName.Key)?.script;
			if (uIModule != null && uIModule.gameObject.activeInHierarchy && uIModule is IGamepadTaskHUDFocus gamepadTaskHUDFocus && gamepadTaskHUDFocus.CanGamepadFocus())
			{
				taskHUDFocusList.Add(gamepadTaskHUDFocus);
			}
		}
	}

	private EGamepadFocusTaskUI GetActiveFocusTaskUI()
	{
		using (IEnumerator<KeyValuePair<EGamepadFocusTaskUI, bool>> enumerator = m_focusTaskUIIsActive.Where((KeyValuePair<EGamepadFocusTaskUI, bool> pair) => pair.Value).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current.Key;
			}
		}
		return EGamepadFocusTaskUI.Max;
	}

	private void OnQuickItemBarUpdate(EQuickItemEvent quickItemEvent, VarList varList)
	{
		if (varList != null && varList.count != 0)
		{
			bool flag = varList.GetBool(0);
			EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
			if (activeFocusTaskUI != EGamepadFocusTaskUI.Max)
			{
				VarList varList2 = VarList.Get();
				varList2.AddInt((int)activeFocusTaskUI);
				EMainCityLeftHudFocusEvent eventEnum = (flag ? EMainCityLeftHudFocusEvent.DeActive : EMainCityLeftHudFocusEvent.Active);
				Dispatch(eventEnum, varList2);
			}
		}
	}

	public void SetSubmitKey(object obj, bool show)
	{
		SetKey(obj, EInputKeyType.ESubmit, show);
	}

	public void SetFocusKey(object obj, bool show)
	{
		SetKey(obj, EInputKeyType.EMainInputFocusTaskHUD, show);
	}

	private void SetKey(object obj, EInputKeyType inputKeyType, bool show)
	{
		if (GuideConst.InputKey2ActionMap.TryGetValue(inputKeyType, out var value))
		{
			show = show && InputManager.IsEnableGamePad && !AzurWorld.QuickItemMgr.isShowQuickItemBar && !m_isNewTaskActive;
			LuaShitManager.ShortCutManager.DoAction("setShortKeyActive", obj, value, show, LuaCallMode.Self);
		}
	}

	public void InitSubmitKey(object obj, int anchorType, RectTransform rect)
	{
		InitKey(obj, EInputKeyType.ESubmit, anchorType, rect, new Vector2(15f, 0f));
		SetSubmitKey(obj, show: false);
	}

	public void InitFocusKey(object obj, int anchorType, RectTransform rect, Vector2 offset = default(Vector2), float scale = 1f)
	{
		InitKey(obj, EInputKeyType.EMainInputFocusTaskHUD, anchorType, rect, offset, scale);
		SetFocusKey(obj, show: false);
	}

	public void ClearAllKey(object obj)
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", obj);
	}

	private void InitKey(object obj, EInputKeyType keyType, int anchorType, RectTransform rect, Vector2 offset = default(Vector2), float scale = 1f)
	{
		if (!(rect == null) && anchorType != 0 && GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", obj, value, anchorType, rect, offset, scale);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!InputManager.IsEnableGamePad)
		{
			UnFocusTaskHUD();
			return;
		}
		EGamepadFocusTaskUI activeFocusTaskUI = GetActiveFocusTaskUI();
		if (activeFocusTaskUI != EGamepadFocusTaskUI.Max)
		{
			VarList varList = VarList.Get();
			varList.AddInt((int)activeFocusTaskUI);
			Dispatch(EMainCityLeftHudFocusEvent.Active, varList);
		}
	}
}
