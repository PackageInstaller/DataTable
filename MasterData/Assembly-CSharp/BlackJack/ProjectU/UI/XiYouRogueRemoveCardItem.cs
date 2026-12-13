using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueRemoveCardItem : ScrollItemBaseUIController
{
	public Action<int> ActionOnCardDetailBtnClick;

	public Action<UIControllerBase> ActionOnCardBtnClick;

	private SouShenCardSimpleShortItemUIController m_cardCtrl;

	[AutoBind("./SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardPrefab;

	[AutoBind("./SearchGodShortCardPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cardBtn;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_selectState;

	[AutoBind("./NumGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardCountGo;

	[AutoBind("./NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_cardCount;

	public bool IsSelect => m_selectState.activeSelf;

	public int CardId { get; private set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_cardCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSimpleShortItemUIController>(m_cardPrefab);
		m_cardCtrl.Init();
		m_cardCtrl.EventOnDetailButtonClick = (int obj) =>
		{
			if (ActionOnCardDetailBtnClick != null)
			{
				ActionOnCardDetailBtnClick(obj);
			}
		};
		m_cardBtn.AddClickListener(OnCardBtnClick);
	}

	public void FillInfo(int _1, int _1, int _1 = 1, bool _1 = false)
	{
		CardId = _1;
		m_cardCtrl.UpdateItem(_1, false, true, true, true);
		m_cardCtrl.SetCostText(_1);
		m_cardCount.SetTextSafely(_1);
		m_cardCountGo.SetActiveSafely(_1 > 1);
		m_selectState.SetActiveSafely(_1);
	}

	public void SetSelect(bool _1)
	{
		m_selectState.SetActive(_1);
	}

	private void OnCardBtnClick()
	{
		if (ActionOnCardBtnClick != null)
		{
			ActionOnCardBtnClick(this);
		}
	}
}
