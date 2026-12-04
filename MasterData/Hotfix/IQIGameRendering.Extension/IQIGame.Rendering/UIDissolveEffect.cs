using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[AddComponentMenu("IQIGame/UI Effects/UIDissolveEffect")]
public sealed class UIDissolveEffect : UIEffectBase
{
	[Tooltip("使用 R 通道作为溶解遮罩；建议关闭贴图 sRGB。未指定贴图时不启用溶解。")]
	public Texture2D dissolveTexture;

	[Range(0f, 1f)]
	[Tooltip("0 完整显示，1 完全消失。支持 Animator/Animation K 帧。")]
	public float threshold;

	[Tooltip("溶解图使用整个 UI Rect 的归一化坐标，不受 Sprite 图集 UV 影响。")]
	public Vector2 tiling = Vector2.one;

	public Vector2 offset;

	[Range(0f, 1f)]
	public float edgeWidth = 0.05f;

	[Tooltip("Alpha 控制边缘染色强度；不会增加原图的 Alpha。")]
	public Color edgeColor = new Color(1f, 0.5f, 0f, 1f);

	private static readonly int TextureId = Shader.PropertyToID("_DissolveTex");

	private static readonly int ThresholdId = Shader.PropertyToID("_DissolveThreshold");

	private static readonly int EdgeWidthId = Shader.PropertyToID("_DissolveEdgeWidth");

	private static readonly int EdgeColorId = Shader.PropertyToID("_DissolveEdgeColor");

	internal static readonly int UseGroupRectId = Shader.PropertyToID("_DissolveUseGroupRect");

	private UIDissolveGroupMember _groupMember;

	private readonly List<UIDissolveGroupMember> _groupMembers = new List<UIDissolveGroupMember>();

	protected override string EffectKeyword => "IQI_UI_DISSOLVE";

	protected override bool IsEffectEnabled
	{
		get
		{
			if (_groupMember == null || !_groupMember.IsTakingOver)
			{
				return dissolveTexture != null;
			}
			return false;
		}
	}

	protected override void OnEnable()
	{
		GetComponents(_groupMembers);
		for (int i = 0; i < _groupMembers.Count; i++)
		{
			UIDissolveGroupMember uIDissolveGroupMember = _groupMembers.get_Item(i);
			if (uIDissolveGroupMember != null && uIDissolveGroupMember.Group != null && !uIDissolveGroupMember.IsRetiring)
			{
				uIDissolveGroupMember.BindLocalEffect();
			}
		}
		_groupMembers.Clear();
		base.OnEnable();
	}

	internal void BindGroupMember(UIDissolveGroupMember member)
	{
		_groupMember = member;
		RequestRefresh();
	}

	internal void UnbindGroupMember(UIDissolveGroupMember member)
	{
		if (!(_groupMember != member))
		{
			_groupMember = null;
			RequestRefresh();
		}
	}

	protected override void ApplyEffectProperties(Material material)
	{
		ApplyDissolveProperties(material, dissolveTexture, threshold, tiling, offset, edgeWidth, edgeColor);
		material.SetFloat(UseGroupRectId, 0f);
	}

	internal static void ApplyDissolveProperties(Material material, Texture2D dissolveTexture, float threshold, Vector2 tiling, Vector2 offset, float edgeWidth, Color edgeColor)
	{
		material.SetTexture(TextureId, dissolveTexture);
		material.SetTextureScale(TextureId, tiling);
		material.SetTextureOffset(TextureId, offset);
		material.SetFloat(ThresholdId, Mathf.Clamp01(threshold));
		material.SetFloat(EdgeWidthId, Mathf.Clamp01(edgeWidth));
		material.SetColor(EdgeColorId, edgeColor);
	}
}
