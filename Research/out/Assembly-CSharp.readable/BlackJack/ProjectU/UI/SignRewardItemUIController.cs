using System;
using System.Collections;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SignRewardItemUIController : UIControllerBase, IPointerClickHandler, IEventSystemHandler
{
	public enum SignState
	{
		Signed,
		NeedSign,
		NotSign
	}

	private CommonItemIconUIController m_itemCtrl;

	private SignState m_signState;

	private ItemType m_itemType;

	private int m_itemId;

	private int m_itemCount;

	private ConfigDataItemInfo m_itemInfo;

	private static int m_getCount = 1;

	[AutoBind("./ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_signItemGoodsDummy;

	[AutoBind("./FrameImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemFrameImage;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_signItemUIStateCtrl;

	[AutoBind("./GetImage", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_getStateCtrl;

	[AutoBind("./DateText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dayText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./EffectGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_effCommonUIStateController;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public event Action EventOnSignTodayItemClick;

	public event Action<ItemType, int, int> EventOnSignTodayBoxOpenClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath);
		m_itemCtrl = CommonItemIconUIController.CreateItemIcon(m_signItemGoodsDummy.transform, null);
	}

	public void OnPointerClick(PointerEventData p1)
	{
	}

	public void SetRewardInfo(ItemInfo p1, int p2)
	{
		m_itemType = p1.ItemType;
		m_itemId = p1.ItemId;
		m_itemCount = p1.Count;
		m_itemInfo = null;
		if (p1.ItemType == ItemType.ItemType_Item)
		{
			m_itemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(m_itemId);
		}
		m_itemCtrl.SetItemInfo(p1, p2: false);
		m_itemCtrl.RegisterDefaultItemClick();
		m_effCommonUIStateController.SetActiveSafely(p2: false);
		m_valueText.text = m_itemCount.ToString();
		if (p2 <= m_playerContext.GamePlayer._0024TtD())
		{
			m_signState = SignState.Signed;
			m_signItemUIStateCtrl.SetToUIStateExtra("Got", p2: true);
			m_getStateCtrl.SetToUIStateExtra(m_getCount.ToString());
			m_getCount = ((m_getCount == 3) ? 1 : m_getCount++);
		}
		else if (p2 == m_playerContext.GamePlayer._0024TtD() + 1 && m_playerContext.GamePlayer._0024utD())
		{
			m_signState = SignState.NeedSign;
			m_signItemUIStateCtrl.SetToUIStateExtra("Normal", p2: true);
		}
		else
		{
			m_signState = SignState.NotSign;
			m_signItemUIStateCtrl.SetToUIStateExtra("Normal", p2: true);
		}
		m_dayText.text = SignUtils.GetNumStr(p2);
	}

	public void SetNoInfo(int p1)
	{
		m_signItemUIStateCtrl.SetToUIStateExtra("Grey", p2: true);
		m_dayText.text = SignUtils.GetNumStr(p1);
	}

	public void TodayAutoSign()
	{
		if (m_itemInfo != null && m_itemInfo.FunType == ItemFunType.ItemFunType_TreasureBox)
		{
			if (EventOnSignTodayBoxOpenClick != null)
			{
				EventOnSignTodayBoxOpenClick(m_itemType, m_itemId, m_itemCount);
			}
		}
		else if (EventOnSignTodayItemClick != null)
		{
			EventOnSignTodayItemClick();
		}
	}

	public void PlaySignAnimation(Action p1)
	{
		StartCoroutine(Co_ChangeStateToSigning(p1));
	}

	private IEnumerator Co_ChangeStateToSigning(Action p1)
	{
		yield return new WaitForSeconds(0.3f);
		m_effCommonUIStateController.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_effCommonUIStateController.SetActiveSafely(p2: false);
			p1();
		});
	}

	public ItemType GetGoodsType()
	{
		return m_itemType;
	}

	public int GetItemId()
	{
		return m_itemId;
	}

	public int GetItemCount()
	{
		return m_itemCount;
	}
}
