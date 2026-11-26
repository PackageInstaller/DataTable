using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization.Formatters.Binary;
using Azur.Gameplay.Core.Asset;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

namespace Lens.Gameplay.World.Tools;

public class WorldUtil
{
	public static GameObject GetGameObject(string name, bool isCreate = true)
	{
		GameObject gameObject = GameObject.Find(name);
		if (!gameObject & isCreate)
		{
			gameObject = new GameObject(name);
		}
		return gameObject;
	}

	public static Vector3 RotatePointAroundPivot(Vector3 point, Vector3 pivot, Vector3 euler)
	{
		Vector3 vector = point - pivot;
		return Quaternion.Euler(euler) * vector + pivot;
	}

	public static Texture2D ScreenShot(Rect rect, params Camera[] cameraList)
	{
		RenderTexture temporary = RenderTexture.GetTemporary((int)rect.width, (int)rect.height, 24, GraphicsFormat.R16G16B16A16_SFloat);
		Texture2D texture2D = AssetManager.Instance.NewTexture2D("WorldUtil-ScreenShot", (int)rect.width, (int)rect.height);
		texture2D.name = "WorldUtil_cs";
		foreach (Camera obj in cameraList)
		{
			obj.targetTexture = temporary;
			obj.Render();
			RenderTexture renderTexture = (RenderTexture.active = RenderTexture.GetTemporary(temporary.width, temporary.height, 24, GraphicsFormat.R8G8B8A8_SRGB));
			Graphics.Blit(temporary, renderTexture);
			texture2D.ReadPixels(rect, 0, 0);
			texture2D.Apply();
			obj.targetTexture = null;
			RenderTexture.active = null;
			RenderTexture.ReleaseTemporary(renderTexture);
		}
		RenderTexture.ReleaseTemporary(temporary);
		return texture2D;
	}

	public static string SaveTexture2D(Texture2D t2d, string path)
	{
		byte[] bytes = t2d.EncodeToJPG();
		string text = "ResourcesAssets/UI/Texture/MiniMap/" + path + ".png";
		File.WriteAllBytes(Application.dataPath + "/" + text, bytes);
		return "Assets/" + text;
	}

	public static string MakeRelativePath(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return "";
		}
		return path.Substring(path.IndexOf("Assets/", StringComparison.OrdinalIgnoreCase));
	}

	public static string GetWorldCSVPath()
	{
		return "Assets/Program/World/CSVConfig/world_config.csv";
	}

	public static T DeepCopyByReflection<T>(T obj)
	{
		Type type = obj.GetType();
		object obj2;
		if (type.IsValueType)
		{
			obj2 = obj;
		}
		else
		{
			obj2 = Activator.CreateInstance(type);
			MemberInfo[] members = obj.GetType().GetMembers();
			foreach (MemberInfo memberInfo in members)
			{
				if (memberInfo.MemberType == MemberTypes.Field)
				{
					FieldInfo fieldInfo = (FieldInfo)memberInfo;
					object value = fieldInfo.GetValue(obj);
					if (value is ICloneable)
					{
						fieldInfo.SetValue(obj2, (value as ICloneable).Clone());
					}
					else
					{
						fieldInfo.SetValue(obj2, DeepCopyByReflection(value));
					}
				}
				else
				{
					if (memberInfo.MemberType != MemberTypes.Property)
					{
						continue;
					}
					PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
					if (!(propertyInfo.GetSetMethod(nonPublic: false) != null))
					{
						continue;
					}
					try
					{
						object value2 = propertyInfo.GetValue(obj, null);
						if (value2 is ICloneable)
						{
							propertyInfo.SetValue(obj2, (value2 as ICloneable).Clone(), null);
						}
						else
						{
							propertyInfo.SetValue(obj2, DeepCopyByReflection(value2), null);
						}
					}
					catch (Exception)
					{
					}
				}
			}
		}
		return (T)obj2;
	}

	public static T DeepCopyBySerialize<T>(T obj)
	{
		MemoryStream memoryStream = new MemoryStream();
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		binaryFormatter.Serialize(memoryStream, obj);
		memoryStream.Seek(0L, SeekOrigin.Begin);
		object obj2 = binaryFormatter.Deserialize(memoryStream);
		memoryStream.Close();
		return (T)obj2;
	}
}
