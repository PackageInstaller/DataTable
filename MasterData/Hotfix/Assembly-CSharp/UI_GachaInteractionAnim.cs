using System;
using System.Collections.Generic;
using App.GameLogic.Controller;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_GachaInteractionAnim : UIBase
{
	[Header("城市")]
	public Transform trans_pageCity;

	public UI_Gacha_QTE gacha_QTE;

	public Transform trans_spreadR;

	public Transform trans_spreadSR;

	public Transform trans_spreadSSR;

	public GameObject uiObj_effectR;

	public GameObject uiObj_effectSR;

	public GameObject uiObj_effectSSR;

	[Header("卡片列表")]
	public Transform trans_pageCardList;

	public CardItem[] cardItemList = new CardItem[10];

	public Transform trans_linePanel;

	public Transform trans_line;

	[Header("卡片展示")]
	public Transform trans_cardSkipBtn;

	public Transform trans_pageCardShow;

	public Animation animation_cardShow;

	public CardAnimDisplay cardAnimDisplay;

	private List<GachaCardInfo> allCardInfo;

	private Action _endAction;

	private Camera _uiCamera;

	private Ctrl_Gacha _ctrlGacha;

	private bool isSkip;

	private float[] delayTimeArr = new float[10] { 0.1f, 0.13f, 0.16f, 0.2f, 0.23f, 0.26f, 0.29f, 0.35f, 0.38f, 0.4f };

	private int drawLineState = 2;

	private List<CardItem> _drawLineList = new List<CardItem>();

	private bool isShowing;

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_ShowCardAnim>(CallBack_ShowCardAnim);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_ShowGotAnim>(CallBack_ShowGachaResult);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Gacha_AllCardDisplayEnd>(CallBack_AllCardDisplayEnd);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchBegin>(DrawLineStart);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchMove>(DrawLineMove);
		Singleton<SignalManager>.Get().Subscribe<Signal_UI__TouchEnd>(DrawLineEnd);
		_ctrlGacha = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Gacha>();
		if (MonoSingleton<GUIRoot>.Valid())
		{
			_uiCamera = MonoSingleton<GUIRoot>.Get().UICamera;
		}
		GLMisc.HideAllChild(trans_linePanel);
		for (int i = 0; i < cardItemList.Length; i++)
		{
			GLMisc.SetActive(cardItemList[i].transform, in_enable: false);
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_ShowCardAnim>(CallBack_ShowCardAnim);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_ShowGotAnim>(CallBack_ShowGachaResult);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Gacha_AllCardDisplayEnd>(CallBack_AllCardDisplayEnd);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchBegin>(DrawLineStart);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchMove>(DrawLineMove);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_UI__TouchEnd>(DrawLineEnd);
	}

	public void CallBack_ShowGachaResult(List<GachaCardInfo> gachaCardInfos, int coinId, int count, Action endAction)
	{
		allCardInfo = gachaCardInfos;
		_endAction = endAction;
		CityShowStart();
	}

	private void CityShowStart()
	{
		GLMisc.SetActive(trans_pageCity, in_enable: true);
		PlayAnim("City_ShowNew", 1);
		isSkip = false;
	}

	public void CallBack_CityShowEnd()
	{
		if (!isSkip)
		{
			GLMisc.SetActive(gacha_QTE, in_enable: true);
			gacha_QTE.PlayStartAnim();
		}
	}

	public void Callback_QTEAnimEnd()
	{
		CardRarity cardRarity = CardRarity.R;
		for (int i = 0; i < allCardInfo.Count; i++)
		{
			if (allCardInfo.get_Item(i).rarity > cardRarity)
			{
				cardRarity = allCardInfo.get_Item(i).rarity;
			}
		}
		switch (cardRarity)
		{
		case CardRarity.R:
			GLMisc.SetActive(trans_spreadR, in_enable: true);
			GLMisc.SetActive(trans_spreadSR, in_enable: false);
			GLMisc.SetActive(trans_spreadSSR, in_enable: false);
			break;
		case CardRarity.SR:
			GLMisc.SetActive(trans_spreadR, in_enable: false);
			GLMisc.SetActive(trans_spreadSR, in_enable: true);
			GLMisc.SetActive(trans_spreadSSR, in_enable: false);
			break;
		case CardRarity.SSR:
			GLMisc.SetActive(trans_spreadR, in_enable: false);
			GLMisc.SetActive(trans_spreadSR, in_enable: false);
			GLMisc.SetActive(trans_spreadSSR, in_enable: true);
			break;
		}
		CreateCardList();
		DelayInvoke(0.2f, ShowBottomEffect);
	}

	public void CallBack_CitySkip()
	{
		List<GachaCardInfo> list = new List<GachaCardInfo>();
		for (int i = 0; i < allCardInfo.Count; i++)
		{
			if (allCardInfo.get_Item(i).rarity == CardRarity.SSR)
			{
				list.Add(allCardInfo.get_Item(i));
			}
		}
		if (list.Count > 0)
		{
			CardDisplay(list);
		}
		else
		{
			CallBack_AllCardDisplayEnd();
		}
	}

	public void CreateCardList()
	{
		GLMisc.SetActive(trans_pageCardList, in_enable: true);
		if (allCardInfo.Count == 1)
		{
			CardItem item = cardItemList[0];
			if (item != null)
			{
				DelayInvoke(0.23f, () =>
				{
					GLMisc.SetActive(item.transform, in_enable: true);
					Vector3 localPosition = item.transform.parent.localPosition;
					item.transform.localPosition = new Vector3(0f - localPosition.x, 0f - localPosition.y, 0f - localPosition.z);
					item.ShowCardJump(allCardInfo.get_Item(0).rarity);
				});
				DelayInvoke(2f, () =>
				{
					CardDisplay(allCardInfo);
				});
			}
			drawLineState = 0;
			return;
		}
		for (int num = 0; num < allCardInfo.Count; num++)
		{
			int index = num;
			if (index >= cardItemList.Length)
			{
				continue;
			}
			float delay = delayTimeArr[index];
			DelayInvoke(delay, () =>
			{
				CardItem cardItem = cardItemList[index];
				if (cardItem != null)
				{
					GLMisc.SetActive(cardItem.transform, in_enable: true);
					cardItem.ShowCardJump(allCardInfo.get_Item(index).rarity);
				}
			});
			DelayInvoke(2f, () =>
			{
				CardDisplay(allCardInfo);
			});
		}
	}

	private void ShowBottomEffect()
	{
		CardRarity cardRarity = CardRarity.R;
		for (int i = 0; i < allCardInfo.Count; i++)
		{
			CardRarity rarity = allCardInfo.get_Item(i).rarity;
			if (rarity > cardRarity)
			{
				cardRarity = rarity;
			}
		}
		switch (cardRarity)
		{
		case CardRarity.R:
			GLMisc.SetActive(uiObj_effectR, in_enable: true);
			GLMisc.SetActive(uiObj_effectSR, in_enable: false);
			GLMisc.SetActive(uiObj_effectSSR, in_enable: false);
			break;
		case CardRarity.SR:
			GLMisc.SetActive(uiObj_effectR, in_enable: false);
			GLMisc.SetActive(uiObj_effectSR, in_enable: true);
			GLMisc.SetActive(uiObj_effectSSR, in_enable: false);
			break;
		case CardRarity.SSR:
			GLMisc.SetActive(uiObj_effectR, in_enable: false);
			GLMisc.SetActive(uiObj_effectSR, in_enable: false);
			GLMisc.SetActive(uiObj_effectSSR, in_enable: true);
			break;
		}
	}

	private void DrawLineStart(Touch touch)
	{
		if (drawLineState == 0)
		{
			drawLineState = 1;
		}
	}

	private void DrawLineMove(Touch touch)
	{
		if (drawLineState == 1)
		{
			Vector2 position = touch.position;
			VecInt2 screenSize = MonoSingleton<UIMgr>.Get().GetScreenSize();
			position.x -= 0.5f * (float)screenSize.x;
			position.y -= 0.5f * (float)screenSize.y;
			CheckIsTouchCardItem(position);
		}
	}

	private void DrawLineEnd(Touch touch)
	{
		if (drawLineState != 1)
		{
			return;
		}
		drawLineState = 2;
		if (allCardInfo.Count == 1)
		{
			DelayInvoke(0.5f, () =>
			{
				CardDisplay(allCardInfo);
			});
		}
		else
		{
			DelayInvoke(0.5f, () =>
			{
				CardDisplay(allCardInfo);
			});
		}
	}

	private void ShowAllCardJump()
	{
	}

	private void CheckIsTouchCardItem(Vector3 touch)
	{
	}

	private void DrawLine(Vector3 start, Vector3 end)
	{
		Transform childWithClone = GLMisc.GetChildWithClone(trans_linePanel, start.x + "_" + start.y, trans_line);
		if (childWithClone != null)
		{
			childWithClone.localPosition = start;
			float x = start.x;
			float y = start.y;
			float x2 = end.x;
			float y2 = end.y;
			float posAngle = GetPosAngle(x, y, x2, y2);
			childWithClone.localEulerAngles = new Vector3(0f, 0f, posAngle);
			int arrowLineLength = GetArrowLineLength(x, y, x2, y2);
			childWithClone.GetComponent<UI2DSprite>().width = arrowLineLength;
		}
	}

	private bool CheckIsInArea(Vector3 point, Vector3 touch)
	{
		if (touch.x >= point.x - 50f && touch.x <= point.x + 50f && touch.y >= point.y)
		{
			return touch.y <= point.y + 120f;
		}
		return false;
	}

	private float GetPosAngle(float x1, float y1, float x2, float y2)
	{
		return (float)(Math.Atan2(y2 - y1, x2 - x1) * 180.0 / Math.PI);
	}

	private int GetArrowLineLength(float x1, float y1, float x2, float y2)
	{
		return (int)Math.Sqrt(Math.Pow(x1 - x2, 2.0) + Math.Pow(y1 - y2, 2.0));
	}

	public void CallBack_ShowCardAnim(List<GachaCardInfo> _showCardList, Action endAction)
	{
		GLMisc.SetActive(trans_cardSkipBtn, in_enable: true);
		CardDisplay(_showCardList);
		_endAction = () =>
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UI_GachaInteractionAnim });
			endAction?.Invoke();
		};
	}

	public void CardDisplay(List<GachaCardInfo> _showCardList)
	{
		if (!isShowing)
		{
			isShowing = true;
			GLMisc.SetActive(trans_pageCity, in_enable: false);
			GLMisc.SetActive(trans_pageCardList, in_enable: false);
			GLMisc.SetActive(trans_pageCardShow, in_enable: true);
			cardAnimDisplay.InitData(_showCardList);
		}
	}

	public void CallBack_AllCardDisplayEnd()
	{
		_endAction?.Invoke();
	}

	private CardRarity GetCardRarity(ProtoData_Gacha__gotCard cardItem)
	{
		int cItemId = cardItem._mainItem.cItemId;
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(cItemId);
		if (data == null)
		{
			return CardRarity.R;
		}
		if (data.itemType == 14)
		{
			GameData_ItemEffect data2 = Singleton<DataHub>.Get().GetData<GameData_ItemEffect>(cItemId);
			if (data2 != null)
			{
				int value = data2.value;
				GameData_CharacterPlayer data3 = Singleton<DataHub>.Get().GetData<GameData_CharacterPlayer>(value);
				if (data3 != null)
				{
					return (CardRarity)data3.buddyStar;
				}
			}
		}
		return (CardRarity)data.rare;
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}
}
