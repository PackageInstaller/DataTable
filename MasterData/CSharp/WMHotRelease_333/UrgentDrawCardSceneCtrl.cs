using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UrgentDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage Bg;

	public RawImage PoolTitle;

	public RawImage CardTitleImg;

	public RawImage SelectCardNameImg;

	public Transform UrgentCardParent;

	public CanvasGroup DefineCG;

	public ToggleGroup UrgentToggleGroup;

	private int _lastSelectCardId;

	private int _selectCardId;

	private Dictionary<int, UrgentCardItemCtrl> _loadItemDic = new Dictionary<int, UrgentCardItemCtrl>();

	private Dictionary<int, string> _cardNameImgStrDic = new Dictionary<int, string>();

	private Dictionary<int, string> _cardBgImgStrDic = new Dictionary<int, string>();

	private Dictionary<int, string> _cardTitleImgStrDic = new Dictionary<int, string>();

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-jjzj-bt.png");
	}

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		_lastSelectCardId = (LocalPlayer.inst.model.target_pool_cardId.ContainsKey(_poolId) ? LocalPlayer.inst.model.target_pool_cardId.get_Item(_poolId) : 0);
		LoadTargetCardItem();
		StartCoroutine(ShowCD());
	}

	public void LoadTargetCardItem()
	{
		_loadItemDic.Clear();
		string text = _poolConfig.get_Item("target_card_arr");
		if (!string.IsNullOrWhiteSpace(_poolConfig.get_Item("parameter")))
		{
			string[] array = LogicCache.DicCardPoolConfig.get_Item(_poolId).get_Item("parameter").Split(';');
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split('#');
				if (array2.Length != 4)
				{
					Debug.LogError("卡池配置参数错误");
					continue;
				}
				int key = int.Parse(array2[0]);
				_cardNameImgStrDic.Add(key, array2[1]);
				_cardBgImgStrDic.Add(key, array2[2]);
				_cardTitleImgStrDic.Add(key, array2[3]);
			}
		}
		if (!string.IsNullOrWhiteSpace(text))
		{
			string[] array3 = text.Split(';');
			for (int j = 0; j < array3.Length; j++)
			{
				int num = int.Parse(array3[j]);
				UrgentCardItemCtrl item = UrgentCardItemCtrl.GetItem(UrgentCardParent);
				item.Init(num, ChangeTargetCard);
				item.ToggleItem.group = UrgentToggleGroup;
				_loadItemDic.Add(num, item);
			}
		}
		if (_loadItemDic.ContainsKey(_lastSelectCardId))
		{
			_loadItemDic.get_Item(_lastSelectCardId).ToggleItem.isOn = true;
			_loadItemDic.get_Item(_lastSelectCardId).SetSelectObj(isSelect: true);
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
		if (_cardBgImgStrDic.ContainsKey(_selectCardId))
		{
			WMClientLanguage.SetLanguageTexture(Bg, "Textures/ProbabilityDesScene/" + _cardBgImgStrDic.get_Item(_selectCardId) + ".png", (Texture tex) =>
			{
				Bg.SetNativeSize();
			});
		}
		if (_cardTitleImgStrDic.ContainsKey(_selectCardId))
		{
			WMClientLanguage.SetLanguageTexture(CardTitleImg, "Textures/ProbabilityDesScene/" + _cardTitleImgStrDic.get_Item(_selectCardId) + ".png", (Texture tex) =>
			{
				CardTitleImg.SetNativeSize();
			});
		}
		if (_cardNameImgStrDic.ContainsKey(_selectCardId))
		{
			WMClientLanguage.SetLanguageTexture(SelectCardNameImg, "Textures/ProbabilityDesScene/" + _cardNameImgStrDic.get_Item(_selectCardId) + ".png", (Texture tex) =>
			{
				SelectCardNameImg.SetNativeSize();
			});
		}
	}

	public override void OnClickDrawCardBtn()
	{
		if (_lastSelectCardId == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2190"));
		}
		else
		{
			base.OnClickDrawCardBtn();
		}
	}

	public override void OnClickDrawTenCardBtn()
	{
		if (_lastSelectCardId == 0)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("2190"));
		}
		else
		{
			base.OnClickDrawTenCardBtn();
		}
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
