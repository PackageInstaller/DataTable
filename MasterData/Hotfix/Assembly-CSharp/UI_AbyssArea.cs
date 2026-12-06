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

public class UI_AbyssArea : UIBase
{
	public AbyssAreaEntranceItem[] areaEntranceItems = new AbyssAreaEntranceItem[5];

	public UITexture texture_bg;

	public UILabel label_effect;

	public UILabel label_time;

	public UILabel label_name;

	public GameObject btn_pre;

	public GameObject btn_next;

	private Ctrl_AbyssArea ctrl_abyssArea;

	public override void Init()
	{
		base.Init();
		ctrl_abyssArea = MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_AbyssArea>();
		Singleton<SignalManager>.Get().Subscribe<Signal_Flush_AbyssArea_RefreshArea>(CallBack_RefreshArea);
	}

	public override void Term()
	{
		base.Term();
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Flush_AbyssArea_RefreshArea>(CallBack_RefreshArea);
	}

	public override void RequestData()
	{
		base.RequestData();
		ctrl_abyssArea.RequestAreaData();
		RefreshAbyssEffect();
		RefreshAbyssSeasonTime();
	}

	protected override void ShowOverlayProcess()
	{
		base.ShowOverlayProcess();
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_Title });
	}

	public void CB_ClickPre()
	{
		ctrl_abyssArea.RequestPre();
	}

	public void CB_ClickNext()
	{
		ctrl_abyssArea.RequestNext();
	}

	private void CallBack_RefreshArea(int maxRank, GameData_AbyssRank abyssRank, List<GameData_AbyssStage> abyssStages, List<ProtoData_NewAbyss_StageRecord> areaInfoList, int rank)
	{
		for (int i = 0; i < areaEntranceItems.Length; i++)
		{
			if (i < abyssStages.Count && i < areaInfoList.Count)
			{
				GameData_AbyssStage data = abyssStages.get_Item(i);
				GLMisc.SetActive(areaEntranceItems[i].gameObject, in_enable: true);
				areaEntranceItems[i].SetPosition(abyssStages.get_Item(i).Position);
				bool passed = Singleton<AbyssManager>.Get().CheckAbyssAreaPass(data.ID);
				int pre_stage = data.pre_stage;
				bool flag = false;
				flag = Singleton<DataHub>.Get().GetData<GameData_AbyssStage>(pre_stage) == null || Singleton<AbyssManager>.Get().CheckAbyssAreaPass(pre_stage);
				areaEntranceItems[i].RefreshData(data, areaInfoList.get_Item(i).charaList, areaInfoList.get_Item(i).score, passed, flag, () =>
				{
					ClickAreaEntrance(data);
				});
			}
			else
			{
				GLMisc.SetActive(areaEntranceItems[i].gameObject, in_enable: false);
			}
		}
		GLMisc.SetUITexture(texture_bg, GLMisc.LoadUITexture("Area" + rank, "Abyss"));
		Singleton<SignalManager>.Get().Find<Signal_Flush_Title_SetTitle>()?.Invoke("UI_AbyssMapText" + rank, PrefabName);
		if (abyssRank != null)
		{
			label_name.text = abyssRank.Name;
			GLMisc.SetAbyssLabelEffectColor(label_name, abyssRank.ID);
			GLMisc.SetActive(btn_pre, abyssRank.ID > 1);
			int seasonId = Singleton<AbyssManager>.Get().GetSeasonId();
			ProtoData_Abyss_season abyssSeasonInfo = Singleton<AbyssManager>.Get().GetAbyssSeasonInfo();
			if (abyssSeasonInfo != null)
			{
				if (Singleton<AbyssManager>.Get().GetAbyssChapterState(seasonId, rank, abyssRank.ID, abyssSeasonInfo.level) == AbyssAreaState.Lock)
				{
					GLMisc.SetActive(btn_next, in_enable: false);
				}
				else
				{
					GLMisc.SetActive(btn_next, abyssRank.ID < maxRank);
				}
			}
			else
			{
				GLMisc.SetActive(btn_next, in_enable: false);
			}
		}
		else
		{
			label_name.text = string.Empty;
			GLMisc.SetActive(btn_pre, in_enable: false);
			GLMisc.SetActive(btn_next, in_enable: false);
		}
	}

	private void RefreshAbyssSeasonTime()
	{
		if (Singleton<AbyssManager>.Get().AbyssSeasonData != null)
		{
			TimeSpan endTime = Singleton<AbyssManager>.Get().GetCurrentSeasonEndTime();
			GLMisc.SetText(label_time, GLMisc.StringText("UI_AbyssText11", GLMisc.ParseTimeStrDHM(endTime)));
			float b = (float)endTime.TotalSeconds;
			GameTimer.ClearOnce("UI_AbyssMap_RefreshAbyssTime", ignoreAction: true);
			GameTimer.CreateOnce("UI_AbyssMap_RefreshAbyssTime", Mathf.Max(1f, b), (float pass, float delta) =>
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

	private void ClickAreaEntrance(GameData_AbyssStage data)
	{
		ctrl_abyssArea.RP_OpenEntrancePop(data);
	}

	public void CB_ClickEffectViewBtn()
	{
		ctrl_abyssArea.RP_ShowEffectView();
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
