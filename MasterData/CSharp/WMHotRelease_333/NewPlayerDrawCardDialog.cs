using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class NewPlayerDrawCardDialog : BaseDrawCardSceneCtrl
{
	public RawImage[] NameImageArry;

	public Text TipText;

	public RawImage TitleImg;

	private int[] _cardIdArr = new int[6] { 1039, 1034, 1108, 1022, 1021, 1020 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ProbabilityDesScene/ui-kc-jr-bt1.png");
		TipText.text = HotBehaviour.LANG("1494");
		for (int i = 0; i < NameImageArry.Length; i++)
		{
			WMClientLanguage.SetLanguageTexture(NameImageArry[i], "Textures/ProbabilityDesScene/ui-kc-jrtq-mz" + (i + 1) + ".png");
		}
	}

	public override void RefreshDrawBtn()
	{
		if (_resContainer.CheckResEnoughById(9002, 10))
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsTenText.text = $"<color=#f1e9d8>{10}</color>";
		}
		else
		{
			WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-ckzt-xd");
			CountsTenText.text = $"<color=#ff4646>{10}</color>";
		}
	}

	protected override void Refresh5StarLeftCount(Dictionary<string, object> dic)
	{
	}

	protected override void RefreshDrawCardTime(int times)
	{
	}

	public override void OnClickDrawTenCardBtn()
	{
		if (!LocalPlayer.inst.model.had_new_player_draw)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("798"));
			return;
		}
		if (LocalPlayer.inst.model.common_cardTimes < 10)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("569"));
			return;
		}
		WantToDrawCardByUseRes(9002, 10, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_get10CardFromNewPlayerPool", 10);
			}
		});
	}

	protected override void DrawCard(string cmd, int number)
	{
		if (_drawCardScene.IsInDrawCard)
		{
			return;
		}
		_drawCardScene.IsInDrawCard = true;
		Sequence s = DOTween.Sequence();
		Dictionary<string, object> sendDic = new Dictionary<string, object>();
		sendDic.set_Item("poolId", (object)_poolId);
		_drawCardScene.BlackMask.blocksRaycasts = true;
		s.Append(_drawCardScene.BlackMask.DOFade(1f, 0.5f).OnComplete(() =>
		{
			RpcClient.inst.RpcWait(cmd, sendDic, (object rst) =>
			{
				if (rst == null)
				{
					_drawCardScene.IsInDrawCard = false;
					_drawCardScene.BlackMask.DOFade(0f, 0.1f);
					_drawCardScene.BlackMask.blocksRaycasts = false;
					Debug.LogError("2没有抽到卡");
				}
				else
				{
					bool isTen = number == 10;
					Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
					if (dictionary.Count == 0)
					{
						_drawCardScene.IsInDrawCard = false;
						_drawCardScene.BlackMask.DOFade(0f, 0.1f);
						_drawCardScene.BlackMask.blocksRaycasts = false;
						Debug.LogError("3没有抽到卡");
					}
					else
					{
						HideDrawCardScene(hide: true);
						Dictionary<string, object> cardDic = dictionary.get_Item("cardId") as Dictionary<string, object>;
						DrawCardHelper.GetDrawCardDataFromNetInfo(cardDic, (bool isDrawAgain) =>
						{
							HideDrawCardScene(hide: false);
							_drawCardScene.IsInDrawCard = false;
							_drawCardScene.BlackMask.DOFade(0f, 0.1f);
							_drawCardScene.BlackMask.blocksRaycasts = false;
							if (isDrawAgain)
							{
								if (isTen)
								{
									OnClickDrawTenCardBtn();
								}
								else
								{
									Debug.LogError("DrawFreeCardScene: Shouldn't draw one card again, please check!");
								}
							}
						}, isTen, isNewPlayerPool: true, () =>
						{
							_drawCardScene.IsInDrawCard = false;
							_drawCardScene.AfterDrawCardRefresh(_poolId, needDestory: true);
						});
					}
				}
			}, (string err) =>
			{
				_drawCardScene.IsInDrawCard = false;
				_drawCardScene.BlackMask.DOFade(0f, 0.1f);
				_drawCardScene.BlackMask.blocksRaycasts = false;
				AlertManager.ShowMini(err);
			});
		}));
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

	public void OnClickGetCardDetailInfoFoue()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[3]);
	}

	public void OnClickGetCardDetailInfoFive()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[4]);
	}

	public void OnClickGetCardDetailInfoSix()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[5]);
	}
}
