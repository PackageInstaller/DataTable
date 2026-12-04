using CSnap.UIFramework;
using UnityEngine;

namespace CSnap.Client;

public class LaunchActivityCardCollectButtonItem : AUIItemView
{
	private UIButton _btn;

	private MonoLaunchActivityCardCollectButtonItem monoData;

	private int _btnIndex;

	protected override void OnInit()
	{
		base.OnInit();
		_btn = GetComponent<UIButton>();
		_btn.onClick.AddListener(ClickEvent);
		monoData = GetComponent<MonoLaunchActivityCardCollectButtonItem>();
	}

	public void SetIndex(int curIndex)
	{
		_btnIndex = curIndex;
	}

	public void SetState(int state)
	{
		switch (state)
		{
		case 0:
			monoData.txtProgress.SetTBText(8538);
			break;
		case 1:
			monoData.txtProgress.SetTBText(51);
			break;
		case 2:
			monoData.txtProgress.SetTBText(12019);
			break;
		}
	}

	public void SetSelectState(bool isSelect)
	{
		monoData.goNormal.SetActive(!isSelect);
		monoData.goSelect.SetActive(isSelect);
		if (isSelect)
		{
			monoData.goSelect.GetComponent<Animation>().Play();
		}
		else
		{
			monoData.goSelect.GetComponent<Animation>().Stop();
		}
	}

	private void ClickEvent()
	{
		Signals.Get<CardCollectChangeDownTabSignal>().Dispatch(_btnIndex);
	}
}
