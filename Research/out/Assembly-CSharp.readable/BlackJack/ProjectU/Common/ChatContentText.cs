using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class ChatContentText : ChatInfo
{
	public string m_text;

	public int m_stringId;

	public List<FormatStringParamInfo> m_formatStrParamList = new List<FormatStringParamInfo>();
}
