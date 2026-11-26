using Lens.Gameplay.Managers;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.Tools;

[ExecuteInEditMode]
public class SceneEventReceiver : AbsTriggerReceiver
{
	public string senderName;

	[Space(4f)]
	public UnityEvent onStart;

	public UnityEvent onEnd;

	protected override void OnTrigger_Enter(Collider other)
	{
		if (CheckSender(other))
		{
			onStart?.Invoke();
		}
	}

	protected override void OnTrigger_Stay(Collider other)
	{
	}

	protected override void OnTrigger_Exit(Collider other)
	{
		if (CheckSender(other))
		{
			onEnd?.Invoke();
		}
	}

	private bool CheckSender(Collider other)
	{
		return other.gameObject.name == senderName;
	}
}
