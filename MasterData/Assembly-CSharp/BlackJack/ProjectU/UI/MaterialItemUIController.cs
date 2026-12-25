using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MaterialItemUIController : UIControllerBase
{
	private int m_itemId;

	private ItemType m_itemType;

	private int m_itemCount;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_availableState;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./TagGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_priorityTag;

	[AutoBind("./ItemGroup/ZhuanShu", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_zhuanshuTag;

	[AutoBind("./ItemGroup/LimitTime", AutoBindAttribute.InitState.Inactive, false)]
	public CommonUIStateController m_timeLimitState;

	[AutoBind("./ItemGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemIcon;

	[AutoBind("./InfoPanel/TitleGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCountText;

	[AutoBind("./InfoPanel/ScrollView/Viewport/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_desc;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.AddClickListener(OnItemIconLick);
	}

	public void FillInfo(int p1 = 0, int p2 = 0, bool p3 = true, bool p4 = false, bool p5 = false)
	{
		m_itemId = p1;
		m_itemCount = p2;
		m_itemType = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId)?.ItemType ?? ItemType.ItemType_Unknow;
		m_itemCountText.SetTextSafely(p2);
		UIUtility.SetItemIcon(m_itemIcon, p1, m_itemType);
		m_priorityTag.SetActiveSafely(p4);
		m_zhuanshuTag.SetActiveSafely(p5);
		if (!SpecificMaterialUtility.IsTimeLimitItem(m_itemId, out var _, out var p7))
		{
			m_timeLimitState.SetActiveSafely(p2: false);
		}
		else
		{
			m_timeLimitState.SetActiveSafely(p2: true);
			m_timeLimitState.SetToUIStateExtra(p7);
		}
		m_availableState.SetToUIStateExtra(p3 ? "Normal" : "Grey");
		m_desc.SetTextSafely(UIUtility.GetItemDesc(p1, m_itemType));
	}

	private void OnItemIconLick()
	{
		ItemGetApproachUITask.StartUITask(m_itemType, m_itemId, null);
	}
}
