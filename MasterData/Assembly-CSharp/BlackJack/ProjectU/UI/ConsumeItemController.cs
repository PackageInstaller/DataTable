using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ConsumeItemController : UIControllerBase
{
	private ItemInfo m_itemInfo;

	private UIIntent m_prevIntent;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_state;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_text;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		transform.Find("IconImage").gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
		{
			ItemGetApproachUITask.StartUITask(m_itemInfo.ItemType, m_itemInfo.ItemId, m_prevIntent, m_itemInfo.Count);
		});
	}

	public void RefreshItem(ItemInfo p1, ConfigDataItemInfo p2, UIIntent p3)
	{
		m_itemInfo = p1;
		m_prevIntent = p3;
		int num = GameStaticVar.gamePlayer._0024tud(p1.ItemType, p1.ItemId);
		string format = ((num >= p1.Count) ? "<color=#23ED7DFF>{0}</color>/{1}" : "<color=#FF0000FF>{0}</color>/{1}");
		m_text.text = string.Format(format, num, p1.Count);
		m_iconImage.sprite = AssetUtility.GetSprite(p2.ItemIcon);
	}
}
