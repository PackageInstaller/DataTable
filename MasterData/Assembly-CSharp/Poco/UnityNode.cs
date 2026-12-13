using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Poco;

public class UnityNode : AbstractNode
{
	public static Dictionary<string, string> TypeNames = new Dictionary<string, string>
	{
		{ "Text", "Text" },
		{ "Gradient Text", "Gradient.Text" },
		{ "Image", "Image" },
		{ "RawImage", "Raw.Image" },
		{ "Mask", "Mask" },
		{ "2DRectMask", "2D-Rect.Mask" },
		{ "Button", "Button" },
		{ "InputField", "InputField" },
		{ "Toggle", "Toggle" },
		{ "Toggle Group", "ToggleGroup" },
		{ "Slider", "Slider" },
		{ "ScrollBar", "ScrollBar" },
		{ "DropDown", "DropDown" },
		{ "ScrollRect", "ScrollRect" },
		{ "Selectable", "Selectable" },
		{ "Camera", "Camera" },
		{ "RectTransform", "Node" },
		{ "TextMeshProUGUI", "TMPROUGUI" },
		{ "TMP_Text", "TMPRO" }
	};

	public static string DefaultTypeName = "GameObject";

	private GameObject gameObject;

	private Renderer renderer;

	private RectTransform rectTransform;

	private Rect rect;

	private Vector2 objectPos;

	private List<string> components;

	private Camera camera;

	public UnityNode(GameObject _1)
	{
		gameObject = _1;
		this.camera = Camera.main;
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			if (!(camera == Camera.main) && (camera.cullingMask & (1 << gameObject.layer)) != 0)
			{
				this.camera = camera;
			}
		}
		renderer = gameObject.GetComponent<Renderer>();
		rectTransform = gameObject.GetComponent<RectTransform>();
		rect = GameObjectRect(renderer, rectTransform);
		objectPos = (renderer ? WorldToGUIPoint(this.camera, renderer.bounds.center) : Vector2.zero);
		components = GameObjectAllComponents();
	}

	public override AbstractNode getParent()
	{
		return new UnityNode(gameObject.transform.parent.gameObject);
	}

	public override List<AbstractNode> getChildren()
	{
		List<AbstractNode> list = new List<AbstractNode>();
		foreach (Transform item in gameObject.transform)
		{
			list.Add(new UnityNode(item.gameObject));
		}
		return list;
	}

	public override object getAttr(string _1)
	{
		return _1 switch
		{
			"name" => (object)gameObject.name, 
			"type" => GuessObjectTypeFromComponentNames(components), 
			"visible" => GameObjectVisible(renderer, components), 
			"pos" => GameObjectPosInScreen(objectPos, renderer, rectTransform, rect), 
			"size" => GameObjectSizeInScreen(rect, rectTransform), 
			"scale" => new List<float> { 1f, 1f }, 
			"anchorPoint" => GameObjectAnchorInScreen(renderer, rect, objectPos), 
			"zOrders" => GameObjectzOrders(), 
			"clickable" => GameObjectClickable(components), 
			"text" => GameObjectText(), 
			"components" => components, 
			"texture" => GetImageSourceTexture(), 
			"tag" => GameObjectTag(), 
			"layer" => GameObjectLayerName(), 
			"_ilayer" => GameObjectLayer(), 
			"_instanceId" => gameObject.GetInstanceID(), 
			_ => null, 
		};
	}

	public override Dictionary<string, object> enumerateAttrs()
	{
		Dictionary<string, object> payload = GetPayload();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (KeyValuePair<string, object> item in payload)
		{
			if (item.Value != null)
			{
				dictionary.Add(item.Key, item.Value);
			}
		}
		return dictionary;
	}

	private Dictionary<string, object> GetPayload()
	{
		return new Dictionary<string, object>
		{
			{ "name", gameObject.name },
			{
				"type",
				GuessObjectTypeFromComponentNames(components)
			},
			{
				"visible",
				GameObjectVisible(renderer, components)
			},
			{
				"pos",
				GameObjectPosInScreen(objectPos, renderer, rectTransform, rect)
			},
			{
				"size",
				GameObjectSizeInScreen(rect, rectTransform)
			},
			{
				"scale",
				new List<float> { 1f, 1f }
			},
			{
				"anchorPoint",
				GameObjectAnchorInScreen(renderer, rect, objectPos)
			},
			{
				"zOrders",
				GameObjectzOrders()
			},
			{
				"clickable",
				GameObjectClickable(components)
			},
			{
				"text",
				GameObjectText()
			},
			{ "components", components },
			{
				"texture",
				GetImageSourceTexture()
			},
			{
				"tag",
				GameObjectTag()
			},
			{
				"_ilayer",
				GameObjectLayer()
			},
			{
				"layer",
				GameObjectLayerName()
			},
			{
				"_instanceId",
				gameObject.GetInstanceID()
			}
		};
	}

	private string GuessObjectTypeFromComponentNames(List<string> _1)
	{
		List<string> list = new List<string>(_1);
		list.Reverse();
		foreach (string item in list)
		{
			if (TypeNames.ContainsKey(item))
			{
				return TypeNames.get_Item(item);
			}
		}
		return DefaultTypeName;
	}

	private bool GameObjectVisible(Renderer _1, List<string> _1)
	{
		if (gameObject.activeInHierarchy)
		{
			bool flag = _1.Contains("Light");
			bool flag2 = _1.Contains("ParticleSystem") && _1.Contains("ParticleSystemRenderer");
			if (flag | flag2)
			{
				return false;
			}
			if (!_1)
			{
				return true;
			}
			return _1.isVisible;
		}
		return false;
	}

	private int GameObjectLayer()
	{
		return gameObject.layer;
	}

	private string GameObjectLayerName()
	{
		return LayerMask.LayerToName(gameObject.layer);
	}

	private bool GameObjectClickable(List<string> _1)
	{
		Button component = gameObject.GetComponent<Button>();
		if (!component)
		{
			return false;
		}
		return component.isActiveAndEnabled;
	}

	private string GameObjectText()
	{
		Text component = gameObject.GetComponent<Text>();
		if (!component)
		{
			return null;
		}
		return component.text;
	}

	private string GameObjectTag()
	{
		try
		{
			return (!gameObject.CompareTag("Untagged")) ? gameObject.tag : null;
		}
		catch (UnityException)
		{
			return null;
		}
	}

	private List<string> GameObjectAllComponents()
	{
		List<string> list = new List<string>();
		Component[] array = gameObject.GetComponents<Component>();
		if (array != null)
		{
			Component[] array2 = array;
			foreach (Component component in array2)
			{
				if (component != null)
				{
					list.Add(component.GetType().Name);
				}
			}
		}
		return list;
	}

	private Dictionary<string, float> GameObjectzOrders()
	{
		float num = 0f;
		if (camera != null)
		{
			num = Math.Abs(camera.WorldToViewportPoint(gameObject.transform.position).z);
		}
		return new Dictionary<string, float>
		{
			{ "global", 0f },
			{
				"local",
				-1f * num
			}
		};
	}

	private Rect GameObjectRect(Renderer _1, RectTransform _1)
	{
		Rect result = new Rect(0f, 0f, 0f, 0f);
		if ((bool)_1)
		{
			return RendererToScreenSpace(camera, _1);
		}
		if ((bool)_1)
		{
			return RectTransformToScreenSpace(_1);
		}
		return result;
	}

	private float[] GameObjectPosInScreen(Vector3 _1, Renderer _1, RectTransform _1, Rect _1)
	{
		float[] array = new float[2];
		if ((bool)_1)
		{
			array[0] = _1.x / (float)Screen.width;
			array[1] = _1.y / (float)Screen.height;
		}
		else if ((bool)_1)
		{
			Canvas rootCanvas = GetRootCanvas(gameObject);
			switch ((rootCanvas != null) ? rootCanvas.renderMode : RenderMode.ScreenSpaceOverlay)
			{
			case RenderMode.ScreenSpaceCamera:
			{
				Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, _1.transform.position);
				vector2.Set(vector2.x - _1.rect.width * rootCanvas.scaleFactor * (_1.pivot.x - 0.5f), (float)Screen.height - (vector2.y - _1.rect.height * rootCanvas.scaleFactor * (_1.pivot.y - 0.5f)));
				array[0] = vector2.x / (float)Screen.width;
				array[1] = vector2.y / (float)Screen.height;
				break;
			}
			case RenderMode.WorldSpace:
			{
				Vector2 vector = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, _1.transform.position);
				array[0] = vector.x / (float)Screen.width;
				array[1] = ((float)Screen.height - vector.y) / (float)Screen.height;
				break;
			}
			default:
				array[0] = _1.center.x / (float)Screen.width;
				array[1] = _1.center.y / (float)Screen.height;
				break;
			}
		}
		return array;
	}

	private Canvas GetRootCanvas(GameObject _1)
	{
		Canvas componentInParent = _1.GetComponentInParent<Canvas>();
		if ((bool)componentInParent && componentInParent.isRootCanvas)
		{
			return componentInParent;
		}
		if ((bool)componentInParent)
		{
			return componentInParent.rootCanvas;
		}
		return null;
	}

	private float[] GameObjectSizeInScreen(Rect _1, RectTransform _1)
	{
		float[] array = new float[2];
		if ((bool)_1)
		{
			Canvas rootCanvas = GetRootCanvas(gameObject);
			switch ((rootCanvas != null) ? rootCanvas.renderMode : RenderMode.ScreenSpaceOverlay)
			{
			case RenderMode.ScreenSpaceCamera:
			{
				Rect rect2 = RectTransformUtility.PixelAdjustRect(_1, rootCanvas);
				return new float[2]
				{
					rect2.width * rootCanvas.scaleFactor / (float)Screen.width,
					rect2.height * rootCanvas.scaleFactor / (float)Screen.height
				};
			}
			case RenderMode.WorldSpace:
			{
				Rect rect = _1.rect;
				RectTransform component = rootCanvas.GetComponent<RectTransform>();
				return new float[2]
				{
					rect.width / component.rect.width,
					rect.height / component.rect.height
				};
			}
			default:
				return new float[2]
				{
					_1.width / (float)Screen.width,
					_1.height / (float)Screen.height
				};
			}
		}
		return new float[2]
		{
			_1.width / (float)Screen.width,
			_1.height / (float)Screen.height
		};
	}

	private float[] GameObjectAnchorInScreen(Renderer _1, Rect _1, Vector3 _1)
	{
		float[] array = new float[2] { 0.5f, 0.5f };
		if ((bool)rectTransform)
		{
			Vector2 pivot = rectTransform.pivot;
			array[0] = pivot.get_Item(0);
			array[1] = 1f - pivot.get_Item(1);
			return array;
		}
		if (!_1)
		{
			return array;
		}
		float[] array2 = new float[2]
		{
			(_1.x - _1.xMin) / _1.width,
			(_1.y - _1.yMin) / _1.height
		};
		if (double.IsNaN(array2[0]) || double.IsNaN(array2[1]))
		{
			return array;
		}
		if (double.IsPositiveInfinity(array2[0]) || double.IsPositiveInfinity(array2[1]))
		{
			return array;
		}
		if (double.IsNegativeInfinity(array2[0]) || double.IsNegativeInfinity(array2[1]))
		{
			return array;
		}
		return array2;
	}

	private string GetImageSourceTexture()
	{
		Image component = gameObject.GetComponent<Image>();
		if (component != null && component.sprite != null)
		{
			return component.sprite.name;
		}
		RawImage component2 = gameObject.GetComponent<RawImage>();
		if (component2 != null && component2.texture != null)
		{
			return component2.texture.name;
		}
		SpriteRenderer component3 = gameObject.GetComponent<SpriteRenderer>();
		if (component3 != null && component3.sprite != null)
		{
			return component3.sprite.name;
		}
		gameObject.GetComponent<Renderer>();
		if (renderer != null && renderer.material != null)
		{
			return renderer.material.color.ToString();
		}
		return null;
	}

	protected static Vector2 WorldToGUIPoint(Camera _1, Vector3 _1)
	{
		Vector2 result = Vector2.zero;
		if (_1 != null)
		{
			result = _1.WorldToScreenPoint(_1);
			result.y = (float)Screen.height - result.y;
		}
		return result;
	}

	protected static Rect RendererToScreenSpace(Camera _1, Renderer _1)
	{
		Vector3 center = _1.bounds.center;
		Vector3 extents = _1.bounds.extents;
		Vector2[] array = new Vector2[8]
		{
			WorldToGUIPoint(_1, new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z)),
			WorldToGUIPoint(_1, new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z))
		};
		Vector2 lhs = array[0];
		Vector2 lhs2 = array[0];
		Vector2[] array2 = array;
		foreach (Vector2 rhs in array2)
		{
			lhs = Vector2.Min(lhs, rhs);
			lhs2 = Vector2.Max(lhs2, rhs);
		}
		return new Rect(lhs.x, lhs.y, lhs2.x - lhs.x, lhs2.y - lhs.y);
	}

	protected static Rect RectTransformToScreenSpace(RectTransform _1)
	{
		Vector2 vector = Vector2.Scale(_1.rect.size, _1.lossyScale);
		Rect result = new Rect(_1.position.x, (float)Screen.height - _1.position.y, vector.x, vector.y);
		result.x -= _1.pivot.x * vector.x;
		result.y -= (1f - _1.pivot.y) * vector.y;
		return result;
	}

	public static bool SetText(GameObject _1, string _1)
	{
		if (_1 != null)
		{
			InputField component = _1.GetComponent<InputField>();
			if (component != null)
			{
				component.text = _1;
				return true;
			}
		}
		return false;
	}
}
