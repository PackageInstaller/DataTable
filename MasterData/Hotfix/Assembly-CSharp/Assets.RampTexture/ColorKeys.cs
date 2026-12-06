using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.RampTexture;

public class ColorKeys : ScriptableObject
{
	public enum MCJILMACFCB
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

		public Key(Color DEMILDDLMBN, float LMPKNNDBFFF)
		{
			color = DEMILDDLMBN;
			time = LMPKNNDBFFF;
			id = GetHashCode();
		}
	}

	public List<Key> keys = new List<Key>();

	public MCJILMACFCB blendMode;

	public bool randomizeColour;

	public int Count => keys.Count;

	private void OnEnable()
	{
	}

	private ColorKeys()
	{
		keys.Add(new Key(Color.black, 0f));
		keys.Add(new Key(Color.white, 1f));
	}

	public Color NNANHFAGKBI(float LMPKNNDBFFF)
	{
		Key key = keys.get_Item(0);
		Key key2 = keys.get_Item(keys.Count - 1);
		for (int i = 0; i < keys.Count; i++)
		{
			if (keys.get_Item(i).time < LMPKNNDBFFF)
			{
				key = keys.get_Item(i);
			}
			if (keys.get_Item(i).time > LMPKNNDBFFF)
			{
				key2 = keys.get_Item(i);
				break;
			}
		}
		if (blendMode == MCJILMACFCB.Linear)
		{
			float t = Mathf.InverseLerp(key.time, key2.time, LMPKNNDBFFF);
			return Color.Lerp(key.color, key2.color, t);
		}
		return key2.color;
	}
}
