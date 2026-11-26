namespace Lens.Gameplay.Modules.BigWorld;

public interface IServerSync
{
	void OnSyncServerData(ESyncServerDataType syncServerDataType, BaseServerData serverData);
}
