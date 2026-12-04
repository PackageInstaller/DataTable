using CSnap.Core;
using cfg.common;

namespace CSnap.Client;

public class CommandPlayFunctionOpenGuide : CommandPlayGuide
{
	private int _functionId;

	public override CommandType GetCommandType()
	{
		return CommandType.CommandPlayFunctionOpenGuide;
	}

	public CommandPlayFunctionOpenGuide Init(int functionId, int id, int step = 1)
	{
		_functionId = functionId;
		guideGroupId = id;
		stepId = step;
		return this;
	}

	protected override void OnGuideComplete(int groupId, bool force)
	{
		base.OnGuideComplete(groupId, force);
		FunctionOpen functionOpen = PbConfigManager.GetTables().TbFunctionOpen.Get(_functionId);
		if (functionOpen != null && functionOpen.OpenTips)
		{
			MonoSingleton<FunctionController>.Instance.RecordFunctionOpen(_functionId);
		}
	}
}
