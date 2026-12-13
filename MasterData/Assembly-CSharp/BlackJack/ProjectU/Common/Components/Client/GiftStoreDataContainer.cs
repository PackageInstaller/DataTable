using System.Collections.Generic;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public sealed class GiftStoreDataContainer : GiftStoreDataContainerBase, IGiftStoreDataContainer, IGiftStoreDataContainerBase
{
	private GiftStoreDataSection _0024zFb;

	public override void _0024MED(GiftStoreDataSectionBase _1)
	{
		base._0024MED(_1);
		_0024zFb = _1 as GiftStoreDataSection;
	}

	public IEnumerable<string> _0024lED()
	{
		return _0024zFb._0024OkB();
	}

	public void _0024LED(string _1)
	{
		_0024zFb._0024pkB(_1);
	}

	public void _0024mED(string _1)
	{
		_0024zFb._0024PkB(_1);
	}
}
