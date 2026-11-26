using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ChallengeAutoBattleCellReward : UIModule
{
	protected const string TXT_ON = "txt_on";

	protected const string TXT_OFF = "txt_off";

	private LTextMeshProUGUI m_txtOn;

	private LTextMeshProUGUI m_txtOff;

	private LButton m_btnCell;

	private Action<PageAutoBattleTip.SetInfo> m_clickCall;

	public PageAutoBattleTip.SetInfo Info;

	public override void BindComponent()
	{
		base.BindComponent();
	}

	public override void Created()
	{
		m_txtOn = bind.Get<RectTransform>("txt_on").GetComponent<LTextMeshProUGUI>();
		m_txtOff = bind.Get<RectTransform>("txt_off").GetComponent<LTextMeshProUGUI>();
		m_btnCell = gameObject.GetComponent<LButton>();
		m_btnCell.onClick.AddListener(OnClick);
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	private void OnClick()
	{
		m_clickCall(Info);
	}

	public void UpdateSelect()
	{
		m_txtOn.transform.parent.SetActive(Info.IsSelect);
	}

	public void SetData(PageAutoBattleTip.SetInfo info, Action<PageAutoBattleTip.SetInfo> clickCall)
	{
		Info = info;
		info.Item = this;
		m_txtOn.text = info.Data.name;
		m_txtOff.text = m_txtOn.text;
		m_clickCall = clickCall;
		UpdateSelect();
	}
}
