using System;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public interface IToastView
{
	string GameObjectName { get; set; }

	bool IsActiveSelf { get; }

	void SetActive(bool p1);

	void Inflate(IToastData p1);

	void Play(Action p1);
}
