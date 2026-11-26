namespace Lens.Gameplay.Modules.BigWorld;

public interface IEntityDataManager
{
	void Init();

	IDataOperate GetDataOperate<T>() where T : IDataOperate;

	void Stop();
}
