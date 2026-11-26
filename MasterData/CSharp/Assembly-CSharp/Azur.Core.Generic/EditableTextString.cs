using Cysharp.Text;
using TMPro;

namespace Azur.Core.Generic;

public struct EditableTextString(int capacity)
{
	private EditableString m_UsingString = new EditableString(capacity);

	private EditableString m_SwapString = new EditableString(capacity);

	public void RefreshText(TextMeshProUGUI text, in Utf16ValueStringBuilder builder)
	{
		text.text = RefreshValue(in builder);
	}

	public string RefreshValue(in Utf16ValueStringBuilder builder)
	{
		EditableString swapString = m_SwapString;
		EditableString usingString = m_UsingString;
		m_UsingString = swapString;
		m_SwapString = usingString;
		m_UsingString.SetValue(in builder);
		return m_UsingString.value;
	}
}
