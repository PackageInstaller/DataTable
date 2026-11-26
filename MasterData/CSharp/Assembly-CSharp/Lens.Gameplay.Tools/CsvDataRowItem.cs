namespace Lens.Gameplay.Tools;

public class CsvDataRowItem
{
	private string m_value;

	private string m_keyName;

	private int m_lineNbr;

	public int lineNbr => m_lineNbr;

	public string value => m_value;

	public string keyName => m_keyName;

	public CsvDataRowItem(string value, string keyName, int lineNbr)
	{
		m_value = value;
		m_lineNbr = lineNbr;
		m_keyName = keyName;
	}
}
