using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldDifficultyUITask(string p1) : UITask(p1)
{
	private int m_entryId;

	private int m_current;

	private int m_selected;

	private readonly List<int> m_difficulties = new List<int>();

	private MajorBattleFieldDifficultyUIController m_ctrl;

	private readonly LayerDesc[] m_layers = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "MajorBattleFieldDifficulty",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/OB75SanGuoPrefab_ABS/OB75DifficultyUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_controllers = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "MajorBattleFieldDifficulty",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.MajorBattleFieldDifficultyUIController"),
			m_ctrlName = "MajorBattleFieldDifficultyUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layers;

	protected override UIControllerDesc[] UICtrlDescArray => m_controllers;

	public static void Open(int p1, UIIntent p2)
	{
		MajorBattleFieldLogUtil.LogRelease("[大战场] MajorBattleFieldDifficultyUITask.Open EntryId:" + p1);
		UIIntentCustom uIIntentCustom = new UIIntentCustom("MajorBattleFieldDifficultyUITask");
		uIIntentCustom.SetParam("EntryId", p1);
		uIIntentCustom.SetParam("MapIntent", p2);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public void ConfirmDifficulty(int p1, int p2, Action<bool> p3)
	{
		if (!m_playerContext.GamePlayer._0024HDe(p1, p2, out var p4))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p4);
			if (p3 != null)
			{
				p3(obj: false);
			}
			return;
		}
		new MajorBattleFieldDifficultyChangeReqNetTask(p1, p2).Send((MajorBattleFieldDifficultyChangeReqNetTask majorBattleFieldDifficultyChangeReqNetTask) =>
		{
			if (p3 != null)
			{
				p3(majorBattleFieldDifficultyChangeReqNetTask.Result == 0);
			}
		});
	}

	public void ConfirmReset(int p1, UIIntent p2)
	{
		if (!m_playerContext.GamePlayer._0024iDe(p1, out var p3))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p3);
			return;
		}
		new MajorBattleFieldRunResetReqNetTask(p1).Send((MajorBattleFieldRunResetReqNetTask majorBattleFieldRunResetReqNetTask) =>
		{
			if (majorBattleFieldRunResetReqNetTask.Result == 0 && State == TaskState.Running)
			{
				MajorBattleFieldStageUITask.StartUITask((!(p2 is UIIntentReturnable uIIntentReturnable)) ? p2 : uIIntentReturnable.PrevTaskIntent, p1, (bool flag) =>
				{
					if (flag)
					{
						UIManager.Instance.FindUITaskWithName("MajorBattleFieldMapUITask", p2: false)?.Stop();
						Stop();
					}
				});
			}
		});
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_ctrl = (MajorBattleFieldDifficultyUIController)m_uiCtrlArray[0];
		m_ctrl.SetButtonClickListener("m_close", OnClose);
		m_ctrl.SetButtonClickListener("m_background", OnClose);
		m_ctrl.SetButtonClickListener("m_normal", OnNormal);
		m_ctrl.SetButtonClickListener("m_hard", OnHard);
		m_ctrl.SetButtonClickListener("m_challenge", OnChallenge);
		m_ctrl.SetButtonClickListener("m_confirm", OnConfirm);
		m_ctrl.SetButtonClickListener("m_reset", OnReset);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		UIIntentCustom uIIntentCustom = (UIIntentCustom)m_currIntent;
		m_entryId = uIIntentCustom.GetStructParam<int>("EntryId");
		m_difficulties.Clear();
		ConfigDataMajorBattleFieldEntryInfo configDataMajorBattleFieldEntryInfo = ConfigDataLoader.Instance.GetConfigDataMajorBattleFieldEntryInfo(m_entryId);
		if (configDataMajorBattleFieldEntryInfo != null)
		{
			m_difficulties.AddRange(configDataMajorBattleFieldEntryInfo.AllowedDifficulties);
		}
		m_difficulties.Sort();
		m_current = m_playerContext.GamePlayer._0024pDe(m_entryId)?.Difficulty ?? 0;
		m_selected = m_current;
		if (m_difficulties.Count > 3)
		{
			MajorBattleFieldLogUtil.LogRelease("[大战场] 难度资源最多支持三档 EntryId:" + m_entryId, LogType.Error);
			m_difficulties.Clear();
		}
	}

	protected override void UpdateView()
	{
		m_ctrl.Refresh(m_difficulties, m_current, m_selected);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_ctrl.CreateShowPanelState(p1: true));
		}
	}

	protected override void OnReconnectInitEnd()
	{
		StartUpdatePipeLine();
	}

	private void OnNormal(UIControllerBase p1)
	{
		Select(0);
	}

	private void OnHard(UIControllerBase p1)
	{
		Select(1);
	}

	private void OnChallenge(UIControllerBase p1)
	{
		Select(2);
	}

	private void Select(int p1)
	{
		if (p1 < m_difficulties.Count)
		{
			MajorBattleFieldRunInfo majorBattleFieldRunInfo = m_playerContext.GamePlayer._0024pDe(m_entryId);
			if (majorBattleFieldRunInfo != null && m_difficulties.get_Item(p1) <= majorBattleFieldRunInfo.Difficulty)
			{
				m_current = majorBattleFieldRunInfo.Difficulty;
				m_selected = m_difficulties.get_Item(p1);
				m_ctrl.Refresh(m_difficulties, m_current, m_selected);
			}
		}
	}

	private void OnConfirm(UIControllerBase p1)
	{
		int difficulty = m_selected;
		if (!m_playerContext.GamePlayer._0024HDe(m_entryId, difficulty, out var p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldDifficultyConfirm), () =>
		{
			if (State == TaskState.Running)
			{
				ConfirmDifficulty(m_entryId, difficulty, (bool flag) =>
				{
					if (State == TaskState.Running)
					{
						StartUpdatePipeLine();
					}
				});
			}
		}, null);
	}

	private void OnReset(UIControllerBase p1)
	{
		if (!m_playerContext.GamePlayer._0024iDe(m_entryId, out var p2))
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(p2);
			return;
		}
		MessageBox.Show(ConfigDataUtils._0024thb(StringTableId.StringTableId_MajorBattleFieldResetConfirm), () =>
		{
			if (State == TaskState.Running)
			{
				ConfirmReset(m_entryId, ((UIIntentCustom)m_currIntent).GetClassParam<UIIntent>("MapIntent"));
			}
		}, null);
	}

	private void OnClose(UIControllerBase p1)
	{
		PlayUIProcess(m_ctrl.CreateShowPanelState(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Stop();
			}
		});
	}
}
