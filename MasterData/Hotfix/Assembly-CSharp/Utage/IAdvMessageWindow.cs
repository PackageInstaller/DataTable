using System;
using UnityEngine;

namespace Utage;

public interface IAdvMessageWindow
{
	AdvBackLogStyle BackLogStyle { get; }

	bool NeedHideDefaultTop { get; }

	GameObject gameObject { get; }

	void SwitchAutoAni(bool isAuto);

	void OnInit(AdvMessageWindowManager windowManager);

	void OnReset();

	void OnChangeCurrent(bool isCurrent);

	void OnChangeActive(bool isActive, bool needHideDefaultTop = false);

	void FadeOut(Action callback);

	void OnTextChanged(AdvMessageWindow window, float textFadeTime = 0f);

	void Pause();

	void Resume();
}
