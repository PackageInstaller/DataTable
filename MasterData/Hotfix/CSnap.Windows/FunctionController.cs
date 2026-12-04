using CSnap.Client;
using CSnap.Core;
using CSnap.Setting;
using Model;
using cfg.common;

public class FunctionController : MonoSingleton<FunctionController>
{
	private ModelFunction _modelFunction;

	private ModelCommand _modelCommand;

	public void Refresh()
	{
		_modelFunction = ModelFacade4Lobby.GetModel<ModelFunction>();
		_modelCommand = ModelFacade4All.GetModel<ModelCommand>();
	}

	protected override void Dispose()
	{
	}

	public bool CheckFunctionOpen(FunctionConst.FunctionType id, bool showTips = false)
	{
		return CheckFunctionOpen((int)id, showTips);
	}

	public bool CheckFunctionOpen(int id, bool showTips = false)
	{
		if (_modelFunction.IsfunctionOpen(id) && !_modelFunction.IsfunctionGmClose(id))
		{
			return true;
		}
		if (!showTips)
		{
			return false;
		}
		FunctionOpen functionOpen = PbConfigManager.GetTables().TbFunctionOpen.Get(id);
		if (functionOpen == null)
		{
			return false;
		}
		if (functionOpen.UnopenedTips > 0)
		{
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips((ulong)functionOpen.UnopenedTips);
			return false;
		}
		string arg = string.Empty;
		if (LocalizationManager.Instance.TryGetLanguage((ulong)functionOpen.FunctionName, out var value))
		{
			arg = value;
		}
		string message = $"{arg}{LocalizationManager.Instance.GetLanguage(750uL)}";
		MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		return false;
	}

	public bool CheckFunctionOpen(int id, out FunctionOpen functionData, bool showTips = false)
	{
		functionData = _modelFunction.GetFunctionData(id);
		return CheckFunctionOpen(id, showTips);
	}

	public bool ShowFunctionBtn(int id)
	{
		if (_modelFunction.IsfunctionOpen(id) && !_modelFunction.IsfunctionGmClose(id))
		{
			return true;
		}
		return _modelFunction.GetFunctionData(id).Display;
	}

	public void ShowFunctionOpenEffect(int id)
	{
		if (_modelCommand.TryAddSingleCommand(CommandConst.CommandPriority.FunctionOpen, id))
		{
			ModelCommand.AddEasyCommand(CommandPool.Instance.GetCommand<CommandFuncOpenShow>().Init(id), CommandConst.CommandPriority.FunctionOpen);
		}
	}

	public void PlayFunctionOpenGuide(int functionId, int guideGroupId)
	{
		if (RuntimeSetting<GameSetting>.inst.enableGuide && _modelCommand.TryAddSingleCommand(CommandConst.CommandPriority.Guide, guideGroupId))
		{
			ModelCommand.AddGuideCommand(CommandPool.Instance.GetCommand<CommandPlayFunctionOpenGuide>().Init(functionId, guideGroupId), CommandConst.CommandPriority.Guide, 99);
		}
	}

	public void PlayFunctionCommonGuide(int guideGroupId)
	{
		if (RuntimeSetting<GameSetting>.inst.enableGuide && _modelCommand.TryAddSingleCommand(CommandConst.CommandPriority.Guide, guideGroupId))
		{
			ModelCommand.AddGuideCommand(CommandPool.Instance.GetCommand<CommandPlayGuide>().Init(guideGroupId), CommandConst.CommandPriority.Guide, 99);
		}
	}

	public void RecordFunctionOpen(int id)
	{
		_modelFunction.CS_FunctionOpenTipped(id);
	}
}
