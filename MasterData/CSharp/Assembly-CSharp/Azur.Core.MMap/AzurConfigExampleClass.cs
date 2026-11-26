using System.Collections.Generic;
using UnityEngine;

namespace Azur.Core.MMap;

public class AzurConfigExampleClass
{
	public short shortValue;

	public int intValue;

	public long longValue;

	public string stringValue;

	public Vector3 vector3Value;

	public AzurConfigExampleStruct structValue;

	public AzurConfigExampleEnum enumValue;

	public UObjectId uidValue;

	public long[] longArray;

	public Vector3[] vector3Array;

	public AzurConfigExampleStruct[] structArray;

	public AzurConfigExampleEnum[] enumArray;

	public List<long> longList;

	public List<Vector3> vectorList;

	public List<AzurConfigExampleStruct> structList;

	public List<AzurConfigExampleEnum> enumList;

	public Dictionary<int, string> stringDic;

	public Dictionary<int, AzurConfigExampleStruct> structDic;

	public Dictionary<string, int> intDic;

	public Dictionary<UObjectId, int> uidDic;

	public static AzurConfigExampleClass CreateExample()
	{
		AzurConfigExampleClass azurConfigExampleClass = new AzurConfigExampleClass();
		azurConfigExampleClass.intValue = 1;
		azurConfigExampleClass.longValue = 2L;
		azurConfigExampleClass.stringValue = "string";
		azurConfigExampleClass.vector3Value = new Vector3(1f, 2f, 3f);
		azurConfigExampleClass.structValue = new AzurConfigExampleStruct
		{
			intValue = 1,
			longArray = new long[3] { 1L, 2L, 3L },
			vector3Array = new Vector3[2]
			{
				new Vector3(1f, 2f, 3f),
				new Vector3(4f, 5f, 6f)
			}
		};
		azurConfigExampleClass.enumValue = AzurConfigExampleEnum.Value1;
		azurConfigExampleClass.uidValue = new UObjectId("AssetPath", 1234567890L);
		azurConfigExampleClass.longArray = new long[3] { 1L, 2L, 3L };
		azurConfigExampleClass.vector3Array = new Vector3[2]
		{
			new Vector3(1f, 2f, 3f),
			new Vector3(4f, 5f, 6f)
		};
		azurConfigExampleClass.structArray = new AzurConfigExampleStruct[1]
		{
			new AzurConfigExampleStruct
			{
				intValue = 1,
				longArray = new long[3] { 1L, 2L, 3L },
				vector3Array = new Vector3[2]
				{
					new Vector3(1f, 2f, 3f),
					new Vector3(4f, 5f, 6f)
				}
			}
		};
		azurConfigExampleClass.enumArray = new AzurConfigExampleEnum[2]
		{
			AzurConfigExampleEnum.Value1,
			AzurConfigExampleEnum.Value2
		};
		azurConfigExampleClass.longList = new List<long> { 1L, 2L, 3L };
		azurConfigExampleClass.vectorList = new List<Vector3>
		{
			new Vector3(1f, 2f, 3f),
			new Vector3(4f, 5f, 6f)
		};
		azurConfigExampleClass.structList = new List<AzurConfigExampleStruct>
		{
			new AzurConfigExampleStruct
			{
				intValue = 1,
				longArray = new long[3] { 1L, 2L, 3L },
				vector3Array = new Vector3[2]
				{
					new Vector3(1f, 2f, 3f),
					new Vector3(4f, 5f, 6f)
				}
			}
		};
		azurConfigExampleClass.enumList = new List<AzurConfigExampleEnum>
		{
			AzurConfigExampleEnum.Value1,
			AzurConfigExampleEnum.Value2
		};
		azurConfigExampleClass.stringDic = new Dictionary<int, string>
		{
			{ 1, "string1" },
			{ 2, "string2" }
		};
		azurConfigExampleClass.structDic = new Dictionary<int, AzurConfigExampleStruct> { 
		{
			1,
			new AzurConfigExampleStruct
			{
				intValue = 1,
				longArray = new long[3] { 1L, 2L, 3L },
				vector3Array = new Vector3[2]
				{
					new Vector3(1f, 2f, 3f),
					new Vector3(4f, 5f, 6f)
				}
			}
		} };
		azurConfigExampleClass.intDic = new Dictionary<string, int>
		{
			{ "1", 1 },
			{ "2", 2 }
		};
		azurConfigExampleClass.uidDic = new Dictionary<UObjectId, int>
		{
			{
				new UObjectId("AssetPath1", 1555555L),
				1
			},
			{
				new UObjectId("AssetPath2", 2555555L),
				2
			}
		};
		return azurConfigExampleClass;
	}
}
