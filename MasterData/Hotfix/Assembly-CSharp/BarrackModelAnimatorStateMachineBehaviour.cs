using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class BarrackModelAnimatorStateMachineBehaviour : StateMachineBehaviour
{
	public delegate void CHKBPKBFFDC(AnimatorStateInfo DJKKFNLMAKK);

	private Animator _animator;

	private CHKBPKBFFDC _onAnimatorChangeClip;

	private int _curAnimHash;

	public override void OnStateEnter(Animator JODIKCJCEIP, AnimatorStateInfo IHCFCPEBGJG, int DBCJOJGIAGB)
	{
		base.OnStateEnter(JODIKCJCEIP, IHCFCPEBGJG, DBCJOJGIAGB);
		AnimatorStateInfo animatorStateInfo = IHCFCPEBGJG;
		int shortNameHash = animatorStateInfo.shortNameHash;
		if (shortNameHash != _curAnimHash)
		{
			if (_curAnimHash != 0)
			{
				_onAnimatorChangeClip?.Invoke(animatorStateInfo);
				Singleton<MessageSystemEx>.Instance.SendMessage(29009u, animatorStateInfo);
			}
			_curAnimHash = shortNameHash;
			Singleton<MessageSystemEx>.Instance.SendMessage(29019u, animatorStateInfo);
		}
	}

	public bool JDMDPCBIMCL(string LBGDGHOBDOB)
	{
		return Animator.StringToHash(LBGDGHOBDOB) == _curAnimHash;
	}

	public void NEBPPNEKKAE(CHKBPKBFFDC EKKHGACDHMG)
	{
		_onAnimatorChangeClip = EKKHGACDHMG;
	}
}
