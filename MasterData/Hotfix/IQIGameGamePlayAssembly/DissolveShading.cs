using System.Collections.Generic;
using IQIGame.Rendering;
using UnityEngine;

[ExecuteAlways]
public class DissolveShading : MonoBehaviour
{
	public Texture Noise;

	public Vector4 NoiseST = new Vector4(1f, 1f, 0f, 0f);

	public Vector3 Center = Vector3.zero;

	[Range(0f, 1f)]
	public float Factor;

	[Range(0f, 1f)]
	public float Range;

	public float MaxLength;

	public float Scale;

	public float intensity = 1f;

	public Color color = Color.white;

	[Range(0f, 1f)]
	public float Fade;

	private Renderer[] renderer;

	[SerializeField]
	[Space(10f)]
	private List<Material> mats = new List<Material>();

	private Renderer[] MeshRender
	{
		get
		{
			if (renderer == null)
			{
				renderer = GetComponentsInChildren<Renderer>();
			}
			return renderer;
		}
	}

	private List<Material> Materials
	{
		get
		{
			if (mats == null)
			{
				mats = new List<Material>();
			}
			GameRender.TryFindMaterialsByRenderer(MeshRender, mats);
			return mats;
		}
	}

	private void Awake()
	{
		mats.Clear();
		renderer = null;
	}

	private void Update()
	{
		if (!enabled || Materials == null || Materials.Count < 1)
		{
			return;
		}
		for (int i = 0; i < Materials.Count; i++)
		{
			if (Noise != null && Materials.get_Item(i).HasProperty(GameRender.ShaderKeywords.NoiseTex))
			{
				Materials.get_Item(i).SetTexture(GameRender.ShaderKeywords.NoiseTex, Noise);
				Materials.get_Item(i).SetTextureScale(GameRender.ShaderKeywords.NoiseTex, new Vector2(NoiseST.x, NoiseST.y));
				Materials.get_Item(i).SetTextureOffset(GameRender.ShaderKeywords.NoiseTex, new Vector2(NoiseST.z, NoiseST.w));
			}
			if (Materials.get_Item(i).HasProperty(GameRender.ShaderKeywords.CharacterDissovleParam))
			{
				Materials.get_Item(i).SetVector(GameRender.ShaderKeywords.CharacterDissovleParam, new Vector4(Factor, Fade, Range, Scale));
				Materials.get_Item(i).SetVector(GameRender.ShaderKeywords.CharacterDissolveCenter, new Vector4(Center.x, Center.y, Center.z, MaxLength));
				Vector4 vector = new Vector4(color.r, color.g, color.b, 1f) * intensity;
				Materials.get_Item(i).SetColor(GameRender.ShaderKeywords.CharacterDissovleColor, vector);
			}
		}
	}
}
