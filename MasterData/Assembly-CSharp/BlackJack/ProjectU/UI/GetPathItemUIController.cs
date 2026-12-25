using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class GetPathItemUIController : UIControllerBase
{
	private ItemGetApproachData m_itemGetApproachData;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText1;

	[AutoBind("./NameText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText2;

	[AutoBind("./GoToButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_button;

	[AutoBind("./SaoDangButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_sweepBtn;

	[AutoBind("./UseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_useBtn;

	[AutoBind("./TimesImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_timeBg;

	[AutoBind("./TimeCountText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_timeText;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TagState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_tagState;

	[AutoBind("./TextState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_textState;

	[AutoBind("./GetItemValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_getItemValueText;

	public GetPathData GetPathInfo { get; private set; }

	public BagItem TreasureBoxItemInfo { get; private set; }

	public event Action<GetPathData> EventOnGotoButtonClick;

	public event Action<GetPathData> EventOnSweepBtnClick;

	public event Action<BagItem> EventOnUseBtnClick;

	public event Action<GetPathData> EventOnUseCommonMatClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_button.onClick.AddListener(OnGotoButtonClick);
		m_sweepBtn.onClick.AddListener(OnSweepButtonClick);
		SetButtonClickListener("m_useBtn", OnUseButtonClick);
		Button component = m_iconImage.GetComponent<Button>();
		if (component != null)
		{
			component.onClick.AddListener(OnItemImgCb);
		}
	}

	public void SetGetPath(GetPathData p1, ItemGetApproachData p2)
	{
		m_itemGetApproachData = p2;
		gameObject.SetActiveSafely(p2: true);
		GetPathInfo = p1;
		TreasureBoxItemInfo = null;
		bool flag = false;
		bool flag2 = true;
		bool flag3 = false;
		string empty = string.Empty;
		bool flag4 = ItemApproachExtension.IsApproachHaveEnter(p1);
		flag2 = flag4 && ItemApproachExtension.IsJumpFunctionUnlock(GetPathInfo, p2: false);
		flag3 = flag2 && ItemApproachExtension.IsApproachCanSweep(p1, p2: false, p3: false, p2);
		if (!flag3 && p1.PathType == GetPathType.GetPathType_SpiritLight && p1.P1 > 0)
		{
			flag2 = false;
		}
		empty = (flag2 ? ItemApproachExtension.GetApproachChallengeNumStr(GetPathInfo) : string.Empty);
		flag = flag2 && !string.IsNullOrEmpty(empty);
		m_nameText.text = ItemApproachExtension.GetApproachName(GetPathInfo);
		m_tagState.SetToUIStateExtra("None", p2: true);
		m_textState.SetToUIStateExtra("Normal");
		if (!flag4)
		{
			m_stateCtrl.SetToUIStateExtra("TextOnly");
		}
		else if (!flag2)
		{
			m_stateCtrl.SetToUIStateExtra("Lock");
		}
		else if (flag3)
		{
			m_stateCtrl.SetToUIStateExtra("SaoDang");
		}
		else
		{
			m_stateCtrl.SetToUIStateExtra("GoTo");
		}
		m_timeText.SetActiveSafely(flag);
		m_timeBg.SetActiveSafely(flag);
		m_timeText.text = empty;
		UIUtility.SetImageDefault(m_useBtn.gameObject);
		UIUtility.SetTextDefault(m_useBtn.gameObject);
	}

	public void SetCommonMat(GetPathData p1, int p2, ItemType p3, int p4)
	{
		int num = p2 - GameStaticVar.gamePlayer._0024tud(p3, p4);
		num = ((num > 0) ? num : p2);
		GetPathInfo = p1;
		int iD = p1.ID;
		gameObject.SetActiveSafely(p2: true);
		bool flag = ItemApproachExtension.IsCommonStoreOpen(p1);
		m_stateCtrl.SetToUIStateExtra(flag ? "Use" : "TextOnly", p2: true);
		m_textState.SetToUIStateExtra(flag ? "Text1" : "Text2");
		m_tagState.SetToUIStateExtra("GetItem");
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
		if (configDataExchangeStoreItemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get conf error !");
			return;
		}
		ItemInfo itemInfo = ((configDataExchangeStoreItemInfo.NeedItems.Count > 0) ? configDataExchangeStoreItemInfo.NeedItems.get_Item(0) : null);
		if (itemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get item error !");
			return;
		}
		UIUtility.SetItemIcon(m_iconImage, itemInfo.ItemId, itemInfo.ItemType);
		int num2 = GameStaticVar.gamePlayer._0024tud(itemInfo.ItemType, itemInfo.ItemId);
		m_getItemValueText.text = num2.ToString();
		m_nameText2.text = ItemApproachExtension.GetApproachName(GetPathInfo);
		int num3 = num * itemInfo.Count;
		string itemName = UIUtility.GetItemName(itemInfo.ItemId, itemInfo.ItemType);
		m_nameText1.text = string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_HomeTip6), num3, itemName);
		m_timeText.SetActiveSafely(p2: false);
		if (num2 >= num3)
		{
			UIUtility.SetImageDefault(m_useBtn.gameObject);
			UIUtility.SetTextDefault(m_useBtn.gameObject);
		}
		else
		{
			UIUtility.SetImageGray(m_useBtn.gameObject);
			UIUtility.SetTextGray(m_useBtn.gameObject);
		}
	}

	public void SetActivityStorePath(GetPathData p1)
	{
		GetPathInfo = p1;
		TreasureBoxItemInfo = null;
		gameObject.SetActiveSafely(p2: true);
		m_nameText.text = ItemApproachExtension.GetApproachName(GetPathInfo);
		m_tagState.SetToUIStateExtra("TimeLimit", p2: true);
		m_textState.SetToUIStateExtra("Normal");
		m_stateCtrl.SetToUIStateExtra("GoTo");
		m_timeText.SetActiveSafely(p2: false);
	}

	private void OnItemImgCb()
	{
		if (GetPathInfo == null || GetPathInfo.PathType != GetPathType.GetPathType_CommonMaterial)
		{
			return;
		}
		int iD = GetPathInfo.ID;
		ConfigDataExchangeStoreItemInfo configDataExchangeStoreItemInfo = ConfigDataLoader.Instance.GetConfigDataExchangeStoreItemInfo(iD);
		if (configDataExchangeStoreItemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get conf error !");
			return;
		}
		ItemInfo itemInfo = ((configDataExchangeStoreItemInfo.NeedItems.Count > 0) ? configDataExchangeStoreItemInfo.NeedItems.get_Item(0) : null);
		if (itemInfo == null)
		{
			Debug.LogError("in SetCommonMat , get item error !");
		}
		else
		{
			CommonUITask.Instance.ShowItemDescView(itemInfo.ItemType, itemInfo.ItemId, m_iconImage.gameObject);
		}
	}

	public void SetGetPathForTreasureBox(BagItem p1)
	{
		gameObject.SetActiveSafely(p2: true);
		GetPathInfo = null;
		TreasureBoxItemInfo = p1;
		m_tagState.SetToUIStateExtra("Times", p2: true);
		m_timeText.SetActiveSafely(p2: false);
		m_timeBg.SetActiveSafely(p2: false);
		m_nameText.text = UIUtility.GetItemName(p1.m_itemId, p1.m_type);
		m_stateCtrl.SetToUIStateExtra("Use");
		m_textState.SetToUIStateExtra("Normal");
		UIUtility.SetImageDefault(m_useBtn.gameObject);
		UIUtility.SetTextDefault(m_useBtn.gameObject);
	}

	private void OnGotoButtonClick()
	{
		if (ItemApproachExtension.CanOpenJumpFunction(GetPathInfo, p2: true) && EventOnGotoButtonClick != null)
		{
			EventOnGotoButtonClick(GetPathInfo);
		}
	}

	private void OnSweepButtonClick()
	{
		if (ItemApproachExtension.IsApproachCanSweep(GetPathInfo, p2: true, p3: true, m_itemGetApproachData) && EventOnSweepBtnClick != null)
		{
			EventOnSweepBtnClick(GetPathInfo);
		}
	}

	private void OnUseButtonClick(UIControllerBase p1)
	{
		Debug.Log("on OnUseButtonClick, GetPathInfo");
		if (GetPathInfo != null && GetPathInfo.PathType == GetPathType.GetPathType_CommonMaterial)
		{
			Debug.Log("on OnUseButtonClick, use CommonMat ！！！");
			if (EventOnUseCommonMatClick != null)
			{
				EventOnUseCommonMatClick(GetPathInfo);
			}
		}
		else if (TreasureBoxItemInfo == null)
		{
			Debug.LogError("ItemGetApproachUIController");
		}
		else if (EventOnUseBtnClick != null)
		{
			EventOnUseBtnClick(TreasureBoxItemInfo);
		}
	}
}
