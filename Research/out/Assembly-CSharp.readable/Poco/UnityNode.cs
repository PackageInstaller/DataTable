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

	public UnityNode(GameObject p1)
	{
		gameObject = p1;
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

	public override object getAttr(string p1)
	{
		return p1 switch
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

	private string GuessObjectTypeFromComponentNames(List<string> p1)
	{
		List<string> list = new List<string>(p1);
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

	private bool GameObjectVisible(Renderer p1, List<string> p2)
	{
		if (gameObject.activeInHierarchy)
		{
			bool flag = p2.Contains("Light");
			bool flag2 = p2.Contains("ParticleSystem") && p2.Contains("ParticleSystemRenderer");
			if (flag | flag2)
			{
				return false;
			}
			if (!p1)
			{
				return true;
			}
			return p1.isVisible;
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

	private bool GameObjectClickable(List<string> p1)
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

	private Rect GameObjectRect(Renderer p1, RectTransform p2)
	{
		Rect result = new Rect(0f, 0f, 0f, 0f);
		if ((bool)p1)
		{
			return RendererToScreenSpace(camera, p1);
		}
		if ((bool)p2)
		{
			return RectTransformToScreenSpace(p2);
		}
		return result;
	}

	private float[] GameObjectPosInScreen(Vector3 p1, Renderer p2, RectTransform p3, Rect p4)
	{
		float[] array = new float[2];
		if ((bool)p2)
		{
			array[0] = p1.x / (float)Screen.width;
			array[1] = p1.y / (float)Screen.height;
		}
		else if ((bool)p3)
		{
			Canvas rootCanvas = GetRootCanvas(gameObject);
			switch ((rootCanvas != null) ? rootCanvas.renderMode : RenderMode.ScreenSpaceOverlay)
			{
			case RenderMode.ScreenSpaceCamera:
			{
				Vector2 vector2 = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, p3.transform.position);
				vector2.Set(vector2.x - p3.rect.width * rootCanvas.scaleFactor * (p3.pivot.x - 0.5f), (float)Screen.height - (vector2.y - p3.rect.height * rootCanvas.scaleFactor * (p3.pivot.y - 0.5f)));
				array[0] = vector2.x / (float)Screen.width;
				array[1] = vector2.y / (float)Screen.height;
				break;
			}
			case RenderMode.WorldSpace:
			{
				Vector2 vector = RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, p3.transform.position);
				array[0] = vector.x / (float)Screen.width;
				array[1] = ((float)Screen.height - vector.y) / (float)Screen.height;
				break;
			}
			default:
				array[0] = p4.center.x / (float)Screen.width;
				array[1] = p4.center.y / (float)Screen.height;
				break;
			}
		}
		return array;
	}

	private Canvas GetRootCanvas(GameObject p1)
	{
		Canvas componentInParent = p1.GetComponentInParent<Canvas>();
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

	private float[] GameObjectSizeInScreen(Rect p1, RectTransform p2)
	{
		float[] array = new float[2];
		if ((bool)p2)
		{
			Canvas rootCanvas = GetRootCanvas(gameObject);
			switch ((rootCanvas != null) ? rootCanvas.renderMode : RenderMode.ScreenSpaceOverlay)
			{
			case RenderMode.ScreenSpaceCamera:
			{
				Rect rect2 = RectTransformUtility.PixelAdjustRect(p2, rootCanvas);
				return new float[2]
				{
					rect2.width * rootCanvas.scaleFactor / (float)Screen.width,
					rect2.height * rootCanvas.scaleFactor / (float)Screen.height
				};
			}
			case RenderMode.WorldSpace:
			{
				Rect rect = p2.rect;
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
					p1.width / (float)Screen.width,
					p1.height / (float)Screen.height
				};
			}
		}
		return new float[2]
		{
			p1.width / (float)Screen.width,
			p1.height / (float)Screen.height
		};
	}

	private float[] GameObjectAnchorInScreen(Renderer p1, Rect p2, Vector3 p3)
	{
		float[] array = new float[2] { 0.5f, 0.5f };
		if ((bool)rectTransform)
		{
			Vector2 pivot = rectTransform.pivot;
			array[0] = pivot.get_Item(0);
			array[1] = 1f - pivot.get_Item(1);
			return array;
		}
		if (!p1)
		{
			return array;
		}
		float[] array2 = new float[2]
		{
			(p3.x - p2.xMin) / p2.width,
			(p3.y - p2.yMin) / p2.height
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

	protected static Vector2 WorldToGUIPoint(Camera p1, Vector3 p2)
	{
		Vector2 result = Vector2.zero;
		if (p1 != null)
		{
			result = p1.WorldToScreenPoint(p2);
			result.y = (float)Screen.height - result.y;
		}
		return result;
	}

	protected static Rect RendererToScreenSpace(Camera p1, Renderer p2)
	{
		Vector3 center = p2.bounds.center;
		Vector3 extents = p2.bounds.extents;
		Vector2[] array = new Vector2[8]
		{
			WorldToGUIPoint(p1, new Vector3(center.x - extents.x, center.y - extents.y, center.z - extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x + extents.x, center.y - extents.y, center.z - extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x - extents.x, center.y - extents.y, center.z + extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x + extents.x, center.y - extents.y, center.z + extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x - extents.x, center.y + extents.y, center.z - extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x + extents.x, center.y + extents.y, center.z - extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x - extents.x, center.y + extents.y, center.z + extents.z)),
			WorldToGUIPoint(p1, new Vector3(center.x + extents.x, center.y + extents.y, center.z + extents.z))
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

	protected static Rect RectTransformToScreenSpace(RectTransform p1)
	{
		Vector2 vector = Vector2.Scale(p1.rect.size, p1.lossyScale);
		Rect result = new Rect(p1.position.x, (float)Screen.height - p1.position.y, vector.x, vector.y);
		result.x -= p1.pivot.x * vector.x;
		result.y -= (1f - p1.pivot.y) * vector.y;
		return result;
	}

	public static bool SetText(GameObject p1, string p2)
	{
		if (p1 != null)
		{
			InputField component = p1.GetComponent<InputField>();
			if (component != null)
			{
				component.text = p2;
				return true;
			}
		}
		return false;
	}
}
