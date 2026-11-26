namespace VirtualTexture;

public static class VTInitSystem
{
	public static void Initialize(VTConfigs configs)
	{
		configs.Data.InitWithModuleData(configs, configs.VTIndex);
	}
}
