using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

[CSPage("pageChallengeSettle")]
public class PageChallengeSettle : Page
{
	private TimerComponent m_TimerComponent;

	private Transform m_Success;

	private Transform m_Fail;

	private Animation m_SucAnim;

	private Animation m_FailAnim;

	public override void Created()
	{
		m_TimerComponent = AddComponent<TimerComponent>();
		m_Success = bind.GetComponent<Transform>("success");
		m_Fail = bind.GetComponent<Transform>("failure");
		m_SucAnim = bind.GetComponent<Animation>("sucAnim");
		m_FailAnim = bind.GetComponent<Animation>("failAnim");
		EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.ChallengeSettle, OnChallengeSettle);
		if (m_Success.gameObject.activeSelf)
		{
			m_Success.gameObject.SetActive(value: false);
		}
		if (m_Fail.gameObject.activeSelf)
		{
			m_Fail.gameObject.SetActive(value: false);
		}
	}

	public override void Destroy()
	{
		base.Destroy();
		m_Success = null;
		m_Fail = null;
		m_SucAnim = null;
		m_FailAnim = null;
		if (EventAdapter<EWorldEvent>.instance != null)
		{
			EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.ChallengeSettle, OnChallengeSettle);
		}
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!gameObject.activeSelf)
		{
			gameObject.SetActive(value: true);
		}
		m_TimerComponent.AddTimerOnce("OnClose", (float ud) =>
		{
			UIManager.Close(name);
		}, 3f);
	}

	public override void OnClose()
	{
		m_TimerComponent.ClearTimer();
		if (m_Success.gameObject.activeSelf)
		{
			m_Success.gameObject.SetActive(value: false);
		}
		if (m_Fail.gameObject.activeSelf)
		{
			m_Fail.gameObject.SetActive(value: false);
		}
		OnCloseCallback();
	}

	private void OnChallengeSettle(EWorldEvent et, VarList data)
	{
		bool flag = data.GetBool(0);
		EChallengeSettleSource eChallengeSettleSource = (EChallengeSettleSource)data.GetInt(1);
		if (flag)
		{
			if (!m_Success.gameObject.activeSelf)
			{
				m_Success.gameObject.SetActive(value: true);
			}
			if (!m_SucAnim.isPlaying)
			{
				m_SucAnim.PlayQueued(ChallengeConst.ChallengeSettleSucIn);
				m_SucAnim.PlayQueued(ChallengeConst.ChallengeSettleSucOut);
				switch (eChallengeSettleSource)
				{
				case EChallengeSettleSource.Dungeon:
					AudioManager.Play("Play_SFX_System_Dungeon_Info_Win");
					break;
				case EChallengeSettleSource.Playable:
					AudioManager.Play("Play_SFX_System_MountChallenge_Win");
					break;
				}
			}
			return;
		}
		if (!m_Fail.gameObject.activeSelf)
		{
			m_Fail.gameObject.SetActive(value: true);
		}
		if (!m_FailAnim.isPlaying)
		{
			m_FailAnim.PlayQueued(ChallengeConst.ChallengeSettleFailIn);
			m_FailAnim.PlayQueued(ChallengeConst.ChallengeSettleFailOut);
			switch (eChallengeSettleSource)
			{
			case EChallengeSettleSource.Dungeon:
				AudioManager.Play("Play_SFX_System_Dungeon_Info_Loose");
				break;
			case EChallengeSettleSource.Playable:
				AudioManager.Play("Play_SFX_System_MountChallenge_Loose");
				break;
			}
		}
	}
}
