using System.Collections.Generic;

namespace BlackJack.BJFramework.Runtime;

public class CRIDesc
{
	public class SheetDesc
	{
		public string m_sheetName;

		public string m_acbFullPath;

		public string m_awbFullPath;

		public bool m_multiLanguage;
	}

	public string m_acfFullPath;

	public List<SheetDesc> m_sheetList = new List<SheetDesc>();
}
