using System.Collections.Generic;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MailItem
{
	public bool m_fetch;

	public string m_senderId = "";

	public string m_content = "";

	public string m_title = "";

	public uint m_effecttm;

	public uint m_templateId;

	public List<Protocal.Cs.CommonItem> m_reward;

	public uint m_createtm;

	public uint m_businessEventTime;

	public ulong m_guid;

	public ulong m_gmId;

	public bool m_read;

	public bool m_collect;

	public Dictionary<string, object> m_mailDataDic;

	public List<ExtraInfo> m_args;

	public int m_weight;
}
