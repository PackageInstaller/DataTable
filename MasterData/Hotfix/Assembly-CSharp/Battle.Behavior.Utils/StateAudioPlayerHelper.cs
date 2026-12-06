using UnityEngine;
using UnityEngine.Animations;

namespace Battle.Behavior.Utils;

public class StateAudioPlayerHelper : StateMachineBehaviour
{
	[Header("状态切换音效")]
	public int LoopAudioID;

	public int EnterAudioID;

	public int ExitAudioID;

	[Header("子状态机切换音效")]
	public int StateMachineLoopAudioID;

	public int StateMachineEnterAudioID;

	public int StateMachineExitAudioID;

	private GFAnimationEvent _gfAnimationEvent;

	public override void OnStateExit(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		DKHJHPCBNON(ExitAudioID, JODIKCJCEIP);
		if (LoopAudioID > 0)
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(LoopAudioID);
			if (dataById != null)
			{
				CGBMGEDJEOK.MIIEONNGKPC(dataById.OALBLBHCHJH, JODIKCJCEIP.gameObject);
			}
		}
	}

	public override void OnStateMachineEnter(Animator JODIKCJCEIP, int LDIENDNHEEI, AnimatorControllerPlayable OINGEAGOEFI)
	{
		if (_gfAnimationEvent == null)
		{
			_gfAnimationEvent = JODIKCJCEIP.gameObject.GetComponent<GFAnimationEvent>();
		}
		DKHJHPCBNON(StateMachineEnterAudioID, JODIKCJCEIP);
		DKHJHPCBNON(StateMachineLoopAudioID, JODIKCJCEIP);
	}

	private void DKHJHPCBNON(int IHCHOJFOAAJ, Animator JODIKCJCEIP)
	{
		if (IHCHOJFOAAJ != 0 && (!(_gfAnimationEvent != null) || !_gfAnimationEvent.DisableAllEvents))
		{
			if (IHCHOJFOAAJ == -1)
			{
				CriWareAudioController.MEPBMKEGKME(IALFDIGGMIE.SoundSource);
			}
			else
			{
				CGBMGEDJEOK.GIHGGCIHBLK(IHCHOJFOAAJ, JODIKCJCEIP.gameObject);
			}
		}
	}

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		if (_gfAnimationEvent == null)
		{
			_gfAnimationEvent = JODIKCJCEIP.gameObject.GetComponent<GFAnimationEvent>();
		}
		DKHJHPCBNON(EnterAudioID, JODIKCJCEIP);
		DKHJHPCBNON(LoopAudioID, JODIKCJCEIP);
	}

	public override void OnStateMachineExit(Animator JODIKCJCEIP, int LDIENDNHEEI, AnimatorControllerPlayable OINGEAGOEFI)
	{
		DKHJHPCBNON(StateMachineExitAudioID, JODIKCJCEIP);
		if (StateMachineLoopAudioID > 0)
		{
			PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(StateMachineLoopAudioID);
			if (dataById != null)
			{
				CGBMGEDJEOK.MIIEONNGKPC(dataById.OALBLBHCHJH, JODIKCJCEIP.gameObject);
			}
		}
	}
}
