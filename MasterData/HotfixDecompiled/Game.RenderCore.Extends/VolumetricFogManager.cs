public class VolumetricFogManager
{
	public static VolumetricFogManager Instance;

	private List<VolumetricFogItem> volumetricFog = new List<VolumetricFogItem>();

	static VolumetricFogManager()
	{
		if (Instance == null)
		{
			Instance = new VolumetricFogManager();
		}
	}

	public void AddVolumetricFog(VolumetricFogItem item)
	{
		int num = 1;
		while (true)
		{
			switch (num)
			{
			default:
				if (!volumetricFog.Contains(item))
				{
					break;
				}
				return;
			case 0:
				volumetricFog.Add(item);
				return;
			}
			num = 0;
		}
	}

	public void RemoveVolumetricFog(VolumetricFogItem item)
	{
		volumetricFog.Remove(item);
	}

	public int GetVolumetricFogCount()
	{
		return volumetricFog.Count;
	}
}
