using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EastStarGetResPanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleImage;

	public RawImage LogoImage;

	public Text DescriptionText;

	public Text TimeText;

	public Image ArmyTypeLogo;

	public Text ArmyTypeName;

	public Text CardName;

	public Transform TagGroup;

	public Transform AwardHidePos;

	public Image GetResButton;

	private Coroutine _coroutine;

	private ActivitySceneCtrl _activitySceneCtrl;

	private int _cardId = 1141;

	private void Awake()
	{
		WMClientLanguage.SetLanguageTexture(TitleImage, "Textures/Activity/ui-hd-dfqmx-bt.png");
		WMClientLanguage.SetLanguageSprite(GetResButton, "ActivityScene", "ui-hd-dfqmx-an3");
	}

	private void OnEnable()
	{
		if (_coroutine != null)
		{
			StopCoroutine(_coroutine);
			_coroutine = StartCoroutine(ChangeCd(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), _coroutine, TimeText));
		}
	}

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		_activitySceneCtrl = activitySceneCtrl;
		CardBaseModel cardBaseModel = new CardBaseModel().InitStaticModel(1141, 3, 1);
		CardName.text = LogicCache.DicCardConfig.get_Item(_cardId).get_Item("number_normal");
		WMResourcesHelper.LoadSpriteToImage(ArmyTypeLogo, "SoldierType", "trial_card_type_" + (int)cardBaseModel.ArmySoldier);
		ArmyTypeLogo.SetNativeSize();
		ArmyTypeName.text = LogicCache.GetDicByKey((int)cardBaseModel.ArmySoldier + "_" + (int)cardBaseModel.ArmySpecify, LogicCache.DicArmyTypeConfig).get_Item("name");
		_coroutine = StartCoroutine(ChangeCd(LocalPlayer.inst.model.activation_close_activity_ids.get_Item(_activityId), _coroutine, TimeText));
		LoadCardTag();
	}

	public void OnClick()
	{
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			return;
		}
		string res = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("disposable_sign_award");
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("res", (object)res);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_one_day_sign_in_get_awards", dictionary, (object rst) =>
		{
			CommonResSceneCtrl.inst.ShowItems(res, (bool close) =>
			{
				_activitySceneCtrl.CompleteActivityDelete(_activityId);
			}, isDrawCard: false);
		}, (string ex) =>
		{
			AlertManager.ShowMini(ex.ToString());
		});
	}

	private void LoadCardTag()
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardConfig = LogicCache.DicCardConfig;
		string text = dicCardConfig.get_Item(_cardId).get_Item("tag_arr");
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			string text2 = dicCardConfig.get_Item(_cardId).get_Item("tag_color");
			if (string.IsNullOrEmpty(text2))
			{
				text2 = "#141414";
			}
			for (int i = 0; i < array.Length; i++)
			{
				Transform tagGroup = TagGroup;
				DrawCardTagCtrl item = DrawCardTagCtrl.GetItem(tagGroup);
				item.Show(text2, HotBehaviour.LANG(array[i]));
			}
		}
	}

	public void OnClickPreview()
	{
		if (_cardId != 0)
		{
			DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
			dialog.Show(_cardId);
		}
	}
}
