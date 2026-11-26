using System;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class AnimPlay
{
	public Animation animation;

	public string animName;

	public float delaytime;

	public Action callback;

	public AnimPlay next { get; private set; }

	public AnimPlay(Animation anim, string name, float delay, Action func)
	{
		animation = anim;
		animName = name;
		delaytime = delay;
		callback = func;
	}

	public AnimPlay SetNext(Animation anim, string name, float delay, Action onCallback = null)
	{
		next = new AnimPlay(anim, name, delay, onCallback);
		return next;
	}
}
