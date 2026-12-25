using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Protocol;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class PreviewLevelDataSection : PreviewLevelDataSectionBase, IClientDataSection, IDataSection
{
	public void InitFromPB(object p1)
	{
		ClearInitedData();
		PreviewLevelDataSectionNtf previewLevelDataSectionNtf = p1 as PreviewLevelDataSectionNtf;
		_0024PCb((ushort)previewLevelDataSectionNtf.Version, (ushort)previewLevelDataSectionNtf.Version);
		foreach (int passLevelId in previewLevelDataSectionNtf.PassLevelIds)
		{
			PassLevelIdSet.Add(passLevelId);
		}
	}

	public override void ClearInitedData()
	{
		base.ClearInitedData();
		PassLevelIdSet.Clear();
	}
}
