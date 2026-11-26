namespace Azur.Gameplay.Core.Table;

public class TDTableMetaData
{
	private DTableOnPreParse m_OnPreParse;

	private DTableOnParse m_OnParse;

	private DTableOnMultiParse m_onMultiParse;

	public DTableOnPreParse onPreParse => m_OnPreParse;

	public DTableOnParse onParse => m_OnParse;

	public string tableName { get; set; }

	public TDTableMetaData(DTableOnPreParse onPreParse, DTableOnParse onParse, string tName)
	{
		m_OnPreParse = onPreParse;
		m_OnParse = onParse;
		tableName = tName;
	}
}
