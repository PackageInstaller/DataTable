using System;
using UnityEngine;

namespace Lens.Simulate.Flock;

[Serializable]
public class RenderSetting
{
	public Mesh mesh;

	public int submeshIndex;

	public Material material;

	[Space]
	public Vector3 scale = Vector3.one;

	public Vector3 offset;

	public Vector3 eularAngle;

	[NonSerialized]
	public Material mat;

	private int _VAT_Offset { get; } = Shader.PropertyToID("_VAT_Offset");

	private int _VAT_Scale { get; } = Shader.PropertyToID("_VAT_Scale");

	private int _VAT_Anim_Debug { get; } = Shader.PropertyToID("_VAT_Anim_Debug");

	private int _VAT_AnimBuffer { get; } = Shader.PropertyToID("_VAT_AnimBuffer");

	private int _VAT_MatricesBuffer { get; } = Shader.PropertyToID("_VAT_MatricesBuffer");

	private string _VAT_ANIM_DEBUG { get; } = "_VAT_ANIM_DEBUG";

	private int _VAT_Anim_Matrix_Draw { get; } = Shader.PropertyToID("_VAT_Anim_Matrix_Draw");

	public void Draw(int unitCount, Bounds bounds, ComputeBuffer animBuffer, ComputeBuffer matricesBuffer)
	{
		mat.DisableKeyword(_VAT_ANIM_DEBUG);
		mat.SetInt(_VAT_Anim_Debug, 0);
		mat.SetFloat(_VAT_Anim_Matrix_Draw, 1f);
		mat.SetVector(_VAT_Offset, offset);
		mat.SetVector(_VAT_Scale, scale);
		mat.SetBuffer(_VAT_AnimBuffer, animBuffer);
		mat.SetBuffer(_VAT_MatricesBuffer, matricesBuffer);
		Graphics.DrawMeshInstancedProcedural(mesh, submeshIndex, mat, bounds, unitCount);
	}
}
