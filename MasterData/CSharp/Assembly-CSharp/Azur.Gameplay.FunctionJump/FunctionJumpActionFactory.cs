using Lens.Framework;

namespace Azur.Gameplay.FunctionJump;

public class FunctionJumpActionFactory
{
	private static int sID;

	private FunctionJumpActionFactory()
	{
	}

	public static FunctionJumpAction CreateAction(int functionId)
	{
		FunctionJumpAction functionJumpAction;
		switch (functionId)
		{
		case 30001:
			functionJumpAction = ClassManager.Get<CommonTaskFuncJumpAction>();
			break;
		case 30002:
			functionJumpAction = ClassManager.Get<FreshRandomTaskFuncJumpAction>();
			break;
		case 10001:
		case 10002:
		case 10003:
		case 10004:
		case 10005:
		case 10006:
		case 10007:
		case 10008:
		case 10009:
		case 20001:
		case 20002:
		case 40001:
		case 50001:
			functionJumpAction = ClassManager.Get<FunctionJumpAction>();
			break;
		case 40000:
			functionJumpAction = ClassManager.Get<MultiPlayerCityFuncJumpAction>();
			break;
		default:
			if (functionId > 40000 && functionId < 50000)
			{
				functionJumpAction = ClassManager.Get<FunctionJumpAction>();
				break;
			}
			return null;
		}
		if (functionJumpAction != null)
		{
			functionJumpAction.FunctionId = functionId;
			functionJumpAction.InitSID(NewSID());
		}
		return functionJumpAction;
	}

	public static int NewSID()
	{
		sID++;
		return sID;
	}

	public static void ResetSID()
	{
		sID = 0;
	}
}
