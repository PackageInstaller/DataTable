using UnityEngine;

[AddComponentMenu("Utage/TemplateUI/UtageUguiConfigTaggedMasterVolume")]
public class UtageUguiConfigTaggedMasterVolume : MonoBehaviour
{
	public string volumeTag = "";

	public UtageUguiConfig config;

	public virtual void FBMFBLJFGDN(float IMBDBDFDNLH)
	{
		if (!string.IsNullOrEmpty(volumeTag))
		{
			config.LMLABBGANDJ(volumeTag, IMBDBDFDNLH);
		}
	}
}
