using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class MonoExtension
{
	public const float Epsilon = 0.0001f;

	public static T GetOrAddComponent<T>(this GameObject p1) where T : Component
	{
		if (p1 == null)
		{
			return null;
		}
		T component = p1.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return p1.AddComponent<T>();
	}

	public static void SetParent(this GameObject p1, GameObject p2)
	{
		if (p1 != null && p2 != null)
		{
			p1.transform.SetParent(p2.transform);
		}
	}

	public static void SetActiveSafely(this GameObject p1, bool p2)
	{
		if (p1 != null && p1.activeSelf != p2)
		{
			p1.SetActive(p2);
		}
	}

	public static void SetSpriteSafely(this Image p1, Sprite p2)
	{
		if (p1 != null)
		{
			p1.sprite = p2;
		}
	}

	public static void SetLayer(this GameObject p1, int p2, bool p3 = true)
	{
		p1.layer = p2;
		if (p3)
		{
			Transform[] componentsInChildren = p1.transform.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = p2;
			}
		}
	}

	public static void SetActiveSafely(this Component p1, bool p2)
	{
		if (p1 != null && p1.gameObject != null && p1.gameObject.activeSelf != p2)
		{
			p1.gameObject.SetActive(p2);
		}
	}

	public static void SetEnableSafely(this Behaviour p1, bool p2)
	{
		if (p1 != null)
		{
			p1.enabled = p2;
		}
	}

	public static void AddClickListener(this Button p1, UnityAction p2)
	{
		if (p1 != null && p2 != null)
		{
			p1.onClick.AddListener(p2);
		}
	}

	public static GameObject FindChild(this GameObject p1, string p2)
	{
		if (p1 != null)
		{
			Transform transform = p1.transform.Find(p2);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public static T FindChildComponent<T>(this GameObject p1, string p2)
	{
		GameObject gameObject = p1.FindChild(p2);
		if (null == gameObject)
		{
			return default;
		}
		T component = gameObject.GetComponent<T>();
		if (component == null)
		{
			return default;
		}
		return component;
	}

	public static string GetRoute(this Transform p1, Transform p2 = null, string p3 = "/")
	{
		string text = p1.name;
		Transform parent = p1.parent;
		while (parent != p2)
		{
			text = $"{parent.name}{p3}{text}";
			parent = parent.parent;
		}
		return text;
	}

	public static Transform SetPositionX(this Transform p1, float p2)
	{
		Vector3 position = p1.position;
		p1.position = new Vector3(p2, position.y, position.z);
		return p1;
	}

	public static Transform SetPositionY(this Transform p1, float p2)
	{
		Vector3 position = p1.position;
		p1.position = new Vector3(position.x, p2, position.z);
		return p1;
	}

	public static Transform SetPositionZ(this Transform p1, float p2)
	{
		Vector3 position = p1.position;
		p1.position = new Vector3(position.x, position.y, p2);
		return p1;
	}

	public static Transform SetLocalPositionX(this Transform p1, float p2)
	{
		Vector3 localPosition = p1.localPosition;
		localPosition.x = p2;
		p1.localPosition = localPosition;
		return p1;
	}

	public static Transform SetLocalPositionY(this Transform p1, float p2)
	{
		Vector3 localPosition = p1.localPosition;
		localPosition.y = p2;
		p1.localPosition = localPosition;
		return p1;
	}

	public static Transform SetLocalPositionZ(this Transform p1, float p2)
	{
		Vector3 localPosition = p1.localPosition;
		localPosition.z = p2;
		p1.localPosition = localPosition;
		return p1;
	}

	public static RectTransform SetAnchoredPositionX(this RectTransform p1, float p2)
	{
		Vector3 vector = p1.anchoredPosition;
		vector.x = p2;
		p1.anchoredPosition = vector;
		return p1;
	}

	public static RectTransform SetAnchoredPositionY(this RectTransform p1, float p2)
	{
		Vector3 vector = p1.anchoredPosition;
		vector.y = p2;
		p1.anchoredPosition = vector;
		return p1;
	}

	public static RectTransform SetAnchoredPositionZ(this RectTransform p1, float p2)
	{
		Vector3 vector = p1.anchoredPosition;
		vector.z = p2;
		p1.anchoredPosition = vector;
		return p1;
	}

	public static Transform SetLocalScaleX(this Transform p1, float p2)
	{
		Vector3 localScale = p1.localScale;
		localScale.x = p2;
		p1.localScale = localScale;
		return p1;
	}

	public static Transform SetLocalScaleY(this Transform p1, float p2)
	{
		Vector3 localScale = p1.localScale;
		localScale.y = p2;
		p1.localScale = localScale;
		return p1;
	}

	public static Transform SetLocalScaleZ(this Transform p1, float p2)
	{
		Vector3 localScale = p1.localScale;
		localScale.z = p2;
		p1.localScale = localScale;
		return p1;
	}

	public static Vector2 CenterPosition(this Transform p1)
	{
		RectTransform rectTransform = p1 as RectTransform;
		float x = rectTransform.position.x - rectTransform.rect.width * rectTransform.lossyScale.x * (rectTransform.pivot.x - 0.5f);
		float y = rectTransform.position.y - rectTransform.rect.height * rectTransform.lossyScale.y * (rectTransform.pivot.y - 0.5f);
		return new Vector2(x, y);
	}

	public static bool IsNearlySamePosition(this Transform p1, Transform p2, float p3)
	{
		return p1.position.IsNearlySamePosition(p2.position, p3);
	}

	public static bool IsNearlySamePosition(this Transform p1, Transform p2, float p3, out float p4)
	{
		return p1.position.IsNearlySamePosition(p2.position, p3, out p4);
	}

	public static bool IsNearlySamePosition(this RectTransform p1, RectTransform p2, float p3)
	{
		return p1.anchoredPosition.IsNearlySamePosition(p2.anchoredPosition, p3);
	}

	public static bool IsNearlySamePosition(this RectTransform p1, RectTransform p2, float p3, out float p4)
	{
		return p1.anchoredPosition.IsNearlySamePosition(p2.anchoredPosition, p3, out p4);
	}

	public static bool IsNearlySamePosition(this Vector3 p1, Vector3 p2, float p3)
	{
		return (p1 - p2).sqrMagnitude <= p3 * p3;
	}

	public static bool IsNearlySamePosition(this Vector3 p1, Vector3 p2, float p3, out float p4)
	{
		if (p3 < 0f)
		{
			p3 = Mathf.Abs(p3);
		}
		p4 = (p1 - p2).magnitude;
		return p4 <= p3;
	}

	public static bool IsNearlySamePosition(this Vector2 p1, Vector2 p2, float p3)
	{
		return (p1 - p2).sqrMagnitude <= p3 * p3;
	}

	public static bool IsNearlySamePosition(this Vector2 p1, Vector2 p2, float p3, out float p4)
	{
		if (p3 < 0f)
		{
			p3 = Mathf.Abs(p3);
		}
		p4 = (p1 - p2).magnitude;
		return p4 <= p3;
	}

	public static void ScrollToTop(this ScrollRect p1)
	{
		if (p1 != null)
		{
			p1.normalizedPosition = new Vector2(0f, 1f);
		}
	}

	public static void ScrollToBottom(this ScrollRect p1)
	{
		if (p1 != null)
		{
			p1.normalizedPosition = new Vector2(1f, 0f);
		}
	}

	public static void SetTextSafely(this Text p1, string p2)
	{
		if (p1 != null)
		{
			p1.text = ((p2 != null) ? p2 : string.Empty);
		}
	}

	public static void SetTextSafely(this Text p1, int p2)
	{
		if (p1 != null)
		{
			p1.text = p2.ToString();
		}
	}

	public static void SetFillAmountSafely(this Image p1, float p2)
	{
		if (p1 != null)
		{
			p1.fillAmount = p2;
		}
	}

	public static void SetColorSafely(this Graphic p1, Color p2)
	{
		if (p1 != null)
		{
			p1.color = p2;
		}
	}

	public static void SetAlpha(this Graphic p1, float p2)
	{
		if (p1 != null)
		{
			Color color = p1.color;
			color.a = Mathf.Clamp01(p2);
			p1.color = color;
		}
	}

	public static void SetWidth(this RectTransform p1, float p2)
	{
		if (p1 != null)
		{
			Vector2 sizeDelta = p1.sizeDelta;
			sizeDelta.x = p2;
			p1.sizeDelta = sizeDelta;
		}
	}

	public static void SetHeight(this RectTransform p1, float p2)
	{
		if (p1 != null)
		{
			Vector2 sizeDelta = p1.sizeDelta;
			sizeDelta.y = p2;
			p1.sizeDelta = sizeDelta;
		}
	}

	public static void SetSizeDelta(this RectTransform p1, float p2, float p3)
	{
		if (p1 != null)
		{
			p1.sizeDelta = new Vector2(p2, p3);
		}
	}

	public static void SetSizeDelta(this RectTransform p1, Vector2 p2)
	{
		if (p1 != null)
		{
			p1.sizeDelta = p2;
		}
	}

	public static void SetAlpha(this CanvasGroup p1, float p2)
	{
		if (p1 != null)
		{
			p1.alpha = p2;
		}
	}

	public static bool CheckParticleLoop(this Transform p1)
	{
		if (p1 == null)
		{
			return false;
		}
		Transform transform = p1.transform.Find("Efx");
		if (transform != null)
		{
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if (component != null)
			{
				return component.main.loop;
			}
			return false;
		}
		ParticleSystem[] componentsInChildren = p1.GetComponentsInChildren<ParticleSystem>();
		if (componentsInChildren.Length == 0)
		{
			return true;
		}
		ParticleSystem[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].main.loop)
			{
				return true;
			}
		}
		return false;
	}

	public static float GetParticleDuration(this Transform p1)
	{
		if (p1 == null)
		{
			return 0f;
		}
		Transform transform = p1.transform.Find("Efx");
		if (transform != null)
		{
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if (component != null)
			{
				return component.main.duration;
			}
		}
		float num = 0f;
		ParticleSystem[] componentsInChildren = p1.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			num = Mathf.Max(componentsInChildren[i].main.duration, num);
		}
		return num;
	}

	public static void SetParticlePlayOnAwake(this ParticleSystem p1, bool p2)
	{
		if (p1 != null)
		{
			ParticleSystem.MainModule main = p1.main;
			main.playOnAwake = p2;
		}
	}

	public static T GetValueSafely<T>(this IList<T> p1, int p2, T p3 = default(T))
	{
		if (p1 != null && p2 >= 0 && p2 < p1.Count)
		{
			return p1.get_Item(p2);
		}
		return p3;
	}

	public static T GetValueSafelyByLast<T>(this IList<T> p1, int p2, T p3 = default(T))
	{
		if (p1 != null && p1.Count > 0)
		{
			return p1.GetValueSafely(p2, p1.get_Item(p1.Count - 1));
		}
		return p3;
	}

	public static bool ContainsStr(this IList<string> p1, string p2)
	{
		if (p1 != null && p1.Count > 0)
		{
			for (int i = 0; i < p1.Count; i++)
			{
				if (p1.get_Item(i) == p2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsNullOrEmpty<T>(this T[] p1)
	{
		if (p1 != null)
		{
			return p1.Length == 0;
		}
		return true;
	}

	public static bool IsNullOrEmpty(this ICollection p1)
	{
		if (p1 != null)
		{
			return p1.Count == 0;
		}
		return true;
	}

	public static bool IsIndexValid(this IList p1, int p2)
	{
		if (p1 != null && p2 >= 0)
		{
			return p2 < p1.Count;
		}
		return false;
	}

	public static void SortGameObjectsLayer<T>(this List<T> p1) where T : MonoBehaviour
	{
		p1.Sort((T val, T val2) =>
		{
			float x = val.gameObject.transform.position.x;
			float y = val.gameObject.transform.position.y;
			float x2 = val2.gameObject.transform.position.x;
			float y2 = val2.gameObject.transform.position.y;
			if (Mathf.Approximately(y, y2))
			{
				if (x > x2)
				{
					return -1;
				}
				return 1;
			}
			return (!(y > y2)) ? 1 : (-1);
		});
		for (int num = 0; num < p1.Count; num++)
		{
			if (p1.get_Item(num).gameObject.transform.GetSiblingIndex() != num)
			{
				p1.get_Item(num).gameObject.transform.SetSiblingIndex(num);
			}
		}
	}

	public static void ResetScrollNormalizedPosition(this ScrollRect p1, int p2, bool p3 = true)
	{
		LayoutGroup layoutGroup = ((null == p1 || null == p1.content) ? null : p1.content.GetComponent<LayoutGroup>());
		if (!(layoutGroup != null))
		{
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(p1.content);
		Vector2 size = p1.content.rect.size;
		Vector2 size2 = p1.viewport.rect.size;
		float num = ((layoutGroup is HorizontalLayoutGroup) ? (size.get_Item(0) - size2.get_Item(0)) : (size.get_Item(1) - size2.get_Item(1)));
		if (num <= 1f)
		{
			return;
		}
		int childCount = layoutGroup.transform.childCount;
		int num2 = 0;
		float num3 = 0f;
		float num4 = 0f;
		for (int i = 0; i < childCount; i++)
		{
			RectTransform rectTransform = layoutGroup.transform.GetChild(i) as RectTransform;
			if (!(rectTransform == null) && rectTransform.gameObject.activeSelf)
			{
				num4 = ((layoutGroup is HorizontalLayoutGroup) ? rectTransform.rect.width : rectTransform.rect.height);
				if (num2 >= p2)
				{
					break;
				}
				num3 += num4;
				if (num2 < p2)
				{
					num3 += ((layoutGroup is HorizontalOrVerticalLayoutGroup) ? (layoutGroup as HorizontalOrVerticalLayoutGroup).spacing : 0f);
				}
				num2++;
			}
		}
		float num5 = ((layoutGroup is HorizontalLayoutGroup) ? p1.horizontalNormalizedPosition : p1.verticalNormalizedPosition);
		float num6 = num5 * num;
		float num7 = num6 + ((layoutGroup is HorizontalLayoutGroup) ? size2.get_Item(0) : size2.get_Item(1));
		if (!p3)
		{
			float num8 = num3;
			if (num8 >= num6 && num8 + num4 <= num7)
			{
				return;
			}
		}
		float num9 = num3 / num;
		if (layoutGroup is HorizontalLayoutGroup)
		{
			num5 = ((layoutGroup.GetComponent<RectTransform>().pivot.x <= 0.5f) ? Mathf.Clamp01(num9) : Mathf.Clamp01(1f - num9));
			p1.horizontalNormalizedPosition = num5;
		}
		else if (layoutGroup is VerticalLayoutGroup)
		{
			num5 = ((layoutGroup.GetComponent<RectTransform>().pivot.y <= 0.5f) ? Mathf.Clamp01(num9) : Mathf.Clamp01(1f - num9));
			p1.verticalNormalizedPosition = num5;
		}
	}
}
