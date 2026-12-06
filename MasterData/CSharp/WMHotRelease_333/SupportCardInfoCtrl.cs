using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SupportCardInfoCtrl : HotBehaviour
{
	public Text Uid;

	public Text Nickname;

	public Text PlayerLv;

	public RawImage PlayerFace;

	public Text LastLoginTime;

	public Transform CardFaceAnchor;

	public Text CardName;

	public Text ActiveSkillLvText;

	public Text Active2SkillLvText;

	public Text CommandSkillLv;

	public RawImage ActiveSkillIcon;

	public RawImage Active2SkillIcon;

	public RawImage CommandSkillIcon;

	public GameObject ActiveSkillLock;

	public GameObject Active2SkillLock;

	public GameObject CommandSkillLock;

	public GameObject ApplyBtn;

	public GameObject AlreadyFriendTips;

	private SupportCardData _supportCardData;

	private SupportCardItemCtrl _cardFaceItem;

	private CallBackVoid _onClickBack;

	public void InitData(SupportCardData supportCardData, CallBackVoid onClickBack)
	{
		_supportCardData = supportCardData;
		_onClickBack = onClickBack;
		RefreshPlayerInfoUI();
		RefreshCardInfoUI();
	}

	private void RefreshPlayerInfoUI()
	{
		Uid.text = "UID:" + _supportCardData.Uid;
		Nickname.text = _supportCardData.NickName;
		PlayerLv.text = HotBehaviour.LANG("1304") + "：" + _supportCardData.PlayerLevel;
		bool flag = _supportCardData.PlayerOfflineTime == 0;
		LastLoginTime.text = HotHelper.TimeMan(WMUtilTime.GetTimeZone(), (!flag) ? _supportCardData.PlayerOfflineTime : RpcClient.inst.ServerTime, HotBehaviour.LANG("1271"));
		WMResourcesHelper.LoadTextureToRawImage(PlayerFace, HomePageCtrl.GetHeadImgPath(_supportCardData.PlayerHeadId, _supportCardData.PlayerHeadSkinId, _supportCardData.Sex), (Texture tex) =>
		{
			PlayerFace.SetNativeSize();
		});
		AlreadyFriendTips.SetActive(_supportCardData.IsFriend);
		ApplyBtn.SetActive(!_supportCardData.IsFriend);
	}

	private void RefreshCardInfoUI()
	{
		CardBaseModel cardModel = _supportCardData.CardModel;
		if (_cardFaceItem == null)
		{
			_cardFaceItem = SupportCardItemCtrl.GetItem(CardFaceAnchor);
		}
		_cardFaceItem.Show(cardModel.CardId, cardModel.SkinId, cardModel.Level, cardModel.Elite, cardModel.Stars, cardModel.ArmySoldier);
		CardName.text = cardModel.EliteStaticInfo.NumberBasic;
		RefreshSkillInfo(cardModel);
	}

	private void RefreshSkillInfo(CardBaseModel cardModel)
	{
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> dicCardSkillLevelName = LogicCache.DicCardSkillLevelName;
		if (cardModel.ActiveSkillList.Count > 0 && cardModel.ActiveSkillList.get_Item(0) != -1)
		{
			SkillInfo skillInfo = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, cardModel.ActiveSkillList.get_Item(0), cardModel.SkillActiveLvDic.get_Item(cardModel.ActiveSkillList.get_Item(0).ToString()));
			ActiveSkillLock.SetActive(value: false);
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicActiveSkill = LogicCache.DicActiveSkill;
			string key = cardModel.ActiveSkillList.get_Item(0).ToString();
			ActiveSkillLvText.text = dicCardSkillLevelName.get_Item(cardModel.SkillActiveLvDic.get_Item(key)).get_Item("new_name");
			WMResourcesHelper.LoadTextureToRawImage(ActiveSkillIcon, "Textures/SkillIcons/" + dicActiveSkill.get_Item(cardModel.ActiveSkillList.get_Item(0) + "_" + cardModel.SkillActiveLvDic.get_Item(key)).get_Item("icon"), (Texture tex) =>
			{
				ActiveSkillIcon.SetNativeSize();
			});
		}
		else
		{
			ActiveSkillLock.SetActive(value: true);
			ActiveSkillLvText.text = "——";
			Debug.LogError(cardModel.CardId + "没有配置主动技能一");
		}
		if (cardModel.ActiveSkillList.Count > 1 && cardModel.ActiveSkillList.get_Item(0) != -1)
		{
			SkillInfo skillInfo2 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Active, cardModel.ActiveSkillList.get_Item(1), cardModel.SkillActiveLvDic.get_Item(cardModel.ActiveSkillList.get_Item(1).ToString()));
			Active2SkillLock.SetActive(value: false);
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicActiveSkill2 = LogicCache.DicActiveSkill;
			string key2 = cardModel.ActiveSkillList.get_Item(1).ToString();
			Active2SkillLvText.text = dicCardSkillLevelName.get_Item(cardModel.SkillActiveLvDic.get_Item(key2)).get_Item("new_name");
			WMResourcesHelper.LoadTextureToRawImage(Active2SkillIcon, "Textures/SkillIcons/" + dicActiveSkill2.get_Item(cardModel.ActiveSkillList.get_Item(1) + "_" + cardModel.SkillActiveLvDic.get_Item(key2)).get_Item("icon"), (Texture tex) =>
			{
				Active2SkillIcon.SetNativeSize();
			});
		}
		else
		{
			Active2SkillIcon.gameObject.SetActive(value: false);
			Active2SkillLvText.text = "——";
			Active2SkillLock.SetActive(value: true);
		}
		if (cardModel.CommandSkillId != -1)
		{
			SkillInfo skillInfo3 = SkillInfoManager.inst.GetSkillInfo(SkillMode.Command, cardModel.CommandSkillId, cardModel.SkillCommandLv);
			CommandSkillLv.text = "LV.MAX";
			CommandSkillLock.SetActive(value: false);
			IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>> dicCommandSkill = LogicCache.DicCommandSkill;
			WMResourcesHelper.LoadTextureToRawImage(CommandSkillIcon, "Textures/SkillIcons/" + dicCommandSkill.get_Item(cardModel.CommandSkillId + "_" + cardModel.SkillCommandLv).get_Item("icon"), (Texture tex) =>
			{
				CommandSkillIcon.SetNativeSize();
			});
		}
		else
		{
			CommandSkillLv.text = "——";
			CommandSkillLock.SetActive(value: true);
			Debug.LogError(cardModel.CardId + "没有配置指令技能");
		}
	}

	private void OnClickCheck()
	{
		PersonalInfoSceneCtrl.Show(isShowOther: true, _supportCardData.Uid, _supportCardData.AreaId, () =>
		{
			if (!(WMSceneManager.inst.CurSceneData.cmd == Scenes.MainScene))
			{
				GameAudioManger.Inst.StopVoice(isCallBack: false);
				WMSceneManager.inst.Forward(Scenes.MainScene);
			}
		}, autoOpenSetSpCard: false, null, showReportBtn: true);
	}

	private void OnClickApply()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("friendAeraId", (object)_supportCardData.AreaId);
		dictionary.set_Item("friendUid", (object)_supportCardData.Uid);
		RpcClient.inst.RpcWait("main.logic_player_friends.on_send_friend_apply", dictionary, (object rst) =>
		{
			AlertManager.ShowMini(string.Format(HotBehaviour.LANG("1342"), _supportCardData.NickName, _supportCardData.Uid));
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
		});
	}

	private void OnClickAttribute()
	{
		_onClickBack();
	}
}
