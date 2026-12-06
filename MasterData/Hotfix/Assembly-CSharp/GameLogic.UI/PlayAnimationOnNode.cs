using Framework.Helper;
using Framework.Signal;
using UnityEngine;

namespace GameLogic.UI;

public class PlayAnimationOnNode : MonoBehaviour
{
	public int id;

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	private void sig_Combat__CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		if (msgType == 2 && !msgStr.IsNullOrEmpty() && id == msgId)
		{
			Animation component = gameObject.GetComponent<Animation>();
			if (!(component == null))
			{
				component.Play(msgStr);
			}
		}
	}
}
