using System;
using System.Reflection;
using UnityEngine;

namespace IQIGame.Rendering;

public static class GameRenderUtility
{
	public struct CameraCorners
	{
		public Vector3 FarTopL;

		public Vector3 FarTopR;

		public Vector3 FarBtmL;

		public Vector3 FarBtmR;

		public Vector3 NearTopL;

		public Vector3 NearTopR;

		public Vector3 NearBtmL;

		public Vector3 NearBtmR;

		public Vector3 FarMaxL;

		public Vector3 FarMaxR;

		public Vector3 NearMaxL;

		public Vector3 NearMaxR;
	}

	public static void DeepCopyByReflect<T>(T obj, object carrier)
	{
		if (obj is string || obj.GetType().IsValueType)
		{
			return;
		}
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			try
			{
				fieldInfo.SetValue(carrier, DeepCopyByReflect(fieldInfo.GetValue(obj)));
			}
			catch
			{
			}
		}
	}

	public static T DeepCopyByReflect<T>(T obj)
	{
		if (obj is string || obj.GetType().IsValueType)
		{
			return obj;
		}
		object obj2 = Activator.CreateInstance(obj.GetType());
		FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (FieldInfo fieldInfo in fields)
		{
			try
			{
				fieldInfo.SetValue(obj2, DeepCopyByReflect(fieldInfo.GetValue(obj)));
			}
			catch
			{
			}
		}
		return (T)obj2;
	}

	public static string GetNameWithType(this object obj, Type defaultType = null)
	{
		if (obj == null)
		{
			if (defaultType == null)
			{
				return "None";
			}
			return "None (" + defaultType.Name + ")";
		}
		if (!(obj is UnityEngine.Object))
		{
			return obj.GetType().Name;
		}
		return ((UnityEngine.Object)obj).name + " (" + obj.GetType().Name + ")";
	}

	public static float ConvertVerticalFOVToHorizontally(float fov, float aspect)
	{
		return Mathf.Atan(Mathf.Tan(fov * ((float)Math.PI / 180f) * 0.5f) * aspect) * 2f * 57.29578f;
	}

	public static CameraCorners GetLocalCameraCorners(Camera camera, float z, float widthExt)
	{
		widthExt = Mathf.Max(0f, widthExt);
		z = Mathf.Max(0f, z);
		float fieldOfView = camera.fieldOfView;
		float f = Camera.VerticalToHorizontalFieldOfView(fieldOfView, camera.aspect) * ((float)Math.PI / 180f) * 0.5f;
		float num = Mathf.Tan(f) * z + widthExt;
		float f2 = fieldOfView * ((float)Math.PI / 180f) * 0.5f;
		float num2 = Mathf.Tan(f2) * z;
		Vector3 farTopR = new Vector3(num, num2, z);
		Vector3 farTopL = new Vector3(0f - num, num2, z);
		Vector3 farBtmR = new Vector3(num, 0f - num2, z);
		Vector3 farBtmL = new Vector3(0f - num, 0f - num2, z);
		float num3 = camera.nearClipPlane - widthExt;
		float num4 = Mathf.Tan(f) * num3 + widthExt;
		float num5 = Mathf.Tan(f2) * num3;
		Vector3 nearTopR = new Vector3(num4, num5, num3);
		Vector3 nearTopL = new Vector3(0f - num4, num5, num3);
		Vector3 nearBtmR = new Vector3(num4, 0f - num5, num3);
		Vector3 nearBtmL = new Vector3(0f - num4, 0f - num5, num3);
		return new CameraCorners
		{
			FarTopR = farTopR,
			FarTopL = farTopL,
			FarBtmR = farBtmR,
			FarBtmL = farBtmL,
			NearTopR = nearTopR,
			NearTopL = nearTopL,
			NearBtmR = nearBtmR,
			NearBtmL = nearBtmL
		};
	}

	public static CameraCorners GetCameraCorners(Camera camera, float length, float widthExt)
	{
		CameraCorners localCameraCorners = GetLocalCameraCorners(camera, length, widthExt);
		Transform transform = camera.transform;
		Matrix4x4 matrix4x = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
		float num = (transform.eulerAngles.x + 360f) % 360f;
		Vector3 vector = ((num > 180f) ? matrix4x.MultiplyPoint(localCameraCorners.FarTopR) : matrix4x.MultiplyPoint(localCameraCorners.FarBtmR));
		vector = new Vector3(vector.x, transform.position.y, vector.z);
		Vector3 vector2 = ((num > 180f) ? matrix4x.MultiplyPoint(localCameraCorners.FarTopL) : matrix4x.MultiplyPoint(localCameraCorners.FarBtmL));
		vector2 = new Vector3(vector2.x, transform.position.y, vector2.z);
		Vector3 vector3 = ((num > 180f) ? matrix4x.MultiplyPoint(localCameraCorners.NearTopR) : matrix4x.MultiplyPoint(localCameraCorners.NearBtmR));
		vector3 = new Vector3(vector3.x, transform.position.y, vector3.z);
		Vector3 vector4 = ((num > 180f) ? matrix4x.MultiplyPoint(localCameraCorners.NearTopL) : matrix4x.MultiplyPoint(localCameraCorners.NearBtmL));
		vector4 = new Vector3(vector4.x, transform.position.y, vector4.z);
		CameraCorners result = localCameraCorners;
		result.FarMaxR = vector;
		result.FarMaxL = vector2;
		result.NearMaxR = vector3;
		result.NearMaxL = vector4;
		return result;
	}

	public static (Vector3 pos, Quaternion rot, Vector3 scale) DisassemblyTRSMatrix(Matrix4x4 m)
	{
		Vector3 position = m.GetPosition();
		Quaternion rotation = m.rotation;
		Vector3 lossyScale = m.lossyScale;
		return (pos: position, rot: rotation, scale: lossyScale);
	}

	public static Vector4 MultiVector4(Vector4 a, Vector4 b)
	{
		return new Vector4(a.x * b.x, a.y * b.y, a.z * b.z, a.w * b.w);
	}

	public static Vector4 SqrtVector4(Vector4 a)
	{
		return new Vector4(Mathf.Sqrt(a.x), Mathf.Sqrt(a.y), Mathf.Sqrt(a.z), Mathf.Sqrt(a.w));
	}

	public static int GetBlendModePass(GameRender.BlendMode mode)
	{
		return mode switch
		{
			GameRender.BlendMode.Blend => 11, 
			GameRender.BlendMode.Addtive => 12, 
			GameRender.BlendMode.Premultiply => 13, 
			GameRender.BlendMode.SoftAdd => 4, 
			GameRender.BlendMode.Multiply => 3, 
			GameRender.BlendMode.Multiply2x => 14, 
			GameRender.BlendMode.Darken => 8, 
			GameRender.BlendMode.Lighten => 7, 
			GameRender.BlendMode.Screen => 4, 
			GameRender.BlendMode.Luminance => 9, 
			GameRender.BlendMode.LuminanceStep => 10, 
			GameRender.BlendMode.Lerp => 2, 
			GameRender.BlendMode.AlphaLerp => 1, 
			GameRender.BlendMode.Invert => 15, 
			_ => throw new ArgumentOutOfRangeException("mode", mode, "不支持的混合模式"), 
		};
	}

	public static Vector4 ColorBlendToVectorCorrected(Vector4 srcColor, Vector4 destColor, float factor, GameRender.BlendMode mode)
	{
		Vector4 vector;
		switch (mode)
		{
		case GameRender.BlendMode.Invert:
			return new Vector4(1f - srcColor.x, 1f - srcColor.y, 1f - srcColor.z, srcColor.w);
		case GameRender.BlendMode.Lerp:
			vector = destColor;
			break;
		case GameRender.BlendMode.Blend:
		case GameRender.BlendMode.AlphaLerp:
			vector = srcColor + (destColor - srcColor) * destColor.w;
			break;
		case GameRender.BlendMode.Addtive:
			vector = srcColor + destColor;
			break;
		case GameRender.BlendMode.Premultiply:
			vector = destColor + srcColor * (1f - destColor.w);
			break;
		case GameRender.BlendMode.SoftAdd:
		case GameRender.BlendMode.Screen:
			vector = Vector4.one - MultiVector4(Vector4.one - srcColor, Vector4.one - destColor);
			break;
		case GameRender.BlendMode.Multiply:
			vector = MultiVector4(srcColor, destColor);
			break;
		case GameRender.BlendMode.Multiply2x:
			vector = 2f * MultiVector4(srcColor, destColor);
			break;
		case GameRender.BlendMode.Darken:
			vector = Vector4.Min(srcColor, destColor);
			break;
		case GameRender.BlendMode.Lighten:
			vector = Vector4.Max(srcColor, destColor);
			break;
		case GameRender.BlendMode.Luminance:
			vector = srcColor + (destColor - srcColor) * (0.2126f * srcColor.x + 0.7152f * srcColor.y + 0.0722f * srcColor.z);
			break;
		case GameRender.BlendMode.LuminanceStep:
			vector = ((0.2126f * destColor.x + 0.7152f * destColor.y + 0.0722f * destColor.z >= 1E-05f) ? destColor : srcColor);
			break;
		default:
			throw new ArgumentOutOfRangeException("mode", mode, "不支持的混合模式");
		}
		Vector4 vector2 = srcColor + (vector - srcColor) * factor;
		return new Vector4(Mathf.Clamp01(vector2.x), Mathf.Clamp01(vector2.y), Mathf.Clamp01(vector2.z), factor);
	}

	public static Vector4 ColorBlendToVector(Vector4 srcColor, Vector4 destColor, float factor, GameRender.BlendMode mode)
	{
		if (mode == GameRender.BlendMode.Invert)
		{
			return new Vector4(1f - srcColor.x, 1f - srcColor.y, 1f - srcColor.z, srcColor.w);
		}
		Vector4 vector = Vector4.zero;
		switch (mode)
		{
		case GameRender.BlendMode.Lerp:
			vector = Vector4.Lerp(srcColor, destColor, factor);
			break;
		case GameRender.BlendMode.Blend:
			vector = (1f - factor) * srcColor + factor * destColor;
			break;
		case GameRender.BlendMode.Addtive:
			vector = srcColor + factor * destColor;
			break;
		case GameRender.BlendMode.SoftAdd:
		{
			float num = 0.299f * srcColor.x + 0.587f * srcColor.y + 0.114f * srcColor.z;
			Vector4 a = 2f * srcColor - Vector4.one;
			vector = ((!(num <= 0.5f)) ? (MultiVector4(a, SqrtVector4(destColor) - destColor) + destColor) : (MultiVector4(a, destColor - MultiVector4(destColor, destColor)) + destColor));
			break;
		}
		case GameRender.BlendMode.Multiply:
			vector = (1f - factor) * srcColor + factor * destColor;
			break;
		case GameRender.BlendMode.Multiply2x:
			vector = MultiVector4(srcColor, destColor);
			break;
		case GameRender.BlendMode.Darken:
			vector = Vector4.Min(srcColor, destColor);
			break;
		case GameRender.BlendMode.Lighten:
			vector = Vector4.Max(srcColor, destColor);
			break;
		case GameRender.BlendMode.Screen:
			vector = (1f - factor) * srcColor + factor * (Vector4.one - MultiVector4(Vector4.one - srcColor, Vector4.one - destColor));
			break;
		default:
			Debug.LogError($"混合模式错误：{mode}");
			break;
		}
		return new Vector4(Mathf.Clamp01(vector.x), Mathf.Clamp01(vector.y), Mathf.Clamp01(vector.z), factor);
	}

	public static Vector3 GetMinimumVector(Vector3 a, Vector3 b)
	{
		float x = ((a.x < b.x) ? a.x : b.x);
		float y = ((a.y < b.y) ? a.y : b.y);
		float z = ((a.z < b.z) ? a.z : b.z);
		return new Vector3(x, y, z);
	}

	public static Vector3 GetMaximumVector(Vector3 a, Vector3 b)
	{
		float x = ((a.x > b.x) ? a.x : b.x);
		float y = ((a.y > b.y) ? a.y : b.y);
		float z = ((a.z > b.z) ? a.z : b.z);
		return new Vector3(x, y, z);
	}
}
