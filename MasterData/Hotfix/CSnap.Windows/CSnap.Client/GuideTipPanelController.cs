#define LOG_PUBLISH
using CSnap.Core;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class GuideTipPanelController : AnyInputGetPanelController
{
	private MonoGuideTipPanelController monoData;

	protected override void OnOpen()
	{
		base.OnOpen();
		GuideTipPanelParameterData guideTipPanelParameterData = (GuideTipPanelParameterData)Data;
		InforFull(guideTipPanelParameterData.data);
		if (guideTipPanelParameterData.parentTrans != null)
		{
			transform.SetParent(guideTipPanelParameterData.parentTrans);
			transform.localPosition = guideTipPanelParameterData.data.DialoguePos;
		}
		else
		{
			Log.Error("GuideTipPanelController parentData isNull!!");
		}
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

	private void InforFull(dialogueConfig data)
	{
		if (data != null)
		{
			if (data.Content.HasValue)
			{
				monoData.txtDes.SetText((ulong)data.Content.Value);
			}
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
			monoData = GetComponent<MonoGuideTipPanelController>();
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
