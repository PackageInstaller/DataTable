using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_MallActivePanel : UIBaseNode
{
	protected class UIB_UIN_MallActivePanel
	{
		public RectTransform viewContainer { get; protected set; }

		public ExButton buttonFunc { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<RectTransform>("viewContainer", out var value);
			viewContainer = value;
			__binding.TryGetVariableValue<ExButton>("buttonFunc", out var value2);
			buttonFunc = value2;
		}
	}

	private CfgMallType cfgMallType;

	private UIEntityViewHelper entityHelper;

	protected UIB_UIN_MallActivePanel ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_MallActivePanel();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.buttonFunc.AddClickEvent(OnButtonFunction_Clicked);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		cfgMallType = null;
		ClearModel();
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

	public void Show(CfgMallType mallType)
	{
		cfgMallType = mallType;
		Show();
		if (string.IsNullOrEmpty(cfgMallType.BG))
		{
			LogGame.LogError($"MallType配置表 Id = {cfgMallType.Id}，推荐页的BG字段为空！！！");
		}
		else
		{
			ShowModel(cfgMallType.BG, ui.viewContainer);
		}
	}

	private void ShowModel(string assetPath, Transform parent)
	{
		if (entityHelper == null)
		{
			entityHelper = UIEntityViewHelper.NewFromPool();
		}
		entityHelper.ShowModel(assetPath, parent);
	}

	private void ClearModel()
	{
		entityHelper?.Put2Pool();
		entityHelper = null;
	}

	private void OnButtonFunction_Clicked()
	{
		NoticeModule.ShowDebugFloat("跳转逻辑尚未开发！！！");
	}
}
