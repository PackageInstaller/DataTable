using System;
using System.Threading.Tasks;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class VoidMessageResult : MessageResult
{
	public static readonly VoidMessageResult Instance = new VoidMessageResult();

	private VoidMessageResult()
	{
	}

	public override MessageResult GetFutureResult(Task task)
	{
		throw new NotImplementedException();
	}

	public override int GetMessageId()
	{
		throw new NotImplementedException();
	}

	public override SendPackage ToPackage()
	{
		throw new NotImplementedException();
	}
}
