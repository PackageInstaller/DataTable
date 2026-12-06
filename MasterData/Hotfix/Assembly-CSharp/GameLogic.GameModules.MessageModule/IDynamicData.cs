namespace GameLogic.GameModules.MessageModule;

public interface IDynamicData
{
	DyncDataType GetDataType();

	void Dispose();

	bool Valid();
}
