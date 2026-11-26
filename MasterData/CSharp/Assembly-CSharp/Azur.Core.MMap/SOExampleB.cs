using System.Collections.Generic;
using UnityEngine;

namespace Azur.Core.MMap;

[CreateAssetMenu(menuName = "Scriptable Object/SOExampleB", fileName = "SOExampleB")]
public class SOExampleB : ScriptableObject, IConfigSourceBeforeWrite
{
	public int a;

	public SOExampleA soExampleA;

	public List<string> stringList;

	public Dictionary<string, int> stringDic;

	public Dictionary<int, int> intDic;

	[AzurConfigIgnore]
	public Dictionary<int, int> intDicB;

	public Keyframe keyframe;

	[AzurConfigField]
	public int propertyA { get; set; }

	public int propertyB { get; set; }

	public void OnBeforeWrite()
	{
		stringDic = null;
		intDic = null;
		if (stringList != null)
		{
			stringDic = new Dictionary<string, int>();
			intDic = new Dictionary<int, int>();
			for (int i = 0; i < stringList.Count; i++)
			{
				stringDic.set_Item(stringList.get_Item(i), i);
				intDic.Add(i, i);
			}
		}
	}
}
