using CSnap.Core;
using CSnap.Gameplay;
using CSnap.UIFramework;
using CustomGamePlay;
using UnityEngine;
using cfg.client;

namespace CSnap.Client;

public class TeamMatchScoreboardPanelController : APanelController
{
	private MonoTeamMatchScoreboardPanelController monoData;

	private HudDataService _hudDataService;

	public VersionList<int> TeamScoreList = new VersionList<int>();

	public WarningScoreData[] WarningScoreDataLst;

	private int LocalTeamIndex;

	private bool isDirty;

	private int targetScore;

	private static string AliasString;

	private static string EnemyString;

	private static int _lastLeadingTeam = -1;

	private static float _lastLeadChangeTipsTime = 0f;

	private BattlePvpTeamHeadItem _teamHeadItem;

	protected override void OnOpen()
	{
		LocalizationManager.Instance.TryGetLanguage(925uL, out AliasString);
		LocalizationManager.Instance.TryGetLanguage(926uL, out EnemyString);
		_hudDataService = MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<HudDataService>("HudDataService");
		AddUpdate();
		InitGameModeInfo();
		_teamHeadItem.InitPlayerData();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
		TeamScoreList.Clear();
		_teamHeadItem.Release();
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (world == null)
		{
			return;
		}
		isDirty = false;
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		int num = ((_hudDataService.LocalPlayerGroupID != 1) ? 1 : 0);
		if (num != LocalTeamIndex)
		{
			isDirty = true;
			LocalTeamIndex = num;
		}
		int num2 = 1 - num;
		if (TeamScoreList.Count <= 0)
		{
			isDirty = true;
			TeamScoreList.AddRange(singletonComponent.RoundTeamScoreList);
		}
		else
		{
			for (int i = 0; i < singletonComponent.RoundTeamScoreList.Count; i++)
			{
				if (TeamScoreList.get_Item(i) == singletonComponent.RoundTeamScoreList.get_Item(i))
				{
					continue;
				}
				isDirty = true;
				if (WarningScoreDataLst != null && WarningScoreDataLst.Length != 0)
				{
					int modeId = LevelUtils.GetModeId(world);
					WarningScoreData[] warningScoreDataLst = WarningScoreDataLst;
					for (int j = 0; j < warningScoreDataLst.Length; j++)
					{
						WarningScoreData warningScoreData = warningScoreDataLst[j];
						if (warningScoreData.ModeId <= 0 || warningScoreData.ModeId == modeId)
						{
							int num3 = targetScore - warningScoreData.LeftScore;
							if (TeamScoreList.get_Item(i) < num3 && singletonComponent.RoundTeamScoreList.get_Item(i) >= num3)
							{
								ShowBroadCast(warningScoreData.TipsId, i != num, (i == num) ? AliasString : EnemyString, warningScoreData.LeftScore);
								break;
							}
						}
					}
				}
				TeamScoreList.set_Item(i, singletonComponent.RoundTeamScoreList.get_Item(i));
			}
		}
		if (isDirty)
		{
			int num4 = TeamScoreList.get_Item(num);
			int num5 = TeamScoreList.get_Item(num2);
			monoData.txtLeftScore.SetText(IntToStringCache.ToStringCached(num4));
			monoData.txtRightScore.SetText(IntToStringCache.ToStringCached(num5));
			int num6;
			if (num4 > num5)
			{
				num6 = num;
			}
			else
			{
				num6 = ((num5 > num4) ? num2 : (-1));
			}
			if (num6 != -1 && num6 != _lastLeadingTeam && _lastLeadingTeam != -1)
			{
				TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(1838);
				if (tipsConfig != null)
				{
					float time = Time.time;
					float num7 = (float)tipsConfig.CD / 1000f;
					if (time - _lastLeadChangeTipsTime >= num7)
					{
						int tipsConfigId = ((num6 == num) ? 1838 : 1837);
						MonoSingleton<UIViewManager>.Instance.ShowBroadCast(tipsConfigId);
						_lastLeadChangeTipsTime = time;
					}
				}
			}
			if (num6 != -1)
			{
				_lastLeadingTeam = num6;
			}
		}
		_teamHeadItem.UpdateTeam();
	}

	private void InitGameModeInfo()
	{
		targetScore = 0;
		int totalSeconds = 0;
		BaseGameModeConfigData curModeConfigData = GameConfigManager.GetCurModeConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (curModeConfigData != null)
		{
			targetScore = curModeConfigData.TargetScore;
			totalSeconds = curModeConfigData.RoundInProgressSecs;
		}
		monoData.txtTarget.text = IntToStringCache.ToStringCached(targetScore);
		monoData.txtTime.text = Util.SecondsToMMSS(totalSeconds);
		monoData.txtLeftScore.text = IntToStringCache.ToStringCached(0);
		monoData.txtRightScore.text = IntToStringCache.ToStringCached(0);
	}

	private void OnButtonDetailClick()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePvpbrawlPlayerInfoPanelController");
	}

	private void ShowBroadCast(int tipsConfigId, bool isEnemyCamp, params object[] userData)
	{
		BroadcastParamData data = new BroadcastParamData
		{
			tipsConfigId = tipsConfigId,
			userData = userData,
			audioIdx = (isEnemyCamp ? 1 : 0)
		};
		MonoSingleton<UIViewManager>.Instance.ShowBroadCast(data);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoTeamMatchScoreboardPanelController>();
			_teamHeadItem = monoData.BattlePvpTeamHeadItem.GetComponent<BattlePvpTeamHeadItem>();
		}
	}

	protected override void AddListeners()
	{
		monoData.btnDetail.onClick.AddListener(OnButtonDetailClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnDetail.onClick.RemoveListener(OnButtonDetailClick);
	}
}
