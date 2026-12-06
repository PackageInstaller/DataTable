using UnityEngine;
using UnityEngine.UI;

public class UIFade : HotBehaviour
{
	public float startPos;

	public float endPos;

	public float fade;

	private void Start()
	{
		RawImage component = GetComponent<RawImage>();
		if (!(component == null))
		{
			Material material = Object.Instantiate(WMResources.Load<Material>("Materials_UI/UIFade.mat"));
			Vector4 value = new Vector4(startPos, endPos, fade, component.uvRect.width);
			material.SetVector(ShaderPropertyToID._FadeParam, value);
			component.material = material;
		}
	}
}
