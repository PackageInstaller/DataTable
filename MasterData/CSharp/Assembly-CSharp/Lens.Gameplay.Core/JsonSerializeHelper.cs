using Cysharp.Text;
using LitJson;
using UnityEngine;

namespace Lens.Gameplay.Core;

public static class JsonSerializeHelper
{
	private static bool hasAdd;

	public static void AddExporters()
	{
		if (!hasAdd)
		{
			hasAdd = true;
			JsonMapper.RegisterExporter<Vector3>(Export);
			JsonMapper.RegisterExporter<Vector2>(Export);
			JsonMapper.RegisterExporter<Quaternion>(Export);
		}
	}

	private static void Export(Vector3 o, JsonWriter writer)
	{
		writer.Write(ZString.Format("({0},{1},{2})", o.x, o.y, o.z));
	}

	private static void Export(Vector2 o, JsonWriter writer)
	{
		writer.Write(ZString.Format("({0},{1})", o.x, o.y));
	}

	private static void Export(Quaternion o, JsonWriter writer)
	{
		writer.Write(ZString.Format("({0},{1},{2},{3})", o.x, o.y, o.z, o.w));
	}
}
