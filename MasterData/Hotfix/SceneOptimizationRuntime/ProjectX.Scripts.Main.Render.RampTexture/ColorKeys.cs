using System;
using System.Collections.Generic;
using UnityEngine;

namespace ProjectX.Scripts.Main.Render.RampTexture;

public class ColorKeys : ScriptableObject
{
	public enum BlendMode
	{
		Linear,
		Discrete
	}

	[Serializable]
	public class Key
	{
		public Color color;

		public float time;

		public int id;

		public Key(Color color, float time)
		{
			this.color = color;
			this.time = time;
			id = GetHashCode();
		}
	}

	public List<Key> keys = new List<Key>();

	public BlendMode blendMode;

	public bool randomizeColour;

	public int Count => keys.Count;

	private ColorKeys()
	{
		keys.Add(new Key(Color.black, 0f));
		keys.Add(new Key(Color.white, 1f));
	}

	private void OnEnable()
	{
	}

	public Color Evaluate(float time)
	{
		Key key = keys.get_Item(0);
		Key key2 = keys.get_Item(keys.Count - 1);
		for (int i = 0; i < keys.Count; i++)
		{
			if (keys.get_Item(i).time < time)
			{
				key = keys.get_Item(i);
			}
			if (keys.get_Item(i).time > time)
			{
				key2 = keys.get_Item(i);
				break;
			}
		}
		if (blendMode == BlendMode.Linear)
		{
			float t = Mathf.InverseLerp(key.time, key2.time, time);
			return Color.Lerp(key.color, key2.color, t);
		}
		return key2.color;
	}
}
