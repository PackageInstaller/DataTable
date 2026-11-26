using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
public abstract class AvatarProperty
{
	public static string precision = "F4";

	public static string splitter = ";";

	public static string vectorprecision = "{0:F4},{1:F4},{2:F4},{3:F4}";

	public static char[] vectorsplitter = new char[1] { ',' };

	public string name;

	public abstract void Apply(Material mpb);

	public abstract AvatarProperty Clone();

	public static AvatarProperty FromString(string serializedString)
	{
		char[] separator = new char[1] { splitter.get_Chars(0) };
		string[] array = serializedString.Split(separator, StringSplitOptions.RemoveEmptyEntries);
		if (array.Length < 3)
		{
			array = new List<string>(array) { "0", "0" }.ToArray();
		}
		switch (array[0])
		{
		case "Float":
			return new AvatarFloatProperty
			{
				Value = Convert.ToSingle(array[1]),
				name = array[2]
			};
		case "Int":
			return new AvatarIntProperty
			{
				Value = Convert.ToInt32(array[1]),
				name = array[2]
			};
		case "Color":
		{
			Color color = Color.white;
			ColorUtility.TryParseHtmlString(array[1], out color);
			return new AvatarColorProperty
			{
				Value = color,
				name = array[2]
			};
		}
		case "Vector":
		{
			string[] array2 = array[1].Split(vectorsplitter);
			float x = Convert.ToSingle(array2[0]);
			float y = Convert.ToSingle(array2[1]);
			float z = Convert.ToSingle(array2[2]);
			float w = Convert.ToSingle(array2[3]);
			return new AvatarVectorProperty
			{
				Value = new Vector4(x, y, z, w),
				name = array[2]
			};
		}
		case "VectorArray":
			return new AvatarVectorArrayProperty
			{
				name = array[2]
			};
		case "Texture":
			return new AvatarTextureProperty
			{
				name = array[2]
			};
		case "FloatArray":
			return new AvatarFloatArrayProperty
			{
				name = array[2]
			};
		case "Matrix":
			return new AvatarMatrixProperty
			{
				name = array[2]
			};
		case "MatrixArray":
			return new AvatarMatrixArrayProperty
			{
				name = array[2]
			};
		case "ComputeBuffer":
			return new AvatarComputeBufferProperty
			{
				name = array[2]
			};
		case "ConstantComputeBuffer":
			return new AvatarConstantComputeBufferProperty
			{
				name = array[2]
			};
		default:
			return null;
		}
	}

	public override string ToString()
	{
		return "property" + splitter + name;
	}
}
