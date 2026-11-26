using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.ShopContent;

public class CellDayReward_Test2 : UIModule
{
	private const string TXT_DAY = "txt_day";

	private const string IMG_ITEM1 = "img_item1";

	private const string IMG_ITEM2 = "img_item2";

	private const string TXT_NUM1 = "txt_num1";

	private const string TXT_NUM2 = "txt_num2";

	private const string GO_LOCK = "go_lock";

	private const string GO_CANRECEIVE = "go_canreceive";

	private const string GO_RECEIVE = "go_received";

	private const string ON_CLICK_CLAIM = "onClick_claim";

	private LTextMeshProUGUIBinderWrap<string> m_txtDay;

	private LImageBinderWrap<string> m_imgItem1;

	private LImageBinderWrap<string> m_imgItem2;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum1;

	private LTextMeshProUGUIBinderWrap<string> m_txtNum2;

	private GameObjectBinderWrapBool m_goLock;

	private GameObjectBinderWrapBool m_goCanreceive;

	private GameObjectBinderWrapBool m_goReceived;

	private LButtonBinderWrap<UnityAction> m_onClickClaim;

	public int DayIndex { get; private set; }

	public EShopReceiveState ReceiveState { get; private set; }

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtDay = new LTextMeshProUGUIBinderWrap<string>("txt_day", bind);
		m_imgItem1 = new LImageBinderWrap<string>("img_item1", bind);
		m_imgItem2 = new LImageBinderWrap<string>("img_item2", bind);
		m_txtNum1 = new LTextMeshProUGUIBinderWrap<string>("txt_num1", bind);
		m_txtNum2 = new LTextMeshProUGUIBinderWrap<string>("txt_num2", bind);
		m_goLock = new GameObjectBinderWrapBool("go_lock", bind);
		m_goCanreceive = new GameObjectBinderWrapBool("go_canreceive", bind);
		m_goReceived = new GameObjectBinderWrapBool("go_received", bind);
		m_onClickClaim = new LButtonBinderWrap<UnityAction>("onClick_claim", bind);
	}

	public override void Created()
	{
		m_onClickClaim.Add = OnClickClaim;
	}

	public override void OnClose()
	{
		m_onClickClaim.Remove = OnClickClaim;
	}

	public void SetData(int dayIndex, string item1Icon, int item1Num, string item2Icon, int item2Num, EShopReceiveState receiveState)
	{
		DayIndex = dayIndex;
		ReceiveState = receiveState;
		m_txtDay.Value = dayIndex.ToString();
		m_imgItem1.Value = item1Icon ?? string.Empty;
		m_imgItem2.Value = item2Icon ?? string.Empty;
		m_txtNum1.Value = item1Num.ToString();
		m_txtNum2.Value = item2Num.ToString();
		m_goLock.Value = receiveState == EShopReceiveState.Unavailable;
		m_goCanreceive.Value = receiveState == EShopReceiveState.CanReceive;
		m_goReceived.Value = receiveState == EShopReceiveState.Received;
	}

	private void OnClickClaim()
	{
		_ = ReceiveState;
		_ = 1;
	}
}
