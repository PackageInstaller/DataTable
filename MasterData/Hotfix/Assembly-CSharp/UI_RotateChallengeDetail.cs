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

public class UI_RotateChallengeDetail : UIBase
{
	[Header("关卡信息")]
	public UILabel label_dungenonName;

	public UILabel label_totalScore;

	public UILabel label_upperScore;

	public UILabel label_lowerScore;

	public UILabel label_recommondLevel;

	public GameObject[] uiObj_elements;

	public UI2DSprite[] sprites_elements;

	public GameObject uiObj_elementNone;

	[Header("关卡环境")]
	public UINode_envDesc uiNode_instEnv;

	public UILayoutTable uiLayout_env;

	public UINode_RotateChip[] uINode_RotateChips;

	[Header("队伍信息")]
	public GameObject[] uiObj_teamSelects;

	public GameObject[] uiObj_teamUnselects;

	public UIGrid grid_team1;

	public UIGrid grid_team2;

	private List<UIComponent_buddySquare> list_team1 = new List<UIComponent_buddySquare>();

	private List<UIComponent_buddySquare> list_team2 = new List<UIComponent_buddySquare>();

	private List<UINode_envDesc> _listEnv = new List<UINode_envDesc>();

	private Ctrl_RotateChallengeDetail ctrl_RotateChallengeDetail;

	public override void Init()
	{
		base.Init();
		ctrl_RotateChallengeDetail = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_RotateChallengeDetail>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateChallengeDetail_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateChallengeDetail_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_RotateChallengeDetail_RefreshChip>(CallBack_RefreshRotateChip);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateChallengeDetail_RefreshPanel>(CallBack_RefreshPanel);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateChallengeDetail_RefreshTeam>(CallBack_RefreshTeam);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_RotateChallengeDetail_RefreshChip>(CallBack_RefreshRotateChip);
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_RotateChallengeDetailTitle", PrefabName);
	}

	public override void RequestData()
	{
		ctrl_RotateChallengeDetail.RequestData();
		RefreshTeamSelect(-1);
	}

	private void CallBack_RefreshPanel(GameData_RotationDungeon rotationDungeon, ProtoData_RotationActivity_ScoreInfo scoreInfo)
	{
		if (rotationDungeon != null)
		{
			RefreshDungeonBase(rotationDungeon);
			RefreshScore(scoreInfo);
			int dungeonId = rotationDungeon.GetDungeonId(0);
			GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dungeonId);
			if (data != null)
			{
				RefreshDungeonElement(data);
				RefreshDungeonEnv(data);
			}
		}
	}

	private void RefreshDungeonBase(GameData_RotationDungeon csvData)
	{
		GLMisc.SetText(label_dungenonName, csvData.Name);
		GLMisc.SetText(label_recommondLevel, csvData.Level.ToString());
	}

	private void RefreshScore(ProtoData_RotationActivity_ScoreInfo scoreInfo)
	{
		if (scoreInfo == null)
		{
			GLMisc.SetText(label_totalScore, "0");
			GLMisc.SetText(label_upperScore, "0");
			GLMisc.SetText(label_lowerScore, "0");
			return;
		}
		GLMisc.SetText(label_totalScore, scoreInfo.totalScore.ToString());
		if (scoreInfo.scoreList != null && scoreInfo.scoreList.Length >= 2)
		{
			GLMisc.SetText(label_upperScore, scoreInfo.scoreList[0].ToString());
			GLMisc.SetText(label_lowerScore, scoreInfo.scoreList[1].ToString());
		}
	}

	private void RefreshDungeonElement(GameData_Dungeon dungeonData)
	{
		if (dungeonData != null)
		{
			List<int> dungeonWeak = dungeonData.DungeonWeak;
			for (int i = 0; i < uiObj_elements.Length; i++)
			{
				if (i < dungeonWeak.Count && i < sprites_elements.Length)
				{
					GLMisc.SetActive(uiObj_elements[i], in_enable: true);
					Color elementColor = CommonColor.GetElementColor(dungeonWeak.get_Item(i));
					GLMisc.SetUI2DSprite(sprites_elements[i], MonoSingleton<UIAtlasMgr>.Get().CompBuddy.GetSprite("element" + dungeonWeak.get_Item(i)));
					GLMisc.SetColor(sprites_elements[i], elementColor);
				}
				else
				{
					GLMisc.SetActive(uiObj_elements[i], in_enable: false);
				}
			}
			GLMisc.SetActive(uiObj_elementNone, dungeonWeak.Count <= 0);
		}
		else
		{
			GLMisc.SetActive(uiObj_elements, in_enable: false);
			GLMisc.SetActive(uiObj_elementNone, in_enable: true);
		}
	}

	private void RefreshDungeonEnv(GameData_Dungeon dungeonData)
	{
		if (dungeonData == null)
		{
			return;
		}
		List<int> collection = dungeonData.startBuffGroupPlayer.ParseIntFromStr_noCache();
		List<int> collection2 = dungeonData.startBuffGroupMonster.ParseIntFromStr_noCache();
		List<int> list = new List<int>();
		list.AddRange(collection);
		list.AddRange(collection2);
		if (_listEnv.Count < list.Count)
		{
			for (int i = 0; i < list.Count; i++)
			{
				GameData_BuffGroupEx data = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(i));
				if (data != null && !string.IsNullOrEmpty(data.groupEffect))
				{
					if (i < _listEnv.Count)
					{
						UINode_envDesc uINode_envDesc = _listEnv.get_Item(i);
						uINode_envDesc.RefreshData(data.icon, data.groupEffect);
						GLMisc.SetActive(uINode_envDesc.gameObject, in_enable: true);
					}
					else
					{
						UINode_envDesc uINode_envDesc2 = Object.Instantiate(uiNode_instEnv, uiLayout_env.transform);
						uINode_envDesc2.RefreshData(data.icon, data.groupEffect);
						GLMisc.SetActive(uINode_envDesc2.gameObject, in_enable: true);
						_listEnv.Add(uINode_envDesc2);
					}
				}
			}
		}
		else
		{
			for (int j = 0; j < _listEnv.Count; j++)
			{
				UINode_envDesc uINode_envDesc3 = _listEnv.get_Item(j);
				if (j < list.Count)
				{
					GameData_BuffGroupEx data2 = Singleton<DataHub>.Get().GetData<GameData_BuffGroupEx>(list.get_Item(j));
					if (data2 != null && !string.IsNullOrEmpty(data2.groupEffect))
					{
						uINode_envDesc3.RefreshData(data2.icon, data2.groupEffect);
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: true);
					}
					else
					{
						GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
					}
				}
				else
				{
					GLMisc.SetActive(uINode_envDesc3.gameObject, in_enable: false);
				}
			}
		}
		uiLayout_env.Reposition();
	}

	private void CallBack_RefreshTeam(List<Buddy> team1, List<Buddy> team2)
	{
		for (int i = 0; i < 3; i++)
		{
			UIComponent_buddySquare uIComponent_buddySquare;
			if (i >= list_team1.Count)
			{
				uIComponent_buddySquare = GLMisc.GetUIComponent<UIComponent_buddySquare>(Name_UIComponent.UIComponent_buddySquare, grid_team1.transform);
				if (uIComponent_buddySquare == null)
				{
					return;
				}
				uIComponent_buddySquare.gameObject.name = Name_UIComponent.UIComponent_buddySquare + "_" + i;
				list_team1.Add(uIComponent_buddySquare);
			}
			else
			{
				uIComponent_buddySquare = list_team1.get_Item(i);
			}
			Buddy buddy = null;
			if (team1 != null && i < team1.Count)
			{
				buddy = team1.get_Item(i);
			}
			uIComponent_buddySquare.RefreshData(buddy, (Buddy b) =>
			{
				ctrl_RotateChallengeDetail.RP_SetTeam(b, 0);
				RefreshTeamSelect(0);
			});
		}
		for (int num = 0; num < 3; num++)
		{
			UIComponent_buddySquare uIComponent_buddySquare2;
			if (num >= list_team2.Count)
			{
				uIComponent_buddySquare2 = GLMisc.GetUIComponent<UIComponent_buddySquare>(Name_UIComponent.UIComponent_buddySquare, grid_team2.transform);
				if (uIComponent_buddySquare2 == null)
				{
					break;
				}
				uIComponent_buddySquare2.gameObject.name = Name_UIComponent.UIComponent_buddySquare + "_" + num;
				list_team2.Add(uIComponent_buddySquare2);
			}
			else
			{
				uIComponent_buddySquare2 = list_team2.get_Item(num);
			}
			Buddy buddy2 = null;
			if (team2 != null && num < team2.Count)
			{
				buddy2 = team2.get_Item(num);
			}
			uIComponent_buddySquare2.RefreshData(buddy2, (Buddy b) =>
			{
				ctrl_RotateChallengeDetail.RP_SetTeam(b, 1);
				RefreshTeamSelect(1);
			});
		}
	}

	private void RefreshTeamSelect(int team)
	{
		for (int i = 0; i < uiObj_teamSelects.Length; i++)
		{
			GLMisc.SetActive(uiObj_teamSelects[i], i == team);
		}
		for (int j = 0; j < uiObj_teamUnselects.Length; j++)
		{
			GLMisc.SetActive(uiObj_teamUnselects[j], j != team);
		}
	}

	private void CallBack_RefreshRotateChip(List<int> rotationChips, List<int> chipsSetting)
	{
		if (rotationChips == null || chipsSetting == null)
		{
			return;
		}
		for (int i = 0; i < uINode_RotateChips.Length; i++)
		{
			int index = i;
			if (chipsSetting.Contains(index + 1))
			{
				if (i < rotationChips.Count)
				{
					uINode_RotateChips[i].RefreshData(rotationChips.get_Item(i), () =>
					{
						ctrl_RotateChallengeDetail.RP_SelectRotateChip(index);
					});
				}
				else
				{
					uINode_RotateChips[i].RefreshData(0, () =>
					{
						ctrl_RotateChallengeDetail.RP_SelectRotateChip(index);
					});
				}
			}
			else
			{
				uINode_RotateChips[i].RefreshEmpty();
			}
		}
	}

	public void CB_ClickEnterDungeon()
	{
		ctrl_RotateChallengeDetail.RP_EnterDungeon();
	}

	public void CB_ClickEnemyInfo()
	{
		ctrl_RotateChallengeDetail.RP_ClickEnemyInfo();
	}

	protected override void setupDelegateCmd()
	{
	}

	protected override void callBack_Release_A(int in_dex)
	{
	}

	protected override void callBack_Release_B(int in_dex)
	{
	}
}
