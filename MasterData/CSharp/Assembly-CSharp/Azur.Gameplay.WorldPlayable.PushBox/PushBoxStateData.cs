namespace Azur.Gameplay.WorldPlayable.PushBox;

public class PushBoxStateData
{
	public string animBoxInit;

	public string animBoxRise;

	public string animBoxFloat;

	public string animBoxLeft;

	public string animBoxRight;

	public string animBoxForward;

	public string animBoxBack;

	public string animBoxStop;

	public string animBoxEnd;

	public string animBoxHit;

	public string animObstacleUp;

	public string animObstacleDown;

	public string animObstacleHitDown;

	public string animDesAppear;

	public string animDesDisappear;

	public void InitFromNode(string boxInit, string boxRise, string boxFloat, string boxLeft, string boxRight, string boxForward, string boxBack, string boxStop, string boxEnd, string boxHit, string obstacleUp, string obstacleDown, string obstacleHitDown, string desAppear, string desDisappear)
	{
		animBoxInit = boxInit;
		animBoxRise = boxRise;
		animBoxFloat = boxFloat;
		animBoxLeft = boxLeft;
		animBoxRight = boxRight;
		animBoxForward = boxForward;
		animBoxBack = boxBack;
		animBoxStop = boxStop;
		animBoxEnd = boxEnd;
		animBoxHit = boxHit;
		animObstacleUp = obstacleUp;
		animObstacleDown = obstacleDown;
		animObstacleHitDown = obstacleHitDown;
		animDesAppear = desAppear;
		animDesDisappear = desDisappear;
	}

	public string GetStateName(EBoxAnimState state)
	{
		return state switch
		{
			EBoxAnimState.None => animBoxInit, 
			EBoxAnimState.Rise => animBoxRise, 
			EBoxAnimState.Float => animBoxFloat, 
			EBoxAnimState.MoveLeft => animBoxLeft, 
			EBoxAnimState.MoveRight => animBoxRight, 
			EBoxAnimState.MoveForward => animBoxForward, 
			EBoxAnimState.MoveBack => animBoxBack, 
			EBoxAnimState.Stop => animBoxStop, 
			EBoxAnimState.End => animBoxEnd, 
			EBoxAnimState.Hit => animBoxHit, 
			_ => string.Empty, 
		};
	}

	public string GetStateName(EObstacleAnimState state)
	{
		return state switch
		{
			EObstacleAnimState.Up => animObstacleUp, 
			EObstacleAnimState.Down => animObstacleDown, 
			EObstacleAnimState.HitDown => animObstacleHitDown, 
			_ => string.Empty, 
		};
	}

	public string GetStateName(EDestinationAnimState state)
	{
		return state switch
		{
			EDestinationAnimState.Appear => animDesAppear, 
			EDestinationAnimState.Disappear => animDesDisappear, 
			_ => string.Empty, 
		};
	}
}
