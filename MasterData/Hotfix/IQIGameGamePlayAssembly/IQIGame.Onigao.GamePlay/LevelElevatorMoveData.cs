using IQIGame.Onigao.Game;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public struct LevelElevatorMoveData(LevelPlayer operatorPlayer, LevelEntity elevator, int targetFloor, EntityOccupationStatus status, int startFrame, int frameDuration, Vector3Logic startPos, Vector3Logic targetPos, LevelHeroEntity carryingEntity)
{
	public LevelPlayer operatorPlayer = operatorPlayer;

	public LevelEntity elevator = elevator;

	public int targetFloor = targetFloor;

	public EntityOccupationStatus status = status;

	public int startFrame = startFrame;

	public int frameDuration = frameDuration;

	public Vector3Logic startPos = startPos;

	public Vector3Logic targetPos = targetPos;

	public LevelHeroEntity carryingEntity = carryingEntity;

	public int StopLeftFrame = 0;
}
