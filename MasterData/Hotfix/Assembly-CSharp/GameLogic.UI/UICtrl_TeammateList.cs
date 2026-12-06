using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_TeammateList : MonoBehaviour
{
	private readonly int _NUMBER_PER_LINE = 4;

	private readonly int STEP_X = 248;

	private readonly int STEP_Y = -385;

	private readonly int START_X = -372;

	private readonly int START_Y = -30;

	private static readonly float DELAY_RATE = 0.1f;

	public Transform uiTrans_addTo;

	public UIPanel uiPanel;

	private List<UIComponent_buddySelect> _listComponent = new List<UIComponent_buddySelect>();

	public bool IsInit => _listComponent.Count > 0;

	public void ShowComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			float delay = DELAY_RATE * (float)(i / _NUMBER_PER_LINE + i % _NUMBER_PER_LINE);
			_listComponent.get_Item(i).ShowComp(delay);
		}
	}

	public void HideComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).HideComp();
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
		GLMisc.ResetDraggablePanelPosition_vert(uiPanel);
	}

	public void RefreshData(List<Buddy> buddies, List<int> listLock, List<int> listUsed)
	{
		ClearComponent();
		UpdateUI(buddies, listLock, listUsed);
	}

	public void InTeam(Buddy[] standings)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			bool inTeam = false;
			bool opposed = false;
			for (int j = 0; j < standings.Length; j++)
			{
				if (standings[j] != null)
				{
					if (_listComponent.get_Item(i).ID == standings[j].ID)
					{
						inTeam = true;
						break;
					}
					if (_listComponent.get_Item(i).Oppo > 0 && _listComponent.get_Item(i).Oppo == standings[j].Data.opposed)
					{
						opposed = true;
						break;
					}
				}
			}
			_listComponent.get_Item(i).RefreshInTeam(inTeam);
			_listComponent.get_Item(i).RefreshOpposed(opposed);
		}
	}

	public void Select(Buddy select)
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (select != null && select.ID == _listComponent.get_Item(i).ID)
			{
				_listComponent.get_Item(i).RefreshSelect(select: true);
			}
			else
			{
				_listComponent.get_Item(i).RefreshSelect(select: false);
			}
		}
	}

	private void UpdateUI(List<Buddy> buddys, List<int> listLocked, List<int> listUsed)
	{
		for (int i = 0; i < buddys.Count; i++)
		{
			if (buddys.get_Item(i) == null)
			{
				continue;
			}
			bool locked = false;
			for (int j = 0; j < listLocked.Count; j++)
			{
				if (buddys.get_Item(i).ID == listLocked.get_Item(j))
				{
					locked = true;
					break;
				}
			}
			bool used = false;
			for (int k = 0; k < listUsed.Count; k++)
			{
				if (buddys.get_Item(i).ID == listUsed.get_Item(k))
				{
					used = true;
					break;
				}
			}
			CreateComponent(buddys.get_Item(i), locked, used);
		}
		CreateEmptyComponent(buddys.Count);
		RepositionComponent();
	}

	private void CreateComponent(Buddy buddy, bool locked, bool used)
	{
		if (buddy == null)
		{
			return;
		}
		UIComponent_buddySelect uIComponent = GLMisc.GetUIComponent<UIComponent_buddySelect>(Name_UIComponent.UIComponent_buddySelect, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_buddySelect + "_" + _listComponent.Count;
			uIComponent.RefreshData(buddy, locked, used, (UIComponent_buddySelect com) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_ClickBuddySelect>()?.Invoke(com.ID);
			}, (int id) =>
			{
				Singleton<SignalManager>.Get().Find<Signal_Flush_Team_ClickBuddyLongPress>()?.Invoke(id);
			});
			_listComponent.Add(uIComponent);
		}
	}

	private void CreateEmptyComponent(int totalCount)
	{
		int num = 0;
		num = Mathf.Max(Mathf.CeilToInt((float)totalCount / 4f), 3) * 4 - totalCount;
		for (int i = 0; i < num; i++)
		{
			UIComponent_buddySelect uIComponent = GLMisc.GetUIComponent<UIComponent_buddySelect>(Name_UIComponent.UIComponent_buddySelect, uiTrans_addTo);
			if (uIComponent == null)
			{
				break;
			}
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_buddySelect + "_" + _listComponent.Count + "(emptyNum" + i + ")";
			uIComponent.RefreshEmpty(-10 - i);
			_listComponent.Add(uIComponent);
		}
	}

	private void RepositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = START_X + i % _NUMBER_PER_LINE * STEP_X;
			zero.y = START_Y + i / _NUMBER_PER_LINE * STEP_Y;
			_listComponent.get_Item(i).transform.localPosition = zero;
		}
	}
}
