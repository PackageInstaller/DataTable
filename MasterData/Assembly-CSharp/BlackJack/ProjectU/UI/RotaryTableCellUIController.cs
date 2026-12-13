using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class RotaryTableCellUIController : UIControllerBase
{
	public enum EState
	{
		Up,
		UpAnim,
		DownAnim,
		StopAtAnim
	}

	private ItemInfo m_itemInfo;

	private static List<ItemInfo> m_tempItemInfoList = new List<ItemInfo>(1);

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_rootStateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_itemBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_icon;

	[AutoBind("./Num", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numTxt;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effectStateCtrl;

	public EState uiState { get; private set; }

	public int Index { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemBtn.onClick.RemoveAllListeners();
		m_itemBtn.onClick.AddListener(OnItemClick);
	}

	public void Refresh(int _1)
	{
		Index = _1;
		List<ItemInfo> curActivityRewardList = RotaryTableUtils.GetCurActivityRewardList();
		m_itemInfo = ((curActivityRewardList != null && curActivityRewardList.Count > 0) ? curActivityRewardList.get_Item(_1) : null);
		if (m_itemInfo != null)
		{
			m_icon.sprite = AssetUtility.GetSprite(BagItemHelper._0024kLB(m_itemInfo.ItemType, m_itemInfo.ItemId));
			if ((bool)m_numTxt)
			{
				m_numTxt.text = m_itemInfo.Count.ToString();
			}
		}
		else
		{
			m_icon.sprite = null;
			if ((bool)m_numTxt)
			{
				m_numTxt.text = string.Empty;
			}
		}
		m_effectStateCtrl.SetToUIStateExtra("Close");
	}

	public void SetUIState(EState _1, bool _1)
	{
		uiState = _1;
		switch (_1)
		{
		case EState.Up:
			m_rootStateCtrl.SetToUIStateExtra("Up", true, false);
			break;
		case EState.UpAnim:
			m_rootStateCtrl.SetToUIStateExtra("UpAnime", _1, false);
			break;
		case EState.DownAnim:
			m_rootStateCtrl.SetToUIStateExtra("Down", _1, false);
			break;
		case EState.StopAtAnim:
			m_rootStateCtrl.SetToUIStateExtra("DownAnime", _1, false);
			break;
		default:
			m_rootStateCtrl.SetToUIStateExtra("Up", true, false);
			break;
		}
		bool flag = _1 == EState.StopAtAnim;
		m_effectStateCtrl.SetToUIStateExtra(flag ? "Show" : "Close", true, false);
		bool flag2 = _1 != EState.DownAnim && _1 != EState.StopAtAnim;
		m_icon.SetActiveSafely(flag2);
		m_numTxt.SetActiveSafely(flag2);
	}

	private void OnItemClick()
	{
		if (m_itemInfo != null)
		{
			CommonItemIconUIController.ShowDefaultItemClickDesc(m_itemInfo.ItemType, m_itemInfo.ItemId, m_icon.gameObject);
		}
	}

	private ItemInfo GetItemInfoByDropGroup(int _1)
	{
		m_tempItemInfoList.Clear();
		UIUtility.AddItemInfoToListByDropGroup(_1, m_tempItemInfoList);
		ItemInfo result = ((m_tempItemInfoList.Count > 0) ? m_tempItemInfoList.get_Item(0) : null);
		m_tempItemInfoList.Clear();
		return result;
	}
}
