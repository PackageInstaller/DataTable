using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class TianDiZhanJiDataContainer : TianDiZhanJiDataContainerBase, ITianDiZhanJiDataContainer, ITianDiZhanJiDataContainerBase
{
	private TianDiZhanJiDataSection _0024mGb;

	public override void _0024QgD(TianDiZhanJiDataSectionBase p1)
	{
		base._0024QgD(p1);
		_0024mGb = p1 as TianDiZhanJiDataSection;
	}
}
