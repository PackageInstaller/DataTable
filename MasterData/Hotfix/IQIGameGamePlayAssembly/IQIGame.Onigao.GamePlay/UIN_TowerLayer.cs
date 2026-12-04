using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_TowerLayer : UIBaseNode
{
	protected class UIB_UIN_TowerLayer
	{
		public ExImage image { get; protected set; }

		public ExText text_Num { get; protected set; }

		public GameObject commonItem { get; protected set; }

		public ExText textLayer { get; protected set; }

		public ExToggle towerLayer { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image", out var value);
			image = value;
			__binding.TryGetVariableValue<ExText>("text_Num", out var value2);
			text_Num = value2;
			__binding.TryGetVariableValue<GameObject>("commonItem", out var value3);
			commonItem = value3;
			__binding.TryGetVariableValue<ExText>("textLayer", out var value4);
			textLayer = value4;
			__binding.TryGetVariableValue<ExToggle>("towerLayer", out var value5);
			towerLayer = value5;
		}
	}

	private TowerLayerData _layerData;

	private UIN_OneItem _oneItem;

	protected UIB_UIN_TowerLayer ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_TowerLayer();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_oneItem = InitChildNode<UIN_OneItem>(ui.commonItem);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void Show(TowerLayerData data)
	{
		_layerData = data;
		RefreshView();
		Show();
	}

	private void RefreshView()
	{
		if (_layerData == null)
		{
			return;
		}
		CfgTowerFloor cfgData = _layerData.GetCfgData();
		SetImageSprite(ui.image, cfgData.Icon_fullPath);
		ui.textLayer.text = APIUITower.GetTowerLayerString(cfgData.Floor);
		if (cfgData.ClearReward.Count > 1)
		{
			int itemId = cfgData.ClearReward.get_Item(0);
			int itemNum = cfgData.ClearReward.get_Item(1);
			_oneItem.ShowWithComplete(itemId, itemNum, _layerData.IsPass());
			_oneItem.SetCustomClick((UIN_OneItem item) =>
			{
				OpenUI<UICommonRewardTips>(UD_UICommonRewardTips.Create(cfgData.ClearReward));
			});
		}
	}
}
