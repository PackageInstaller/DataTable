using System;
using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MapRegionItem : UIBaseNode
{
	protected class UIB_UIN_MapRegionItem
	{
		public ExText textName { get; protected set; }

		public GameObject tags { get; protected set; }

		public ExToggle toggle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExText>("textName", out var value);
			textName = value;
			__binding.TryGetVariableValue<GameObject>("tags", out var value2);
			tags = value2;
			__binding.TryGetVariableValue<ExToggle>("toggle", out var value3);
			toggle = value3;
		}
	}

	private CfgRegionInstance _cfgRegion;

	private UIN_MapRegionTagGroup _tagGroup;

	protected UIB_UIN_MapRegionItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	public int regionCid => _cfgRegion.Id;

	public bool isOn
	{
		get
		{
			return ui.toggle.isOn;
		}
		set
		{
			ui.toggle.SetIsOnWithoutNotify(value);
		}
	}

	public bool isPlayerIn { get; private set; }

	public bool hasMainQuest { get; private set; }

	public bool hasSideQuest { get; private set; }

	public event Action<UIN_MapRegionItem> onSelected;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MapRegionItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_tagGroup = InitChildNode<UIN_MapRegionTagGroup>(ui.tags);
		ui.toggle.SetIsOnWithoutNotify(value: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		onSelected = null;
		ui.toggle.SetIsOnWithoutNotify(value: false);
	}

	protected override void AddUGUIListener()
	{
		ui.toggle.onValueChanged.AddListener(OnToggleValueChanged);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(CfgRegionInstance cfgRegion, int defaultSelectRegionCid, Dictionary<int, HashSet<int>> regionQuestMap)
	{
		_cfgRegion = cfgRegion;
		ui.textName.text = cfgRegion.Name;
		if (cfgRegion.Id == defaultSelectRegionCid)
		{
			ui.toggle.isOn = true;
		}
		CalcTags(regionQuestMap);
		_tagGroup.Show(isPlayerIn, hasMainQuest, hasSideQuest);
		gameObject.name = "RegionItem_" + _cfgRegion.Id;
	}

	private void CalcTags(Dictionary<int, HashSet<int>> regionQuestMap)
	{
		isPlayerIn = _cfgRegion.Id == (Singleton<GameplayAreaManager>.Instance.curSceneArea?.curRegionCid ?? 0);
		hasMainQuest = false;
		hasSideQuest = false;
		if (!regionQuestMap.TryGetValue(_cfgRegion.Id, out var value))
		{
			return;
		}
		foreach (int item in value)
		{
			if (TableCenter.quest.Get(item).Type == QuestType.Main)
			{
				hasMainQuest = true;
			}
			else
			{
				hasSideQuest = true;
			}
			if (hasMainQuest && hasSideQuest)
			{
				break;
			}
		}
	}

	private void OnToggleValueChanged(bool isOn)
	{
		if (isOn)
		{
			onSelected?.Invoke(this);
		}
		else
		{
			ui.toggle.SetIsOnWithoutNotify(value: true);
		}
	}
}
