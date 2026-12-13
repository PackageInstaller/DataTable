namespace BlackJack.ProjectU.UI;

public struct EncryptFloat
{
	private float m_encryptedValue;

	public float Value
	{
		get
		{
			return (m_encryptedValue - 321f) / 7f;
		}
		set
		{
			m_encryptedValue = value * 7f + 321f;
		}
	}
}
