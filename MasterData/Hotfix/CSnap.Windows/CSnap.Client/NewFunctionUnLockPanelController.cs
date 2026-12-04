#define LOG_PUBLISH
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using ProtoObject;
using cfg.common;

namespace CSnap.Client;

public class NewFunctionUnLockPanelController : APanelController
{
	private enum UIStyle
	{
		Function,
		Activity
	}

	private MonoNewFunctionUnLockPanelController monoData;

	private int _funcId;

	private UIStyle _uiStyle;

	protected override void OnOpen()
	{
		if (Data == null)
		{
			CSnapLogInstance.Error("出现意外情况，传入参数为空");
		}
		else
		{
			NewFunctionUnLockParamData newFunctionUnLockParamData = (NewFunctionUnLockParamData)Data;
			_funcId = newFunctionUnLockParamData.funcOpenId;
			_uiStyle = (UIStyle)newFunctionUnLockParamData.uiStyle;
		}
		switch (_uiStyle)
		{
		case UIStyle.Function:
			RefreshUIByFunc();
			break;
		case UIStyle.Activity:
			RefreshUIByAct();
			break;
		}
	}

	protected override void OnClose()
	{
	}

	private void RefreshUIByFunc()
	{
		FunctionOpen functionOpen = PbConfigManager.GetTables().TbFunctionOpen.Get(_funcId);
		if (functionOpen == null)
		{
			CSnapLogInstance.Error("出现意外情况，读取配置为空");
			return;
		}
		if (functionOpen.OpenTips && functionOpen.GuideId <= 0)
		{
			MonoSingleton<FunctionController>.Instance.RecordFunctionOpen(_funcId);
		}
		monoData.txtFunctionName.SetTBText(functionOpen.FunctionName);
		UIUtils.SetImageAsync(functionOpen.UnlockIcon, monoData.imgIcon);
	}

	private void RefreshUIByAct()
	{
		ModelActivity model = ModelFacade4Lobby.GetModel<ModelActivity>();
		ActivityTable actTableInfo = model.GetActTableInfo(_funcId);
		if (actTableInfo == null)
		{
			CSnapLogInstance.Error("出现意外情况，读取配置为空");
			return;
		}
		monoData.txtFunctionName.SetTBText(actTableInfo.TitleId);
		UIUtils.SetImageAsync(actTableInfo.OpenIcon, monoData.imgIcon);
		model.Req_LookActivityFuncOpen(_funcId);
	}

	private void OnBtnCloseUIClick()
	{
		CloseUI();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoNewFunctionUnLockPanelController>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnCloseUI.onClick.AddListener(OnBtnCloseUIClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnCloseUI.onClick.RemoveListener(OnBtnCloseUIClick);
	}
}
