using UnityEngine;

public class UsageHint : MonoBehaviour
{
	public enum HintType
	{
		Info,
		Warning,
		Error
	}

	public string editorLabel;

	public HintType hintType;

	[Multiline]
	[Tooltip("提示内容")]
	public string hint;
}
