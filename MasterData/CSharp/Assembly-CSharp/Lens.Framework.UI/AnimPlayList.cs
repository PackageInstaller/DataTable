using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Framework.UI;

[Serializable]
public class AnimPlayList
{
	public List<(Animation animation, string animName)> anim2Name;

	public float delaytime;

	public Action callback;

	public AnimPlayList next { get; private set; }

	public AnimPlayList(List<(Animation animation, string animName)> animations, float delay, Action func)
	{
		anim2Name = animations;
		delaytime = delay;
		callback = func;
	}

	public AnimPlayList SetNext(List<(Animation animation, string animName)> animations, float delay, Action onCallback = null)
	{
		next = new AnimPlayList(animations, delay, onCallback);
		return next;
	}
}
