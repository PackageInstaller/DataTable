using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Helper;
using UnityEngine;

public abstract class ExploreSceneController : MonoBehaviour
{
	public int ControlMessageId = -1;

	public GameObject[] NodeClose;

	public GameObject[] NodeOpen;

	public Animation Animation;

	public Animation Animation2;

	public float DelayTime;

	public GameObject[] DelayNodeClose;

	public GameObject[] DelayNodeOpen;

	protected EnumExploreSceneControllerType _type;

	public ExploreSceneController()
	{
		init();
	}

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Combat__CommonUseMessage>(sig_Combat__CommonUseMessage);
	}

	public void TryExecuteEnter()
	{
		if (_type == EnumExploreSceneControllerType.Enter)
		{
			execute();
		}
	}

	public void TryExecuteExit()
	{
		if (_type == EnumExploreSceneControllerType.Exit)
		{
			execute();
		}
	}

	public void TryExecuteInteract()
	{
	}

	private void execute()
	{
		for (int i = 0; i < NodeClose.Length; i++)
		{
			GLMisc.SetActive(NodeClose[i], in_enable: false);
		}
		for (int j = 0; j < NodeOpen.Length; j++)
		{
			GLMisc.SetActive(NodeOpen[j], in_enable: true);
		}
		if (Animation != null)
		{
			Animation.Play();
		}
		if (Animation2 != null)
		{
			Animation2.Play();
		}
		if (!(DelayTime > 0f))
		{
			return;
		}
		GameTimer.Create(DelayTime, null, () =>
		{
			for (int k = 0; k < DelayNodeClose.Length; k++)
			{
				GLMisc.SetActive(DelayNodeClose[k], in_enable: false);
			}
			for (int l = 0; l < DelayNodeOpen.Length; l++)
			{
				GLMisc.SetActive(DelayNodeOpen[l], in_enable: false);
			}
		});
	}

	private void sig_Combat__CommonUseMessage(int msgType, int msgId, string msgStr)
	{
		if (msgType == 6 && _type == EnumExploreSceneControllerType.InterAct && ControlMessageId == msgId)
		{
			execute();
		}
	}

	private void init()
	{
	}
}
