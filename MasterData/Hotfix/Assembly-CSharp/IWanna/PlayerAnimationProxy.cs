using System;
using UnityEngine;
using UnityEngine.Rendering;

namespace IWanna;

[Serializable]
public class PlayerAnimationProxy : MonoBehaviour
{
	public IWannaPlayerBlackboard Blackboard;

	public PlayerAnimationStatus AnimaStatus = PlayerAnimationStatus.Idle;

	[SerializeField]
	private static SerializedDictionary<PlayerAnimationStatus, PlayerAnimContext> animData;

	public void PADJHECFOCO(PlayerAnimationStatus MAMBHNAGHMB)
	{
		if (!animData.TryGetValue(MAMBHNAGHMB, out var value) || (value.isLoop && AnimaStatus == MAMBHNAGHMB))
		{
			return;
		}
		if (Blackboard.isShooting && BICMIMHFIDJ(MAMBHNAGHMB))
		{
			if (Time.time - Blackboard.shootStartTime < Blackboard.CLBHAINPIOK)
			{
				return;
			}
			Blackboard.isShooting = false;
		}
		AnimaStatus = MAMBHNAGHMB;
		try
		{
			Blackboard.spine.PADJHECFOCO(value.animName, value.isLoop);
		}
		catch (Exception)
		{
		}
	}

	public bool BICMIMHFIDJ(PlayerAnimationStatus MAMBHNAGHMB)
	{
		if (MAMBHNAGHMB != PlayerAnimationStatus.Idle)
		{
			return MAMBHNAGHMB == PlayerAnimationStatus.Move;
		}
		return true;
	}

	public void LPGHBBNLIFA()
	{
		animData = new SerializedDictionary<PlayerAnimationStatus, PlayerAnimContext>();
		animData.Add(PlayerAnimationStatus.Idle, new PlayerAnimContext(IJNCFLMAJLB: true, "wait"));
		animData.Add(PlayerAnimationStatus.Move, new PlayerAnimContext(IJNCFLMAJLB: true, "move"));
		animData.Add(PlayerAnimationStatus.Attack, new PlayerAnimContext(IJNCFLMAJLB: false, "attack"));
		animData.Add(PlayerAnimationStatus.StartJump, new PlayerAnimContext(IJNCFLMAJLB: false, "jumpstart"));
		animData.Add(PlayerAnimationStatus.Jumping, new PlayerAnimContext(IJNCFLMAJLB: true, "jumpup"));
		animData.Add(PlayerAnimationStatus.Failing, new PlayerAnimContext(IJNCFLMAJLB: true, "jumpdown"));
		animData.Add(PlayerAnimationStatus.Landed, new PlayerAnimContext(IJNCFLMAJLB: false, "jumpend"));
		animData.Add(PlayerAnimationStatus.Die, new PlayerAnimContext(IJNCFLMAJLB: false, "die"));
		animData.Add(PlayerAnimationStatus.Win, new PlayerAnimContext(IJNCFLMAJLB: false, "happy"));
	}

	public void EPHMKCBDBDC(PlayerAnimationStatus MAMBHNAGHMB)
	{
		if (!animData.TryGetValue(MAMBHNAGHMB, out var value))
		{
			return;
		}
		AnimaStatus = MAMBHNAGHMB;
		try
		{
			Blackboard.spine.PADJHECFOCO(value.animName, value.isLoop);
		}
		catch (Exception)
		{
		}
	}
}
