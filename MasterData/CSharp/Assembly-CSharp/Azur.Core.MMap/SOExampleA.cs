using UnityEngine;

namespace Azur.Core.MMap;

[AzurConfigInterface(typeof(ISOExampleA))]
[CreateAssetMenu(menuName = "Scriptable Object/SOExampleA", fileName = "SOExampleA")]
public class SOExampleA : ScriptableObject
{
	public int a;
}
