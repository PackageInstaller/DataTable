using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DrawFreeCardScene : BaseDrawCardSceneCtrl
{
	public RawImage[] NameImageArry;

	public RawImage TitleImage;

	public Text DrawCardTimes;

	public GameObject CanClick;

	public GameObject SelectCard;

	private int[] _cardIdArr = new int[3] { 1039, 1020, 1022 };

	private string[] _nameArry = new string[3] { "bfz", "t50", "lkst" };

	private int _totalTime;

	private void Awake()
	{
		_isUpPool = false;
	}

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(TitleImage, "Textures/ProbabilityDesScene/ui-ck-ck-bt.png");
		for (int i = 0; i < NameImageArry.Length; i++)
		{
			WMClientLanguage.SetLanguageTexture(NameImageArry[i], "Textures/ProbabilityDesScene/" + _nameArry[i] + ".png");
		}
	}

	public override void Show(DrawCardScene drawCardScene, int drawCardPoolId)
	{
		base.Show(drawCardScene, drawCardPoolId);
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(0, LogicCache.DicDrawCardConfig);
		_totalTime = int.Parse(dicByKey.get_Item("common_card_totalTime"));
		RefreshDrawCardTime();
	}

	public override void OnClickDrawCardBtn()
	{
		if (LocalPlayer.inst.model.common_cardTimes < 1)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("569"));
			return;
		}
		WantToDrawCardByUseRes(9001, 1, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_lmb_getOneCard", 1);
			}
		});
	}

	public override void OnClickDrawTenCardBtn()
	{
		if (LocalPlayer.inst.model.common_cardTimes < 10)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("570"));
			return;
		}
		WantToDrawCardByUseRes(9001, 10, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_lmb_getTenCard", 10);
			}
		});
	}

	public override void RefreshDrawBtn()
	{
		if (_resContainer.CheckResEnoughById(9001, 10))
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-ck");
			CountsTenText.text = $"<color=#f1e9d8>{10}</color>";
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-ck");
			CountsTenText.text = $"<color=#ff4646>{10}</color>";
		}
		if (_resContainer.CheckResEnoughById(9001, 1))
		{
			WMResourcesHelper.LoadSpriteToImage(DrawOneBtnImg, "ProbabilityExplainDialog", "ui-ckzt-ck");
			CountsOneText.text = $"<color=#f1e9d8>{1}</color>";
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(DrawOneBtnImg, "ProbabilityExplainDialog", "ui-ckzt-ck");
			CountsOneText.text = $"<color=#ff4646>{1}</color>";
		}
		RefreshDrawCardTime();
	}

	public void RefreshDrawCardTime()
	{
		if (LocalPlayer.inst.model.common_card_totalTime < _totalTime)
		{
			SelectCard.SetActive(value: true);
			CanClick.SetActive(value: false);
		}
		else if (LocalPlayer.inst.model.common_card_totalTime >= _totalTime && !LocalPlayer.inst.model.common_card_presenterCard)
		{
			SelectCard.SetActive(value: true);
			CanClick.SetActive(value: true);
		}
		else
		{
			SelectCard.SetActive(value: false);
		}
		int common_card_totalTime = LocalPlayer.inst.model.common_card_totalTime;
		int num = ((common_card_totalTime <= _totalTime) ? common_card_totalTime : _totalTime);
		DrawCardTimes.text = string.Format(HotBehaviour.LANG("1951"), num.ToString(), _totalTime);
	}

	public void OpenSelfSelectionPame()
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.set_Item("Draw_Card_Type", _poolId);
		RpcClient.inst.RpcWait("main.logic_draw_card.on_propDesCard", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary3 = dictionary2.get_Item("cardInfo") as Dictionary<string, object>;
			Dictionary<string, object> dictionary4 = dictionary3.get_Item("5") as Dictionary<string, object>;
			int num = 0;
			string[] array = new string[dictionary4.Count];
			foreach (KeyValuePair<string, object> item in dictionary4)
			{
				array[num] = item.Key;
				num++;
			}
			CardSelectInfoPanelCtrl.Show(0, () =>
			{
				SelectCard.SetActive(value: false);
			}, 2, array);
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	public void OnClickNoGetCard()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1956"));
	}

	public void OnClickGetCardDetailInfoOne()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}

	public void OnClickGetCardDetailInfoTwo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[1]);
	}

	public void OnClickGetCardDetailInfoThree()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[2]);
	}
}
