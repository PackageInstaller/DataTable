using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ULRBoxDataSectionBase : DataSection
{
	protected Dictionary<int, ULRBoxInfo> m_allBox = new Dictionary<int, ULRBoxInfo>();

	public Dictionary<int, ULRBoxInfo> Boxes => m_allBox;

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_ULRBox;
	}

	public override void ClearInitedData()
	{
		m_allBox.Clear();
	}
}
