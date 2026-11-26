using UnityEngine;

namespace Lens.RenderPipeline.GPUParticles;

[CreateAssetMenu(menuName = "CreateCustomAsset/Weather/ast_Particles_Profile", fileName = "ast_Particles_Profile")]
public class Profile : ScriptableObject
{
	public int particleType;

	public int litType = 1;

	[Header("Reference")]
	public Mesh mesh;

	public Shader shader;

	[Header("Setting")]
	[SerializeReference]
	public BaseSetting setting;

	public void Init()
	{
		if (mesh == null)
		{
			mesh = setting.GetDefaultMesh();
		}
		if (shader == null)
		{
			shader = setting.GetDefaultShader(litType);
		}
	}

	public void OnValidate()
	{
		shader = setting.GetDefaultShader(litType);
	}
}
