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

	public void ShowItemInfo(BagItem _1, int _1, int _1, int _1, int _1)
	{
		if (_1 != null)
		{
			m_curItemInfo = new ItemInfo();
			m_curItemInfo.ItemId = _1.m_itemId;
			m_curItemInfo.ItemType = _1.m_type;
			m_curItemInfo.Count = _1.m_count;
			m_curStage = _1;
			m_curState = _1;
			m_txtDay.text = string.Format(ConfigDataUtils._0024nGb(StringTableId.StringTableId_TheDayth), _1);
			m_txtValue.text = _1.ToString();
			switch (_1)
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
			m_goItemIcon.SetActiveSafely(_1: false);
			if (mItemCtrl != null)
			{
				mItemCtrl.SetActiveSafely(_1: true);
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

	private void OnClickItem(UIControllerBase _1)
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
