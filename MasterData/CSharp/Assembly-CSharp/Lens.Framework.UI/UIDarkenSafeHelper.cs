using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Framework.UI;

[ExecuteAlways]
public class UIDarkenSafeHelper : MonoBehaviour
{
	private Dictionary<Graphic, Color> _originalColors = new Dictionary<Graphic, Color>();

	private Dictionary<Material, Dictionary<string, Color>> _originalMatColors = new Dictionary<Material, Dictionary<string, Color>>();

	[SerializeField]
	private Color maskColor = Color.black;

	[SerializeField]
	[Range(0f, 1f)]
	private float m_darkFactor = 0.5f;

	[SerializeField]
	private List<Transform> _exceptList = new List<Transform>();

	private Dictionary<string, string[]> _materialBlacklist = new Dictionary<string, string[]> { 
	{
		"Lens Render Pipeline/TMP/Distance Field",
		new string[2] { "_OutlineColor", "_UnderlayColor" }
	} };

	public float darkFactor
	{
		get
		{
			return m_darkFactor;
		}
		set
		{
			m_darkFactor = Mathf.Clamp01(value);
			SetGray(m_darkFactor);
		}
	}

	[ContextMenu("执行压暗效果")]
	public void SetGray()
	{
		SetGray(m_darkFactor);
	}

	public void SetGrayForLua(float darkenFactor, Transform exceptNodes = null)
	{
		if (exceptNodes != null)
		{
			List<Transform> list = new List<Transform>();
			list.Add(exceptNodes);
			SetGray(darkenFactor, list);
		}
		else
		{
			SetGray(darkenFactor);
		}
	}

	public void SetGray(float darkenFactor, List<Transform> exceptNodes = null)
	{
		if (exceptNodes == null)
		{
			exceptNodes = new List<Transform>();
		}
		Graphic[] componentsInChildren = GetComponentsInChildren<Graphic>(includeInactive: true);
		foreach (Graphic graphic in componentsInChildren)
		{
			if (IsSelectedIndicator(graphic.transform))
			{
				_originalColors.Remove(graphic);
			}
			else if (!IsInExceptNodes(graphic.transform, exceptNodes) && !IsInExceptNodes(graphic.transform, _exceptList))
			{
				if (!_originalColors.ContainsKey(graphic))
				{
					_originalColors.Add(graphic, graphic.color);
				}
				Color a = _originalColors.get_Item(graphic);
				graphic.color = Color.Lerp(a, maskColor, darkenFactor);
			}
		}
		TextMeshProUGUI[] componentsInChildren2 = GetComponentsInChildren<TextMeshProUGUI>(includeInactive: true);
		foreach (TextMeshProUGUI textMeshProUGUI in componentsInChildren2)
		{
			if (textMeshProUGUI == null || IsSelectedIndicator(textMeshProUGUI.transform) || IsInExceptNodes(textMeshProUGUI.gameObject.transform, exceptNodes) || IsInExceptNodes(textMeshProUGUI.gameObject.transform, _exceptList) || textMeshProUGUI.fontSharedMaterial == null)
			{
				continue;
			}
			Material fontMaterial = textMeshProUGUI.fontMaterial;
			if (fontMaterial == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, string[]> item in _materialBlacklist)
			{
				if (!fontMaterial.shader.name.Contains(item.Key))
				{
					continue;
				}
				if (!_originalMatColors.ContainsKey(fontMaterial))
				{
					_originalMatColors.set_Item(fontMaterial, new Dictionary<string, Color>());
				}
				string[] value = item.Value;
				foreach (string key in value)
				{
					if (fontMaterial.HasProperty(key))
					{
						if (!_originalMatColors.get_Item(fontMaterial).ContainsKey(key))
						{
							_originalMatColors.get_Item(fontMaterial).set_Item(key, fontMaterial.GetColor(key));
						}
						Color a2 = _originalMatColors.get_Item(fontMaterial).get_Item(key);
						fontMaterial.SetColor(key, Color.Lerp(a2, maskColor, darkenFactor));
					}
				}
			}
		}
	}

	[ContextMenu("重置颜色")]
	public void ResetColors()
	{
		foreach (KeyValuePair<Graphic, Color> originalColor in _originalColors)
		{
			if (originalColor.Key != null && !IsSelectedIndicator(originalColor.Key.transform))
			{
				originalColor.Key.color = originalColor.Value;
			}
		}
		_originalColors.Clear();
		foreach (KeyValuePair<Material, Dictionary<string, Color>> originalMatColor in _originalMatColors)
		{
			Material key = originalMatColor.Key;
			if (key == null)
			{
				continue;
			}
			foreach (KeyValuePair<string, Color> item in originalMatColor.Value)
			{
				key.SetColor(item.Key, item.Value);
			}
		}
		_originalMatColors.Clear();
	}

	private static bool IsSelectedIndicator(Transform node)
	{
		LSelectableAssistant instance = LSelectableAssistant.Instance;
		GameObject gameObject = ((instance != null) ? instance.selectedIndicator : null);
		if (gameObject != null)
		{
			if (!(node == gameObject.transform))
			{
				return node.IsChildOf(gameObject.transform);
			}
			return true;
		}
		return false;
	}

	private bool IsInExceptNodes(Transform node, List<Transform> exceptNodes)
	{
		if (node == null)
		{
			return false;
		}
		foreach (Transform exceptNode in exceptNodes)
		{
			if (node == exceptNode || node.IsChildOf(exceptNode))
			{
				return true;
			}
		}
		return false;
	}
}
