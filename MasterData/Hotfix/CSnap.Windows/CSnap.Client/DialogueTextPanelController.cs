using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class DialogueTextPanelController : AnyInputGetPanelController
{
	private MonoDialogueTextPanelController monoData;

	private float PlotImageTextHoldTime;

	protected override void OnOpen()
	{
		base.OnOpen();
	}

	protected override void OnClose()
	{
		base.OnClose();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		if (PlotImageTextHoldTime > 0f)
		{
			PlotImageTextHoldTime -= Time.deltaTime;
		}
		if (PlotImageTextHoldTime < 0f)
		{
			RemoveUpdate();
			DoAction();
		}
		else
		{
			base.OnUpdate();
		}
	}

	protected override void DoAction()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("DialogueTextPanelController");
	}

	private void InforFull(dialogueConfig data)
	{
		if (data != null)
		{
			if (data.Content.HasValue)
			{
				monoData.txtDialogue.SetText((ulong)data.Content.Value);
			}
			PlotImageTextHoldTime = data.Time;
			Signals.Get<DynamicPosSetSignal>().Dispatch(data.DialoguePlace, ScreenId);
		}
	}

	private void InforFull(dialogueConfig data, Transform _transform)
	{
		if (transform != null)
		{
			transform.SetParent(_transform);
			transform.localPosition = data.DialoguePos;
		}
		InforFull(data);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoDialogueTextPanelController>();
		}
	}

	protected override void AddListeners()
	{
		Signals.Get<DialogueInforFull>().AddListener(InforFull);
	}

	protected override void RemoveListeners()
	{
		Signals.Get<DialogueInforFull>().RemoveListener(InforFull);
	}
}
