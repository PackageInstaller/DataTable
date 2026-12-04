using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public sealed class OccupyModeDirectionGuideItem : DirectionGuideItem
{
	private uint mEntityId;

	public Color OccupyColor_Team = new Color(92f / 255f, 200f / 255f, 252f / 255f, 1f);

	public Color OccupyColor_Enemy = new Color(1f, 111f / 255f, 111f / 255f, 1f);

	public Color OccupyColor_None = new Color(0.8f, 0.8f, 0.8f, 1f);

	private int currentBGId = 20001;

	[SerializeField]
	public Image imgGuideIconFrmBg;

	protected override void InitIcon(DirectionGuideDataBase guideData)
	{
		base.InitIcon(guideData);
		UIUtils.SetActive(IconTrans.gameObject, flag: true);
		IconImage2.transform.localScale = Vector3.one;
		IconImage3.transform.localScale = Vector3.one;
	}

	protected override void InitIconExtension(DirectionGuideDataBase _guideData, Sprite _defaultIcon)
	{
	}

	protected override void OnRefreshData(DirectionGuideDataBase _guideData)
	{
		base.OnRefreshData(_guideData);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (LevelUtils.ChecKWorldValid(world))
		{
			mEntityId = _guideData.TargetEntityId;
			InitSlider(world);
		}
	}

	private void InitSlider(World _world)
	{
		Entity entity = _world.GetEntity(mEntityId);
		if (entity == null)
		{
			return;
		}
		CombatActorInteract combatActor = PawnUtil.GetCombatActor<CombatActorInteract>(entity);
		if (combatActor != null)
		{
			InteractInstance instanceXls = combatActor.GetInstanceXls();
			if (instanceXls != null)
			{
				ShowByOccupyValue(_world);
			}
		}
	}

	private void ShowByOccupyValue(World _world)
	{
		Entity entity = PawnUtil.LocalRoleEntity(_world);
		if (entity == null)
		{
			return;
		}
		int teamGroupId = (int)TeamUtils.GetTeamGroupId(_world, entity);
		Entity entity2 = _world.GetEntity(mEntityId);
		if (entity2 == null)
		{
			return;
		}
		OccupyGameModeComponent singletonComponent = _world.GetSingletonComponent<OccupyGameModeComponent>(createNew: false);
		if (singletonComponent != null)
		{
			Image iconImage = IconImage3;
			if (0 >= singletonComponent.CompeteTeamGroupId)
			{
				iconImage.fillAmount = 0f;
			}
			else
			{
				iconImage.fillAmount = singletonComponent.TeamCompeteProgress / (float)singletonComponent.GetCompeteMax();
				iconImage.color = GetTeamColor(teamGroupId, singletonComponent.CompeteTeamGroupId);
			}
			SetTeamBg(teamGroupId, singletonComponent.OwnedTeamGroupId);
		}
	}

	private Color GetTeamColor(int _localTeamId, int _calcTeamId)
	{
		if (_calcTeamId < 0)
		{
			return OccupyColor_None;
		}
		if (_localTeamId == _calcTeamId)
		{
			return OccupyColor_Team;
		}
		return OccupyColor_Enemy;
	}

	private void SetTeamBg(int localTeamID, int currentTeamID)
	{
		if (currentTeamID < 0)
		{
			if (currentBGId != 20001)
			{
				UIUtils.SetImageAsync(20001, imgGuideIconFrmBg);
				currentBGId = 20001;
			}
		}
		else if (localTeamID == currentTeamID)
		{
			if (currentBGId != 20002)
			{
				UIUtils.SetImageAsync(20002, imgGuideIconFrmBg);
				currentBGId = 20002;
			}
		}
		else if (localTeamID != currentTeamID && currentBGId != 20003)
		{
			UIUtils.SetImageAsync(20003, imgGuideIconFrmBg);
			currentBGId = 20003;
		}
	}
}
