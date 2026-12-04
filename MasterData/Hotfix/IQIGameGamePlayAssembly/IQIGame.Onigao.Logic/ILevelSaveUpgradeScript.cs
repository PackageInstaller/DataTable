using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public interface ILevelSaveUpgradeScript
{
	string Description { get; }

	void Upgrade(LevelSavePOD save);
}
