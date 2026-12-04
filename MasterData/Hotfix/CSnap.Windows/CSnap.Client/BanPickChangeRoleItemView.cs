using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class BanPickChangeRoleItemView : AUIItemView
{
	private MonoBanPickChangeRoleItemView monoData;

	public const int MenuTypeAll = -1;

	private List<int> _menuToggles;

	private Dictionary<int, List<int>> _roleMap;

	private int _currentMenuType = -1;

	private CanvasGroup _rootCanvasGroup;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBanPickChangeRoleItemView>();
			Transform transform = monoData.transform;
			if (transform.childCount > 0)
			{
				_rootCanvasGroup = transform.GetChild(0).GetComponent<CanvasGroup>();
			}
		}
		_currentMenuType = -1;
		GenerateMenuList();
		GenerateRoleMap();
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().AddListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().AddListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().AddListener(OnAllyRoleSelectionChanged);
		Signals.Get<RoleTrialExpiredSignal>().AddListener(OnRoleExpired);
	}

	protected override void OnClear()
	{
		monoData.scrollCharacter.Clear();
		monoData.listBanPickWeaponTypeMenuItem.Clear();
		ClearRoleMap();
		Signals.Get<BanPickOnAllyRoleSelectionChangedSignal>().RemoveListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleConfirmedSignal>().RemoveListener(OnAllyRoleSelectionChanged);
		Signals.Get<BanPickOnAllyPickRoleCanceledSignal>().RemoveListener(OnAllyRoleSelectionChanged);
		Signals.Get<RoleTrialExpiredSignal>().RemoveListener(OnRoleExpired);
	}

	public void Show(bool playAnim)
	{
		UIUtils.SetActive(monoData.gameObject, flag: true);
		if (_rootCanvasGroup != null)
		{
			_rootCanvasGroup.blocksRaycasts = true;
		}
		GetRoleList(_currentMenuType, out var roles);
		monoData.scrollCharacter.UpdateScrollView(roles);
		if (playAnim)
		{
			PlayFadeInAnim();
		}
	}

	public void Hide(bool playAnim)
	{
		monoData.scrollCharacter.Clear();
		if (!playAnim)
		{
			UIUtils.SetActive(monoData.gameObject, flag: false);
			return;
		}
		PlayFadeOutAnim();
		if (_rootCanvasGroup != null)
		{
			_rootCanvasGroup.blocksRaycasts = false;
		}
	}

	private void GenerateMenuList()
	{
		if (_menuToggles != null)
		{
			_menuToggles.Clear();
			CollectionPool<List<int>, int>.Release(_menuToggles);
		}
		_menuToggles = CollectionPool<List<int>, int>.Get();
		_menuToggles.Clear();
		List<RoleType> dataList = PbConfigManager.GetTables().TbRoleType.DataList;
		_menuToggles.Add(-1);
		foreach (RoleType item in dataList)
		{
			_menuToggles.Add(item.Id);
		}
		RefreshToggles(reload: true);
	}

	private void GenerateRoleMap()
	{
		ClearRoleMap();
		_roleMap = CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Get();
	}

	private void ClearRoleMap()
	{
		if (_roleMap == null)
		{
			return;
		}
		foreach (List<int> value in _roleMap.Values)
		{
			value.Clear();
			CollectionPool<List<int>, int>.Release(value);
		}
		_roleMap.Clear();
		CollectionPool<Dictionary<int, List<int>>, KeyValuePair<int, List<int>>>.Release(_roleMap);
		_roleMap = null;
	}

	private void GetRoleList(int menuType, out List<int> roles)
	{
		if (_roleMap.TryGetValue(menuType, out roles))
		{
			return;
		}
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		roles = CollectionPool<List<int>, int>.Get();
		_roleMap.Add(menuType, roles);
		List<RoleBaseConfig> dataList = PbConfigManager.GetTables().TbRoleBase.DataList;
		List<(int, bool)> list = CollectionPool<List<(int, bool)>, (int, bool)>.Get();
		foreach (RoleBaseConfig item in dataList)
		{
			if (item.CareerName == menuType || menuType == -1)
			{
				bool roleAvailable = model.GetRoleAvailable(item.Id, out var _);
				list.Add((item.Id, roleAvailable));
			}
		}
		list.Sort(((int, bool) a, (int, bool) b) => (b.Item2 != a.Item2) ? b.Item2.CompareTo(a.Item2) : a.Item1.CompareTo(b.Item1));
		for (int num = 0; num < list.Count; num++)
		{
			roles.Add(list.get_Item(num).Item1);
		}
		list.Clear();
		CollectionPool<List<(int, bool)>, (int, bool)>.Release(list);
	}

	private void OnMenuSelected(int newIndex)
	{
		_currentMenuType = _menuToggles.get_Item(newIndex);
		RefreshToggles(reload: false);
		GetRoleList(_currentMenuType, out var roles);
		monoData.scrollCharacter.UpdateScrollView(roles);
	}

	private void RefreshToggles(bool reload)
	{
		for (int i = 0; i < _menuToggles.Count; i++)
		{
			int num = _menuToggles.get_Item(i);
			BanPickWeaponTypeMenuItem component;
			if (reload)
			{
				string templateName = ((num == -1) ? "ToggleAll" : "ToggleNormal");
				component = monoData.listBanPickWeaponTypeMenuItem.AddMultiItem(templateName).GetComponent<BanPickWeaponTypeMenuItem>();
			}
			else
			{
				component = monoData.listBanPickWeaponTypeMenuItem.GetItemByIndex(i).GetComponent<BanPickWeaponTypeMenuItem>();
			}
			component.OnSelectCallback = OnMenuSelected;
			component.UpdateCell(num, _currentMenuType, i);
		}
	}

	private void OnAllyRoleSelectionChanged(uint playerUid)
	{
		monoData.scrollCharacter.UpdateData();
	}

	private void OnRoleExpired(RoleExpiredData data)
	{
		GetRoleList(_currentMenuType, out var roles);
		monoData.scrollCharacter.UpdateScrollView(roles);
	}
}
