using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Home;

public class HomeWorldGamePlayBuild : BaseHomeBuild
{
	private PlayableUnit m_gameplayUnit;

	private Vector3 _lastUnitPos;

	private Quaternion _lastUnitRot;

	private const int PuzzleBuildingGroupId = 13006;

	private bool _visible;

	public HomeWorldGamePlayBuild(uint groupType, uint blockId)
		: base(groupType, blockId)
	{
	}

	public override void OnSetHomeEntityVisible(bool visible, EEntityHideSource hideSource, bool immediately)
	{
		base.OnSetHomeEntityVisible(visible, hideSource, immediately);
		bool flag = AzurWorld.visbleMgr.IsEntityVisible(BuildEntityId);
		if (m_gameplayUnit == null)
		{
			return;
		}
		m_gameplayUnit.SetVisible(visible, hideSource);
		_visible = flag;
		if (flag != visible)
		{
			if (flag)
			{
				SetUnitPos();
			}
			else if (tdBuildingConfig.groupId == 13006)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaHomePlace, VarList.Get() < 0);
			}
		}
	}

	public override void RefreshBuildState()
	{
		base.RefreshBuildState();
		m_gameplayUnit?.SetVisible(show: true, EEntityHideSource.HomeBuilding);
		SetUnitPos();
	}

	protected override void AfterSetLocate()
	{
		base.AfterSetLocate();
		_visible = true;
		if (isEditing)
		{
			if (tdBuildingConfig.groupId == 13006)
			{
				SetUnitPos(0);
			}
			else
			{
				m_gameplayUnit?.SetVisible(show: false, EEntityHideSource.HomeBuilding);
			}
		}
		else if (m_gameplayUnit == null)
		{
			CreatGameplayUnit();
		}
		else
		{
			SetUnitPos();
		}
	}

	private void CreatGameplayUnit()
	{
		if (tdBuildingConfig.groupId == 13006)
		{
			_lastUnitPos = offsetNode.position;
			_lastUnitRot = offsetNode.rotation;
			m_gameplayUnit = AzurWorld.PlayableUnitMgr.CreateUnit(10198, _lastUnitPos, EPlayableCreateReason.HomeBuilding);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaHomePlaceReady, OnPuzzleJengaHomePlaceReady);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnPuzzleJengaHomePlaceReady, OnPuzzleJengaHomePlaceReady);
			SetUnitPos();
		}
	}

	private void OnPuzzleJengaHomePlaceReady(EWorldEvent id, VarList args)
	{
		if (m_gameplayUnit != null && !isEditing)
		{
			SetUnitPos();
		}
	}

	private void SetUnitPos(int state = 1)
	{
		if (tdBuildingConfig.groupId == 13006)
		{
			if (isEditing || state == 0)
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaHomePlace, VarList.Get() < 0);
				m_gameplayUnit.SetVisible(show: false, EEntityHideSource.HomeBuilding);
				return;
			}
			Vector3 vector = new Vector3(0f, 0.586f, 0f);
			_lastUnitPos = offsetNode.position;
			_lastUnitRot = offsetNode.rotation;
			m_gameplayUnit.SetVisible(show: true, EEntityHideSource.HomeBuilding);
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnPuzzleJengaHomePlace, VarList.Get() < state < _lastUnitPos + vector < _lastUnitRot);
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnPuzzleJengaHomePlaceReady, OnPuzzleJengaHomePlaceReady);
		if (m_gameplayUnit != null)
		{
			AzurWorld.PlayableUnitMgr.DestroyUnit(m_gameplayUnit);
		}
		m_gameplayUnit = null;
	}
}
