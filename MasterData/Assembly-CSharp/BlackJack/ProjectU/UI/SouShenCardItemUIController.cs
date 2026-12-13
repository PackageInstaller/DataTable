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

	public void UpdateItem(int _1, int _1, bool _1, int _1 = 1, bool _1 = false, bool _1 = true, int _1 = 0)
	{
		CardIndex = _1;
		CardId = _1;
		m_cardInstanceId = _1;
		m_isFront = _1;
		m_count = _1;
		m_stateCtrl.SetToUIStateExtra(_1 ? "Front" : "Back");
		m_simpleItemCtrl.UpdateItem(CardId, _1, _1);
		m_fragmentStateCtrl.SetActiveSafely(_1: false);
	}

	public void SetTurn(bool _1, bool _1 = false, bool _1 = false, Action _1 = null)
	{
		if (!_1 && m_isFront == _1)
		{
			_1?.Invoke();
			return;
		}
		m_isFront = _1;
		ActionOnTurnStateFinish = _1;
		if (!_1)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Back" : "Rot", _1: false, _1: true, OnTurnStateFinish);
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		m_stateCtrl.SetToUIStateExtra((configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR) ? "SSRFx" : "OtherFx", _1: false, _1: true, OnTurnStateFinish);
	}

	public void SetTurn2(bool _1, bool _1 = false, bool _1 = false, Action _1 = null)
	{
		if (!_1 && m_isFront == _1)
		{
			_1?.Invoke();
			return;
		}
		m_isFront = _1;
		ActionOnTurnStateFinish = _1;
		if (!_1)
		{
			m_stateCtrl.SetToUIStateExtra(_1 ? "Back" : "Rot", _1: false, _1: true, OnTurnStateFinish);
			return;
		}
		ConfigDataSouShenCardInfo configDataSouShenCardInfo = ConfigDataLoader.Instance.GetConfigDataSouShenCardInfo(CardId);
		m_stateCtrl.SetToUIStateExtra((configDataSouShenCardInfo.Rarity == Rarity.Rarity_SSR) ? "SSRFx2" : "OtherFx2", _1, _1: true, OnTurnStateFinish);
	}

	public void ShowItemFragmentAni(Action _1 = null)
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
		m_fragmentStateCtrl.SetToUIStateExtra("Show", _1: false, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	public void ShowFixedFragmentAni(int _1, bool _1 = false, Action _1 = null)
	{
		ConfigDataSouShenConstInfo constValue = ConfigDataSouShenConstInfo.ConstValue;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(constValue.DecomposeItemId);
		m_fragmentImage.sprite = AssetUtility.GetSprite(configDataItemInfo.ItemIcon);
		m_fragmentCount.text = _1.ToString();
		m_simpleItemCtrl.SetDarkState();
		m_fragmentStateCtrl.SetToUIStateExtra("Show", _1, _1: true, (bool flag) =>
		{
			if (flag && _1 != null)
			{
				_1();
			}
		});
	}

	private void OnTurnStateFinish(bool _1)
	{
		if (ActionOnTurnStateFinish != null)
		{
			Action actionOnTurnStateFinish = ActionOnTurnStateFinish;
			ActionOnTurnStateFinish = null;
			actionOnTurnStateFinish();
		}
	}

	private void OnDetailButtonClick(int _1)
	{
		if (EventOnDetailButtonClick != null)
		{
			EventOnDetailButtonClick(_1);
		}
	}

	private void OnSimpleCardItemClick(int _1)
	{
		OnButtonClick();
	}

	public void SetGuideState(bool _1 = false)
	{
		m_stateCtrl.SetToUIStateExtra("Guide", _1);
	}

	public void SetReplaceState()
	{
		m_simpleItemCtrl.SetReplaceState();
	}

	public void SetGotState(bool _1)
	{
		m_simpleItemCtrl.SetGotState(_1);
	}

	public void ShowCardSelf()
	{
		m_cardSelf.SetActiveSafely(_1: true);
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
