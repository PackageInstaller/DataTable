using Azur.Gameplay;
using UnityEngine;

namespace Lens.Gameplay.Utility;

[ExecuteInEditMode]
public class OnEnablePlayAudio : MonoBehaviour, IControlTrackInspectorExtension
{
	[SerializeField]
	[Tooltip("音频事件名称")]
	private string eventName = "";

	[SerializeField]
	[Tooltip("是否启用音效播放（运行时与Timeline预览）")]
	private bool enableAudio = true;

	private const string EventPrefix = "Play_SFX_System_UI_CharEmoji_";

	public string InspectorTitle => "音效控制";

	private void Reset()
	{
		TryAutoSetEventName();
	}

	private void TryAutoSetEventName()
	{
		string text = GetSuffixAfterLastUnderscore(gameObject.name);
		if (!string.IsNullOrWhiteSpace(text))
		{
			text = char.ToUpper(text.get_Chars(0)) + text.Substring(1);
		}
		if (!string.IsNullOrEmpty(text))
		{
			eventName = "Play_SFX_System_UI_CharEmoji_" + text;
		}
	}

	private static string GetSuffixAfterLastUnderscore(string name)
	{
		if (string.IsNullOrEmpty(name))
		{
			return "";
		}
		int num = name.LastIndexOf('_');
		if (num < 0 || num == name.Length - 1)
		{
			return name;
		}
		return name.Substring(num + 1);
	}

	private void OnEnable()
	{
		if (!string.IsNullOrEmpty(eventName) && enableAudio && Application.isPlaying)
		{
			PlayAudioRuntime();
		}
	}

	private void PlayAudioRuntime()
	{
		if (!string.IsNullOrEmpty(eventName) && enableAudio)
		{
			GameAudioManager.PlaySound(eventName, gameObject);
		}
	}
}
