using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI;

[CSPage("pagePamiMailView")]
public class PagePamiMailView : Page
{
	private const string IMG_HEADER = "img_header";

	private const string TEXT_HEADER = "txt_header";

	protected BinderWrap<string> p_headerImg;

	protected BinderWrap<string> p_headerText;

	private const string LETTER_LIST = "letter_list";

	private const string TEXT_VIEW_ANIM = "textView_anim";

	private const string MODULE_PAMI_TEXT_VIEW = "module_pami_text_view";

	protected LList p_letterList;

	protected Animation p_textViewAnim;

	protected ModulePamiLetterTextView p_letterTextView;

	protected TimerComponent p_timer;

	private const int HERO_AVATAR_INDEX = 2;

	protected int p_groupId;

	protected int p_guidId;

	protected List<PamiLetter> p_letters;

	protected TableComponent<CellPamiLetter> p_cellLetters;

	private const string RIGHT_AREA_NAME = "RightArea";

	private const string BOTTOM_GROUP_WITH_REPLY = "GroupWithReply";

	private const string BOTTOM_GROUP_WITHOUT_INTERACT = "GroupWithoutInteract";

	private string m_currentGroupName;

	private UIInputActionBinding m_inputActionBinding;

	public int selectedGuid => p_guidId;

	public override void BindComponent()
	{
		base.BindComponent();
		p_letterList = bind.GetComponent<LList>("letter_list");
		p_textViewAnim = bind.GetComponent<Animation>("textView_anim");
		p_headerImg = new BinderWrap<string>("img_header", bind);
		p_headerText = new BinderWrap<string>("txt_header", bind);
		p_letterTextView = AddModule<ModulePamiLetterTextView, GameObject>(this, bind.GetComponent<RectTransform>("module_pami_text_view").gameObject);
		p_timer = AddComponent<TimerComponent>();
	}

	public override void Created()
	{
		p_cellLetters = AddComponent<TableComponent<CellPamiLetter>>();
		LList lList = p_letterList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToLetterList));
		LList lList2 = p_letterList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Combine(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromLetterList));
	}

	public override void Destroy()
	{
		LList lList = p_letterList;
		lList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList.onAddHandler, new Action<GameObject, int, bool>(OnAddToLetterList));
		LList lList2 = p_letterList;
		lList2.onDeleteHandler = (Action<GameObject, int, bool>)Delegate.Remove(lList2.onDeleteHandler, new Action<GameObject, int, bool>(OnRemoveFromLetterList));
		base.Destroy();
	}

	public override void OnPreOpen()
	{
		CommonUIOptions<int> commonUIOptions = options as CommonUIOptions<int>;
		p_groupId = commonUIOptions.value;
		RefreshData(isRefresh: true);
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiLetterSync, OnDataSync);
		EventAdapter<EPamiStoreEvent>.instance.RegisterEvent(EPamiStoreEvent.PamiToDayChangedCheck, ChangeToDay);
		AudioManager.Play("Play_SFX_System_UI_PamiPost_Mail_Open");
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnGamepadNavigateLeft);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnGamepadNavigateRight);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnGamepadNavigateDown);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnGamepadNavigateUp);
		InputManager.AddKeyListener(EInputKeyType.ESubmit, OnGamepadSubmit);
		p_letterTextView.OnInteractiveStateChanged += RefreshBottomCutsGroup;
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		RefreshBottomCutsGroup();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnClose()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnGamepadNavigateLeft);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnGamepadNavigateRight);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateDown, OnGamepadNavigateDown);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateUp, OnGamepadNavigateUp);
		InputManager.RemoveKeyListener(EInputKeyType.ESubmit, OnGamepadSubmit);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		p_letterTextView.OnInteractiveStateChanged -= RefreshBottomCutsGroup;
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiLetterSync, OnDataSync);
		EventAdapter<EPamiStoreEvent>.instance.UnregisterEvent(EPamiStoreEvent.PamiToDayChangedCheck, ChangeToDay);
		p_timer.RemoveTimer("select");
		OnCloseCallback();
	}

	private void OnDataSync(EPamiStoreEvent eventName, VarList data)
	{
		RefreshData(isRefresh: false);
	}

	private void RefreshData(bool isRefresh)
	{
		TDPamiLetterGroup data = TDBaseTable<TDPamiLetterGroupTable, TDPamiLetterGroup, int>.GetData(p_groupId);
		ref BinderWrap<string> reference;
		object value;
		if (data.heroId != 0)
		{
			TDHeroClothing data2 = TDBaseTable<TDHeroClothingTable, TDHeroClothing, int>.GetData(data.heroId);
			reference = ref p_headerImg;
			if (data2 != null)
			{
				string[] avatarTexture = data2.avatarTexture;
				if (avatarTexture != null && avatarTexture.Length > 2)
				{
					value = data2.avatarTexture[2];
					goto IL_0065;
				}
			}
			value = string.Empty;
			goto IL_0065;
		}
		p_headerImg.value = ((data.icon != null && data.icon.Length != 0) ? data.icon[0] : "");
		goto IL_009a;
		IL_009a:
		p_headerText.value = data.name.value;
		Dictionary<int, PamiLetterGroup> pamiLetterGroups = StoreManager.GetStore<PamiStore>().GetPamiLetterGroups(data.categoryId);
		if (pamiLetterGroups == null || !pamiLetterGroups.TryGetValue(data.id, out var value2))
		{
			p_letters = null;
			p_guidId = 0;
			p_letterList.totalCount = 0;
			p_letterList.ReloadData();
			p_letterTextView.Clear();
			return;
		}
		p_letters = value2.letters;
		p_letterList.totalCount = p_letters.Count;
		p_letterList.ReloadData();
		if (p_letters.Count == 0)
		{
			p_guidId = 0;
			p_letterTextView.Clear();
			return;
		}
		int guid = p_letters.get_Item(0).guid;
		for (int i = 0; i < p_letters.Count; i++)
		{
			if (p_letters.get_Item(i).guid == p_guidId)
			{
				guid = p_guidId;
				break;
			}
		}
		SelectLetter(guid, isRefresh);
		EnsureGamepadSelectionAlive();
		return;
		IL_0065:
		reference.value = (string)value;
		goto IL_009a;
	}

	private void OnAddToLetterList(GameObject obj, int id, bool isAnim)
	{
		p_cellLetters.Spawn(obj, id).parent = this;
	}

	private void OnRemoveFromLetterList(GameObject obj, int id, bool isAnim)
	{
		p_cellLetters.Despawn(id);
	}

	public void SelectLetter(int selectedGuid, bool isRefresh, bool isChange = false)
	{
		if (p_letters == null)
		{
			return;
		}
		p_guidId = selectedGuid;
		for (int i = 0; i < p_letters.Count; i++)
		{
			CellPamiLetter cellByIndex = p_cellLetters.GetCellByIndex(i);
			PamiLetter pamiLetter = p_letters.get_Item(i);
			if (pamiLetter.guid == p_guidId)
			{
				cellByIndex.Refresh(pamiLetter, isSelected: true);
				if (isChange)
				{
					p_timer.RemoveTimer("select");
					p_textViewAnim.Stop();
					p_textViewAnim.Play("anim_PamiMail_view_change");
					AudioManager.Play("Play_SFX_System_UI_PamiPost_Mail_Open_Switchover");
					p_timer.AddTimerOnce("select", TextViewSelectAnim, 0.14f);
				}
				else
				{
					p_letterTextView.SetLetter(pamiLetter, isRefresh);
					AlignGamepadFocusToSelectedCell(cellByIndex);
				}
			}
			else
			{
				cellByIndex.Refresh(pamiLetter);
			}
		}
	}

	protected void TextViewSelectAnim(float interval)
	{
		foreach (PamiLetter p_letter in p_letters)
		{
			if (p_letter.guid == p_guidId)
			{
				p_letterTextView.SetLetter(p_letter, isRefresh: true);
				break;
			}
		}
	}

	public void ChangeToDay(EPamiStoreEvent eventName, VarList data)
	{
		UIManager.Close(name);
	}

	private void OnControlSchemeChange(BaseEventArgs _)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name) && InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.areaName != "Default")
		{
			UIPageAreaStateMachine.instance.ReplaceArea(m_inputActionBinding.runtimePageName, "Default");
		}
	}

	private void OnGamepadNavigateLeft(bool isPressed)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name) && isPressed && UIPageAreaStateMachine.instance.CurrentState is PageAreaState && ((PageAreaState)UIPageAreaStateMachine.instance.CurrentState).areaName == "RightArea")
		{
			UIPageAreaStateMachine.instance.ReplaceArea(m_inputActionBinding.runtimePageName, "Default");
		}
	}

	private void OnGamepadNavigateRight(bool isPressed)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name) && isPressed)
		{
			RefreshBottomCutsGroup();
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState && ((PageAreaState)UIPageAreaStateMachine.instance.CurrentState).areaName == "Default" && p_letterTextView.HasPendingReply() && p_letterTextView.IsReplyVisible())
			{
				UIPageAreaStateMachine.instance.ReplaceArea(m_inputActionBinding.runtimePageName, "RightArea");
			}
		}
	}

	private void RefreshBottomCutsGroup()
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name))
		{
			string text = (p_letterTextView.HasAnyInteractiveElement() ? "GroupWithReply" : "GroupWithoutInteract");
			string text2 = ((UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) ? pageAreaState.areaName : "Default");
			if (text != m_currentGroupName)
			{
				m_currentGroupName = text;
				m_inputActionBinding.SetBottomCutsGroupInitName(text, "Default", bDispatchEvent: true);
				m_inputActionBinding.SetBottomCutsGroupInitName(text, "RightArea", bDispatchEvent: true);
			}
			if (text2 == "RightArea" && (!p_letterTextView.HasPendingReply() || !p_letterTextView.IsReplyVisible()))
			{
				UIPageAreaStateMachine.instance.ReplaceArea(m_inputActionBinding.runtimePageName, "Default");
			}
		}
	}

	private void OnGamepadNavigateDown(bool isPressed)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name))
		{
		}
	}

	private void OnGamepadNavigateUp(bool isPressed)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name))
		{
		}
	}

	private void OnGamepadSubmit(bool isPressed)
	{
		if (!(UIManager.GetGroup(EUIGroup.Stack).top.name != name))
		{
			RefreshBottomCutsGroup();
		}
	}

	private void EnsureGamepadSelectionAlive()
	{
		if (InputManager.IsEnableGamePad && UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && !(pageAreaState.pageName != name))
		{
			EventSystem current = EventSystem.current;
			GameObject gameObject = ((current != null) ? current.currentSelectedGameObject : null);
			if (!(gameObject != null) || !gameObject.activeInHierarchy)
			{
				UIPageAreaStateMachine.instance.ReplaceArea(pageAreaState.pageName, pageAreaState.areaName, 0);
			}
		}
	}

	private void AlignGamepadFocusToSelectedCell(CellPamiLetter cell)
	{
		if (!InputManager.IsEnableGamePad || !(UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState) || pageAreaState.pageName != name || pageAreaState.areaName != "Default")
		{
			return;
		}
		LSelectable componentInChildren = cell.gameObject.GetComponentInChildren<LSelectable>(includeInactive: true);
		if (!(componentInChildren == null) && componentInChildren.isActiveAndEnabled && componentInChildren.interactable)
		{
			EventSystem current = EventSystem.current;
			if (!(current == null) && !(current.currentSelectedGameObject == componentInChildren.gameObject))
			{
				bool autoSubmitAfterNavigate = componentInChildren.AutoSubmitAfterNavigate;
				componentInChildren.SetAutoSubmitAfterNavigate(isEnabled: false);
				componentInChildren.Select();
				componentInChildren.SetAutoSubmitAfterNavigate(autoSubmitAfterNavigate);
			}
		}
	}
}
