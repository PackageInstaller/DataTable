using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UITerminologyArchives : UIBaseWindow
{
	protected class UIB_UITerminologyArchives
	{
		public GameObject topLeftBack { get; protected set; }

		public GameObject panel_WithImage { get; protected set; }

		public GameObject panel_NoneImage { get; protected set; }

		public ExInputField inputField { get; protected set; }

		public ExButtonBack button_Cancel { get; protected set; }

		public GameObject empty { get; protected set; }

		public GameObject terminologyGroup { get; protected set; }

		public GameObject terminology { get; protected set; }

		public ExText text_TitleWithImage { get; protected set; }

		public ExText text_DescWithImage { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public ExText text_TitleNoneImage { get; protected set; }

		public ExText text_DescNoneImage { get; protected set; }

		public GameObject toggle_Top { get; protected set; }

		public ExText text_Search { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<GameObject>("panel_WithImage", out var value2);
			panel_WithImage = value2;
			__binding.TryGetVariableValue<GameObject>("panel_NoneImage", out var value3);
			panel_NoneImage = value3;
			__binding.TryGetVariableValue<ExInputField>("inputField", out var value4);
			inputField = value4;
			__binding.TryGetVariableValue<ExButtonBack>("button_Cancel", out var value5);
			button_Cancel = value5;
			__binding.TryGetVariableValue<GameObject>("empty", out var value6);
			empty = value6;
			__binding.TryGetVariableValue<GameObject>("terminologyGroup", out var value7);
			terminologyGroup = value7;
			__binding.TryGetVariableValue<GameObject>("terminology", out var value8);
			terminology = value8;
			__binding.TryGetVariableValue<ExText>("text_TitleWithImage", out var value9);
			text_TitleWithImage = value9;
			__binding.TryGetVariableValue<ExText>("text_DescWithImage", out var value10);
			text_DescWithImage = value10;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value11);
			image_Icon = value11;
			__binding.TryGetVariableValue<ExText>("text_TitleNoneImage", out var value12);
			text_TitleNoneImage = value12;
			__binding.TryGetVariableValue<ExText>("text_DescNoneImage", out var value13);
			text_DescNoneImage = value13;
			__binding.TryGetVariableValue<GameObject>("toggle_Top", out var value14);
			toggle_Top = value14;
			__binding.TryGetVariableValue<ExText>("text_Search", out var value15);
			text_Search = value15;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UITerminologyArchives",
		layer = EUILayer.Normal,
		blurType = UIBlurType.All
	};

	private readonly List<int> _groups = new List<int>();

	private readonly List<CfgTerminology> _terminologies = new List<CfgTerminology>();

	private ListScrollAdapter<UIN_TerminologyGroup> _groupAdapter;

	private ListScrollAdapter<UIN_Terminology> _terminologyAdapter;

	private int _currentGroupIndex;

	private int _currentTerminologyIndex;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UITerminologyArchives ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UITerminologyArchives();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_groupAdapter = InitListScroll<UIN_TerminologyGroup>(ui.terminologyGroup, OnGroupChanged);
		_groupAdapter.InitSelector(UnitSelectType.ByExToggle, OnGroupSelected);
		_terminologyAdapter = InitListScroll<UIN_Terminology>(ui.terminology, OnTerminologyChanged);
		_terminologyAdapter.InitSelector(UnitSelectType.ByExToggle, OnTerminologySelected);
	}

	protected override void OnShow(UIBaseData data)
	{
		_currentGroupIndex = 0;
		_currentTerminologyIndex = 0;
		ui.inputField.SetTextWithoutNotify(string.Empty);
		RefreshSearchState(isSearch: false);
		RefreshGroups();
	}

	protected override void OnHide()
	{
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
		ui.inputField.onValueChanged.AddListener(OnSearchValueChanged);
		ui.button_Cancel.onClick.AddListener(OnClickCancelSearch);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_terminologies.Clear();
	}

	private void RefreshGroups()
	{
		_groups.Clear();
		IReadOnlyList<int> groups = Singleton<TerminologyArchiveModule>.Instance.GetGroups();
		for (int i = 0; i < groups.Count; i++)
		{
			_groups.Add(groups.get_Item(i));
		}
		_currentGroupIndex = Mathf.Clamp(_currentGroupIndex, 0, _groups.Count - 1);
		_groupAdapter?.RefillCells(_groups.Count, _currentGroupIndex);
	}

	private void RefreshTerminologies()
	{
		_terminologies.Clear();
		int num = ((_groups.Count > 0) ? _groups.get_Item(_currentGroupIndex) : 0);
		string text = ui.inputField.text;
		IReadOnlyList<CfgTerminology> terminologies = Singleton<TerminologyArchiveModule>.Instance.GetTerminologies(num, text);
		for (int i = 0; i < terminologies.Count; i++)
		{
			_terminologies.Add(terminologies.get_Item(i));
		}
		_terminologies.Sort(CompareTerminology);
		bool flag = _terminologies.Count > 0;
		ui.empty.SetActive(!flag);
		ui.text_Search.text = APIUITerminologyArchives.GetEmptySearch(text);
		if (!flag)
		{
			_terminologyAdapter?.RefillCells(0);
			RefreshDetail(null);
		}
		else
		{
			_currentTerminologyIndex = Mathf.Clamp(_currentTerminologyIndex, 0, _terminologies.Count - 1);
			_terminologyAdapter?.RefillCells(_terminologies.Count, _currentTerminologyIndex);
		}
	}

	private int CompareTerminology(CfgTerminology terminologyA, CfgTerminology terminologyB)
	{
		bool flag = Singleton<TerminologyArchiveModule>.Instance.IsTerminologyRead(terminologyA.Id);
		bool flag2 = Singleton<TerminologyArchiveModule>.Instance.IsTerminologyRead(terminologyB.Id);
		if (flag != flag2)
		{
			if (!flag)
			{
				return -1;
			}
			return 1;
		}
		int num = terminologyA.Sort.CompareTo(terminologyB.Sort);
		if (num == 0)
		{
			return terminologyA.Id.CompareTo(terminologyB.Id);
		}
		return num;
	}

	private void RefreshDetail(CfgTerminology cfg)
	{
		if (cfg == null)
		{
			ui.panel_WithImage.SetActive(value: false);
			ui.panel_NoneImage.SetActive(value: false);
			return;
		}
		bool flag = !string.IsNullOrEmpty(cfg.Image);
		ui.panel_WithImage.SetActive(flag);
		ui.panel_NoneImage.SetActive(!flag);
		if (flag)
		{
			ui.text_TitleWithImage.text = cfg.Name;
			ui.text_DescWithImage.text = cfg.Describe;
			SetRawImageTexture(ui.image_Icon, cfg.Image_fullPath);
		}
		else
		{
			ui.text_TitleNoneImage.text = cfg.Name;
			ui.text_DescNoneImage.text = cfg.Describe;
		}
	}

	private void OnGroupChanged(UIN_TerminologyGroup item, int index)
	{
		int num = _groups.get_Item(index);
		bool islast = index == _groups.Count - 1;
		item.SetData(num, APIUITerminologyArchives.GetGroupName(num), islast);
	}

	private void OnGroupSelected(int index, UIN_TerminologyGroup item, bool isOn)
	{
		if (isOn)
		{
			_currentGroupIndex = index;
			_currentTerminologyIndex = 0;
			RefreshTerminologies();
		}
	}

	private void OnTerminologyChanged(UIN_Terminology item, int index)
	{
		item.SetData(_terminologies.get_Item(index));
	}

	private void OnTerminologySelected(int index, UIN_Terminology item, bool isOn)
	{
		if (isOn)
		{
			_currentTerminologyIndex = index;
			CfgTerminology cfgTerminology = _terminologies.get_Item(index);
			Singleton<TerminologyArchiveModule>.Instance.MarkRead(cfgTerminology.Id);
			RefreshDetail(cfgTerminology);
		}
	}

	private void OnSearchValueChanged(string value)
	{
		if (string.IsNullOrEmpty(ui.inputField.text))
		{
			OnClickCancelSearch();
			return;
		}
		RefreshSearchState(isSearch: true);
		_currentTerminologyIndex = 0;
		RefreshTerminologies();
	}

	private void OnClickCancelSearch()
	{
		RefreshSearchState(isSearch: false);
		ui.inputField.SetTextWithoutNotify(string.Empty);
		_currentTerminologyIndex = 0;
		RefreshTerminologies();
	}

	private void RefreshSearchState(bool isSearch)
	{
		ui.button_Cancel.SetActive(isSearch);
		ui.toggle_Top.SetActive(!isSearch);
	}
}
