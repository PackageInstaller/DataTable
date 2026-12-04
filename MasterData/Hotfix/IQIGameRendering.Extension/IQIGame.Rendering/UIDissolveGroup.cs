using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
[AddComponentMenu("IQIGame/UI Effects/UIDissolveGroup")]
public sealed class UIDissolveGroup : MonoBehaviour
{
	[Tooltip("使用 R 通道作为整页溶解遮罩；建议关闭贴图 sRGB。")]
	public Texture2D dissolveTexture;

	[Range(0f, 1f)]
	[Tooltip("0 不启用组溶解，保留子项效果；大于 0 时组接管，1 完全消失。只需对 Threshold K 帧。")]
	public float threshold;

	[Tooltip("以本节点 Rect 归一化后的统一坐标平铺，不改变 UI 主贴图 UV。")]
	public Vector2 tiling = Vector2.one;

	public Vector2 offset;

	[Range(0f, 1f)]
	public float edgeWidth = 0.05f;

	[Tooltip("Alpha 控制边缘染色强度；不会增加原图的 Alpha。")]
	public Color edgeColor = new Color(1f, 0.5f, 0f, 1f);

	private static readonly int GroupRowXId = Shader.PropertyToID("_DissolveGroupRowX");

	private static readonly int GroupRowYId = Shader.PropertyToID("_DissolveGroupRowY");

	private readonly List<Graphic> _graphics = new List<Graphic>();

	private readonly List<UIDissolveGroupMember> _members = new List<UIDissolveGroupMember>();

	private readonly List<UIDissolveGroupMember> _foundMembers = new List<UIDissolveGroupMember>();

	private readonly List<UIDissolveGroupMember> _graphicMembers = new List<UIDissolveGroupMember>();

	private bool _membersDirty = true;

	private bool _refreshing;

	public bool IsNestedGroup
	{
		get
		{
			Transform parent = transform.parent;
			while (parent != null)
			{
				if (parent.GetComponent<UIDissolveGroup>() != null)
				{
					return true;
				}
				parent = parent.parent;
			}
			return false;
		}
	}

	public bool HasValidRect
	{
		get
		{
			Rect rect = ((RectTransform)transform).rect;
			if (rect.width > 1E-05f && rect.height > 1E-05f && !float.IsInfinity(rect.width))
			{
				return !float.IsInfinity(rect.height);
			}
			return false;
		}
	}

	internal bool IsTakingOver
	{
		get
		{
			if (isActiveAndEnabled && threshold > 0f)
			{
				return !IsNestedGroup;
			}
			return false;
		}
	}

	private void OnEnable()
	{
		Canvas.preWillRenderCanvases += RefreshIfNeeded;
		RequestMembersRefresh();
	}

	private void OnDisable()
	{
		Canvas.preWillRenderCanvases -= RefreshIfNeeded;
		for (int i = 0; i < _members.Count; i++)
		{
			if (_members.get_Item(i) != null && _members.get_Item(i).Group == this)
			{
				_members.get_Item(i).SetGroupEnabled(value: false);
			}
		}
	}

	private void OnDestroy()
	{
		CollectOwnedMembers();
		for (int i = 0; i < _members.Count; i++)
		{
			if (_members.get_Item(i) != null && _members.get_Item(i).Group == this)
			{
				_members.get_Item(i).Retire();
			}
		}
		_members.Clear();
	}

	private void LateUpdate()
	{
		RefreshIfNeeded();
	}

	private void OnTransformChildrenChanged()
	{
		RequestMembersRefresh();
	}

	private void OnTransformParentChanged()
	{
		RequestMembersRefresh();
	}

	private void RequestMembersRefresh()
	{
		_membersDirty = true;
	}

	private void RefreshIfNeeded()
	{
		if (isActiveAndEnabled && _membersDirty)
		{
			RefreshMembers();
		}
	}

	public void RefreshMembers()
	{
		if (_refreshing)
		{
			return;
		}
		_refreshing = true;
		try
		{
			_membersDirty = false;
			CollectOwnedMembers();
			_graphics.Clear();
			if (!IsNestedGroup)
			{
				GetComponentsInChildren(includeInactive: true, _graphics);
				for (int num = _graphics.Count - 1; num >= 0; num--)
				{
					if (GetUnsupportedReason(_graphics.get_Item(num)) != null)
					{
						_graphics.RemoveAt(num);
					}
				}
			}
			for (int num2 = _members.Count - 1; num2 >= 0; num2--)
			{
				UIDissolveGroupMember uIDissolveGroupMember = _members.get_Item(num2);
				if (uIDissolveGroupMember == null || uIDissolveGroupMember.Group != this || uIDissolveGroupMember.IsRetiring)
				{
					_members.RemoveAt(num2);
				}
				else if (!_graphics.Contains(uIDissolveGroupMember.GetComponent<Graphic>()))
				{
					_members.RemoveAt(num2);
					uIDissolveGroupMember.Retire();
				}
			}
			for (int i = 0; i < _graphics.Count; i++)
			{
				Graphic graphic = _graphics.get_Item(i);
				graphic.GetComponents(_graphicMembers);
				UIDissolveGroupMember uIDissolveGroupMember2 = null;
				for (int j = 0; j < _graphicMembers.Count; j++)
				{
					UIDissolveGroupMember uIDissolveGroupMember3 = _graphicMembers.get_Item(j);
					if (!(uIDissolveGroupMember3 == null) && !uIDissolveGroupMember3.IsRetiring)
					{
						if (uIDissolveGroupMember2 == null)
						{
							uIDissolveGroupMember2 = uIDissolveGroupMember3;
						}
						else
						{
							uIDissolveGroupMember3.Retire();
						}
					}
				}
				if (uIDissolveGroupMember2 == null)
				{
					uIDissolveGroupMember2 = graphic.gameObject.AddComponent<UIDissolveGroupMember>();
				}
				uIDissolveGroupMember2.Bind(this);
				if (!_members.Contains(uIDissolveGroupMember2))
				{
					_members.Add(uIDissolveGroupMember2);
				}
			}
			_graphicMembers.Clear();
		}
		finally
		{
			_refreshing = false;
		}
	}

	private void CollectOwnedMembers()
	{
		GetComponentsInChildren(includeInactive: true, _foundMembers);
		for (int i = 0; i < _foundMembers.Count; i++)
		{
			UIDissolveGroupMember uIDissolveGroupMember = _foundMembers.get_Item(i);
			if (uIDissolveGroupMember.Group == this && !uIDissolveGroupMember.IsRetiring && !_members.Contains(uIDissolveGroupMember))
			{
				_members.Add(uIDissolveGroupMember);
			}
		}
		_foundMembers.Clear();
	}

	public static string GetUnsupportedReason(Graphic target)
	{
		if (!(target is Image) && !(target is RawImage) && !(target is Text))
		{
			return "仅支持普通 Image、RawImage、Text 及其兼容派生组件；不支持 TMP/SDF 或自定义网格。";
		}
		Mask component = target.GetComponent<Mask>();
		if (component != null && component.enabled)
		{
			return "同一 Graphic 启用了 Mask，请把 Mask 放到父节点。";
		}
		Material material = target.material;
		if (material == null || material.shader == null)
		{
			return "源材质或 Shader 缺失。";
		}
		string text = material.shader.name;
		if (text != "UI/IQIGammaDefault" && text != "UI/Default" && text != "UI/IQIGammaEffects")
		{
			return "材质需使用 UI/IQIGammaDefault、UI/Default 或 UI/IQIGammaEffects。";
		}
		return null;
	}

	internal void ApplyGroupProperties(Material material, RectTransform memberTransform)
	{
		UIDissolveEffect.ApplyDissolveProperties(material, dissolveTexture, threshold, tiling, offset, edgeWidth, edgeColor);
		RectTransform rectTransform = (RectTransform)transform;
		Rect rect = rectTransform.rect;
		Matrix4x4 matrix4x = rectTransform.worldToLocalMatrix * memberTransform.localToWorldMatrix;
		material.SetVector(GroupRowXId, new Vector4(matrix4x.m00 / rect.width, matrix4x.m01 / rect.width, (matrix4x.m03 - rect.xMin) / rect.width, 0f));
		material.SetVector(GroupRowYId, new Vector4(matrix4x.m10 / rect.height, matrix4x.m11 / rect.height, (matrix4x.m13 - rect.yMin) / rect.height, 0f));
		material.SetFloat(UIDissolveEffect.UseGroupRectId, 1f);
	}
}
