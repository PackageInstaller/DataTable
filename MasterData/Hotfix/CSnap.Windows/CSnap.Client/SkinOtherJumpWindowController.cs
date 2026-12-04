using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class SkinOtherJumpWindowController : AWindowController
{
	private MonoSkinOtherJumpWindowController monoData;

	private UISkinData _skinData;

	private bool _isReturn;

	protected override void OnOpen()
	{
		_isReturn = Data == null;
		if (Data != null)
		{
			_skinData = Data as UISkinData;
		}
		_skinData.isReturn = _isReturn;
	}

	protected override void OnReset()
	{
		if (!IsOpenInHistory)
		{
			string screenIds = ((_skinData.uiType == 0) ? "RoleSkinPanelController" : "WeaponSkinPanelController");
			MonoSingleton<UIViewManager>.Instance.OpenScreen(screenIds, _skinData, "SkinOtherJumpWindowController");
		}
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoSkinOtherJumpWindowController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
