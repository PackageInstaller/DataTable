using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UINewMemory : UIBaseWindow
{
	protected class UIB_UINewMemory
	{
		public GameObject panel_lcok { get; protected set; }

		public ExText condition_Text { get; protected set; }

		public ExText name_Text { get; protected set; }

		public GameObject panel_01 { get; protected set; }

		public ExLoopVerticalScrollRect groupList { get; protected set; }

		public ExRawImage image_Icon { get; protected set; }

		public ExButton button_Left { get; protected set; }

		public ExButton button_Right { get; protected set; }

		public ExButton btn_GroupList { get; protected set; }

		public ExButtonBack btn_HideGroupList { get; protected set; }

		public ExButton button_ShowDetail { get; protected set; }

		public GameObject unlock_Effect { get; protected set; }

		public GameObject topLeftBack { get; protected set; }

		public DynamicRedDotComponent dynamicRedDot { get; protected set; }

		public DynamicRedDotComponent listDynamicRedDot { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("panel_lcok", out var value);
			panel_lcok = value;
			__binding.TryGetVariableValue<ExText>("condition_Text", out var value2);
			condition_Text = value2;
			__binding.TryGetVariableValue<ExText>("name_Text", out var value3);
			name_Text = value3;
			__binding.TryGetVariableValue<GameObject>("panel_01", out var value4);
			panel_01 = value4;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("groupList", out var value5);
			groupList = value5;
			__binding.TryGetVariableValue<ExRawImage>("image_Icon", out var value6);
			image_Icon = value6;
			__binding.TryGetVariableValue<ExButton>("button_Left", out var value7);
			button_Left = value7;
			__binding.TryGetVariableValue<ExButton>("button_Right", out var value8);
			button_Right = value8;
			__binding.TryGetVariableValue<ExButton>("btn_GroupList", out var value9);
			btn_GroupList = value9;
			__binding.TryGetVariableValue<ExButtonBack>("btn_HideGroupList", out var value10);
			btn_HideGroupList = value10;
			__binding.TryGetVariableValue<ExButton>("button_ShowDetail", out var value11);
			button_ShowDetail = value11;
			__binding.TryGetVariableValue<GameObject>("unlock_Effect", out var value12);
			unlock_Effect = value12;
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value13);
			topLeftBack = value13;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("dynamicRedDot", out var value14);
			dynamicRedDot = value14;
			__binding.TryGetVariableValue<DynamicRedDotComponent>("listDynamicRedDot", out var value15);
			listDynamicRedDot = value15;
		}
	}

	public class PlotGroup : IReusableClass
	{
		public int cid;

		public bool unlock;

		public CfgSoulPlotGroup config;

		public SoulData soul;

		public uint MaxStore => 5u;

		public void OnReset()
		{
			cid = 0;
			unlock = false;
			config = null;
			soul = null;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UINewMemory",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private SoulData _curSoul;

	private int _curSelectGroupIndex;

	private List<PlotGroup> _groups = new List<PlotGroup>();

	private readonly HashSet<int> _unlockingGroups = new HashSet<int>();

	private LoopScrollAdapter<UIN_SoulPlotGroupItem> _groupList;

	private int _defaultSelectGroup;

	private bool _defaultShowDetail;

	private int _defaultSelectChapter;

	private int _curSelectGroup;

	private int _curSelectChapter;

	private Animation _groupListAnimation;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UINewMemory ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UINewMemory();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
		_groupList = InitLoopScroll<UIN_SoulPlotGroupItem>(ui.groupList, OnGroupItemChanged);
		_groupList.InitSelector(OnGroupItemSelected);
		_groupListAnimation = ui.groupList.GetComponent<Animation>();
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_SoulStory uD_SoulStory = data as UD_SoulStory;
		_curSoul = uD_SoulStory.soul;
		_defaultSelectGroup = uD_SoulStory.selectGroupId;
		_defaultSelectChapter = uD_SoulStory.selectChapterId;
		_defaultShowDetail = uD_SoulStory.showDetail;
		ReleaseGroups();
		if (TableCenter.soulPlotGroup.SoulIdMap.TryGetValue(_curSoul.cid, out var value))
		{
			int defaultSelect = 0;
			for (int i = 0; i < value.Count; i++)
			{
				PlotGroup plotGroup = ClassPool<PlotGroup>.Get();
				plotGroup.cid = value.get_Item(i);
				plotGroup.unlock = _curSoul.unlockPlotGroup.Contains(plotGroup.cid);
				plotGroup.config = TableCenter.soulPlotGroup.Get(plotGroup.cid);
				plotGroup.soul = _curSoul;
				if (plotGroup.unlock || !plotGroup.config.IsHide)
				{
					if (plotGroup.cid == uD_SoulStory.selectGroupId)
					{
						defaultSelect = i;
					}
					_groups.Add(plotGroup);
				}
				else
				{
					ClassPool<PlotGroup>.Put(plotGroup);
				}
			}
			_groupList.RefillCells(_groups.Count, defaultSelect);
		}
		ui.groupList.gameObject.SetActive(value: false);
		_defaultSelectGroup = 0;
		_defaultSelectChapter = 0;
		_defaultShowDetail = false;
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.button_Left.onClick.AddListener(OnLeftGroup);
		ui.button_Right.onClick.AddListener(OnRightGroup);
		ui.btn_GroupList.onClick.AddListener(ShowGroupList);
		ui.btn_HideGroupList.onClick.AddListener(HideGroupList);
		ui.button_ShowDetail.onClick.AddListener(ShowDetail);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<SoulData>(MsgEventType.NewMemoryChanged, OnNewMemoryChanged);
	}

	protected override void OnDispose()
	{
		ReleaseGroups();
		_curSoul = null;
	}

	private void ReleaseGroups()
	{
		foreach (PlotGroup group in _groups)
		{
			ClassPool<PlotGroup>.Put(group);
		}
		_groups.Clear();
	}

	private void OnGroupItemChanged(UIN_SoulPlotGroupItem item, int index)
	{
		PlotGroup plotGroup = _groups.get_Item(index);
		item.SetData(plotGroup.config);
		item.CheckRedPoint();
	}

	private void OnGroupItemSelected(int index, UIN_SoulPlotGroupItem item, bool isOn)
	{
		if (isOn)
		{
			_curSelectGroupIndex = index;
			PlotGroup plotGroup = _groups.get_Item(index);
			RefreshGroupPanel(plotGroup);
			if (_defaultShowDetail && _defaultSelectGroup == plotGroup.cid)
			{
				ShowDetail();
			}
			_curSelectGroup = plotGroup.cid;
			CheckRedPoint();
		}
	}

	private void OnLeftGroup()
	{
		if (_curSelectGroupIndex > 0)
		{
			_groupList.SetSelected(_curSelectGroupIndex - 1, isOn: true);
		}
	}

	private void OnRightGroup()
	{
		if (_curSelectGroupIndex < _groups.Count - 1)
		{
			_groupList.SetSelected(_curSelectGroupIndex + 1, isOn: true);
		}
	}

	private void ShowGroupList()
	{
		ui.groupList.gameObject.SetActive(value: true);
		ui.btn_HideGroupList.enabled = true;
		_groupListAnimation.get_Item("UINewMemory_GroupList").speed = 1f;
		_groupListAnimation.Play("UINewMemory_GroupList");
	}

	private void HideGroupList()
	{
		HideGroupListAsync().Forget();
	}

	private async UniTaskVoid HideGroupListAsync()
	{
		_groupListAnimation.get_Item("UINewMemory_GroupList").speed = -1f;
		_groupListAnimation.get_Item("UINewMemory_GroupList").time = _groupListAnimation.get_Item("UINewMemory_GroupList").length;
		_groupListAnimation.Play("UINewMemory_GroupList");
		ui.btn_HideGroupList.enabled = false;
		while (_groupListAnimation != null && _groupListAnimation.isPlaying)
		{
			await UniTask.DelayFrame(1);
		}
		if (isActive && ui.groupList != null)
		{
			ui.groupList.gameObject.SetActive(value: false);
		}
	}

	private void ShowDetail()
	{
		PlotGroup plotGroup = _groups.get_Item(_curSelectGroupIndex);
		if (plotGroup.unlock)
		{
			_curSelectGroup = plotGroup.cid;
			_curSelectChapter = 0;
			OpenUI<UINewStoryChapter>(UD_NewStoryChapter.Create(_curSoul, plotGroup.cid, _defaultSelectChapter));
		}
		else
		{
			NoticeModule.ShowNotice(20123);
		}
	}

	public void SelectChapter(int chapter)
	{
		_curSelectChapter = chapter;
	}

	private void CheckRedPoint()
	{
		ui.dynamicRedDot.Refresh(RedDotId.GirlNewMemoryGroup, _curSelectGroup);
		ui.listDynamicRedDot.Refresh(RedDotId.GirlNewMemory, _curSoul.cid);
	}

	private void OnNewMemoryChanged(SoulData soul)
	{
		if (soul == _curSoul)
		{
			PlotGroup plotGroup = ((_curSelectGroupIndex >= 0 && _curSelectGroupIndex < _groups.Count) ? _groups.get_Item(_curSelectGroupIndex) : null);
			bool flag = plotGroup != null && !plotGroup.unlock;
			for (int i = 0; i < _groups.Count; i++)
			{
				PlotGroup plotGroup2 = _groups.get_Item(i);
				plotGroup2.unlock = _curSoul.unlockPlotGroup.Contains(plotGroup2.cid);
			}
			_groupList.RefreshCells();
			if (flag && plotGroup.unlock)
			{
				RefreshGroupPanel(plotGroup);
				ui.unlock_Effect.SetActive(value: true);
			}
		}
	}

	private void RefreshGroupPanel(PlotGroup groupData)
	{
		SetRawImageTexture(ui.image_Icon, groupData.config.Icon_fullPath);
		ui.name_Text.text = groupData.config.Name;
		ui.panel_lcok.SetActive(!groupData.unlock);
		ui.unlock_Effect.SetActive(value: false);
		if (!groupData.unlock)
		{
			ui.condition_Text.text = groupData.config.UnlockDesc;
			if (Singleton<SoulModule>.Instance.CheckCanUnlockPlotGroup(groupData.cid))
			{
				UnlockGroup(groupData.cid).Forget();
			}
		}
		ui.button_Left.gameObject.SetActive(_curSelectGroupIndex > 0);
		ui.button_Right.gameObject.SetActive(_curSelectGroupIndex < _groups.Count - 1);
	}

	private async UniTaskVoid UnlockGroup(int groupCid)
	{
		if (!_unlockingGroups.Add(groupCid))
		{
			return;
		}
		try
		{
			await Singleton<SoulModule>.Instance.UnlockSlotGroup(groupCid);
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			_unlockingGroups.Remove(groupCid);
		}
	}
}
