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
using Unity.Mathematics;

public class UI_AbyssMap : UIBase
{
	public AbyssAreaItem[] abyssAreaItems = new AbyssAreaItem[5];

	public UILabel label_effect;

	public UILabel label_time;

	private Ctrl_AbyssArea ctrl_AbyssArea;

	public override void Init()
	{
		base.Init();
		ctrl_AbyssArea = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssMap_RefreshMap>(CallBack_RefreshArea);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssMap_RefreshMap>(CallBack_RefreshArea);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_AbyssArea.RequestMapData();
		RefreshAbyssSeasonTime();
		RefreshAbyssEffect();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_AbyssText4", PrefabName);
	}

	public void CallBack_RefreshArea(int seasonId, List<ProtoData_NewAbyss_StageRecord> abyssDungeonInfos)
	{
		GameData_AbyssSeason data = Singleton<DataHub>.Get().GetData<GameData_AbyssSeason>(seasonId);
		if (data == null)
		{
			return;
		}
		ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
		if (abyssSeasonInfo == null)
		{
			return;
		}
		for (int i = 0; i < abyssAreaItems.Length; i++)
		{
			if (i < data.Chapter)
			{
				int chapterId = i + 1;
				AbyssAreaState abyssAreaState = Singleton<AbyssManager>.Get().GetAbyssChapterState(seasonId, chapterId, abyssSeasonInfo.rank, abyssSeasonInfo.level);
				int abyssChapterTotalScore = Singleton<AbyssManager>.Get().GetAbyssChapterTotalScore(seasonId, chapterId, abyssSeasonInfo.rank, abyssSeasonInfo.level);
				abyssAreaItems[i].RefreshData(abyssAreaState, abyssChapterTotalScore, chapterId, () =>
				{
					if (abyssAreaState == AbyssAreaState.Lock)
					{
						CommonUI.ShowFloatText(GLMisc.StringText("UI_AbyssMapText6", GLMisc.ConvertRomanNumber(chapterId - 1)));
					}
					else
					{
						ctrl_AbyssArea.RP_EnterAbyssArea(chapterId);
					}
				});
				AbyssAreaItem item = abyssAreaItems[i];
				GLMisc.SetActive(item, in_enable: false);
				DelayInvoke(0.1f + (float)i * 0.1f, () =>
				{
					item?.PlayOpenAnim();
					GLMisc.SetActive(item, in_enable: true);
				});
			}
			else
			{
				GLMisc.SetActive(abyssAreaItems[i].gameObject, in_enable: false);
			}
		}
	}

	private void RefreshAbyssEffect()
	{
		if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
		{
			GLMisc.SetText(label_effect, GLMisc.StringText("UI_AbyssText13", Singleton<AbyssManager>.Get().AbyssSeasonData.EffectName));
		}
		else
		{
			GLMisc.SetText(label_effect, "");
		}
	}

	private void RefreshAbyssSeasonTime()
	{
		if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
		{
			TimeSpan endTime = Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime();
			GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(endTime)));
			float y = (float)endTime.TotalSeconds;
			GameTimer.ClearOnce("UI_AbyssMap_RefreshAbyssTime", ignoreAction: true);
			GameTimer.CreateOnce("UI_AbyssMap_RefreshAbyssTime", math.max(1f, y), (float pass, float delta) =>
			{
				TimeSpan timeSpan = TimeSpan.FromSeconds(pass);
				TimeSpan timeSpan2 = endTime - timeSpan;
				GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(timeSpan2)));
			}, () =>
			{
				GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText14"));
			});
		}
		else
		{
			GLMisc.SetText(label_time, "");
		}
	}

	public void CB_ClickEffectViewBtn()
	{
		ctrl_AbyssArea.RP_ShowEffectView();
	}

	protected override void callBack_Release_A(int in_index)
	{
	}

	protected override void callBack_Release_B(int in_index)
	{
	}

	protected override void setupDelegateCmd()
	{
	}
}
