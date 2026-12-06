using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

public class UI_RogueChooseRoom : UIBase
{
	private class RougeTeamMate
	{
		public int buddyId;

		public int hp;

		public int hpMax;
	}

	public UITexture texture_bg;

	public UITexture texture_lineWhite;

	[Header("关卡信息")]
	public UILabel label_totalFloor;

	public GameObject uiObj_btnQuit;

	public UIGrid uiGrid_func;

	[Header("当前房间选择")]
	public Transform trans_currRoom;

	public Transform[] trans_lines = new Transform[3];

	public UIComponent_RogueRoom[] uICompRoguerooms = new UIComponent_RogueRoom[3];

	public UIGrid grid_rooms;

	public UILabel label_currFloor;

	public UI2DSprite sprite_wear;

	[Header("预览房间")]
	public Transform trans_nextRoom;

	public UITexture[] textures_preRoom = new UITexture[3];

	public UIGrid grid_preRoom;

	[Header("右上角信息")]
	public UIInst_TRStamia uIInst_TRStamia;

	[Header("队伍信息")]
	public UIGrid grid_team;

	public UIComponent_RogueBuddy[] uicompBuddys = new UIComponent_RogueBuddy[4];

	private Ctrl_Rogue _ctrl_rogue;

	private ProtoData_Rogue_challengeStart__base _baseData;

	private int _chooseRoomIndex = -1;

	private bool isPlayAnim;

	public override void Init()
	{
		base.Init();
		uIInst_TRStamia.Init();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueChooseRoom_RefreshAreaInfo>(CallBack_RefreshAreaInfo);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RogueChooseRoom_RefreshTeamInfo>(RefreshTeamBuddy);
		_ctrl_rogue = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Rogue>();
	}

	public override void Term()
	{
		base.Term();
		uIInst_TRStamia.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueChooseRoom_RefreshAreaInfo>(CallBack_RefreshAreaInfo);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RogueChooseRoom_RefreshTeamInfo>(RefreshTeamBuddy);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		RefreshOverlay_Title();
	}

	public void CallBack_RefreshAreaInfo(ProtoData_Rogue_challengeStart__base baseData, bool showAnim)
	{
		if (baseData == null)
		{
			return;
		}
		if (showAnim)
		{
			ProtoData_Rogue_challengeStart__base lastChallengeBase = Singleton<RogueManager>.Get().GetLastChallengeBase();
			if (lastChallengeBase != null)
			{
				_baseData = lastChallengeBase;
				RefreshPanel();
				PlayChooseRoomAnim();
				return;
			}
		}
		_baseData = baseData;
		RefreshPanel();
	}

	private void RefreshPanel()
	{
		RefreshOverlay_Title();
		RefreshWear();
		int num = DataMisc.GetRogueTemplates(_baseData.templateType).Count - 1;
		int floor = _baseData.floor;
		GLMisc.SetText(label_totalFloor, GLMisc.StringText("UI_RogueText9", num.ToString()));
		GLMisc.SetText(label_currFloor, floor.ToString());
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("Area" + _baseData.area, "Rogue"));
		if (num == floor)
		{
			GLMisc.SetActive(trans_nextRoom, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(trans_nextRoom, in_enable: true);
			RefreshPreviewRoom(_baseData.previewOptionType);
		}
		CheckRogueState(_baseData);
		RefreshTeamBuddy(_baseData);
		GameData_Rogue gameData_Rogue = Singleton<RogueManager>.Get().GetGameData_Rogue();
		if (gameData_Rogue != null && gameData_Rogue.Special == 1)
		{
			GLMisc.SetActive(uiObj_btnQuit, in_enable: false);
		}
		else
		{
			GLMisc.SetActive(uiObj_btnQuit, in_enable: true);
		}
		uiGrid_func.Reposition();
	}

	private void CheckRogueState(ProtoData_Rogue_challengeStart__base baseData)
	{
		switch ((EnumRogueState)baseData.state)
		{
		case EnumRogueState.WaitChooseRogueTreasure:
			RefreshRoomTreasure();
			return;
		default:
			if (_baseData.floor != 0)
			{
				RefreshRoom(new int[1] { baseData.lastRoomEventId }, new int[1] { baseData.lastRoomEventId }, new int[1] { baseData.lastRoomType });
				return;
			}
			break;
		case EnumRogueState.WaitChooseRoom:
			break;
		}
		RefreshRoom(baseData.option, baseData.optionEventID, baseData.optionType);
	}

	private void RefreshRoomTreasure()
	{
		for (int i = 0; i < uICompRoguerooms.Length; i++)
		{
			if (i == 0)
			{
				GLMisc.SetActive(uICompRoguerooms[i], in_enable: true);
				uICompRoguerooms[i].RefreshTreasure(() =>
				{
					if (!isPlayAnim)
					{
						_ctrl_rogue.RP_ChooseRoom(0, null);
					}
				});
			}
			else
			{
				GLMisc.SetActive(uICompRoguerooms[i], in_enable: false);
			}
		}
		grid_rooms.Reposition();
	}

	private void RefreshRoom(int[] eventIds, int[] optionIds, int[] eventsType)
	{
		_chooseRoomIndex = -1;
		if (eventIds == null || eventsType == null || optionIds == null)
		{
			return;
		}
		for (int i = 0; i < uICompRoguerooms.Length; i++)
		{
			if (i < eventIds.Length && i < eventsType.Length)
			{
				GLMisc.SetActive(uICompRoguerooms[i], in_enable: true);
				int index = i;
				int eventId = eventIds[i];
				int optionEventId = optionIds[i];
				int eventsType2 = eventsType[i];
				uICompRoguerooms[i].RefreshData(eventId, optionEventId, eventsType2, _ctrl_rogue.GetRougeGameData(), () =>
				{
					if (!isPlayAnim && _chooseRoomIndex == -1)
					{
						_chooseRoomIndex = index;
						GLMisc.PlayAnimation(uICompRoguerooms[index].transform, "UIComponent_RogueEvent1_Selected", 1f, () =>
						{
							_ctrl_rogue.RP_ChooseRoom(index, null);
						});
					}
				});
			}
			else
			{
				GLMisc.SetActive(uICompRoguerooms[i], in_enable: false);
			}
		}
		grid_rooms.Reposition();
		for (int num = 0; num < trans_lines.Length; num++)
		{
			GLMisc.SetActive(trans_lines[num], eventIds.Length - 1 == num);
		}
	}

	private void RefreshPreviewRoom(int[] eventsTypes)
	{
		if (eventsTypes == null)
		{
			return;
		}
		for (int i = 0; i < textures_preRoom.Length; i++)
		{
			if (i < eventsTypes.Length)
			{
				GLMisc.SetActive(textures_preRoom[i], in_enable: true);
				GameData_RogueEventEnum data = Singleton<DataHub>.Get().GetData<GameData_RogueEventEnum>(eventsTypes[i]);
				if (data != null)
				{
					GLMisc.SetUITexture(textures_preRoom[i], GLMisc.LoadUITexture(data.Icon, "Rogue"));
				}
			}
			else
			{
				GLMisc.SetActive(textures_preRoom[i], in_enable: false);
			}
		}
		grid_preRoom.Reposition();
	}

	private void RefreshTeamBuddy(ProtoData_Rogue_challengeStart__base baseData)
	{
		GLMisc.HideAllChild(grid_team.transform);
		if (baseData.team == null || baseData.hpList == null || baseData.hpMaxList == null)
		{
			return;
		}
		List<RougeTeamMate> rogueTeamMates = GetRogueTeamMates(baseData.team, baseData.hpList, baseData.hpMaxList);
		for (int i = 0; i < 3; i++)
		{
			if (i >= rogueTeamMates.Count)
			{
				continue;
			}
			int buddyId = rogueTeamMates.get_Item(i).buddyId;
			GameData_Character data = Singleton<DataHub>.Get().GetData<GameData_Character>(buddyId);
			if (data != null)
			{
				GLMisc.SetActive(uicompBuddys[i], in_enable: true);
				uicompBuddys[i].RefreshData(data, rogueTeamMates.get_Item(i).hp, rogueTeamMates.get_Item(i).hpMax);
				if (rogueTeamMates.get_Item(i).hp == 0)
				{
					uicompBuddys[i].transform.name = "Dead";
				}
				else
				{
					uicompBuddys[i].transform.name = "Buddy" + i;
				}
			}
		}
		GameData_Rogue rogueData = DataMisc.GetRogueData(baseData.area, baseData.difficulty);
		if (rogueData != null)
		{
			int roleCharacterId = rogueData.RoleCharacterId;
			GameData_Character data2 = Singleton<DataHub>.Get().GetData<GameData_Character>(roleCharacterId);
			if (data2 != null)
			{
				GLMisc.SetActive(uicompBuddys[3], in_enable: true);
				uicompBuddys[3].RefreshData(data2, 100, 100);
			}
			grid_team.Reposition();
		}
	}

	private void RefreshWear()
	{
		if (Singleton<PlayerManager>.Get().Master.Sex == 1)
		{
			GLMisc.SetUI2DSprite(sprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite("SEX1"));
		}
		else
		{
			GLMisc.SetUI2DSprite(sprite_wear, MonoSingleton<UIAtlasMgr>.Get().Wear.GetSprite("SEX0"));
		}
	}

	private List<RougeTeamMate> GetRogueTeamMates(int[] team, int[] hp, int[] hpMax)
	{
		List<RougeTeamMate> list = new List<RougeTeamMate>();
		for (int i = 0; i < team.Length; i++)
		{
			list.Add(new RougeTeamMate
			{
				buddyId = team[i],
				hp = TryGetHpValue(hp, i),
				hpMax = TryGetHpValue(hpMax, i)
			});
		}
		list.Sort((RougeTeamMate x, RougeTeamMate y) => y.hp - x.hp);
		return list;
	}

	private int TryGetHpValue(int[] list, int index)
	{
		if (index < list.Length)
		{
			return list[index];
		}
		return 0;
	}

	private void RefreshOverlay_Title()
	{
		if (_baseData != null)
		{
			GameData_Rogue rogueData = DataMisc.GetRogueData(_baseData.area, _baseData.difficulty);
			string key = string.Concat(str2: GLMisc.StringText("UI_RogueText2", ((_baseData.difficulty == 0) ? 1 : _baseData.difficulty).ToString()), str0: rogueData.Name, str1: "|");
			Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke(key, PrefabName);
		}
	}

	public void PlayChooseRoomAnim()
	{
		PlayAnim("UI_RogueChooseRoom_Disappear", 1);
	}

	public void CallBack_Herald_Disappear()
	{
		isPlayAnim = true;
		PlayAnim("UI_RogueChooseRoom_Herald_Disappear", 2);
		DelayInvokeOnce(0.5f, () =>
		{
			isPlayAnim = false;
		});
	}

	public void CallBack_RefreshPanel()
	{
		ProtoData_Rogue_challengeStart__base challengeBase = Singleton<RogueManager>.Get().GetChallengeBase();
		if (challengeBase != null)
		{
			_baseData = challengeBase;
			RefreshPanel();
		}
	}

	public void CallBack_HeadAnim()
	{
		PlayAnim("UI_RogueChooseRoom_Head", 3);
	}

	public void CB_ClickBreakBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueBreakTip });
	}

	public void CB_ClickCollectBtn()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_RogueCollect });
	}

	public void CB_ClickCloseBtn()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_RogueText3"), null, QuitRogue);
	}

	public void CB_ClickHomeBtn()
	{
		CommonUI.ShowCommonTips(GLMisc.StringText("UI_RogueText3"), null, CB_BottomHome);
	}

	private void QuitRogue()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
		MonoSingleton<SceneImageMgr>.Get().SwitchSchema(1, init: true);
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
