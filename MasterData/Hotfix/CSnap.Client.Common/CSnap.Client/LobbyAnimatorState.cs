using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class LobbyAnimatorState : MonoBehaviour
{
	[SerializeField]
	public Animator animator;

	[SerializeField]
	public List<string> listStateName = new List<string>();

	[SerializeField]
	public float fovTime = 1.5f;

	[SerializeField]
	public float posTime = 1.5f;

	[SerializeField]
	public float rotTime = 0.8f;

	[SerializeField]
	public int easeType = 1;

	private float _minInterval = 5f;

	private float _maxInterval = 6f;

	private float _timer;

	private int _totalWeight;

	private bool _randomTrigger;

	private Dictionary<string, int> _weightList;

	public bool bPostVoice;

	private bool playIdle;

	private bool calculateTime;

	private int lastPlayAnimNameHash;

	private string targetStateHash;

	public bool RandomTrigger => _randomTrigger;

	public void SetTimelineCameraTime(float posTime, float rotTime, float fovTime, int easeType = 1)
	{
		this.posTime = posTime;
		this.rotTime = rotTime;
		this.fovTime = fovTime;
		this.easeType = easeType;
	}

	public void SetRandomIdleAnimationList(Dictionary<string, int> weightList)
	{
		GameConst gameConst = PbConfigManager.GetTables().TbGameConst.Get(17010);
		if (gameConst != null && gameConst.IntArray.Count > 1)
		{
			_minInterval = gameConst.IntArray.get_Item(0);
			_maxInterval = gameConst.IntArray.get_Item(1);
		}
		_weightList = weightList ?? CollectionPool<Dictionary<string, int>, KeyValuePair<string, int>>.Get();
		CalculateTotalWeight(weightList);
		StartCoroutine(ResetAnimator(isRandom: true));
	}

	private IEnumerator ResetAnimator(bool isRandom, string animName = "")
	{
		yield return null;
		AnimatorControllerParameter[] parameters = animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				animator.ResetTrigger(animatorControllerParameter.name);
			}
		}
		_randomTrigger = isRandom;
		calculateTime = isRandom;
		ResetTimer();
		if (!string.IsNullOrEmpty(animName))
		{
			animator.Play(animName);
		}
	}

	public void SetRandomIdleStatus(bool isRandom, string animName = "")
	{
		StartCoroutine(ResetAnimator(isRandom, animName));
	}

	public void Update()
	{
		if (!_randomTrigger)
		{
			return;
		}
		bool flag = playIdle;
		AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
		playIdle = currentAnimatorStateInfo.IsName("Lobby_Pose_Idle");
		if (!lastPlayAnimNameHash.Equals(currentAnimatorStateInfo.shortNameHash))
		{
			lastPlayAnimNameHash = currentAnimatorStateInfo.shortNameHash;
			Signals.Get<LobbyRoleAnimNameChanged>().Dispatch();
		}
		if (!flag && playIdle)
		{
			ResetTimer();
			calculateTime = true;
		}
		if (!string.IsNullOrEmpty(targetStateHash) && !animator.IsInTransition(0) && animator.GetCurrentAnimatorStateInfo(0).shortNameHash == Animator.StringToHash(targetStateHash))
		{
			if (bPostVoice)
			{
				Signals.Get<LobbyRoleAnimChanged>().Dispatch(targetStateHash);
			}
			targetStateHash = null;
		}
		if (calculateTime && playIdle)
		{
			_timer -= Time.deltaTime;
			if (_timer <= 0f)
			{
				TriggerRandomAnimation();
				calculateTime = false;
			}
		}
	}

	private void CalculateTotalWeight(Dictionary<string, int> weightList)
	{
		_totalWeight = 0;
		foreach (KeyValuePair<string, int> weight in weightList)
		{
			_totalWeight += weight.Value;
		}
	}

	private void ResetTimer()
	{
		_timer = Random.Range(_minInterval, _maxInterval);
		AnimatorControllerParameter[] parameters = animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger)
			{
				animator.ResetTrigger(animatorControllerParameter.name);
			}
		}
	}

	private void TriggerRandomAnimation()
	{
		int num = Random.Range(0, _totalWeight);
		int num2 = 0;
		if (_weightList == null || _weightList.Count == 0)
		{
			return;
		}
		foreach (KeyValuePair<string, int> weight in _weightList)
		{
			num2 += weight.Value;
			if (num < num2)
			{
				animator.SetTrigger(weight.Key);
				targetStateHash = weight.Key;
				break;
			}
		}
	}

	public void TriggerAnimation(string animName)
	{
		animator.SetTrigger(animName);
		targetStateHash = animName;
	}

	private void TriggerVFXEvent(string vfxName)
	{
		Signals.Get<RoleAnimTiggerVFXSignal>().Dispatch(vfxName);
	}
}
