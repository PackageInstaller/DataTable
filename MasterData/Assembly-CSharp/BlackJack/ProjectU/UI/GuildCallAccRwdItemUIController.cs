using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class GuildCallAccRwdItemUIController : UIControllerBase
{
	private int m_curState;

	private int m_curStage;

	private ItemInfo m_curItemInfo;

	private CommonItemIconUIController mItemCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_commonUIState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btn;

	[AutoBind("./Item/CommonItemIconUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItem;

	[AutoBind("./Item/ItemIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goItemIcon;

	[AutoBind("./DayText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtDay;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtValue;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

	public ItemInfo curItemInfo => m_curItemInfo;

	public void ShowItemInfo(BagItem p1, int p2, int p3, int p4, int p5)
	{
		if (p1 != null)
		{
			m_curItemInfo = new ItemInfo();
			m_curItemInfo.ItemId = p1.m_itemId;
			m_curItemInfo.ItemType = p1.m_type;
			m_curItemInfo.Count = p1.m_count;
			m_curStage = p3;
			m_curState = p2;
			m_txtDay.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_TheDayth), p4);
			m_txtValue.text = p5.ToString();
			switch (p2)
			{
			case 2:
				m_commonUIState.SetToUIStateExtra("Gotten");
				break;
			case 1:
				m_commonUIState.SetToUIStateExtra("CanGet");
				break;
			default:
				m_commonUIState.SetToUIStateExtra("Normal");
				break;
			}
			m_goItemIcon.SetActiveSafely(p2: false);
			if (mItemCtrl != null)
			{
				mItemCtrl.SetActiveSafely(p2: true);
				mItemCtrl.SetItemInfo(m_curItemInfo);
				mItemCtrl.Init();
				mItemCtrl.RegisterItemClickEvent(OnClickItem);
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		mItemCtrl = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(m_goItem);
		m_btn.AddClickListener(OnGetReward);
	}

	private void OnClickItem(UIControllerBase p1)
	{
		OnGetReward();
	}

	private void OnGetReward()
	{
		if (m_curState == 1)
		{
			new GuildCallGetAccRwdNetTask(m_curStage).Start();
		}
		else if (m_curState == 0 && m_curItemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_curItemInfo.ItemType, m_curItemInfo.ItemId, gameObject);
		}
	}
}
