using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[CreateAssetMenu(menuName = "CreateCustomAsset/角色/Rendering/PostProcess")]
public class AvatarPostProcess : ScriptableObject
{
	public Shader shader;

	private Material material;

	public void Process(RenderTexture source, RenderTexture destination)
	{
		if (shader == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("UMAPostProcess: " + name + " has no shader assigned!");
			}
			return;
		}
		RenderTexture active = RenderTexture.active;
		if (material == null)
		{
			material = AssetManager.Instance.NewMaterial("AvatarPostProcess", shader);
		}
		Graphics.Blit(source, destination, material);
		RenderTexture.active = active;
	}
}
