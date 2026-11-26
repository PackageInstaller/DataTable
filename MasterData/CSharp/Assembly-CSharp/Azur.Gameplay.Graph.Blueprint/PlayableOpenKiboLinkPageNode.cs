using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("奇波连连看 UI入口", 0)]
[Category("世界/玩法")]
[Description("配置暂通过黑板参数传入")]
public class PlayableOpenKiboLinkPageNode : BasePlayableFlowNode
{
	[Name("棋盘大小", 0)]
	public BBParameter<Vector2Int> boardSize;

	[Name("各种类奇波投放数量", 0)]
	public BBParameter<List<Vector2Int>> cardAmountsPerType;

	[Name("游戏时长（秒）", 0)]
	public BBParameter<float> timeLimit;

	[Name("倒计时警告阈值（秒）", 0)]
	public BBParameter<float> warningTime;

	[Name("棋盘宽度(覆盖)", 0)]
	public BBParameter<int> boardWidth;

	[Name("棋盘高度(覆盖)", 0)]
	public BBParameter<int> boardHeight;

	[Name("禁用方格", 0)]
	public BBParameter<string> disabledCells;

	[Name("卡片数量配置(覆盖)", 0)]
	public BBParameter<string> cardAmountsStr;

	[Name("无解时自动刷新飘字words", 0)]
	public BBParameter<string> autoRefreshWords;

	[Name("启用档位转换", 0)]
	[Description("勾选后，计时结束时根据已用时间输出奖励档位(1/2/3)，3为最高档(用时最少)")]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public bool enableScoreConversion;

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("三档时间(秒)", 0)]
	[Description("已用时间 ≤ 此值为3档(最高档，用时最少)")]
	[MinValue(0)]
	public BBParameter<float> tier3Time = new BBParameter<float>
	{
		value = 20f
	};

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("二档时间(秒)", 0)]
	[Description("已用时间 ≤ 此值为2档")]
	[MinValue(0)]
	public BBParameter<float> tier2Time = new BBParameter<float>
	{
		value = 40f
	};

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("一档时间(秒)", 0)]
	[Description("已用时间超过二档时间则为1档(最低档)")]
	[MinValue(0)]
	public BBParameter<float> tier1Time = new BBParameter<float>
	{
		value = 60f
	};

	[ShowIf("enableScoreConversion", 1, false)]
	[Name("输出奖励档次", 0)]
	[Description("将耗时转换为奖励档次")]
	[MinValue(0)]
	public BBParameter<int> endScore = new BBParameter<int>
	{
		value = 0
	};

	private KiboLinkMiniGameConfig m_CurrentConfig;

	private FlowOutput m_OnSuccess;

	private FlowOutput m_OnFailed;

	private FlowOutput m_OnCancelled;

	private bool m_IsResultReported;

	private bool m_IsStopping;

	private bool m_IsPageOpened;

	protected override void RegisterPorts()
	{
		AddFlowInput("开启", OnInputShow);
		AddFlowInput("重新开始", OnInputRestart);
		AddFlowInput("关闭", OnInputHide);
		m_OnSuccess = AddFlowOutput("玩法完成");
		m_OnFailed = AddFlowOutput("玩法失败");
		m_OnCancelled = AddFlowOutput("玩法取消");
	}

	protected override void OnStart()
	{
		base.OnStart();
		m_IsResultReported = false;
		m_IsStopping = false;
		m_IsPageOpened = false;
	}

	protected override void OnStop()
	{
		ClosePage();
		base.OnStop();
	}

	private void OnInputShow(Flow f)
	{
		ResetResultState();
		InitGameConfig();
		PageKiboLinkGameUIOptions options = new PageKiboLinkGameUIOptions
		{
			gameConfig = m_CurrentConfig,
			autoRefreshWordsKey = (autoRefreshWords?.value ?? "**No solution"),
			gameResultAction = OnGameResult,
			pageClosedAction = OnPageClosed
		};
		m_IsPageOpened = true;
		UIManager.Open("pageKiboLinkGame", options);
	}

	private void OnInputRestart(Flow f)
	{
		if (!m_IsStopping)
		{
			ResetResultState();
			if (UIManager.GetPage("pageKiboLinkGame") is PageKiboLinkGame pageKiboLinkGame)
			{
				m_IsPageOpened = true;
				pageKiboLinkGame.RestartGame();
			}
			else
			{
				OnInputShow(f);
			}
		}
	}

	private void OnInputHide(Flow f)
	{
		ClosePage();
	}

	private void ClosePage()
	{
		m_IsStopping = true;
		if (m_IsPageOpened)
		{
			m_IsPageOpened = false;
			UIManager.Close("pageKiboLinkGame");
		}
	}

	private void InitGameConfig()
	{
		KiboLinkMiniGameConfig kiboLinkMiniGameConfig = new KiboLinkMiniGameConfig();
		kiboLinkMiniGameConfig.levelConfig = new LevelConfigData();
		BBParameter<int> bBParameter = boardWidth;
		if (bBParameter != null && bBParameter.value > 0)
		{
			BBParameter<int> bBParameter2 = boardHeight;
			if (bBParameter2 != null && bBParameter2.value > 0)
			{
				kiboLinkMiniGameConfig.levelConfig.boardWidth = boardWidth.value;
				kiboLinkMiniGameConfig.levelConfig.boardHeight = boardHeight.value;
				goto IL_00db;
			}
		}
		if (boardSize != null)
		{
			Vector2Int value = boardSize.value;
			kiboLinkMiniGameConfig.levelConfig.boardWidth = ((value.x > 0) ? value.x : 10);
			kiboLinkMiniGameConfig.levelConfig.boardHeight = ((value.y > 0) ? value.y : 8);
		}
		else
		{
			kiboLinkMiniGameConfig.levelConfig.boardWidth = 10;
			kiboLinkMiniGameConfig.levelConfig.boardHeight = 8;
		}
		goto IL_00db;
		IL_00db:
		kiboLinkMiniGameConfig.levelConfig.disabledCells = new List<Vector2Int>();
		if (!string.IsNullOrEmpty(disabledCells?.value))
		{
			string[] array = disabledCells.value.Split(new char[1] { ';' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(',');
				if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					kiboLinkMiniGameConfig.levelConfig.disabledCells.Add(new Vector2Int(result, result2));
				}
			}
		}
		if (!string.IsNullOrEmpty(cardAmountsStr?.value))
		{
			kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType = new List<int>();
			string[] array = cardAmountsStr.value.Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				if (int.TryParse(array[i], out var result3))
				{
					kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.Add(result3);
				}
				else
				{
					kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.Add(0);
				}
			}
			kiboLinkMiniGameConfig.levelConfig.cardTypeCount = kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.Count;
		}
		else
		{
			if (cardAmountsPerType?.value != null)
			{
				BBParameter<List<Vector2Int>> bBParameter3 = cardAmountsPerType;
				if (bBParameter3 != null && bBParameter3.value.Count > 0)
				{
					kiboLinkMiniGameConfig.levelConfig.cardTypeCount = cardAmountsPerType.value.Count;
					LevelConfigData levelConfig = kiboLinkMiniGameConfig.levelConfig;
					if (levelConfig.cardsPerSpecificType == null)
					{
						levelConfig.cardsPerSpecificType = new List<int>();
					}
					kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.Clear();
					int length = Enum.GetValues(typeof(EKiboLinkCardType)).Length;
					for (int j = 0; j < length; j++)
					{
						kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.Add(0);
					}
					foreach (Vector2Int item in cardAmountsPerType.value)
					{
						if (item.x >= 0 && item.x < length)
						{
							kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.get_Item(item.x);
							kiboLinkMiniGameConfig.levelConfig.cardsPerSpecificType.set_Item(item.x, item.y);
						}
						else
						{
							MJLog.LogError("[连连看][{0}] 配置错误! 卡牌类型 {1} 超出范围 [0,{2}]", Playable?.id, item.x, length, ELogModule.Playable);
						}
					}
					goto IL_0418;
				}
			}
			if (kiboLinkMiniGameConfig.levelConfig.boardWidth % 2 == 0)
			{
				kiboLinkMiniGameConfig.levelConfig.cardsPerType = kiboLinkMiniGameConfig.levelConfig.boardWidth;
				kiboLinkMiniGameConfig.levelConfig.cardTypeCount = kiboLinkMiniGameConfig.levelConfig.boardHeight;
			}
			else if (kiboLinkMiniGameConfig.levelConfig.boardHeight % 2 == 0)
			{
				kiboLinkMiniGameConfig.levelConfig.cardsPerType = kiboLinkMiniGameConfig.levelConfig.boardHeight;
				kiboLinkMiniGameConfig.levelConfig.cardTypeCount = kiboLinkMiniGameConfig.levelConfig.boardWidth;
			}
			else
			{
				MJLog.LogError("[连连看] 棋盘大小配置错误，长度和宽度都是奇数", ELogModule.Playable);
			}
		}
		goto IL_0418;
		IL_0418:
		kiboLinkMiniGameConfig.levelConfig.timeLimit = timeLimit?.value ?? 300f;
		kiboLinkMiniGameConfig.levelConfig.warningTime = warningTime?.value ?? 30f;
		if (kiboLinkMiniGameConfig.levelConfig.timeLimit < 0f || kiboLinkMiniGameConfig.levelConfig.warningTime > kiboLinkMiniGameConfig.levelConfig.timeLimit)
		{
			MJLog.LogError("[连连看][{0}] 时间配置不合法：time:{1} warn:{2}", Playable?.id, kiboLinkMiniGameConfig.levelConfig.timeLimit, kiboLinkMiniGameConfig.levelConfig.warningTime, ELogModule.Playable);
		}
		kiboLinkMiniGameConfig.levelConfig.levelId = Playable?.id ?? 0;
		kiboLinkMiniGameConfig.levelConfig.levelName = "Blueprint Level";
		kiboLinkMiniGameConfig.levelConfig.targetScore = 1000;
		kiboLinkMiniGameConfig.levelConfig.initialHintCount = 3;
		kiboLinkMiniGameConfig.levelConfig.initialShuffleCount = 2;
		kiboLinkMiniGameConfig.levelConfig.cardLayout = new List<CardLayoutData>();
		m_CurrentConfig = kiboLinkMiniGameConfig;
	}

	private void OnGameResult(bool isWin, float elapsedTime)
	{
		if (!m_IsStopping && !m_IsResultReported)
		{
			m_IsResultReported = true;
			if ((enableScoreConversion & isWin) && endScore != null)
			{
				SetRewardTier(elapsedTime);
			}
			if (isWin)
			{
				m_OnSuccess.Call(Flow.New);
			}
			else
			{
				m_OnFailed.Call(Flow.New);
			}
		}
	}

	private void OnPageClosed()
	{
		m_IsPageOpened = false;
		if (!m_IsStopping && !m_IsResultReported)
		{
			m_IsResultReported = true;
			m_OnCancelled.Call(Flow.New);
		}
	}

	private void ResetResultState()
	{
		m_IsResultReported = false;
		m_IsStopping = false;
		if (endScore != null)
		{
			endScore.value = 0;
		}
	}

	private void SetRewardTier(float elapsedTime)
	{
		float num = tier3Time?.value ?? 20f;
		float num2 = tier2Time?.value ?? 40f;
		if (elapsedTime <= num)
		{
			endScore.value = 3;
		}
		else if (elapsedTime <= num2)
		{
			endScore.value = 2;
		}
		else
		{
			endScore.value = 1;
		}
	}
}
