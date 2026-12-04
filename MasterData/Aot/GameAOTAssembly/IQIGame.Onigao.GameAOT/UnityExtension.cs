using System;
using System.Reflection;
using System.Text;
using Cinemachine;
using IQIGame.Onigao.Framework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace IQIGame.Onigao.GameAOT;

public static class UnityExtension
{
	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		T val = gameObject.GetComponent<T>();
		if (val == null)
		{
			val = gameObject.AddComponent<T>();
		}
		return val;
	}

	public static T GetOrAddComponent<T>(this GameObject gameObject, bool isAdd) where T : Component
	{
		if (isAdd)
		{
			return gameObject.AddComponent<T>();
		}
		return gameObject.GetOrAddComponent<T>();
	}

	public static T Find<T>(this Transform transform, string path) where T : Component
	{
		Transform transform2 = transform.Find(path);
		if (transform2 != null)
		{
			return transform2.GetComponent<T>();
		}
		return null;
	}

	public static T Find<T>(this GameObject gameOjbect, string path) where T : Component
	{
		return gameOjbect.transform.Find<T>(path);
	}

	public static GameObject Instantiate(this GameObject go)
	{
		Transform parent = ((go == null) ? null : go.transform.parent);
		return Instantiate(go, parent);
	}

	public static GameObject Instantiate(this GameObject go, Transform parent)
	{
		try
		{
			return UnityEngine.Object.Instantiate(go, parent);
		}
		catch (ArgumentNullException ex) when (ex.ParamName == "shader")
		{
			LogInstantiateShaderError(go, parent, ex);
			throw;
		}
	}

	public static GameObject Instantiate(this GameObject go, GameObject parent)
	{
		return Instantiate(go, (parent == null) ? null : parent.transform);
	}

	private static void LogInstantiateShaderError(GameObject source, Transform parent, Exception ex)
	{
		try
		{
			FieldInfo field = typeof(Graphic).GetField("m_Material", BindingFlags.Instance | BindingFlags.NonPublic);
			StringBuilder stringBuilder = new StringBuilder(512);
			stringBuilder.Append("[UnityExtension.Instantiate] Instantiate failed because shader is null. source=");
			stringBuilder.Append((source == null) ? "null" : source.name);
			stringBuilder.Append(", parent=");
			stringBuilder.Append((parent == null) ? "null" : parent.name);
			if (source != null)
			{
				Renderer[] componentsInChildren = source.GetComponentsInChildren<Renderer>(includeInactive: true);
				int num = 0;
				int num2 = 0;
				Renderer[] array = componentsInChildren;
				foreach (Renderer renderer in array)
				{
					Material[] sharedMaterials = renderer.sharedMaterials;
					if (sharedMaterials == null)
					{
						continue;
					}
					for (int j = 0; j < sharedMaterials.Length; j++)
					{
						Material material = sharedMaterials[j];
						if (material != null && material.shader == null)
						{
							num++;
							if (num2 < 5)
							{
								num2++;
								stringBuilder.Append($"\nRendererNullShader[{num2}]: renderer={renderer.name}, mat={material.name}, index={j}");
							}
						}
					}
				}
				Graphic[] componentsInChildren2 = source.GetComponentsInChildren<Graphic>(includeInactive: true);
				int num3 = 0;
				int num4 = 0;
				Graphic[] array2 = componentsInChildren2;
				foreach (Graphic graphic in array2)
				{
					Material material2 = field?.GetValue(graphic) as Material;
					if (material2 != null && material2.shader == null)
					{
						num3++;
						if (num4 < 5)
						{
							num4++;
							stringBuilder.Append($"\nGraphicNullShader[{num4}]: graphic={graphic.name}, mat={material2.name}");
						}
					}
				}
				stringBuilder.Append($"\nRendererCount={componentsInChildren.Length}, GraphicCount={componentsInChildren2.Length}, NullShaderRendererMatCount={num}, NullShaderGraphicMatCount={num3}");
			}
			LogGame.LogError(stringBuilder.ToString());
			LogGame.LogException(ex);
		}
		catch (Exception message)
		{
			LogGame.LogError(message);
		}
	}

	public static void SetLayerRecursively(this GameObject obj, int newLayer)
	{
		if (null == obj)
		{
			return;
		}
		obj.layer = newLayer;
		foreach (Transform item in obj.transform)
		{
			if (!(null == item))
			{
				item.gameObject.SetLayerRecursively(newLayer);
			}
		}
	}

	public static void SetLayer(this Transform trans, int layerMask)
	{
		Transform[] componentsInChildren = trans.GetComponentsInChildren<Transform>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layerMask;
		}
	}

	public static void DestroyChildrenExcept(this Transform transform, Transform exceptTransform, bool destroyImmediate = false)
	{
		for (int i = 0; i < transform.childCount; i++)
		{
			if (!(transform.GetChild(i) == exceptTransform))
			{
				if (destroyImmediate)
				{
					UnityEngine.Object.DestroyImmediate(transform.GetChild(i).gameObject);
				}
				else
				{
					UnityEngine.Object.Destroy(transform.GetChild(i).gameObject);
				}
			}
		}
	}

	public static void SetLocalX(this Transform t, float x)
	{
		Vector3 localPosition = t.localPosition;
		localPosition.x = x;
		t.localPosition = localPosition;
	}

	public static void SetLocalY(this Transform t, float y)
	{
		Vector3 localPosition = t.localPosition;
		localPosition.y = y;
		t.localPosition = localPosition;
	}

	public static void SetLocalZ(this Transform t, float z)
	{
		Vector3 localPosition = t.localPosition;
		localPosition.z = z;
		t.localPosition = localPosition;
	}

	public static float GetLocalX(this Transform t)
	{
		return t.localPosition.x;
	}

	public static float GetLocalY(this Transform t)
	{
		return t.localPosition.y;
	}

	public static float GetLocalZ(this Transform t)
	{
		return t.localPosition.z;
	}

	public static void SetPosX(this Transform t, float x)
	{
		Vector3 position = t.position;
		position.x = x;
		t.position = position;
	}

	public static void SetPosY(this Transform t, float y)
	{
		Vector3 position = t.position;
		position.y = y;
		t.position = position;
	}

	public static void SetPosZ(this Transform t, float z)
	{
		Vector3 position = t.position;
		position.z = z;
		t.position = position;
	}

	public static float GetPosX(this Transform t)
	{
		return t.position.x;
	}

	public static float GetPosY(this Transform t)
	{
		return t.position.y;
	}

	public static float GetPosZ(this Transform t)
	{
		return t.position.z;
	}

	public static void AddClickEvent(this ExButton b, UnityAction e)
	{
		b.onClick.AddListener(e);
	}

	public static void ExInstantManualUpdate(this CinemachineBrain cinemachineBrain)
	{
		CinemachineBlendDefinition.Style style = cinemachineBrain.m_DefaultBlend.m_Style;
		cinemachineBrain.m_DefaultBlend.m_Style = CinemachineBlendDefinition.Style.Cut;
		cinemachineBrain.ManualUpdate();
		cinemachineBrain.m_DefaultBlend.m_Style = style;
	}

	public static void SafeDestroy(UnityEngine.Object rObj)
	{
		if ((bool)rObj)
		{
			UnityEngine.Object.Destroy(rObj);
		}
	}

	public static float GetValue(this AnimationCurve curve, float time)
	{
		if (curve == null)
		{
			return 0f;
		}
		float num;
		if (curve.keys.Length == 0)
		{
			num = 0f;
		}
		else
		{
			Keyframe[] keys = curve.keys;
			num = keys[keys.Length - 1].time;
		}
		float num2 = num;
		if (num2 < time)
		{
			time = num2;
		}
		return curve.Evaluate(time);
	}
}
