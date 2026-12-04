using UnityEngine;

namespace Flux;

[FEvent("Sequence/FPlayMsgEvent", typeof(FInputTrack))]
public class FPlayMsgEvent : FEvent
{
	public MsgType msgType;

	public string msgName;

	public string strMsg;

	public float floatMsg;

	public bool boolMsg;

	public bool setOppositeOnFinish = true;

	private Renderer[] renders = new Renderer[0];

	private bool IsRenderEvent => msgName == PlayEventMsg.ActivePlayerRender;

	private void OnValueChange()
	{
	}

	protected override void OnTrigger(float timeSinceTrigger)
	{
		if (IsRenderEvent)
		{
			renders = Owner.transform.GetComponentsInChildren<Renderer>();
		}
	}

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		if (IsRenderEvent)
		{
			SetRenderActive(boolMsg);
		}
	}

	protected override void OnFinish()
	{
		if (IsRenderEvent && setOppositeOnFinish)
		{
			SetRenderActive(!boolMsg);
		}
	}

	protected override void OnStop()
	{
		SetRenderActive(!boolMsg);
	}

	private void SetRenderActive(bool active)
	{
		Renderer[] array = renders;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = active;
		}
	}
}
