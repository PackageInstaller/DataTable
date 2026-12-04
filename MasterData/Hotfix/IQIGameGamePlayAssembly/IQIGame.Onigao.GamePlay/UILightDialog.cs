using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILightDialog : UIEntityWindow
{
	protected class UIB_UILevelLightDialog
	{
		public GameObject msgItem { get; protected set; }

		public GameObject alertItem { get; protected set; }

		public GameObject battleMsgItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("msgItem", out var value);
			msgItem = value;
			__binding.TryGetVariableValue<GameObject>("alertItem", out var value2);
			alertItem = value2;
			__binding.TryGetVariableValue<GameObject>("battleMsgItem", out var value3);
			battleMsgItem = value3;
		}

		public virtual void StartBinding(GameObject __go)
		{
			ObjectBinding component = __go.GetComponent<ObjectBinding>();
			if (component != null)
			{
				InitBinding(component);
			}
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILightDialog",
		layer = EUILayer.Bottom,
		businessType = 1
	};

	protected UIItemPool<UINLightDialogItem> _dialogPool;

	private UIItemPool<UIAlertItem> _alertItemPool;

	protected UIItemPool<UINLightDialogItem> _battleDialogPool;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILevelLightDialog ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UILevelLightDialog();
		ui.StartBinding(gameObject);
	}

	protected override void OnInit()
	{
		ui.msgItem.SetActive(value: false);
		ui.alertItem.SetActive(value: false);
		ui.battleMsgItem.SetActive(value: false);
		_dialogPool = InitPool<UINLightDialogItem>(ui.msgItem);
		_alertItemPool = InitPool<UIAlertItem>(ui.alertItem);
		_battleDialogPool = InitPool<UINLightDialogItem>(ui.battleMsgItem);
	}

	protected override void OnShow(UIBaseData data)
	{
	}

	protected override void OnHide()
	{
	}

	public UINLightDialogItem CreateDialogItem()
	{
		return _dialogPool.GetOne();
	}

	public void PutPoolDialogItem(UINLightDialogItem item)
	{
		_dialogPool.HideOne(item);
	}

	public UINLightDialogItem CreateBattleDialogItem()
	{
		return _battleDialogPool.GetOne();
	}

	public void PutPoolBattleDialogItem(UINLightDialogItem item)
	{
		_battleDialogPool.HideOne(item);
	}

	public UIAlertItem CreateAlertItem()
	{
		return _alertItemPool.GetOne();
	}

	public void PutPoolAlertItem(UIAlertItem item)
	{
		_alertItemPool.HideOne(item);
	}

	protected override void OnDispose()
	{
	}
}
