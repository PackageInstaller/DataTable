using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TransportLineItemCtrl : HotBehaviour
{
	public Text Name;

	public Text RestTime;

	public Text StateText;

	public RectTransform ImgRect;

	public PlatformChildData ChildData;

	private int _id;

	private int _count = 1;

	private Coroutine _coroutine;

	private string _completeString;

	public static TransportLineItemCtrl GetItem(GameObject parent)
	{
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Infrastructure/TransportLineItem", -1, string.Empty).GetHotComponent<TransportLineItemCtrl>();
	}

	public void Init(PlatformType type, PlatformChildData data)
	{
		ChildData = data;
		ImgRect.sizeDelta = new Vector2(0f, ImgRect.sizeDelta.y);
		switch (type)
		{
		case PlatformType.Refinery:
			Name.text = string.Format(HotBehaviour.LANG("1883"), data.Id);
			_completeString = HotBehaviour.LANG("1879");
			break;
		case PlatformType.Transport:
		{
			IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicTransportRouteConfig.get_Item(data.Id);
			Name.text = string.Format(HotBehaviour.LANG("1882"), readOnlyDictionary.get_Item("route_name"));
			_completeString = HotBehaviour.LANG("592");
			break;
		}
		}
		if (!ChildData.IsUnlock)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(0, showHours: true);
			StateText.text = "<color=#b1b1b0>" + HotBehaviour.LANG("1877") + "</color>";
		}
		else
		{
			RefreshUI();
		}
	}

	public void RefreshUI()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		ImgRect.sizeDelta = new Vector2(0f, ImgRect.sizeDelta.y);
		if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Stop)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(0, showHours: true);
			StateText.text = "<color=#de6426>" + HotBehaviour.LANG("1125") + "</color>";
			return;
		}
		if (ChildData.WorkState.GetChildWorkState() == PlatformWorkState.Finish)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str(0, showHours: true);
			StateText.text = HotBehaviour.LANG("843");
			return;
		}
		StateText.text = _completeString;
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
		}
		_coroutine = StartCoroutine(ShowFinishCD());
	}

	private IEnumerator ShowFinishCD()
	{
		long restTime = ChildData.WorkState.WorkStartTime + ChildData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime;
		float percent = (float)restTime / (float)ChildData.WorkState.WorkNeedTime;
		ImgRect.sizeDelta = new Vector2(percent * 542f, ImgRect.sizeDelta.y);
		while (restTime >= 0)
		{
			RestTime.text = LogicUtils.TimeTo_HHMMSS_Str((int)restTime, showHours: true);
			restTime = ChildData.WorkState.WorkStartTime + ChildData.WorkState.WorkNeedTime - RpcClient.inst.ServerTime;
			yield return new WaitForSeconds(1f);
			float temppercent = (float)restTime / (float)ChildData.WorkState.WorkNeedTime;
			if ((double)(percent - temppercent) > 0.1)
			{
				percent = temppercent;
				ImgRect.sizeDelta = new Vector2(percent * 542f, ImgRect.sizeDelta.y);
			}
		}
		if (restTime <= 0)
		{
			ImgRect.sizeDelta = new Vector2(0f, ImgRect.sizeDelta.y);
			StateText.text = HotBehaviour.LANG("843");
			StopCoroutine(_coroutine);
		}
	}
}
