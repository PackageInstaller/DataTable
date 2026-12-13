using System;

namespace BlackJack.ProjectU.UI.RewardToastUI;

public interface IToastView
{
	string GameObjectName { get; set; }

	bool IsActiveSelf { get; }

	void SetActive(bool _1);

	void Inflate(IToastData _1);

	void Play(Action _1);
}
