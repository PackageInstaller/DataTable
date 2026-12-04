using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIDevelopSetting : UIBaseWindow
{
	protected class UIB_UIDevelopSetting
	{
		public ExLoopVerticalScrollRect scroll { get; protected set; }

		public ExButton btnClose { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("scroll", out var value);
			scroll = value;
			__binding.TryGetVariableValue<ExButton>("btnClose", out var value2);
			btnClose = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIDevelopSetting",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_DevelopSettingCell> cells;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIDevelopSetting ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIDevelopSetting();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		cells = InitLoopScroll<UIN_DevelopSettingCell>(ui.scroll, OnCellChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		ShowView();
	}

	protected override void OnHide()
	{
		PlayerPrefs.Save();
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void ShowView()
	{
		ShowList();
	}

	private void ShowList()
	{
		int count = TableCenter.developSetting.DataList.Count;
		cells.RefillCells(count);
	}

	private void OnCellChanged(UIN_DevelopSettingCell item, int index)
	{
		CfgDevelopSetting cfg = TableCenter.developSetting.DataList.get_Item(index);
		item.Show(cfg, OnOpenCloseCfg);
	}

	private void OnOpenCloseCfg(bool isOn, CfgDevelopSetting cfg)
	{
		Singleton<DevelopSettingModule>.Instance.Save(cfg.Type, isOn);
	}
}
