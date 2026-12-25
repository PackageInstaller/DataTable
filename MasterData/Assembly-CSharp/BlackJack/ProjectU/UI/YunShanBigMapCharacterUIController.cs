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

	public void PlayMoveAni(string p1, string p2, Action<bool> p3)
	{
		m_playerStateCtrl.SetToUIStateExtra(p1);
		m_playerPosStateCtrl.SetToUIStateExtra(p2, p2: false, p3: true, p3);
	}

	public void ShowOrHidePlayer(bool p1)
	{
		m_playerStateRect.gameObject.SetActiveSafely(p1);
	}

	public void UpdateStandState(int p1)
	{
		string p2 = $"Stand{p1}";
		m_playerPosStateCtrl.SetToUIStateExtra(p2);
		m_playerStateCtrl.SetToUIStateExtra("Standby");
	}

	public void PlayTeleportEffect()
	{
		m_playerTeleportEffect.SetActiveSafely(p2: true);
		m_playerTeleportEffect.Simulate(0f);
		m_playerTeleportEffect.Play();
	}

	public void StopTeleportEffect()
	{
		m_playerTeleportEffect.SetActiveSafely(p2: false);
	}
}
