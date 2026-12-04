using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_HeroSortComponent : UIBaseNode
{
	protected class UIB_UIN_HeroSortComponent
	{
		public GameObject dropdown { get; protected set; }

		public ExToggle toggleIsAsc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("dropdown", out var value);
			dropdown = value;
			__binding.TryGetVariableValue<ExToggle>("toggleIsAsc", out var value2);
			toggleIsAsc = value2;
		}
	}

	public delegate void OnTheWayOfHeroSortChanged(HeroSortType sortType, bool isAsc);

	private UIN_CommonDropdown _dropdown;

	private IReadOnlyList<HeroSortType> _sortOptions;

	protected UIB_UIN_HeroSortComponent ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public HeroSortType sortType { get; private set; }

	public bool isAsc => ui.toggleIsAsc.isOn;

	public event OnTheWayOfHeroSortChanged onValueChanged;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_HeroSortComponent();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_dropdown = InitChildNode<UIN_CommonDropdown>(ui.dropdown, showFollowParent: true);
		_dropdown.onRadioValueChanged += OnDropdownValueChanged;
		_sortOptions = HeroListUtil.DefaultSortOptions;
		List<string> list = ListPool<string>.Get();
		foreach (HeroSortType sortOption in _sortOptions)
		{
			list.Add(APIUIHeroList.GetHeroSortTypeName(sortOption));
		}
		_dropdown.SetValues(list, isRadio: true);
		ListPool<string>.Put(list);
		sortType = HeroSortType.None;
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.toggleIsAsc.onValueChanged.AddListener(OnToggleIsAscValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnDropdownValueChanged(int index)
	{
		sortType = _sortOptions.get_Item(index);
		onValueChanged?.Invoke(sortType, ui.toggleIsAsc.isOn);
	}

	private void OnToggleIsAscValueChanged(bool isOn)
	{
		onValueChanged?.Invoke(sortType, isOn);
	}
}
