using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ComposeSoulUIControllerSlot : UIControllerBase
{
	private int m_itemNeedCount;

	private int m_itemID;

	private ItemType m_itemtp;

	public SoulIntensifyUITask Belongtask;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtNum;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_imgIcon;

	[AutoBind("./GrayIconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_grayimgIcon;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_slotBtn.onClick.AddListener(OnClick);
	}

	public bool ShowItem(int p1, ItemType p2, int p3)
	{
		bool result = true;
		m_itemNeedCount = p3;
		m_itemID = p1;
		m_itemtp = p2;
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024Sud(p1, p2);
		if (m_state != null)
		{
			if (num < p3)
			{
				m_state.SetToUIStateExtra("CanGet");
			}
			else
			{
				m_state.SetToUIStateExtra("Get");
			}
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		Image grayimgIcon = m_grayimgIcon;
		Sprite sprite = (m_imgIcon.sprite = AssetUtility.GetAsset<Sprite>(configDataItemInfo.ItemIcon));
		grayimgIcon.sprite = sprite;
		if (m_txtNum != null)
		{
			if (num < p3)
			{
				m_txtNum.text = $"<color=#FF4545FF>{num}</color>/{p3}";
				result = false;
			}
			else
			{
				m_txtNum.text = $"{num}/{p3}";
			}
		}
		return result;
	}

	private void OnClick()
	{
		ItemGetApproachUITask.StartUITask(m_itemtp, m_itemID, Belongtask.CurrentIntent, m_itemNeedCount);
	}
}
