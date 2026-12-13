using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public static class MonoExtension
{
	public const float Epsilon = 0.0001f;

	public static T GetOrAddComponent<T>(this GameObject _1) where T : Component
	{
		if (_1 == null)
		{
			return null;
		}
		T component = _1.GetComponent<T>();
		if (component != null)
		{
			return component;
		}
		return _1.AddComponent<T>();
	}

	public static void SetParent(this GameObject _1, GameObject _1)
	{
		if (_1 != null && _1 != null)
		{
			_1.transform.SetParent(_1.transform);
		}
	}

	public static void SetActiveSafely(this GameObject _1, bool _1)
	{
		if (_1 != null && _1.activeSelf != _1)
		{
			_1.SetActive(_1);
		}
	}

	public static void SetSpriteSafely(this Image _1, Sprite _1)
	{
		if (_1 != null)
		{
			_1.sprite = _1;
		}
	}

	public static void SetLayer(this GameObject _1, int _1, bool _1 = true)
	{
		_1.layer = _1;
		if (_1)
		{
			Transform[] componentsInChildren = _1.transform.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].gameObject.layer = _1;
			}
		}
	}

	public static void SetActiveSafely(this Component _1, bool _1)
	{
		if (_1 != null && _1.gameObject != null && _1.gameObject.activeSelf != _1)
		{
			_1.gameObject.SetActive(_1);
		}
	}

	public static void SetEnableSafely(this Behaviour _1, bool _1)
	{
		if (_1 != null)
		{
			_1.enabled = _1;
		}
	}

	public static void AddClickListener(this Button _1, UnityAction _1)
	{
		if (_1 != null && _1 != null)
		{
			_1.onClick.AddListener(_1);
		}
	}

	public static GameObject FindChild(this GameObject _1, string _1)
	{
		if (_1 != null)
		{
			Transform transform = _1.transform.Find(_1);
			if (transform != null)
			{
				return transform.gameObject;
			}
		}
		return null;
	}

	public static T FindChildComponent<T>(this GameObject _1, string _1)
	{
		GameObject gameObject = _1.FindChild(_1);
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

	public static string GetRoute(this Transform _1, Transform _1 = null, string _1 = "/")
	{
		string text = _1.name;
		Transform parent = _1.parent;
		while (parent != _1)
		{
			text = $"{parent.name}{_1}{text}";
			parent = parent.parent;
		}
		return text;
	}

	public static Transform SetPositionX(this Transform _1, float _1)
	{
		Vector3 position = _1.position;
		_1.position = new Vector3(_1, position.y, position.z);
		return _1;
	}

	public static Transform SetPositionY(this Transform _1, float _1)
	{
		Vector3 position = _1.position;
		_1.position = new Vector3(position.x, _1, position.z);
		return _1;
	}

	public static Transform SetPositionZ(this Transform _1, float _1)
	{
		Vector3 position = _1.position;
		_1.position = new Vector3(position.x, position.y, _1);
		return _1;
	}

	public static Transform SetLocalPositionX(this Transform _1, float _1)
	{
		Vector3 localPosition = _1.localPosition;
		localPosition.x = _1;
		_1.localPosition = localPosition;
		return _1;
	}

	public static Transform SetLocalPositionY(this Transform _1, float _1)
	{
		Vector3 localPosition = _1.localPosition;
		localPosition.y = _1;
		_1.localPosition = localPosition;
		return _1;
	}

	public static Transform SetLocalPositionZ(this Transform _1, float _1)
	{
		Vector3 localPosition = _1.localPosition;
		localPosition.z = _1;
		_1.localPosition = localPosition;
		return _1;
	}

	public static RectTransform SetAnchoredPositionX(this RectTransform _1, float _1)
	{
		Vector3 vector = _1.anchoredPosition;
		vector.x = _1;
		_1.anchoredPosition = vector;
		return _1;
	}

	public static RectTransform SetAnchoredPositionY(this RectTransform _1, float _1)
	{
		Vector3 vector = _1.anchoredPosition;
		vector.y = _1;
		_1.anchoredPosition = vector;
		return _1;
	}

	public static RectTransform SetAnchoredPositionZ(this RectTransform _1, float _1)
	{
		Vector3 vector = _1.anchoredPosition;
		vector.z = _1;
		_1.anchoredPosition = vector;
		return _1;
	}

	public static Transform SetLocalScaleX(this Transform _1, float _1)
	{
		Vector3 localScale = _1.localScale;
		localScale.x = _1;
		_1.localScale = localScale;
		return _1;
	}

	public static Transform SetLocalScaleY(this Transform _1, float _1)
	{
		Vector3 localScale = _1.localScale;
		localScale.y = _1;
		_1.localScale = localScale;
		return _1;
	}

	public static Transform SetLocalScaleZ(this Transform _1, float _1)
	{
		Vector3 localScale = _1.localScale;
		localScale.z = _1;
		_1.localScale = localScale;
		return _1;
	}

	public static Vector2 CenterPosition(this Transform _1)
	{
		RectTransform rectTransform = _1 as RectTransform;
		float x = rectTransform.position.x - rectTransform.rect.width * rectTransform.lossyScale.x * (rectTransform.pivot.x - 0.5f);
		float y = rectTransform.position.y - rectTransform.rect.height * rectTransform.lossyScale.y * (rectTransform.pivot.y - 0.5f);
		return new Vector2(x, y);
	}

	public static bool IsNearlySamePosition(this Transform _1, Transform _1, float _1)
	{
		return _1.position.IsNearlySamePosition(_1.position, _1);
	}

	public static bool IsNearlySamePosition(this Transform _1, Transform _1, float _1, out float _1)
	{
		return _1.position.IsNearlySamePosition(_1.position, _1, out _1);
	}

	public static bool IsNearlySamePosition(this RectTransform _1, RectTransform _1, float _1)
	{
		return _1.anchoredPosition.IsNearlySamePosition(_1.anchoredPosition, _1);
	}

	public static bool IsNearlySamePosition(this RectTransform _1, RectTransform _1, float _1, out float _1)
	{
		return _1.anchoredPosition.IsNearlySamePosition(_1.anchoredPosition, _1, out _1);
	}

	public static bool IsNearlySamePosition(this Vector3 _1, Vector3 _1, float _1)
	{
		return (_1 - _1).sqrMagnitude <= _1 * _1;
	}

	public static bool IsNearlySamePosition(this Vector3 _1, Vector3 _1, float _1, out float _1)
	{
		if (_1 < 0f)
		{
			_1 = Mathf.Abs(_1);
		}
		_1 = (_1 - _1).magnitude;
		return _1 <= _1;
	}

	public static bool IsNearlySamePosition(this Vector2 _1, Vector2 _1, float _1)
	{
		return (_1 - _1).sqrMagnitude <= _1 * _1;
	}

	public static bool IsNearlySamePosition(this Vector2 _1, Vector2 _1, float _1, out float _1)
	{
		if (_1 < 0f)
		{
			_1 = Mathf.Abs(_1);
		}
		_1 = (_1 - _1).magnitude;
		return _1 <= _1;
	}

	public static void ScrollToTop(this ScrollRect _1)
	{
		if (_1 != null)
		{
			_1.normalizedPosition = new Vector2(0f, 1f);
		}
	}

	public static void ScrollToBottom(this ScrollRect _1)
	{
		if (_1 != null)
		{
			_1.normalizedPosition = new Vector2(1f, 0f);
		}
	}

	public static void SetTextSafely(this Text _1, string _1)
	{
		if (_1 != null)
		{
			_1.text = ((_1 != null) ? _1 : string.Empty);
		}
	}

	public static void SetTextSafely(this Text _1, int _1)
	{
		if (_1 != null)
		{
			_1.text = _1.ToString();
		}
	}

	public static void SetFillAmountSafely(this Image _1, float _1)
	{
		if (_1 != null)
		{
			_1.fillAmount = _1;
		}
	}

	public static void SetColorSafely(this Graphic _1, Color _1)
	{
		if (_1 != null)
		{
			_1.color = _1;
		}
	}

	public static void SetAlpha(this Graphic _1, float _1)
	{
		if (_1 != null)
		{
			Color color = _1.color;
			color.a = Mathf.Clamp01(_1);
			_1.color = color;
		}
	}

	public static void SetWidth(this RectTransform _1, float _1)
	{
		if (_1 != null)
		{
			Vector2 sizeDelta = _1.sizeDelta;
			sizeDelta.x = _1;
			_1.sizeDelta = sizeDelta;
		}
	}

	public static void SetHeight(this RectTransform _1, float _1)
	{
		if (_1 != null)
		{
			Vector2 sizeDelta = _1.sizeDelta;
			sizeDelta.y = _1;
			_1.sizeDelta = sizeDelta;
		}
	}

	public static void SetSizeDelta(this RectTransform _1, float _1, float _1)
	{
		if (_1 != null)
		{
			_1.sizeDelta = new Vector2(_1, _1);
		}
	}

	public static void SetSizeDelta(this RectTransform _1, Vector2 _1)
	{
		if (_1 != null)
		{
			_1.sizeDelta = _1;
		}
	}

	public static void SetAlpha(this CanvasGroup _1, float _1)
	{
		if (_1 != null)
		{
			_1.alpha = _1;
		}
	}

	public static bool CheckParticleLoop(this Transform _1)
	{
		if (_1 == null)
		{
			return false;
		}
		Transform transform = _1.transform.Find("Efx");
		if (transform != null)
		{
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if (component != null)
			{
				return component.main.loop;
			}
			return false;
		}
		ParticleSystem[] componentsInChildren = _1.GetComponentsInChildren<ParticleSystem>();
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

	public static float GetParticleDuration(this Transform _1)
	{
		if (_1 == null)
		{
			return 0f;
		}
		Transform transform = _1.transform.Find("Efx");
		if (transform != null)
		{
			ParticleSystem component = transform.GetComponent<ParticleSystem>();
			if (component != null)
			{
				return component.main.duration;
			}
		}
		float num = 0f;
		ParticleSystem[] componentsInChildren = _1.GetComponentsInChildren<ParticleSystem>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			num = Mathf.Max(componentsInChildren[i].main.duration, num);
		}
		return num;
	}

	public static void SetParticlePlayOnAwake(this ParticleSystem _1, bool _1)
	{
		if (_1 != null)
		{
			ParticleSystem.MainModule main = _1.main;
			main.playOnAwake = _1;
		}
	}

	public static T GetValueSafely<T>(this IList<T> _1, int _1, T _1 = default(T))
	{
		if (_1 != null && _1 >= 0 && _1 < _1.Count)
		{
			return _1.get_Item(_1);
		}
		return _1;
	}

	public static T GetValueSafelyByLast<T>(this IList<T> _1, int _1, T _1 = default(T))
	{
		if (_1 != null && _1.Count > 0)
		{
			return _1.GetValueSafely(_1, _1.get_Item(_1.Count - 1));
		}
		return _1;
	}

	public static bool ContainsStr(this IList<string> _1, string _1)
	{
		if (_1 != null && _1.Count > 0)
		{
			for (int i = 0; i < _1.Count; i++)
			{
				if (_1.get_Item(i) == _1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool IsNullOrEmpty<T>(this T[] _1)
	{
		if (_1 != null)
		{
			return _1.Length == 0;
		}
		return true;
	}

	public static bool IsNullOrEmpty(this ICollection _1)
	{
		if (_1 != null)
		{
			return _1.Count == 0;
		}
		return true;
	}

	public static bool IsIndexValid(this IList _1, int _1)
	{
		if (_1 != null && _1 >= 0)
		{
			return _1 < _1.Count;
		}
		return false;
	}

	public static void SortGameObjectsLayer<T>(this List<T> _1) where T : MonoBehaviour
	{
		_1.Sort((T val, T val2) =>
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
		for (int num = 0; num < _1.Count; num++)
		{
			if (_1.get_Item(num).gameObject.transform.GetSiblingIndex() != num)
			{
				_1.get_Item(num).gameObject.transform.SetSiblingIndex(num);
			}
		}
	}

	public static void ResetScrollNormalizedPosition(this ScrollRect _1, int _1, bool _1 = true)
	{
		LayoutGroup layoutGroup = ((null == _1 || null == _1.content) ? null : _1.content.GetComponent<LayoutGroup>());
		if (!(layoutGroup != null))
		{
			return;
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(_1.content);
		Vector2 size = _1.content.rect.size;
		Vector2 size2 = _1.viewport.rect.size;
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
				if (num2 >= _1)
				{
					break;
				}
				num3 += num4;
				if (num2 < _1)
				{
					num3 += ((layoutGroup is HorizontalOrVerticalLayoutGroup) ? (layoutGroup as HorizontalOrVerticalLayoutGroup).spacing : 0f);
				}
				num2++;
			}
		}
		float num5 = ((layoutGroup is HorizontalLayoutGroup) ? _1.horizontalNormalizedPosition : _1.verticalNormalizedPosition);
		float num6 = num5 * num;
		float num7 = num6 + ((layoutGroup is HorizontalLayoutGroup) ? size2.get_Item(0) : size2.get_Item(1));
		if (!_1)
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
			_1.horizontalNormalizedPosition = num5;
		}
		else if (layoutGroup is VerticalLayoutGroup)
		{
			num5 = ((layoutGroup.GetComponent<RectTransform>().pivot.y <= 0.5f) ? Mathf.Clamp01(num9) : Mathf.Clamp01(1f - num9));
			_1.verticalNormalizedPosition = num5;
		}
	}
}
