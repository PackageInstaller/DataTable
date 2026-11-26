using System;
using UnityEngine;

namespace Lens.Simulate.Boid;

[Serializable]
public class RenderSetting
{
	public Mesh mesh;

	public int submeshIndex;

	public Material material;

	[Space]
	[Range(0f, 1f)]
	public float randomScaleMin = 1f;

	public Vector3 scale = Vector3.one;

	public Vector3 offset;

	public Vector3 eularAngle;

	[Space]
	[Range(1f, 128f)]
	public int oCTreeNodeSize = 8;

	public int animIndex;

	[NonSerialized]
	public Material mat;

	private int _VAT_MatricesBuffer { get; } = Shader.PropertyToID("_VAT_MatricesBuffer");

	private int _VAT_MatricesBufferPrev { get; } = Shader.PropertyToID("_VAT_MatricesBufferPrev");

	private int _VAT_Anim_Index { get; } = Shader.PropertyToID("_VAT_Anim_Index");

	private int _VAT_Anim_Debug { get; } = Shader.PropertyToID("_VAT_Anim_Debug");

	private string _VAT_ANIM_DEBUG { get; } = "_VAT_ANIM_DEBUG";

	private int _VAT_Anim_Matrix_Draw { get; } = Shader.PropertyToID("_VAT_Anim_Matrix_Draw");

	public void Draw(int unitCount, Bounds bounds, ComputeBuffer matricesBuffer, ComputeBuffer matricesBufferPrev)
	{
		mat.SetInt(_VAT_Anim_Index, animIndex);
		mat.SetFloat(_VAT_Anim_Matrix_Draw, 1f);
		mat.SetBuffer(_VAT_MatricesBuffer, matricesBuffer);
		mat.SetBuffer(_VAT_MatricesBufferPrev, matricesBufferPrev);
		Graphics.DrawMeshInstancedProcedural(mesh, submeshIndex, mat, bounds, unitCount);
	}
}
