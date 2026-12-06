using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SixChooseOneCardPanelCtrl : ActivityBaseCtrl
{
	public Transform CardParent;

	public Text NameText;

	public Text DescriptionText;

	public ToggleGroup TypeGroup;

	public Image Card;

	public Image CardSoldierImg;

	public Text CodeNameText;

	public Text ArmyTypesText;

	public Text DescText;

	public Text TimeText;

	public SixChooseOneCardItemCtrl[] CardItemCtrls;

	private int _cardID = -1;

	private ActivitySceneCtrl _activitySceneCtrl;

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activitySceneCtrl = activitySceneCtrl;
		_activityId = activityId;
		string text = LogicCache.DicActivityOpenTimeConfig.get_Item(activityId).get_Item("six_choose_one_card");
		string[] array = text.Split(';');
		for (int i = 0; i < CardItemCtrls.Length; i++)
		{
			CardItemCtrls[i].Init(int.Parse(array[i]), activityId, TypeGroup, ChooseId);
		}
		CardItemCtrls[0].GetComponent<Toggle>().isOn = true;
		if (activityId == 28)
		{
			string[] array2 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("open_time").Split('-', ' ', ':');
			string[] array3 = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId).get_Item("close_time").Split('-', ' ', ':');
			TimeText.text = HotBehaviour.LANG("1609") + string.Format(HotBehaviour.LANG("2012"), array2[1], array2[2]) + " ~ " + string.Format(HotBehaviour.LANG("2065"), array3[1], array3[2], array3[3]);
			TimeText.gameObject.SetActive(value: true);
		}
	}

	private void ChooseId(int cardID)
	{
		_cardID = cardID;
		CardBaseModel cardByCardId = CardManager.Inst.GetCardByCardId(cardID, 0, 1, initNew: true);
		WMResourcesHelper.LoadSpriteToImage(CardSoldierImg, "SoldierType", "soldier_type_" + (int)cardByCardId.ArmySoldier);
		CardSoldierImg.SetNativeSize();
		CodeNameText.text = cardByCardId.EliteStaticInfo.NumberBasic;
		DescText.text = LogicCache.GetDicByKey((int)cardByCardId.ArmySoldier + "_" + (int)cardByCardId.ArmySpecify, LogicCache.DicArmyTypeConfig).get_Item("desc");
		ArmyTypesText.text = LogicCache.GetDicByKey((int)cardByCardId.ArmySoldier + "_" + (int)cardByCardId.ArmySpecify, LogicCache.DicArmyTypeConfig).get_Item("name");
	}

	private void OnClickPreview()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardID);
	}

	public void OnClickConfirmBtn()
	{
		if (_cardID == -1)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1644"));
			return;
		}
		if (!ActivitySceneCtrl.CheckActivityIsOpen(_activityId))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1685"));
			return;
		}
		AlertManager.ShowModal(HotBehaviour.LANG("2198"), () =>
		{
			Dictionary<string, object> data = new Dictionary<string, object>
			{
				["activityId"] = _activityId,
				["cardId"] = _cardID
			};
			RpcClient.inst.RpcWait("main.logic_activity.on_six_choose_one_card", data, (object rst) =>
			{
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				ResFinalData data2 = new ResFinalData
				{
					ResList = (dictionary.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data2, (bool close) =>
				{
					_activitySceneCtrl.CompleteActivityDelete(_activityId);
				}, isDrawCard: false);
			}, (string ex) =>
			{
				AlertManager.ShowMini(ex.ToString());
			});
		}, null, string.Empty, string.Empty);
	}
}
