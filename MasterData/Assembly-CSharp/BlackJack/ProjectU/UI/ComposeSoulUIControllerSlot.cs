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

	public bool ShowItem(int _1, ItemType _1, int _1)
	{
		bool result = true;
		m_itemNeedCount = _1;
		m_itemID = _1;
		m_itemtp = _1;
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024MOd(_1, _1);
		if (m_state != null)
		{
			if (num < _1)
			{
				m_state.SetToUIStateExtra("CanGet");
			}
			else
			{
				m_state.SetToUIStateExtra("Get");
			}
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		Image grayimgIcon = m_grayimgIcon;
		Sprite sprite = (m_imgIcon.sprite = AssetUtility.GetAsset<Sprite>(configDataItemInfo.ItemIcon));
		grayimgIcon.sprite = sprite;
		if (m_txtNum != null)
		{
			if (num < _1)
			{
				m_txtNum.text = $"<color=#FF4545FF>{num}</color>/{_1}";
				result = false;
			}
			else
			{
				m_txtNum.text = $"{num}/{_1}";
			}
		}
		return result;
	}

	private void OnClick()
	{
		ItemGetApproachUITask.StartUITask(m_itemtp, m_itemID, Belongtask.CurrentIntent, m_itemNeedCount);
	}
}
