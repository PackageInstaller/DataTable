namespace Lens.Gameplay.Home;

public interface IHomeSeverHandle
{
	HomeSeverModule_Build BuildModule { get; }

	HomeSeverModule_Crop CropModule { get; }

	HomeSeverModule_Npc NpcModule { get; }

	HomeSeverModule_Pet PetModule { get; }

	HomeSeverModule_Player PlayerModule { get; }
}
