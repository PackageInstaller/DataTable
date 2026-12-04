using System;
using IQIGame.Rendering;
using UnityEngine;

[ExecuteAlways]
public class ShaderPropertyRandom : MonoBehaviour
{
	public enum RandomType
	{
		Enabled,
		Update
	}

	[Serializable]
	public struct RandomIntData
	{
		public int from;

		public int to;
	}

	[Serializable]
	public struct RandomFloatData
	{
		public float from;

		public float to;
	}

	[Serializable]
	public struct RandomVectorData
	{
		public Vector4 from;

		public Vector4 to;

		public float fx => from.x;

		public float fy => from.y;

		public float fz => from.z;

		public float fw => from.w;

		public float tx => to.x;

		public float ty => to.y;

		public float tz => to.z;

		public float tw => to.w;
	}

	[Serializable]
	public struct RandomVectorIntData
	{
		public Vector4 from;

		public Vector4 to;

		public float fx => from.x;

		public float fy => from.y;

		public float fz => from.z;

		public float fw => from.w;

		public float tx => to.x;

		public float ty => to.y;

		public float tz => to.z;

		public float tw => to.w;

		public int ix => (int)from.x;

		public int iy => (int)from.y;

		public int iz => (int)from.z;

		public int iw => (int)from.w;

		public int itx => (int)to.x;

		public int ity => (int)to.y;

		public int itz => (int)to.z;

		public int itw => (int)to.w;
	}

	[Serializable]
	public struct RandomColorData
	{
		public Color from;

		public Color to;
	}

	public RandomType timing;

	public GameRender.PropertyType valueType;

	public string key;

	public RandomIntData intData;

	public RandomFloatData floatData;

	public RandomVectorData vectorData;

	public RandomVectorIntData vectorIntData;

	public RandomColorData colorData;

	private Material mat;

	private MaterialPropertyBlock propertyBlock;

	private Renderer render;

	private Material Material
	{
		get
		{
			if (mat == null)
			{
				Renderer component = GetComponent<Renderer>();
				mat = component.material;
			}
			return mat;
		}
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
		propertyBlock = new MaterialPropertyBlock();
		render = GetComponent<Renderer>();
		render.GetPropertyBlock(propertyBlock);
		if (timing == RandomType.Enabled)
		{
			OnRandom();
		}
	}

	private void Update()
	{
		if (timing == RandomType.Update)
		{
			OnRandom();
		}
	}

	private void OnRandom()
	{
		switch (valueType)
		{
		case GameRender.PropertyType.Int:
		{
			int value5 = UnityEngine.Random.Range(intData.from, intData.to);
			propertyBlock.SetInt(key, value5);
			break;
		}
		case GameRender.PropertyType.Float:
		{
			float value4 = UnityEngine.Random.Range(floatData.from, floatData.to);
			propertyBlock.SetFloat(key, value4);
			break;
		}
		case GameRender.PropertyType.Vector:
		{
			float x2 = UnityEngine.Random.Range(vectorData.fx, vectorData.tx);
			float y2 = UnityEngine.Random.Range(vectorData.fy, vectorData.ty);
			float z2 = UnityEngine.Random.Range(vectorData.fz, vectorData.tz);
			float w2 = UnityEngine.Random.Range(vectorData.fw, vectorData.tw);
			Vector4 value3 = new Vector4(x2, y2, z2, w2);
			propertyBlock.SetVector(key, value3);
			break;
		}
		case GameRender.PropertyType.VectorInt:
		{
			float x = Float2IntRandom(vectorIntData.fx, vectorIntData.tx, vectorIntData.ix, vectorIntData.itx);
			float y = Float2IntRandom(vectorIntData.fy, vectorIntData.ty, vectorIntData.iy, vectorIntData.ity);
			float z = Float2IntRandom(vectorIntData.fz, vectorIntData.tz, vectorIntData.iz, vectorIntData.itz);
			float w = Float2IntRandom(vectorIntData.fw, vectorIntData.tw, vectorIntData.iw, vectorIntData.itw);
			Vector4 value2 = new Vector4(x, y, z, w);
			propertyBlock.SetVector(key, value2);
			break;
		}
		case GameRender.PropertyType.Color:
		{
			float r = UnityEngine.Random.Range(colorData.from.r, colorData.to.r);
			float g = UnityEngine.Random.Range(colorData.from.g, colorData.to.g);
			float b = UnityEngine.Random.Range(colorData.from.b, colorData.to.b);
			float a = UnityEngine.Random.Range(colorData.from.a, colorData.to.a);
			Color value = new Color(r, g, b, a);
			propertyBlock.SetColor(key, value);
			break;
		}
		}
		render.SetPropertyBlock(propertyBlock);
	}

	private float Float2IntRandom(float a, float b, int c, int d)
	{
		if (a == b)
		{
			return a;
		}
		return UnityEngine.Random.Range(c, d + 1);
	}
}
