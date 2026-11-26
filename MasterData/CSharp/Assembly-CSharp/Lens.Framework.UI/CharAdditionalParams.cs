using System;

namespace Lens.Framework.UI;

[Serializable]
public class CharAdditionalParams
{
	public char character;

	public float m_leftMargin;

	public float m_RightMargin;

	public CharAdditionalParams(char c)
	{
		character = c;
		m_leftMargin = 0f;
		m_RightMargin = 0f;
	}
}
