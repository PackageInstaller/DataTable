using NetProtocol.Client;

namespace IQIGame.Onigao.GamePlay;

public readonly struct ItemUseResult
{
	public bool IsBlocked { get; }

	public CNetItem.UseItemResultData Response { get; }

	public bool IsSuccess
	{
		get
		{
			if (!IsBlocked)
			{
				return Response.IsSuccess;
			}
			return false;
		}
	}

	public bool IsFail
	{
		get
		{
			if (!IsBlocked)
			{
				return Response.IsFail;
			}
			return false;
		}
	}

	public bool IsCanceled
	{
		get
		{
			if (!IsBlocked)
			{
				return Response.IsCanceled;
			}
			return false;
		}
	}

	internal ItemUseResult(bool isBlocked, CNetItem.UseItemResultData response)
	{
		IsBlocked = isBlocked;
		Response = response;
	}
}
