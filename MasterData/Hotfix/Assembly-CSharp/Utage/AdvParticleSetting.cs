using UnityEngine;

namespace Utage;

public class AdvParticleSetting : AdvSettingDataDictinoayBase<AdvParticleSettingData>
{
	public override void BootInit(AdvSettingDataManager dataManager)
	{
		foreach (AdvParticleSettingData item in List)
		{
			item.BootInit(dataManager);
		}
	}

	public override void DownloadAll()
	{
		foreach (AdvParticleSettingData item in List)
		{
			AssetFileManager.Download(item.Graphic.File);
		}
	}

	private AdvParticleSettingData FindData(string label)
	{
		if (!Dictionary.TryGetValue(label, out var value))
		{
			return null;
		}
		return value;
	}

	public AdvGraphicInfo LabelToGraphic(string label)
	{
		AdvParticleSettingData advParticleSettingData = FindData(label);
		if (advParticleSettingData == null)
		{
			Debug.LogError("Not found " + label + " in Particle sheet");
			return null;
		}
		return advParticleSettingData.Graphic;
	}
}
