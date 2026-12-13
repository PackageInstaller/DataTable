namespace BlackJack.ProjectU.UI;

public struct EncryptInt
{
	private int m_encryptedValue;

	public int Value
	{
		get
		{
			return (m_encryptedValue - 765) / 5;
		}
		set
		{
			m_encryptedValue = value * 5 + 765;
		}
	}
}
