using UnityEngine;
using UnityEngine.UI;

namespace Utage;

[AddComponentMenu("Utage/Lib/UI/UguiNovelTextBrPageIcon")]
public class UguiNovelTextBrPageIcon : Text
{
	public UguiNovelText novelText;

	private void Update()
	{
		Vector2 vector = novelText.EndPosition;
		gameObject.transform.localPosition = vector;
	}
}
