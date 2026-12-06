using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UI_PlayerInfo : UIBase
{
	[Header("界面类型控制：自己or他人")]
	public UIController uictrl_type;

	[Header("展示他人信息时状态控制")]
	public UIController uictrl_other;

	[Header("基础信息")]
	public UILabel uiLabel_name;

	public UILabel uiLabel_id;

	public UILabel uiLabel_level;

	public UILabel uiLabel_exp;

	public UI2DSprite uiSprite_exp;

	[Header("头像/头像框")]
	public UI2DSprite uiSprite_portrait;

	public UI2DSprite uiSprite_box;

	public UITexture texture_buddy;

	public UITexture texture_buddyBg;

	public UI2DSprite sprite_trim;

	public UI2DSprite sprite_portraitBg;

	public UI2DSprite sprite_signBg;

	public Transform trans_changeProtrait;

	[Header("签名")]
	public UILabel uiLabel_sign;

	[Header("角色展示")]
	public UIComponent_buddy[] _showBuddyList = new UIComponent_buddy[3];

	public UILabel[] _showBuddyPowerList = new UILabel[3];

	public Transform[] tran_showBuddyEmpty = new Transform[3];

	[Header("爬塔数据")]
	public UILabel label_towerMajor;

	public UILabel label_towerFire;

	public UILabel lable_towerIce;

	public UILabel label_towerLight;

	public UILabel label_towerWind;

	[Header("成就信息")]
	public UILabel label_achieveCopper;

	public UILabel label_achieveSilver;

	public UILabel label_achieveGold;

	[Header("红点")]
	public Transform trans_redPoint;

	public GameObject obj_exit;

	private Ctrl_PlayerInfo _ctrl;

	private Ctrl_FriendDetail _ctrl_friendDetail;

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	public override void Init()
	{
		base.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshBaseInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshSign>(CallBack_RefreshSign);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshName>(CallBack_RefreshName);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshPortrait>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_ShowBuddy>(CallBack_RefreshShowBuddy);
		Singleton<SignalManager>.Get().Subscribe<RedUpdate_PlayerInfo_ChangePortrait>(CallBack_RefreshPortraitRed);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_Friend_AddFriendSuccess>(CallBack_RefreshFriend);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_PlayerInfo_RefreshCharacterBg>(CallBack_RefreshBuddyBg);
		_ctrl = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_PlayerInfo>();
	}

	public override void ParseOptions(string[] options)
	{
		_ctrl_friendDetail = null;
		if (options != null && options.Length != 0 && !string.IsNullOrEmpty(options[0]))
		{
			_ctrl_friendDetail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_FriendDetail>();
			RefreshOtherPlayerData();
		}
	}

	public override void RequestData()
	{
		base.RequestData();
		if (_ctrl_friendDetail == null)
		{
			_ctrl.RP_RequestData();
		}
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshBaseInfo>(CallBack_RefreshInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshSign>(CallBack_RefreshSign);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshName>(CallBack_RefreshName);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshPortrait>(CallBack_RefreshPortrait);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_ShowBuddy>(CallBack_RefreshShowBuddy);
		Singleton<SignalManager>.Get().Unsubscribe<RedUpdate_PlayerInfo_ChangePortrait>(CallBack_RefreshPortraitRed);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_Friend_AddFriendSuccess>(CallBack_RefreshFriend);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_PlayerInfo_RefreshCharacterBg>(CallBack_RefreshBuddyBg);
	}

	private void RefreshOtherPlayerData()
	{
		ProtoData_Friend__brief brief = _ctrl_friendDetail.Brief;
		uictrl_type.Switch(1);
		uiLabel_name.text = brief.user_name;
		uiLabel_id.text = brief.user_code;
		uiLabel_level.text = brief.lvl.ToString();
		int user_exp = brief.user_exp;
		float num = 1f;
		GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(brief.lvl);
		if (data != null)
		{
			num = data.needExp;
		}
		uiLabel_exp.text = user_exp + "/" + num;
		uiSprite_exp.fillAmount = (float)user_exp / num;
		GameData_Portrait data2 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(brief.portrait_0);
		GameData_Portrait data3 = Singleton<DataHub>.Get().GetData<GameData_Portrait>(brief.portrait_1);
		CallBack_RefreshPortrait(data2, data3);
		RefreshFriend();
		CallBack_RefreshTowerInfo();
		RefreshAchieve();
		CallBack_RefreshSign(brief.phrase);
		CallBack_RefreshBuddyBg(brief.player_cover);
	}

	private void RefreshFriend()
	{
		ProtoData_Friend__brief brief = _ctrl_friendDetail.Brief;
		if (brief != null)
		{
			bool flag = Singleton<FriendManager>.Get().IsFriend(brief.user_code);
			int num = uictrl_other.selectedIndex;
			if (flag && num < 2)
			{
				num += 2;
			}
			if (!flag && num >= 2)
			{
				num -= 2;
			}
			uictrl_other.Switch(num);
		}
	}

	private void CallBack_RefreshFriend()
	{
		_ctrl_friendDetail.SearchAndSetBrief(_ctrl_friendDetail.Brief.user_code, RefreshOtherPlayerData);
	}

	public void CB_AddNewFriend()
	{
		_ctrl_friendDetail.RP_AddFriend();
	}

	public void CB_DeleteFriend()
	{
		_ctrl_friendDetail.RP_RemoveFriend(closeMe);
	}

	public void CB_BlockPlayer()
	{
		_ctrl_friendDetail.RP_SetBlackList();
	}

	public void CB_Report()
	{
		Debug.LogError("已点击举报");
	}

	public void CB_ChangeBtnExpand()
	{
		int selectedIndex = uictrl_other.selectedIndex;
		selectedIndex = ((selectedIndex % 2 == 0) ? (selectedIndex + 1) : (selectedIndex - 1));
		uictrl_other.Switch(selectedIndex);
	}

	public void CB_EditName()
	{
		_ctrl.RP_GotoRename();
	}

	public void CB_exit()
	{
		CommonUI.ShowCommonTips(Localization.Get("Code_System_Tips__Content18"), Localization.Get("Code_System_Tips__Title"), () =>
		{
			TitleMainMgr.SdkRelogin = true;
			if (MonoSingleton<VGMain>.Valid())
			{
				MonoSingleton<VGMain>.Get().Restart();
			}
		}, () =>
		{
		});
	}

	public void CB_CopyID()
	{
		GUIUtility.systemCopyBuffer = uiLabel_id.text;
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			"UI_Copy_Success",
			string.Empty
		});
	}

	public void CB_SetPortrait()
	{
		if (!(_ctrl_friendDetail != null))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_PortraitChange });
		}
	}

	public void CB_SetSign()
	{
		if (!(_ctrl_friendDetail != null))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_EditSign });
		}
	}

	public void CB_SwitchChacterBg()
	{
		_ctrl.RP_SwitchChacterBg();
	}

	private void CallBack_RefreshTowerInfo()
	{
		GLMisc.SetText(label_towerMajor, GLMisc.StringText("TowerTrainType1") + GetTowerDes(TowerTrainType.Major));
		GLMisc.SetText(label_towerFire, GetTowerDes(TowerTrainType.Fire));
		GLMisc.SetText(lable_towerIce, GetTowerDes(TowerTrainType.Ice));
		GLMisc.SetText(label_towerLight, GetTowerDes(TowerTrainType.Light));
		GLMisc.SetText(label_towerWind, GetTowerDes(TowerTrainType.Wind));
	}

	private string GetTowerDes(TowerTrainType type)
	{
		return GLMisc.StringText("UI_PlayerInfo_TowerDes", ((_ctrl_friendDetail != null) ? GetTowerNum(type) : DataMisc.GetTowerProgress(type)).ToString());
	}

	private int GetTowerNum(TowerTrainType type)
	{
		if (_ctrl_friendDetail == null || _ctrl_friendDetail.Brief == null || _ctrl_friendDetail.Brief.tower == null)
		{
			return 0;
		}
		ProtoData_Friend__tower[] tower = _ctrl_friendDetail.Brief.tower;
		foreach (ProtoData_Friend__tower protoData_Friend__tower in tower)
		{
			if (protoData_Friend__tower.id == (int)type)
			{
				return protoData_Friend__tower.floor;
			}
		}
		return 0;
	}

	private void CallBack_RefreshName(string name)
	{
		uiLabel_name.text = name;
	}

	private void CallBack_RefreshInfo(Player player)
	{
		if (player != null)
		{
			uictrl_type.Switch(0);
			CallBack_RefreshPortraitRed();
			CallBack_RefreshTowerInfo();
			RefreshAchieve();
			uiLabel_name.text = player.Name;
			uiLabel_id.text = player.Code;
			uiLabel_level.text = player.Level.ToString();
			int exp = player.Exp;
			float num = 1f;
			GameData_GamePlayer data = Singleton<DataHub>.Get().GetData<GameData_GamePlayer>(player.Level);
			if (data != null)
			{
				num = data.needExp;
			}
			uiLabel_exp.text = exp + "/" + num;
			uiSprite_exp.fillAmount = (float)exp / num;
		}
	}

	private void CallBack_RefreshSign(string sign)
	{
		string text = "\u3000\u3000\u3000\u3000";
		if (string.IsNullOrEmpty(sign))
		{
			GLMisc.SetText(uiLabel_sign, text + Localization.Get("UI_PlayerInfo_DefaultSign"), CommonColor.C_929292);
		}
		else
		{
			GLMisc.SetText(uiLabel_sign, text + sign, Color.black);
		}
	}

	private void CallBack_RefreshPortrait(GameData_Portrait portraitData, GameData_Portrait boxData)
	{
		if (portraitData != null)
		{
			uiSprite_portrait.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(portraitData.res);
		}
		else
		{
			uiSprite_portrait.sprite2D = null;
		}
		if (boxData != null)
		{
			uiSprite_box.sprite2D = MonoSingleton<UIAtlasMgr>.Get().PortraitPlayer.GetSprite(boxData.res);
		}
		else
		{
			uiSprite_box.sprite2D = null;
		}
	}

	private void CallBack_RefreshBuddyBg(int buddyId)
	{
		if (buddyId == 0)
		{
			buddyId = 1;
		}
		GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyId);
		if (data != null)
		{
			int type = GLMisc.ParseStringToInt(data.element_type);
			GLMisc.SetUITexture(texture_buddy, GLMisc.LoadUITexture(data.icon, "PlayerInfo/Character"));
			GLMisc.SetUITexture(texture_buddyBg, GLMisc.LoadUITexture("bg" + type, "PlayerInfo"));
			GLMisc.SetUI2DSprite(sprite_portraitBg, MonoSingleton<UIAtlasMgr>.Get().PlayerInfo.GetSprite("portraitBg" + type));
			GLMisc.SetUI2DSprite(sprite_signBg, MonoSingleton<UIAtlasMgr>.Get().PlayerInfo.GetSprite("signBg" + type));
			Color elementColor = CommonColor.GetElementColor(type);
			GLMisc.SetColor(sprite_trim, elementColor);
		}
	}

	private void RefreshAchieve()
	{
		if (_ctrl_friendDetail != null && _ctrl_friendDetail.Brief != null)
		{
			GLMisc.SetText(label_achieveCopper, _ctrl_friendDetail.Brief.achieve_num_s.ToString());
			GLMisc.SetText(label_achieveSilver, _ctrl_friendDetail.Brief.achieve_num_ss.ToString());
			GLMisc.SetText(label_achieveGold, _ctrl_friendDetail.Brief.achieve_num_sss.ToString());
		}
		else
		{
			GLMisc.SetText(label_achieveCopper, Singleton<AchieveManager>.Get().GetAchievementCompleteCount(AchieveQuality.Copper).ToString());
			GLMisc.SetText(label_achieveSilver, Singleton<AchieveManager>.Get().GetAchievementCompleteCount(AchieveQuality.Sliver).ToString());
			GLMisc.SetText(label_achieveGold, Singleton<AchieveManager>.Get().GetAchievementCompleteCount(AchieveQuality.Gold).ToString());
		}
	}

	private void CallBack_RefreshShowBuddy(Buddy[] buddys)
	{
	}

	private void RefreshBuddyItem(Buddy buddy, int index)
	{
	}

	private void CallBack_RefreshPortraitRed()
	{
		bool active = Singleton<RedManager>.Get().CheckShowGetNewPortraitRed();
		GLMisc.SetRedPoint(trans_redPoint, active, 27, 27);
	}

	public override void HideUIContent()
	{
		base.HideUIContent();
		Singleton<SignalManager>.Get().Find<RedUpdate_UI_Main_PlayerInfo>()?.Invoke();
	}
}
