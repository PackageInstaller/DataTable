using TMPro;
using UnityEngine;

namespace CSnap.Client;

[RequireComponent(typeof(CanvasRenderer))]
public class SceneTextMeshPro : TextMeshPro
{
	public void SetText(ulong strId)
	{
		LocalizationManager.Instance.TryGetLanguage(strId, out var value);
		text = value;
	}
}
