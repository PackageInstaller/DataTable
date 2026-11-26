using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;
using UnityEngine.Playables;
using UnityEngine.Timeline;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideSingleSettle")]
public class PageRogueInsideSingleSettle : Page, IEscSystem, IUISystem
{
	private const string ACTIVE_SUCCESS = "active_success";

	private const string ACTIVE_FAIL = "active_fail";

	private const string BTN_BACK = "btn_back";

	private const string BTN_CLOSE = "btn_close";

	private const string BTN_CHALLENGEAGAIN = "btn_ChallengeAgain";

	private const string ROGUESINGLESETTLEDIRECTOR = "RogueSingleSettleDirector";

	private const string ROGUESINGLESETTLESIGNALRECEIVER = "RogueSingleSettleSignalReceiver";

	private GameObjectBinderWrapBool m_success;

	private GameObjectBinderWrapBool m_fail;

	private LButtonBinderWrap<UnityAction> m_btnBack;

	private LButtonBinderWrap<UnityAction> m_btnChallengeAgain;

	private LButtonBinderWrap<UnityAction> m_btnClose;

	private RogueLikeDungeon m_dungeon;

	private LuaTable m_DungeonStore = LuaShitManager.GetTable("L_DungeonStore");

	private PlayableDirector m_Director;

	private SignalReceiver m_signalReceiver;

	private SignalAsset m_signalAsset;

	private UnityEvent m_unityEvent = new UnityEvent();

	private bool m_isOnClose;

	private bool m_isRetryChallenge;

	private bool m_isOnEnd;

	private bool m_isShow = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_success = new GameObjectBinderWrapBool("active_success", bind);
		m_fail = new GameObjectBinderWrapBool("active_fail", bind);
		m_btnBack = new LButtonBinderWrap<UnityAction>("btn_back", bind);
		m_btnChallengeAgain = new LButtonBinderWrap<UnityAction>("btn_ChallengeAgain", bind);
		m_btnClose = new LButtonBinderWrap<UnityAction>("btn_close", bind);
	}

	public override void Created()
	{
		m_btnBack.Add = OnClickBack;
		m_btnClose.Add = OnClickClose;
		m_btnChallengeAgain.Add = OnClickAgain;
		m_Director = bind.GetComponent<PlayableDirector>("RogueSingleSettleDirector");
		m_signalReceiver = bind.GetComponent<SignalReceiver>("RogueSingleSettleSignalReceiver");
		m_unityEvent.AddListener(EventSignal);
	}

	public override void OnPreOpen()
	{
		RefreshPage();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnBack.Remove = OnClickBack;
		m_btnClose.Remove = OnClickClose;
		m_btnChallengeAgain.Remove = OnClickAgain;
		m_unityEvent.RemoveListener(EventSignal);
		if (m_signalAsset != null)
		{
			m_signalReceiver.Remove(m_signalAsset);
		}
		OnCloseCallback();
	}

	private void RefreshPage()
	{
		m_dungeon = options as RogueLikeDungeon;
		if (m_dungeon != null)
		{
			bool flag = m_dungeon.m_Dungeon_Succ == 1;
			if (flag)
			{
				AudioManager.Play("Play_SFX_System_UI_Roguelike_ChallengeSuccess");
			}
			else
			{
				AudioManager.Play("Play_SFX_System_UI_Roguelike_ChallengeFailed");
			}
			m_success.Value = flag;
			m_fail.Value = !flag;
			ShowTimeAsset(flag);
		}
	}

	private void ShowTimeAsset(bool isVictory)
	{
		int index = (isVictory ? 1 : 0);
		TimelineAsset timelineAsset = m_Director.playableAsset as TimelineAsset;
		if (!(timelineAsset != null))
		{
			return;
		}
		_ = timelineAsset.rootTrackCount;
		List<TrackAsset> list = timelineAsset.GetRootTracks().ToList();
		TrackAsset trackAsset = list.get_Item(index);
		trackAsset.muted = true;
		foreach (TrackAsset item in list)
		{
			if (item != trackAsset)
			{
				item.muted = false;
				foreach (TrackAsset childTrack in item.GetChildTracks())
				{
					if (!(childTrack is SignalTrack))
					{
						continue;
					}
					foreach (SignalEmitter item2 in GetAllEmittersOnTrack(childTrack as SignalTrack))
					{
						if (!(item2.asset == null))
						{
							m_signalAsset = item2.asset;
							m_signalReceiver.AddReaction(m_signalAsset, m_unityEvent);
							break;
						}
					}
					break;
				}
			}
			if (m_signalAsset != null)
			{
				break;
			}
		}
	}

	private void EventSignal()
	{
		if (m_isShow)
		{
			m_Director.Pause();
			m_isShow = false;
		}
		else if (m_isOnClose)
		{
			AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RogueSingleDungeonEnd);
			UIManager.Close(name);
		}
		else if (m_isOnEnd)
		{
			AzurWorld.rogueMgr.netReq.ReqRogueQuit((int errorCode, object msgData) =>
			{
				UIManager.Close(name);
			});
		}
		else if (m_isRetryChallenge)
		{
			UIManager.Close(name);
		}
	}

	private List<SignalEmitter> GetAllEmittersOnTrack(SignalTrack track)
	{
		List<SignalEmitter> list = new List<SignalEmitter>();
		foreach (IMarker marker in track.GetMarkers())
		{
			if (marker is SignalEmitter item)
			{
				list.Add(item);
			}
		}
		list.Sort((SignalEmitter a, SignalEmitter b) => a.time.CompareTo(b.time));
		return list;
	}

	private void OnClickBack()
	{
		if (!m_isOnEnd && !m_isShow)
		{
			m_isOnEnd = true;
			PlayerTimeLine();
		}
	}

	private void OnClickAgain()
	{
		if (!m_isRetryChallenge && !m_isShow)
		{
			m_isRetryChallenge = true;
			PlayerTimeLine();
			m_dungeon.beforeInsideRestart?.Invoke();
			AzurWorld.rogueMgr.netReq.ReqRogueChallengeAgain((int errorCode, object msgData) =>
			{
				m_dungeon.onInsideRestartRespondReceived?.Invoke(errorCode, msgData);
			});
		}
	}

	private void OnClickClose()
	{
		if (!m_isShow && m_dungeon.m_Dungeon_Succ == 1 && !m_isOnClose)
		{
			m_isShow = false;
			m_isOnClose = true;
			PlayerTimeLine();
		}
	}

	private void PlayerTimeLine()
	{
		m_Director.time = 3.0;
		m_Director.Play();
	}

	public void OnEsc()
	{
	}
}
