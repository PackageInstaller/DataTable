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
		m_cardCtrl.EventOnDetailButtonClick = (int p1) =>
		{
			if (ActionOnCardDetailBtnClick != null)
			{
				ActionOnCardDetailBtnClick(p1);
			}
		};
		m_cardBtn.AddClickListener(OnCardBtnClick);
	}

	public void FillInfo(int p1, int p2, int p3 = 1, bool p4 = false)
	{
		CardId = p1;
		m_cardCtrl.UpdateItem(p1, p2: false, p3: true, p4: true, p5: true);
		m_cardCtrl.SetCostText(p2);
		m_cardCount.SetTextSafely(p3);
		m_cardCountGo.SetActiveSafely(p3 > 1);
		m_selectState.SetActiveSafely(p4);
	}

	public void SetSelect(bool p1)
	{
		m_selectState.SetActive(p1);
	}

	private void OnCardBtnClick()
	{
		if (ActionOnCardBtnClick != null)
		{
			ActionOnCardBtnClick(this);
		}
	}
}
