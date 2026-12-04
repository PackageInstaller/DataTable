using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIMapIconIntroduce : UIBaseWindow
{
	protected class UIB_UIMapIconIntroduce
	{
		public ExButtonBack btnClose { get; protected set; }

		public ExButton btnClose2 { get; protected set; }

		public ExLoopVerticalScrollRect loopVerticalScrollRect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("btnClose", out var value);
			btnClose = value;
			__binding.TryGetVariableValue<ExButton>("btnClose2", out var value2);
			btnClose2 = value2;
			__binding.TryGetVariableValue<ExLoopVerticalScrollRect>("loopVerticalScrollRect", out var value3);
			loopVerticalScrollRect = value3;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIMapIconIntroduce",
		parentPath = "Map",
		layer = EUILayer.Normal
	};

	private LoopScrollAdapter<UIN_MapIconIntroduceItem> _iconListView;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIMapIconIntroduce ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIMapIconIntroduce();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_iconListView = InitLoopScroll<UIN_MapIconIntroduceItem>(ui.loopVerticalScrollRect, OnMapIconItemUpdate);
	}

	protected override void OnShow(UIBaseData data)
	{
		_iconListView.RefillCells(APIUIMap.IconIntroduceItems.Count);
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
		ui.btnClose.onClick.AddListener(Close);
		ui.btnClose2.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void OnMapIconItemUpdate(UIN_MapIconIntroduceItem cell, int index)
	{
		var (path, name) = APIUIMap.IconIntroduceItems.get_Item(index);
		cell.Show(path, name);
	}
}
