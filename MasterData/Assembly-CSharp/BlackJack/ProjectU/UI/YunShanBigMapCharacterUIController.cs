using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class YunShanBigMapCharacterUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playerPosStateCtrl;

	[AutoBind("./HeroMoveUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_playerStateCtrl;

	[AutoBind("./HeroMoveUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public RectTransform m_playerStateRect;

	[AutoBind("./AppearFx", AutoBindAttribute.InitState.NotInit, false)]
	public ParticleSystem m_playerTeleportEffect;

	public float TeleportEffectDuration => m_playerTeleportEffect.main.duration;

	public void PlayMoveAni(string _1, string _1, Action<bool> _1)
	{
		m_playerStateCtrl.SetToUIStateExtra(_1);
		m_playerPosStateCtrl.SetToUIStateExtra(_1, _1: false, _1: true, _1);
	}

	public void ShowOrHidePlayer(bool _1)
	{
		m_playerStateRect.gameObject.SetActiveSafely(_1);
	}

	public void UpdateStandState(int _1)
	{
		string text = $"Stand{_1}";
		m_playerPosStateCtrl.SetToUIStateExtra(text);
		m_playerStateCtrl.SetToUIStateExtra("Standby");
	}

	public void PlayTeleportEffect()
	{
		m_playerTeleportEffect.SetActiveSafely(_1: true);
		m_playerTeleportEffect.Simulate(0f);
		m_playerTeleportEffect.Play();
	}

	public void StopTeleportEffect()
	{
		m_playerTeleportEffect.SetActiveSafely(_1: false);
	}
}
