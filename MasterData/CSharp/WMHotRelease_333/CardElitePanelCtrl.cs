using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CardElitePanelCtrl : WMBaseDialog
{
	public RawImage RoleImage;

	public RawImage Mask;

	public GameObject ResContent;

	public Text RequiredLvText;

	public Text LvProgressText;

	public List<Text> AttributesUpDesc;

	public Image NowIcon;

	public Image NextIcon;

	public Text NowEliteLv;

	public Text NextEliteLv;

	public Text NeedLmbTxt;

	public Text SelfLmbTxt;

	private bool _isEnough = true;

	private CardBaseModel _model;

	private bool _isEliting;

	private int _eliteLevelMax;

	private List<int> _needResId = new List<int>();

	private Dictionary<int, CardSubResItemCtrl> _cardSubResItemCtrls = new Dictionary<int, CardSubResItemCtrl>();

	public static CardElitePanelCtrl GetPanel()
	{
		return LogicUtils.AddChild<CardElitePanelCtrl>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/CardElite/CardElitePanel", -1, string.Empty);
	}

	private void OnDisable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		if (resourceContainer != null)
		{
			resourceContainer.OnChanged -= ChangeRes;
		}
	}

	private void OnEnable()
	{
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		resourceContainer.OnChanged += ChangeRes;
	}

	private void ChangeRes(ResourceModel resModel)
	{
		if (_needResId.Contains(resModel.r_id))
		{
			RefreshRequiredLvAndRes();
		}
	}

	public void Show(CardBaseModel model)
	{
		_dialogLogName = "精锐化界面";
		EffectUtils.ShowBlurEffect(gameObject, Mask);
		_cardSubResItemCtrls.Clear();
		RefreshModel(model);
	}

	private void RefreshModel(CardBaseModel model)
	{
		_model = model;
		_eliteLevelMax = _model.GetMaxEliteLevel();
		RoleImage.DOFade(0f, 0f);
		RefreshUI(() =>
		{
			RoleImage.DOFade(1f, 0.2f).SetEase(Ease.InOutQuad).SetDelay(0.3f);
		});
	}

	public void ShowDoTween()
	{
		gameObject.SetActive(value: true);
	}

	public void HideDoTween()
	{
		gameObject.SetActive(value: false);
	}

	private void RefreshUI(CallBackVoid onLoadRoleImgFinished = null)
	{
		LoadRoleImgAndPlayAnim(onLoadRoleImgFinished);
		RefreshRequiredLvAndRes();
		RefreshEliteInfo(_model.Elite);
		ShowEliteAttributes(_model.Elite);
	}

	private void LoadRoleImgAndPlayAnim(CallBackVoid onLoadRoleImgFinished)
	{
		SkinInfo skinParam = null;
		if (_model.Elite >= _eliteLevelMax)
		{
			skinParam = _model.SkinInfo;
		}
		else
		{
			string text = LogicCache.DicCardEliteConfig.get_Item(_model.CardId).get_Item(_model.Elite + 1).get_Item("skin");
			if (int.Parse(text) != _model.SkinId)
			{
				SkinInfo skinInfo = SkinInfoCache.inst.Get(_model.CardId.ToString(), text);
				skinParam = skinInfo;
			}
			else
			{
				skinParam = _model.SkinInfo;
			}
		}
		WMResourcesHelper.LoadTextureToRawImage(RoleImage, RawImageLoader.Card + "/" + _model.CardId + "/" + skinParam.PaintingBasic + ".png", (Texture tex) =>
		{
			RoleImageInit(skinParam);
			onLoadRoleImgFinished?.Invoke();
		});
	}

	private void RoleImageInit(SkinInfo skinInfo)
	{
		RoleImage.SetNativeSize();
		Vector2 vector = new Vector2(skinInfo.PaintingPosQh.x, skinInfo.PaintingPosQh.y);
		RoleImage.GetComponent<RectTransform>().localPosition = vector;
		RoleImage.transform.localScale = skinInfo.PaintingScaleQh;
	}

	private void RefreshEliteInfo(int elite)
	{
		NowEliteLv.text = string.Format(HotBehaviour.LANG("1611"), _model.Elite);
		WMResourcesHelper.LoadSpriteToImage(NowIcon, "CardAttribute", StringConcatCache.GetBigEliteImgName(_model.Elite));
		int num = elite + 1;
		NextEliteLv.text = string.Format(HotBehaviour.LANG("1611"), num);
		WMResourcesHelper.LoadSpriteToImage(NextIcon, "CardAttribute", StringConcatCache.GetBigEliteImgName(num));
	}

	private void RefreshRequiredLvAndRes()
	{
		RequiredLvText.text = _model.EliteStaticInfo.LvMax.ToString();
		if (_model.Level < _model.EliteStaticInfo.LvMax)
		{
			LvProgressText.text = "<color=#dc4e07>" + _model.Level + "</color>/" + _model.EliteStaticInfo.LvMax;
		}
		else
		{
			LvProgressText.text = "<color=#a9dc21>" + _model.Level + "</color>/" + _model.EliteStaticInfo.LvMax;
		}
		List<IReadOnlyDictionary<string, string>> listByKey = LogicCache.GetListByKey(_model.CardId.ToString(), LogicCache.DicEliteUpConfig);
		string[] array = null;
		for (int i = 0; i < listByKey.Count; i++)
		{
			if (listByKey.get_Item(i).get_Item("elite") == (_model.Elite + 1).ToString())
			{
				array = listByKey.get_Item(i).get_Item("sub_res").Split(';');
			}
		}
		ResourceContainer resourceContainer = ClientCache.GetResourceContainer();
		_isEnough = true;
		_needResId.Clear();
		for (int j = 0; j < array.Length; j++)
		{
			string[] array2 = array[j].Split('-');
			if (array2[1] == "4001")
			{
				long num = long.Parse(array2[2]);
				NeedLmbTxt.text = "/" + array2[2];
				NeedLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, NeedLmbTxt.preferredWidth);
				long r_num = resourceContainer.GetResById(int.Parse(array2[1])).r_num;
				if (num > r_num)
				{
					SelfLmbTxt.text = "<color=#dc4e07>" + r_num + "</color>";
					SelfLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SelfLmbTxt.preferredWidth);
					_isEnough = false;
				}
				else
				{
					SelfLmbTxt.text = r_num.ToString();
					SelfLmbTxt.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, SelfLmbTxt.preferredWidth);
				}
				_needResId.Add(int.Parse(array2[1]));
			}
			else
			{
				int num2 = int.Parse(array2[1]);
				int count = int.Parse(array2[2]);
				ReuseCardSubResItemCtrl(num2, array[j]);
				_needResId.Add(num2);
				if (_isEnough)
				{
					_isEnough = resourceContainer.CheckResEnoughById(num2, count);
				}
			}
		}
	}

	private void ReuseCardSubResItemCtrl(int id, string resStr)
	{
		if (_cardSubResItemCtrls.ContainsKey(id))
		{
			_cardSubResItemCtrls.get_Item(id).Init(resStr);
			return;
		}
		CardSubResItemCtrl value = CardSubResItemCtrl.Show(ResContent, resStr);
		_cardSubResItemCtrls.Add(id, value);
	}

	private void ShowEliteAttributes(int elite)
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicCardEliteConfig.get_Item(_model.CardId).get_Item(elite + 1);
		string[] array = readOnlyDictionary.get_Item("extr_desc").Split('#');
		for (int i = 0; i < array.Length; i++)
		{
			AttributesUpDesc.get_Item(i).text = array[i];
			AttributesUpDesc.get_Item(i).transform.parent.gameObject.SetActive(value: true);
		}
		for (int j = array.Length; j < AttributesUpDesc.Count; j++)
		{
			AttributesUpDesc.get_Item(j).transform.parent.gameObject.SetActive(value: false);
		}
	}

	public void OnClickEliteUp()
	{
		if (_eliteLevelMax <= _model.Elite)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("408"));
		}
		else if (_model.Level < _model.EliteStaticInfo.LvMax)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key128"));
		}
		else if (!_isEnough)
		{
			AlertManager.ShowMini(WMClientLanguage.GetString("Key161"));
		}
		else
		{
			EliteUpRpc();
		}
	}

	private void EliteUpRpc()
	{
		if (_isEliting)
		{
			return;
		}
		_isEliting = true;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("cardId", (object)_model.CardId);
		RpcClient.inst.RpcWait("main.logic_card.on_cardEliteUp", dictionary, (object rst) =>
		{
			LevelUpTips.ShowMini(HotBehaviour.LANG("130"));
			if (_model.Elite == 1)
			{
				GameAudioManger.Inst.PlayVoice(_model.CardId, "16", null, _model.SkinId);
			}
			else if (_model.Elite == 2)
			{
				GameAudioManger.Inst.PlayVoice(_model.CardId, "17", null, _model.SkinId);
			}
			else if (_model.Elite == 3)
			{
				GameAudioManger.Inst.PlayVoice(_model.CardId, "18", null, _model.SkinId);
			}
			CardEliteCompletePanelCtrl panel = CardEliteCompletePanelCtrl.GetPanel();
			panel.Show(_model);
			HideDialog();
		}, (string ex) =>
		{
			Debug.LogError(ex.ToString());
			AlertManager.ShowMini(ex.ToString());
		});
	}
}
