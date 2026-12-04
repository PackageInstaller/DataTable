using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class GoldRushScorePanelController : APanelController
{
	private MonoGoldRushScorePanelController monoData;

	private int m_targetScore;

	private List<uint> m_listBroadCastGroup = new List<uint>();

	protected override void OnOpen()
	{
		m_targetScore = GameConfigManager.GetCurModeConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld()).TargetScore;
		Refresh();
		AddUpdate();
	}

	protected override void OnClose()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		Refresh();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		MatchPhaseBaseComponent singletonComponent = world.GetSingletonComponent<MatchPhaseBaseComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.CurrentMatchPhase == EGameMatchPhase.kMatchPhase3)
		{
			float num = math.max(0f, math.ceil((float)(singletonComponent.LeaveMatchPhaseFrame - world.CommandFrame) * world.ConstantCommandFrameInterval));
			monoData.txtTime.SetText(Util.SecondsToMMSS((int)num));
		}
	}

	private void Refresh()
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		GameStateComponent singletonComponent = world.GetSingletonComponent<GameStateComponent>();
		GoldRushComponent singletonComponent2 = world.GetSingletonComponent<GoldRushComponent>();
		Entity entity = PawnUtil.LocalPlayerEntity(world);
		PlayerPropertyAvartarComponent playerPropertyAvartarComponent = entity?.GetComponent<PlayerPropertyAvartarComponent, Game>();
		if (playerPropertyAvartarComponent == null)
		{
			return;
		}
		monoData.listOtherTeamScore.IdleAll();
		monoData.txtCurScore.SetText(IntToStringCache.ToStringCached(m_targetScore));
		int i = 0;
		for (int count = singletonComponent.RoundTeamScoreList.Count; i < count; i++)
		{
			GameObject gameObject = monoData.listOtherTeamScore.AddListItem();
			GoldRushTeamScoreTemplateItemView component = gameObject.GetComponent<GoldRushTeamScoreTemplateItemView>();
			if (i + 1 == playerPropertyAvartarComponent.GroupId)
			{
				gameObject.GetComponent<Image>().color = Color.red;
				component.img_curTeam.gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.GetComponent<Image>().color = Color.gray;
				component.img_curTeam.gameObject.SetActive(value: false);
			}
			component.txt_team.SetText($"小队{i + 1}");
			component.txt_teamScore.SetText(IntToStringCache.ToStringCached(singletonComponent.RoundTeamScoreList.get_Item(i)));
			int num = singletonComponent.RoundTeamScoreList.get_Item(i);
			component.txt_teamFinish.gameObject.SetActive(num >= m_targetScore);
			if (num >= m_targetScore && !m_listBroadCastGroup.Contains(playerPropertyAvartarComponent.GroupId))
			{
				MonoSingleton<UIViewManager>.Instance.ShowBroadCast(351);
			}
			bool active = singletonComponent2 != null && singletonComponent2.CurrentState == 1 && singletonComponent2.ParticipantEntityId == entity.ID;
			component.txt_uploading.gameObject.SetActive(active);
		}
		monoData.listOtherTeamScore.SetListReposition(immediately: true);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoGoldRushScorePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
