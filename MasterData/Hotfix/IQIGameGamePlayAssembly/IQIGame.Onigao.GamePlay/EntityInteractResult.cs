namespace IQIGame.Onigao.GamePlay;

public struct EntityInteractResult(EntityInteractOptionResultType type, int value)
{
	public static readonly EntityInteractResult Empty = new EntityInteractResult(EntityInteractOptionResultType.None, 0);

	public EntityInteractOptionResultType type = type;

	public int value = value;
}
