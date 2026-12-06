using System.Collections.Generic;
using UnityEngine;

namespace App.Framework.Source.Resource;

public class TalkContent
{
	public string ClipName;

	public AnimationCurve AnimationCurve;

	public List<Vector2> ClipKeys;

	public List<Vector2> CopyKeys;

	private int _clipIndex;

	public int ClipIndex
	{
		get
		{
			if (_clipIndex >= 0)
			{
				return _clipIndex;
			}
			return 0;
		}
		set
		{
			_clipIndex = value;
		}
	}
}
