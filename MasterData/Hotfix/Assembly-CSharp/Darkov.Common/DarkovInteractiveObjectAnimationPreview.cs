using UnityEngine;

namespace Darkov.Common;

[ExecuteInEditMode]
[DisallowMultipleComponent]
public class DarkovInteractiveObjectAnimationPreview : MonoBehaviour
{
	[SerializeField]
	private uint _templateId;

	[SerializeField]
	private string _prefabPath = string.Empty;

	public uint PLELINGNBKM => _templateId;

	public string MKOAPFHOOAG => _prefabPath;

	public void NPDMGKJOMDO(uint ODILMPPAFDN, string IPHKEPIABKB)
	{
		string text = GPEFLGLFHLL(IPHKEPIABKB);
		if (_templateId != ODILMPPAFDN || !(_prefabPath == text))
		{
			_templateId = ODILMPPAFDN;
			_prefabPath = text;
		}
	}

	private static string GPEFLGLFHLL(string LJOKKHADJFE)
	{
		if (!string.IsNullOrEmpty(LJOKKHADJFE))
		{
			return LJOKKHADJFE.Replace("\\", "/");
		}
		return string.Empty;
	}
}
