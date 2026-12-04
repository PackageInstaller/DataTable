#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.UI;
using cfg.common;

namespace CSnap.Client;

public class OccupyDirectionGuideItem : DirectionGuideItem
{
	private uint mEntityId;

	private Color OccupyColor_Team = Color.cyan;

	private Color OccupyColor_Enemy = Color.yellow;

	private Color OccupyColor_None = Color.white;

	protected override void InitIcon(DirectionGuideDataBase _guideData)
	{
		base.InitIcon(_guideData);
		UIUtils.SetActive(IconTrans.gameObject, flag: true);
		IconImage2.transform.localScale = Vector3.one;
		IconImage3.transform.localScale = Vector3.one;
	}

	protected override void InitIconExtension(DirectionGuideDataBase _guideData, Sprite _defaultIcon)
	{
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		float num = 1f / 255f;
		GameConst gameConst = GameConfigManager.GetTables(world).TbGameConst.Get(60012);
		if (gameConst == null)
		{
			Log.Error($"[Occupy]@Houki GameConst Not Define Team Color Of Id : 【{60012}】！！！");
			return;
		}
		if (gameConst.IntArray.Count < 4)
		{
			Log.Error($"[Occupy]@Houki GameConst Team Color Number Smaller Than 4 Of Id : 【{60012}】！！！");
			return;
		}
		OccupyColor_Team = new Color((float)gameConst.IntArray.get_Item(0) * num, (float)gameConst.IntArray.get_Item(1) * num, (float)gameConst.IntArray.get_Item(2) * num, (float)gameConst.IntArray.get_Item(3) * num);
		gameConst = GameConfigManager.GetTables(world).TbGameConst.Get(60013);
		if (gameConst == null)
		{
			Log.Error($"[Occupy]@Houki GameConst Not Define Team Color Of Id : 【{60013}】！！！");
		}
		else if (gameConst.IntArray.Count < 4)
		{
			Log.Error($"[Occupy]@Houki GameConst Team Color Number Smaller Than 4 Of Id : 【{60013}】！！！");
		}
		else
		{
			OccupyColor_Enemy = new Color((float)gameConst.IntArray.get_Item(0) * num, (float)gameConst.IntArray.get_Item(1) * num, (float)gameConst.IntArray.get_Item(2) * num, (float)gameConst.IntArray.get_Item(3) * num);
		}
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
		if (combatActor == null)
		{
			return;
		}
		InteractInstance instanceXls = combatActor.GetInstanceXls();
		if (instanceXls != null)
		{
			if (1000 == instanceXls.HudDisplay)
			{
				ShowByLifeCount(_world);
			}
			else if (999 == instanceXls.HudDisplay)
			{
				ShowByOccupyValue(_world);
			}
		}
	}

	private void ShowByLifeCount(World _world)
	{
		InteractLifeCountSingleComponent singletonComponent = _world.GetSingletonComponent<InteractLifeCountSingleComponent>(createNew: false);
		if (singletonComponent != null && singletonComponent.TryGetLifeCountData(mEntityId, out var _lifeCountData))
		{
			IconImage2.fillAmount = (float)(_lifeCountData.CurCount - _lifeCountData.MinCount) / (float)(_lifeCountData.MaxCount - _lifeCountData.MinCount);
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
		InteractOccupyComponent component = entity2.GetComponent<InteractOccupyComponent, Game>();
		if (component != null)
		{
			Image iconImage = IconImage3;
			Image iconImage2 = IconImage2;
			if (-1 == component.RemainTeamId)
			{
				iconImage.color = GetTeamColor(teamGroupId, component.OccupiedTeamId);
				iconImage2.color = GetTeamColor(teamGroupId, component.OccupiedTeamId);
				iconImage.fillAmount = 1f;
			}
			else
			{
				iconImage.fillAmount = 1f - component.RuntimeValue / (float)component.GetConfigMaxCount();
				iconImage.color = OccupyColor_None;
				iconImage2.color = GetTeamColor(teamGroupId, component.RemainTeamId);
			}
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
}
