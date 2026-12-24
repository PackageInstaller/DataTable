namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public interface IMigratable<T> : IMigratable
	{
		void Migrate(T model);
	}
}
