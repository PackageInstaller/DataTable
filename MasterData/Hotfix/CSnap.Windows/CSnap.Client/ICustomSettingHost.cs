using UnityEngine;

namespace CSnap.Client;

public interface ICustomSettingHost
{
	GameObject gameObject { get; }

	RectTransform rectTransform { get; }

	string ScreenId { get; }

	bool IsShow { get; }

	void OnSettingChange();
}
