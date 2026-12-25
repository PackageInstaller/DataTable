using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CampDiaryMemoryTitleUIController : UIControllerBase
{
	[AutoBind("./TitleGroup2/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./LineItem", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_lineItem;

	public void ShowView(ConfigDataWayPointChapterInfo p1)
	{
		m_text.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
	}

	public void ShowView(ConfigDataCharacterInfo p1)
	{
		m_text.text = ConfigDataUtils._0024Shb(p1.NameStrKey);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_lineItem.SetActiveSafely(p2: false);
	}
}
