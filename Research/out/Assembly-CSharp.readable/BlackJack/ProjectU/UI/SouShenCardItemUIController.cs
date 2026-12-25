using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SouShenCardItemUIController : UIControllerBase
{
	private int m_cardInstanceId;

	private bool m_isFront;

	private int m_count;

	private SouShenCardSimpleItemUIController m_simpleItemCtrl;

	public Action<int, int> EventOnClick;

	public Action<int> EventOnDetailButtonClick;

	private Action ActionOnTurnStateFinish;

	public Action<int> EventOnClickInBattle;

	private static string m_res = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/CardFxItemUIPrefab.prefab";

	private const string m_turnUpStateSSR = "SSRFx";

	private const string m_turnUpStateOther = "OtherFx";

	private const string m_turnOffState = "Rot";

	private const string m_frontState = "Front";

	private const string m_backState = "Back";

	private const string m_guideState = "Guide";

	private const string m_turnUpStateSSR2 = "SSRFx2";

	private const string m_turnUpStateOther2 = "OtherFx2";

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./TurnItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_fragmentStateCtrl;

	[AutoBind("./TurnItemGroup/ItemImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_fragmentImage;

	[AutoBind("./TurnItemGroup/ItemImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_fragmentCount;

	[AutoBind("./CardSelf/CardItemDummy/SearchGodCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_simpleItemObj;

	[AutoBind("./CardSelf", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardSelf;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_button;

	public int CardId { get; private set; }

	public int CardIndex { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_simpleItemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleItemUIController>(m_simpleItemObj);
	}

	public static GameObject GetCardGameObject()
	{
		return AssetUtility.GetAsset<GameObject>(m_res);
	}

	public void Init()
	{
		EventOnClick = null;
		if (m_button != null)
		{
			m_button.onClick.RemoveListener(OnButtonClick);
			m_button.onClick.AddListener(OnButtonClick);
		}
		if (m_simpleItemCtrl == null)
		{
			m_simpleItemCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleItemUIController>(m_simpleItemObj);
		}
		m_simpleItemCtrl.Init();
		SouShenCardSimpleItemUIController simpleItemCtrl = m_simpleItemCtrl;
		simpleItemCtrl.EventOnDetailButtonClick = (Action<int>)Delegate.Combine(simpleItemCtrl.EventOnDetailButtonClick, new Action<int>(OnDetailButtonClick));
		SouShenCardSimpleItemUIController simpleItemCtrl2 = m_simpleItemCtrl;
		simpleItemCtrl2.EventOnButtonClick = (Action<int>)Delegate.Combine(simpleItemCtrl2.EventOnButtonClick, new Action<int>(OnSimpleCardItemClick));
	}

	public void UpdateItem(int p1, int p2, bool p3, int p4 = 1, bool p5 = false, bool p6 = true, int p7 = 0)
	{
		CardIndex = p1;
		CardId = p2;
		m_cardInstanceId = p7;
		m_isFront = p3;
		m_count = p4;
		m_stateCtrl.SetToUIStateExtra(p3 ? "Front" : "Back");
		m_simpleItemCtrl.UpdateItem(CardId, p5, p6);
		m_fragmentStateCtrl.SetActiveSafely(p2: false);
	}

	public void SetTurn(bool p1, bool p2 = false, bool p3 = false, Action p4 = null)
	{
		if (!p2 && m_isFront == p1)
		{
			p4?.Invoke();
			return;
		}
		m_isFront = p1;
		ActionOnTurnStateFinish = p4;
		if (!p1)
		{
			m_stateCtrl.SetToUIStateExtra(p3 ? "Back" : "Rot", p2: false, p3: true, OnTurnStateFinish);
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		m_stateCtrl.SetToUIStateExtra((configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR) ? "SSRFx" : "OtherFx", p2: false, p3: true, OnTurnStateFinish);
	}

	public void SetTurn2(bool p1, bool p2 = false, bool p3 = false, Action p4 = null)
	{
		if (!p2 && m_isFront == p1)
		{
			p4?.Invoke();
			return;
		}
		m_isFront = p1;
		ActionOnTurnStateFinish = p4;
		if (!p1)
		{
			m_stateCtrl.SetToUIStateExtra(p3 ? "Back" : "Rot", p2: false, p3: true, OnTurnStateFinish);
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		m_stateCtrl.SetToUIStateExtra((configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR) ? "SSRFx2" : "OtherFx2", p3, p3: true, OnTurnStateFinish);
	}

	public void ShowItemFragmentAni(Action p1 = null)
	{
		ConfigDataSouShenConstInfo constValue = ConfigDataSouShenConstInfo.ConstValue;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(constValue.YaoChenItemId);
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		int num = 0;
		switch (configDataSouShenCardInfo.Rarity)
		{
		case Rarity.Rarity_R:
			num = constValue.CardDecomposeR * m_count;
			break;
		case Rarity.Rarity_SR:
			num = constValue.CardDecomposeSR * m_count;
			break;
		case Rarity.Rarity_SSR:
			num = constValue.CardDecomposeSSR * m_count;
			break;
		}
		m_fragmentImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_fragmentCount.text = num.ToString();
		m_simpleItemCtrl.SetDarkState();
		m_fragmentStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	public void ShowFixedFragmentAni(int p1, bool p2 = false, Action p3 = null)
	{
		ConfigDataSouShenConstInfo constValue = ConfigDataSouShenConstInfo.ConstValue;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(constValue.DecomposeItemId);
		m_fragmentImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_fragmentCount.text = p1.ToString();
		m_simpleItemCtrl.SetDarkState();
		m_fragmentStateCtrl.SetToUIStateExtra("Show", p2, p3: true, (bool flag) =>
		{
			if (flag && p3 != null)
			{
				p3();
			}
		});
	}

	private void OnTurnStateFinish(bool p1)
	{
		if (ActionOnTurnStateFinish != null)
		{
			Action actionOnTurnStateFinish = ActionOnTurnStateFinish;
			ActionOnTurnStateFinish = null;
			actionOnTurnStateFinish();
		}
	}

	private void OnDetailButtonClick(int p1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(p1);
		}
	}

	private void OnSimpleCardItemClick(int p1)
	{
		OnButtonClick();
	}

	public void SetGuideState(bool p1 = false)
	{
		m_stateCtrl.SetToUIStateExtra("Guide", p1);
	}

	public void SetReplaceState()
	{
		m_simpleItemCtrl.SetReplaceState();
	}

	public void SetGotState(bool p1)
	{
		m_simpleItemCtrl.SetGotState(p1);
	}

	public void ShowCardSelf()
	{
		m_cardSelf.SetActiveSafely(p2: true);
	}

	private void OnButtonClick()
	{
		if (EventOnClick != null)
		{
			EventOnClick(CardIndex, CardId);
		}
		if (EventOnClickInBattle != null)
		{
			EventOnClickInBattle(m_cardInstanceId);
		}
	}
}
