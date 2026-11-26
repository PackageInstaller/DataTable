using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.MainCity;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMenuBgChange : UIModule
{
	protected const string IMG_RES = "img_res";

	protected const string TXT_RES_NAME = "txt_resName";

	protected const string ON_CLICK = "onClick";

	protected const string ACTIVE_TYPE = "activeType";

	protected const string TXT_TYPE = "txt_type";

	protected const string ON_CLICK_DEL = "onClick_del";

	protected const string ACTIVE_DEL = "activeDel";

	protected const string ACTIVE_LOCK = "activeLock";

	protected const string ACTIVE_COM = "activeCom";

	protected const string ACTIVE_HIGH = "activeHigh";

	protected const string TXT_LOCK = "txtLock";

	protected const string ACTIVE_STORY_LOCK = "activeStoryLock";

	protected LImageBinderWrap<string> m_imgRes;

	protected LTextMeshProUGUIBinderWrap<string> m_txtResName;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected GameObjectBinderWrapBool m_activeType;

	protected LTextMeshProUGUIBinderWrap<string> m_txtType;

	protected LButtonBinderWrap<UnityAction> m_onClickDel;

	protected GameObjectBinderWrapBool m_activeDel;

	protected GameObjectBinderWrapBool m_activeLock;

	protected GameObjectBinderWrapBool m_activeCom;

	protected GameObjectBinderWrapBool m_activeHigh;

	protected LTextMeshProUGUIBinderWrap<string> m_txtLock;

	protected GameObjectBinderWrapBool m_activeStoryLock;

	private int m_escBackgroundTableId;

	private Action<int> m_onClickCallback;

	private bool m_clickRegistered;

	private UnityAction m_onClickCell;

	private Action<int> m_onDelCallback;

	private bool m_delClickRegistered;

	private UnityAction m_onClickDelCell;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgRes = new LImageBinderWrap<string>("img_res", bind);
		m_txtResName = new LTextMeshProUGUIBinderWrap<string>("txt_resName", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_activeType = new GameObjectBinderWrapBool("activeType", bind);
		m_txtType = new LTextMeshProUGUIBinderWrap<string>("txt_type", bind);
		m_onClickDel = new LButtonBinderWrap<UnityAction>("onClick_del", bind);
		m_activeDel = new GameObjectBinderWrapBool("activeDel", bind);
		m_activeLock = new GameObjectBinderWrapBool("activeLock", bind);
		m_activeCom = new GameObjectBinderWrapBool("activeCom", bind);
		m_activeHigh = new GameObjectBinderWrapBool("activeHigh", bind);
		m_txtLock = new LTextMeshProUGUIBinderWrap<string>("txtLock", bind);
		m_activeStoryLock = new GameObjectBinderWrapBool("activeStoryLock", bind);
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
		if (m_clickRegistered)
		{
			m_onClick.Remove = m_onClickCell;
			m_clickRegistered = false;
		}
		if (m_delClickRegistered)
		{
			m_onClickDel.Remove = m_onClickDelCell;
			m_delClickRegistered = false;
		}
		m_activeHigh.Value = false;
		base.OnClose();
	}

	public void SetData(int escBackgroundTableId, bool isPlacedInSlot, bool showCom = true)
	{
		m_escBackgroundTableId = escBackgroundTableId;
		m_activeDel.Value = false;
		m_activeCom.Value = false;
		m_activeHigh.Value = false;
		m_activeLock.Value = false;
		m_activeStoryLock.Value = false;
		m_txtLock.Value = string.Empty;
		m_imgRes.Value = string.Empty;
		if (escBackgroundTableId <= 0)
		{
			return;
		}
		TDEscBackground data = TDBaseTable<TDEscBackgroundTable, TDEscBackground, int>.GetData(escBackgroundTableId, showErrorTips: false);
		if (data.id == escBackgroundTableId)
		{
			m_imgRes.Value = ModuleMenuBgChangeCommon.GetEscBackgroundResIconPath(data);
			m_txtResName.Value = data.name.value;
			m_activeType.Value = data.showType != 0;
			bool flag = MainMenuState.IsEscBackgroundRowUnlocked(data);
			m_activeStoryLock.Value = !flag;
			if (!flag)
			{
				m_txtLock.Value = GetLockTipWordsKey(data.resType);
			}
			m_activeDel.Value = isPlacedInSlot;
			m_activeCom.Value = showCom;
		}
	}

	public void SetListRuntimeState(bool isPlacedInSlot, bool highlightVisible)
	{
		m_activeDel.Value = isPlacedInSlot;
		m_activeHigh.Value = highlightVisible;
	}

	private static string GetLockTipWordsKey(int resType)
	{
		switch ((EMainMenuBgResType)resType)
		{
		case EMainMenuBgResType.Hero:
			return TDWordsTable.GetValue("ui_escbackground_10");
		case EMainMenuBgResType.Soul:
			return TDWordsTable.GetValue("ui_escbackground_11");
		case EMainMenuBgResType.HeroStoryCg:
		case EMainMenuBgResType.PetStoryCg:
			return TDWordsTable.GetValue("ui_escbackground_8");
		default:
			return string.Empty;
		}
	}

	public void SetCallback(Action<int> callback)
	{
		m_onClickCallback = callback;
		if (!m_clickRegistered)
		{
			if (m_onClickCell == null)
			{
				m_onClickCell = OnClickCell;
			}
			m_onClick.Add = m_onClickCell;
			m_clickRegistered = true;
		}
	}

	public void SetDelCallback(Action<int> callback)
	{
		m_onDelCallback = callback;
		if (!m_delClickRegistered)
		{
			if (m_onClickDelCell == null)
			{
				m_onClickDelCell = OnClickDelCell;
			}
			m_onClickDel.Add = m_onClickDelCell;
			m_delClickRegistered = true;
		}
	}

	private void OnClickCell()
	{
		if (m_activeDel.Value)
		{
			m_onDelCallback?.Invoke(m_escBackgroundTableId);
		}
		else
		{
			m_onClickCallback?.Invoke(m_escBackgroundTableId);
		}
	}

	private void OnClickDelCell()
	{
		m_onDelCallback?.Invoke(m_escBackgroundTableId);
	}

	public void SetResourceListHighlightVisible(bool visible)
	{
		m_activeHigh.Value = visible;
	}
}
