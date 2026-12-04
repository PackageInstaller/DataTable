using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UIDoTween : UIComponentBase
{
	private List<string> _UIButtonAnimTrigger = new List<string> { "Normal", "Highlighted", "Pressed", "Disabled" };

	public string animName = "New Animation";

	[SerializeField]
	private List<UIDoTweenAnimation> animations = new List<UIDoTweenAnimation>();

	private bool isInitialized;

	private Dictionary<string, UIDoTweenAnimation> animationDictionary;

	public int AnimationCount => animations.Count;

	public List<UIDoTweenAnimation> Animations => animations;

	public void AddUIDoTweenProperty(int index)
	{
		if (index >= 0 && index < animations.Count)
		{
			animations.get_Item(index).propertys.Add(new UIDoTweenProperty());
		}
	}

	public void RemoveUIDoTweenProperty(int index, int selIndex)
	{
		if (index >= 0 && index < animations.Count && selIndex >= 0 && selIndex < animations.get_Item(index).propertys.Count)
		{
			animations.get_Item(index).propertys.RemoveAt(selIndex);
		}
	}

	private void PlayTween(UIDoTweenAnimation animation)
	{
		if (animation == null)
		{
			return;
		}
		foreach (UIDoTweenProperty property in animation.propertys)
		{
			if (property.targetGameObject == null)
			{
				continue;
			}
			if (!property.IsSelfOrChild(gameObject))
			{
				break;
			}
			if (property.tweenInstance != null && property.tweenInstance.IsActive())
			{
				property.tweenInstance.Kill();
			}
			switch (property.tweenType)
			{
			case UITweenType.Move:
				property.tweenInstance = property.targetGameObject.transform.DOLocalMove(property.targetVector, property.duration).SetEase(property.easeType);
				break;
			case UITweenType.Scale:
			{
				RectTransform component3 = property.targetGameObject.GetComponent<RectTransform>();
				property.tweenInstance = component3.DOScale(property.targetVector, property.duration).SetEase(property.easeType);
				break;
			}
			case UITweenType.Rotate:
				property.tweenInstance = property.targetGameObject.transform.DOLocalRotate(property.targetVector, property.duration).SetEase(property.easeType);
				break;
			case UITweenType.Fade:
			{
				CanvasGroup canvasGroup = property.targetGameObject.transform.GetComponent<CanvasGroup>();
				if (canvasGroup == null)
				{
					return;
				}
				property.tweenInstance = DOTween.To(() => canvasGroup.alpha, (float x) =>
				{
					canvasGroup.alpha = x;
				}, property.targetFloat, property.duration).SetEase(property.easeType);
				break;
			}
			case UITweenType.Color:
			{
				Image component = property.targetGameObject.GetComponent<Image>();
				if (component != null)
				{
					property.tweenInstance = component.DOColor(property.targetColor, property.duration).SetEase(property.easeType);
				}
				UITextMeshPro component2 = property.targetGameObject.GetComponent<UITextMeshPro>();
				if (component2 != null)
				{
					property.tweenInstance = component2.DOColor(property.targetColor, property.duration).SetEase(property.easeType);
				}
				break;
			}
			}
		}
	}

	private void StopTween(UIDoTweenAnimation animation)
	{
		if (animation == null)
		{
			return;
		}
		foreach (UIDoTweenProperty property in animation.propertys)
		{
			if (property.tweenInstance != null && property.tweenInstance.IsActive())
			{
				property.tweenInstance.Kill();
			}
		}
	}

	public string UpdateTargetPath(int index, int selIndex)
	{
		if (index >= 0 && index < animations.Count && selIndex >= 0 && selIndex < animations.get_Item(index).propertys.Count)
		{
			return animations.get_Item(index).propertys.get_Item(selIndex).RefreshRelativePath(gameObject);
		}
		return string.Empty;
	}

	public GameObject UpdateTargetGameobject(int index, int selIndex)
	{
		if (index >= 0 && index < animations.Count && selIndex >= 0 && selIndex < animations.get_Item(index).propertys.Count)
		{
			return animations.get_Item(index).propertys.get_Item(selIndex).ResolvePath(gameObject);
		}
		return null;
	}

	public static string GetGameObjectAbsolutePath(GameObject obj)
	{
		if (obj == null)
		{
			return string.Empty;
		}
		string text = obj.name;
		Transform parent = obj.transform.parent;
		while (parent != null)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		return text;
	}

	private void TestSimpleTween(GameObject targetObject)
	{
		if (!(targetObject == null))
		{
			Debug.Log("Testing simple tween on: " + targetObject.name);
			TweenerCore<Vector3, Vector3, VectorOptions> t = targetObject.transform.DOMove(targetObject.transform.position + Vector3.right * 100f, 2f).SetEase(Ease.OutQuad).OnStart(() =>
			{
				Debug.Log("Test tween STARTED");
			})
				.OnUpdate(() =>
				{
					Debug.Log($"Test position: {targetObject.transform.position}");
				})
				.OnComplete(() =>
				{
					Debug.Log("Test tween COMPLETED");
				});
			Debug.Log($"Test tween created - IsActive: {t.IsActive()}, IsPlaying: {t.IsPlaying()}");
		}
	}

	public bool HasAnimation(string animationName)
	{
		Initialize();
		return animationDictionary.ContainsKey(animationName);
	}

	public void PlayAnimation(string animationName)
	{
		Initialize();
		foreach (KeyValuePair<string, UIDoTweenAnimation> item in animationDictionary)
		{
			StopTween(item.Value);
		}
		if (animationDictionary.ContainsKey(animationName))
		{
			PlayTween(animationDictionary.get_Item(animationName));
		}
		else
		{
			Debug.LogWarning("动画 '" + animationName + "' 不存在!", this);
		}
	}

	private void Initialize()
	{
		if (isInitialized)
		{
			return;
		}
		animationDictionary = new Dictionary<string, UIDoTweenAnimation>();
		foreach (UIDoTweenAnimation animation in animations)
		{
			if (!string.IsNullOrEmpty(animation.animName) && !animationDictionary.ContainsKey(animation.animName))
			{
				animationDictionary.Add(animation.animName, animation);
			}
		}
		isInitialized = true;
	}

	public void AddAnimation()
	{
		animations.Add(new UIDoTweenAnimation(animName + animations.Count));
		isInitialized = false;
	}

	public void AddUIButtonAnimation()
	{
		Initialize();
		for (int i = 0; i < _UIButtonAnimTrigger.Count; i++)
		{
			string key = _UIButtonAnimTrigger.get_Item(i);
			if (!animationDictionary.ContainsKey(key))
			{
				animations.Add(new UIDoTweenAnimation(key));
			}
		}
		isInitialized = false;
	}

	public void RemoveAnimation(int index)
	{
		if (index >= 0 && index < animations.Count)
		{
			StopTween(animations.get_Item(index));
			animations.RemoveAt(index);
			isInitialized = false;
		}
	}

	public void PlayAnimation(int index)
	{
		if (index >= 0 && index < animations.Count)
		{
			PlayAnimation(animations.get_Item(index).animName);
		}
		else
		{
			Debug.LogWarning($"动画index : '{index}' 不存在!", this);
		}
	}
}
