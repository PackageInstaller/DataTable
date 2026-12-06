using UnityEngine;
using UnityEngine.UI;

public class EffectLanguageImgLoad : HotBehaviour
{
	public string languageImgName = string.Empty;

	private void Start()
	{
		RawImage img = GetComponent<RawImage>();
		if ((bool)img)
		{
			WMResourcesHelper.LoadTextureToRawImage(img, "Textures/EffectLanguage/" + languageImgName + ".png", (Texture tex) =>
			{
				img.color = Color.white;
			});
		}
	}
}
