using System.Collections.Generic;
using UnityEngine;

public class BlockUnitModel : BaseUnitModel
{
	public bool canClick = true;

	private List<int> _record = new List<int>();

	public float yRotation { get; protected set; }

	public bool isMirror { get; protected set; }

	public Vector3 posOffset { get; protected set; }

	public int entryIndex { get; protected set; }

	public List<string> dxEffectAfterBroken { get; protected set; }

	public string blockOriginHeadImg { get; protected set; }

	public List<ElementBrokenData> brokenDatas { get; protected set; }

	public string finalPath { get; protected set; }

	public string extraEffect { get; protected set; }

	public bool needCameraFocusWhenTrigger { get; protected set; }

	public bool needFocusEffectRotate { get; protected set; }

	public int focusIndex { get; protected set; }

	public bool needShowModeInBattle { get; protected set; }

	public bool isRotateByCamera { get; protected set; }

	public BlockUnitModel(MapPointBlockData point, int unitDynamicId, UnitInfo info)
		: base((!point.canBeDestroy) ? UnitForcesData.GetNoneData() : UnitForcesManager.Inst.GetForcesDataByCorpsIndex(point.corpsIndex), unitDynamicId, info)
	{
		aiType = AIType.DecorationBaseAI;
		yRotation = (float)(point.yRotate * 90) + float.Parse(point.yRotateOffset);
		if (point.isRandomRotation)
		{
			yRotation = Random.Range(0f, 360f);
		}
		isMirror = point.isMirror;
		posOffset = point.position + new Vector3(0f, point.heightOffset, 0f);
		entryIndex = point.entryIndex;
		winPoint = point.winPoint;
		focusIndex = point.focusIndex;
		dxEffectAfterBroken = info.dxEffectAfterBroken;
		brokenDatas = info.brokenDatas;
		blockOriginHeadImg = info.headPath;
		finalPath = info.finalPath;
		extraEffect = info.extraPath;
		_canBeDestroy = info.canBeDestroy;
		canClick = info.canClick;
		needCameraFocusWhenTrigger = info.needCameraFocusWhenTrigger && focusIndex > 0;
		needFocusEffectRotate = info.needFocusEffectRotate;
		isRotateByCamera = info.isRotateByCamera;
		faceTo = FaceTo.Left;
		OriginPos = info.InitPos;
		UpdatePosition(OriginPos);
		needShowModeInBattle = info.needShowInBattle;
	}

	public void OnMoveoutBattle()
	{
		isEntryBattle = false;
	}

	protected override void InitCorePos(Vector2Int size)
	{
		corePos = GridVector.ZERO;
	}

	public override void Undo(PerformData performData)
	{
		bool isDead = IsDead;
		base.Undo(performData);
		int num = _record.Undo();
		if (num == -1)
		{
			this.RemoveUndo();
			return;
		}
		bool flag = num == 1;
		if (flag != isDead)
		{
			MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(pos);
			byPos.data.ClearEffect(clearDestroyEffects: false);
			byPos.data.effects.AddRange(byPos.data.defaultEffects);
			byPos.data.effectsParams.AddRange(byPos.data.defaultEffectsParams);
		}
	}

	public override void Record()
	{
		base.Record();
		_record.Record(IsDead ? 1 : 0);
	}
}
