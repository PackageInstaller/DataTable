using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSnap.Client;

[Serializable]
public class UIDoTweenAnimation
{
	public enum TweenType
	{
		Move,
		Scale,
		Rotate,
		Fade,
		Color
	}

	[Header("基础设置")]
	[SerializeField]
	public string animName = "New Animation";

	[SerializeField]
	public List<UIDoTweenProperty> propertys = new List<UIDoTweenProperty>();

	public UIDoTweenAnimation()
	{
	}

	public UIDoTweenAnimation(string name)
	{
		animName = name;
	}
}
