using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_ShowGirlList : MonoBehaviour
{
	private static readonly float DELAY_RATE = 0.1f;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	public UIGrid uiGrid;

	private List<UIComponent_showGirl> _listComponent = new List<UIComponent_showGirl>();

	private bool _show;

	private void Awake()
	{
		uiGrid.onCustomSort = (Transform x, Transform y) =>
		{
			UIComponent_showGirl component = x.GetComponent<UIComponent_showGirl>();
			UIComponent_showGirl component2 = y.GetComponent<UIComponent_showGirl>();
			if (component != null && component2 != null)
			{
				if (component.Seat >= 0 && component2.Seat >= 0)
				{
					return component.Seat - component2.Seat;
				}
				if (component.Seat >= 0)
				{
					return -1;
				}
				if (component2.Seat >= 0)
				{
					return 1;
				}
				return component.Buddy.ID - component2.Buddy.ID;
			}
			return 0;
		};
	}

	public void ShowComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			float num = DELAY_RATE * (float)i;
			_listComponent.get_Item(i).ShowComp(num + 0.2f);
		}
		_show = true;
	}

	public void HideComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).HideComp();
		}
		_show = false;
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
		GLMisc.ResetDraggablePanelPosition_hori(uiPanel);
	}

	public void RefreshData(List<Buddy> buddies)
	{
		ClearComponent();
		UpdateUI(buddies);
		HideComponent();
	}

	public void InTeam(Buddy[] standings)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			int seat = -1;
			for (int j = 0; j < standings.Length; j++)
			{
				if (standings[j] != null && _listComponent.get_Item(i).Buddy != null && _listComponent.get_Item(i).Buddy.ID == standings[j].ID)
				{
					seat = j;
					break;
				}
			}
			_listComponent.get_Item(i).RefreshInTeam(seat);
		}
		_listComponent.Sort((UIComponent_showGirl x, UIComponent_showGirl y) => uiGrid.onCustomSort(x.transform, y.transform));
		uiGrid.Reposition();
		if (!_show)
		{
			ShowComponent();
		}
	}

	public void Select(Buddy select)
	{
		if (select != null)
		{
			for (int i = 0; i < _listComponent.Count; i++)
			{
				if (select.ID == _listComponent.get_Item(i).Buddy.ID)
				{
					_listComponent.get_Item(i).RefreshSelect(enabled: true);
				}
				else
				{
					_listComponent.get_Item(i).RefreshSelect(enabled: false);
				}
			}
		}
		else
		{
			for (int j = 0; j < _listComponent.Count; j++)
			{
				_listComponent.get_Item(j).RefreshSelect(enabled: false);
			}
		}
	}

	private void UpdateUI(List<Buddy> buddys)
	{
		for (int i = 0; i < buddys.Count; i++)
		{
			if (buddys.get_Item(i) != null)
			{
				CreateComponent(buddys.get_Item(i));
			}
		}
	}

	private void CreateComponent(Buddy buddy)
	{
		if (buddy == null)
		{
			return;
		}
		UIComponent_showGirl uIComponent = GLMisc.GetUIComponent<UIComponent_showGirl>(Name_UIComponent.UIComponent_showGirl, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_showGirl + "_" + _listComponent.Count;
			uIComponent.RefreshData(buddy, (UIComponent_showGirl com) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_UI_ClickShowGirl>()?.Invoke(com.Buddy);
			});
			_listComponent.Add(uIComponent);
		}
	}
}
