using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.DialogueSystem;

public class SubtitleMiddleware : MonoBehaviour
{
	public Action onChangeShowSubtitle;

	public Action<string> onShowSubtitle;

	public static Func<string, string> getDialogueText;

	public string subtitleText = "";

	public PlayableDirector director;

	public void Clear()
	{
		onChangeShowSubtitle = null;
		onShowSubtitle = null;
		getDialogueText = null;
	}

	public void ShowSubtitle(string text)
	{
		if (subtitleText != text)
		{
			subtitleText = text;
			if (onChangeShowSubtitle != null)
			{
				onChangeShowSubtitle();
			}
		}
		if (onShowSubtitle != null)
		{
			onShowSubtitle(text);
		}
	}
}
