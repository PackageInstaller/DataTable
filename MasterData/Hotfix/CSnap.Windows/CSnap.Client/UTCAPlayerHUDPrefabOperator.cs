using Entitas;

namespace CSnap.Client;

public class UTCAPlayerHUDPrefabOperator : IUTCAMonoOperator<UTCAPlayerHUDPrefabCreateParam>, IUTCAMonoOperatorBase, IResetable
{
	public PlayerHudItem2D playerHudItem;

	public void Init()
	{
		playerHudItem.Init();
	}

	public void OperateMono(UTCAPlayerHUDPrefabCreateParam param)
	{
		if (param.Enable && playerHudItem.IsClose())
		{
			playerHudItem.Open();
		}
		else if (!param.Enable && !playerHudItem.IsClose())
		{
			playerHudItem.Close();
		}
	}

	public void Dispose()
	{
		ReleasePlayerHud();
	}

	public void Reset()
	{
	}

	protected void ReleasePlayerHud()
	{
		if (playerHudItem != null)
		{
			playerHudItem.Clear();
		}
	}
}
