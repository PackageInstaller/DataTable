using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

internal class SoulAbyssRewardItemController : UIControllerBase
{
	[AutoBind("./CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonItemIconUIController m_iconItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_iconItem.RegisterDefaultItemClick();
	}

	public void FillItem(BagItem _1)
	{
		m_iconItem.SetItemInfo(_1, _1: false, CharacterDetailDataType.Normal);
	}
}
