using System.Collections;
using System.Collections.Generic;
using cfg.client;

namespace CSnap.Client;

public class ChatQuickCellItem : AUILoopCell
{
	private MonoChatQuickItem monoData;

	private UIButton btn_self;

	private int m_msgId;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoChatQuickItem>();
			btn_self = GetComponent<UIButton>();
		}
		if (btn_self != null)
		{
			btn_self.onClick.AddListener(OnClick);
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		btn_self.onClick.RemoveListener(OnClick);
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		m_msgId = (dataList as List<int>).get_Item(index);
		ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(m_msgId);
		if (chatQuickMsgConfig != null && chatQuickMsgConfig.Content.HasValue)
		{
			monoData.txtTitle.SetText((ulong)chatQuickMsgConfig.Content.Value);
		}
		bool flag = index < dataList.Count - 1;
		UIUtils.SetActive(monoData.goLine, flag);
	}

	private void OnClick()
	{
		if (m_msgId > 0)
		{
			Signals.Get<ChatSelectQuickSignal>().Dispatch(m_msgId);
		}
	}
}
