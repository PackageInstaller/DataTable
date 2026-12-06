using UnityEngine;

namespace Utage;

[AddComponentMenu("Utage/ADV/Extra/AdvOpenGallery")]
public class AdvOpenGallery : MonoBehaviour
{
	[SerializeField]
	protected AdvEngine engine;

	public AdvEngine Engine => LHNGKALMHLN.ENMIJANAJOB(this, ref engine);

	public void OpenAll()
	{
		OpenAllSceneGallery();
		OpenAllCgGallery();
	}

	public void OpenAllSceneGallery()
	{
		AdvGallerySaveData galleryData = Engine.SystemSaveData.GalleryData;
		foreach (AdvSceneGallerySettingData item in Engine.DataManager.SettingDataManager.SceneGallerySetting.List)
		{
			galleryData.AddSceneLabel(item.ScenarioLabel);
		}
	}

	public void OpenAllCgGallery()
	{
		AdvGallerySaveData galleryData = Engine.SystemSaveData.GalleryData;
		foreach (AdvTextureSettingData item in Engine.DataManager.SettingDataManager.TextureSetting.List)
		{
			if (item.TextureType == AdvTextureSettingData.Type.Event && !string.IsNullOrEmpty(item.ThumbnailPath))
			{
				galleryData.AddCgLabel(item.Key);
			}
		}
	}

	public AdvOpenGallery()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
