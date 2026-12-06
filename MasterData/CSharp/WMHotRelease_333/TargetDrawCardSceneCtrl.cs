using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class TargetDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage Bg;

	public RawImage PoolTitle;

	public Text LeftCountNumText;

	public RawImage SelectCardNameImg;

	public Transform TargetCardParent;

	public CanvasGroup DefineCG;

	public ToggleGroup TargetToggleGroup;

	private int _lastSelectCardId;

	private int _selectCardId;

	private Dictionary<int, TargetCardItemCtrl> _loadItemDic = new Dictionary<int, TargetCardItemCtrl>();

	private Dictionary<int, string> _cardNameImgStrDic = new Dictionary<int, string>
	{
		{ 1020, "ui-kc-t50-mz" },
		{ 1039, "ui-kc-jrtq-mz1" },
		{ 1021, "ui-kc-px-mz" },
		{ 1077, "ui-kc-ym-mz" },
		{ 1054, "ui-kc-rqz-mz" },
		{ 1022, "lkst" }
	};

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-dx-bt.png");
		WMResourcesHelper.LoadSpriteToImage(DrawTenBtnImg, "ProbabilityExplainDialog", "ui-kc-dx-ckan");
	}

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		RefreshLeftCountNumText();
		_lastSelectCardId = (LocalPlayer.inst.model.target_pool_cardId.ContainsKey(_poolId) ? LocalPlayer.inst.model.target_pool_cardId.get_Item(_poolId) : 0);
		ChangeTargetCard(_lastSelectCardId);
		LoadTargetCardItem();
	}

	public void LoadTargetCardItem()
	{
		_loadItemDic.Clear();
		string[] array = _poolConfig.get_Item("target_card_arr").Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			int num = int.Parse(array[i]);
			TargetCardItemCtrl item = TargetCardItemCtrl.GetItem(TargetCardParent);
			item.Init(num, ChangeTargetCard);
			item.CardToggle.group = TargetToggleGroup;
			_loadItemDic.Add(num, item);
		}
		if (_loadItemDic.ContainsKey(_lastSelectCardId))
		{
			_loadItemDic.get_Item(_selectCardId).CardToggle.isOn = true;
			_loadItemDic.get_Item(_selectCardId).SetSelectObj(isSelect: true);
		}
	}

	public void ChangeTargetCard(int targetCardId)
	{
		_selectCardId = targetCardId;
		ChangeDifineBtnAlha();
		if (_selectCardId == 0)
		{
			return;
		}
		CardBaseModel model = new CardBaseModel().InitStaticModel(_selectCardId, 3, 1);
		WMResourcesHelper.LoadTextureToRawImage(Bg, StringConcatCache.GetCardSkinPath(model.CardId, model.SkinId), (Texture tex) =>
		{
			Bg.SetNativeSize();
			Bg.transform.localPosition = model.SkinInfo.PaintingPosYL;
			Bg.transform.localScale = model.SkinInfo.PaintingScaleYL;
		});
		if (_cardNameImgStrDic.ContainsKey(_selectCardId))
		{
			WMClientLanguage.SetLanguageTexture(SelectCardNameImg, "Textures/ProbabilityDesScene/" + _cardNameImgStrDic.get_Item(_selectCardId) + ".png", (Texture tex) =>
			{
				SelectCardNameImg.SetNativeSize();
			});
		}
	}

	public void RefreshLeftCountNumText()
	{
		string arg = ((!LocalPlayer.inst.model.target_pool_left_count.ContainsKey(_poolId)) ? _drawCardScene.TargetPoolSelectTimesMax : LocalPlayer.inst.model.target_pool_left_count.get_Item(_poolId).ToString());
		LeftCountNumText.text = $"{arg}/{_drawCardScene.TargetPoolSelectTimesMax}";
	}

	public override void RefreshDrawBtn()
	{
	}

	protected override void Refresh5StarLeftCount(Dictionary<string, object> dic)
	{
		if (!dic.ContainsKey(_no5StarRecordGroupId))
		{
			FiveStarConut.text = "0/" + _drawCardScene.TargetPoolNo5starMax;
		}
		else
		{
			FiveStarConut.text = dic.get_Item(_no5StarRecordGroupId).ToString() + "/" + _drawCardScene.TargetPoolNo5starMax;
		}
	}

	public override void OnClickDrawTenCardBtn()
	{
		if (LocalPlayer.inst.model.target_pool_left_count.ContainsKey(_poolId) && LocalPlayer.inst.model.target_pool_left_count.get_Item(_poolId) <= 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2192"));
			return;
		}
		if (_lastSelectCardId == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2190"));
			return;
		}
		if (LocalPlayer.inst.model.common_cardTimes < 8)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("569"));
			return;
		}
		WantToDrawCardByUseRes(9002, 8, (bool useRes) =>
		{
			if (useRes)
			{
				DrawCard("main.logic_draw_card.on_lmb_getTenCard", 10);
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
						if (dictionary.ContainsKey("target_pool_left_count"))
						{
							LocalPlayer.inst.model.RefreshTargetPoolLeftCount(dictionary.get_Item("target_pool_left_count"));
						}
						if (dictionary.ContainsKey("target_pool_cardId"))
						{
							LocalPlayer.inst.model.RefreshTargetPoolSelectCard(dictionary.get_Item("target_pool_cardId"));
						}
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
						}, isTen);
						_drawCardScene.AfterDrawCardRefresh(_poolId, LocalPlayer.inst.model.target_pool_left_count.get_Item(_poolId) <= 0);
						RefreshLeftCountNumText();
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

	public void OnClickGetCardDetailInfo()
	{
		if (_selectCardId != 0)
		{
			DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
			dialog.Show(_selectCardId);
		}
	}

	public void ChangeDifineBtnAlha()
	{
		bool flag = _selectCardId == 0 || _selectCardId == _lastSelectCardId;
		DefineCG.alpha = ((!flag) ? 1f : 0.5f);
	}

	public void OnClickConfirmBtn()
	{
		if (_selectCardId == 0 || _selectCardId == _lastSelectCardId)
		{
			return;
		}
		AlertManager.ShowModal(HotBehaviour.LANG("2191"), () =>
		{
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["poolId"] = _poolId,
				["targetCardId"] = _selectCardId
			};
			RpcClient.inst.RpcWait("main.logic_draw_card.on_confirmTargetCard", data, (object rst) =>
			{
				if (LocalPlayer.inst.model.target_pool_cardId.ContainsKey(_poolId))
				{
					LocalPlayer.inst.model.target_pool_cardId.set_Item(_poolId, _selectCardId);
				}
				else
				{
					LocalPlayer.inst.model.target_pool_cardId.Add(_poolId, _selectCardId);
				}
				if (_loadItemDic.ContainsKey(_lastSelectCardId))
				{
					_loadItemDic.get_Item(_lastSelectCardId).SetSelectObj(isSelect: false);
				}
				_lastSelectCardId = _selectCardId;
				ChangeDifineBtnAlha();
				if (_loadItemDic.ContainsKey(_selectCardId))
				{
					_loadItemDic.get_Item(_selectCardId).SetSelectObj(isSelect: true);
				}
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
			});
		}, null, string.Empty, string.Empty);
	}
}
