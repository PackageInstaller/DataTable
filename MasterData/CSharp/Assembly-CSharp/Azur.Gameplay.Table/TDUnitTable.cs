using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDUnitTable : TDBaseTable<TDUnitTable, TDUnit, int>
{
	protected override string tableName => "unit";

	protected override string fingerprint => "c418f00e884989169c027b3e23aecad4";

	public static string GetModelPath(int unitId, int color = 0, int skinId = 0)
	{
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data.id == 0)
		{
			return null;
		}
		return data.GetModelPath(color, skinId);
	}

	public static string GetControllerPath(int unitId, int animatorControllerTypeId, int skinId = 0)
	{
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(unitId);
		if (data.id == 0)
		{
			return null;
		}
		return data.GetControllerPath(animatorControllerTypeId, skinId);
	}

	protected override TDUnit OnGenData(TDUnit data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(65)
		{
			{ "id", 0 },
			{ "model", 1 },
			{ "animatorConfig", 2 },
			{ "animatorTimelinePreload", 3 },
			{ "characterControl", 4 },
			{ "animBakeConfig", 5 },
			{ "avatarTexture", 6 },
			{ "fsmconfig", 7 },
			{ "moveSpeedAcceleration", 8 },
			{ "rotationAngularVelocity", 9 },
			{ "moveDirAngularVelocity", 10 },
			{ "modelSpeed", 11 },
			{ "speedRunSpeed", 12 },
			{ "walkSpeed", 13 },
			{ "spStopStartFrame", 14 },
			{ "effectScale", 15 },
			{ "starlinkEffectScale", 16 },
			{ "worldEffectScale", 17 },
			{ "floatingTextRange", 18 },
			{ "colliderId", 19 },
			{ "kibocollider", 20 },
			{ "colliderParm", 21 },
			{ "yLock", 22 },
			{ "fallowCamShift", 23 },
			{ "swimmingFollowCamShift", 24 },
			{ "focusCamShift", 25 },
			{ "focusMountCamShift", 26 },
			{ "CatchfollowCamShift", 27 },
			{ "photoPose", 28 },
			{ "photoExpr", 29 },
			{ "modelScale", 30 },
			{ "homePetModelScale", 31 },
			{ "petModelScale", 32 },
			{ "kiboduelPetModelScale", 33 },
			{ "skillBodyTag", 34 },
			{ "bloodBarNode", 35 },
			{ "bloodBarPos", 36 },
			{ "bloodBarType", 37 },
			{ "resonanceRotate", 38 },
			{ "petIcon", 39 },
			{ "looaAtCamera", 40 },
			{ "unlockBossCamera", 41 },
			{ "unlockBossCameraPriority", 42 },
			{ "looaAtTime", 43 },
			{ "lookAtIkDistance", 44 },
			{ "lookAtIkAngle", 45 },
			{ "lookAtIkPoint", 46 },
			{ "beHitPoint", 47 },
			{ "deadEffect", 48 },
			{ "corpseTime", 49 },
			{ "animId", 50 },
			{ "swimEffect", 51 },
			{ "intowaterBubbleEffectTime", 52 },
			{ "intowaterEffectTime", 53 },
			{ "intowaterEffectSpeed", 54 },
			{ "personalEffect", 55 },
			{ "specialParm", 56 },
			{ "knockDataIndex", 57 },
			{ "beHitSpace", 58 },
			{ "damageEffectZOffect", 59 },
			{ "fondleAniParam", 60 },
			{ "monsterCamera", 61 },
			{ "monsterCameraDistance", 62 },
			{ "disableMove", 63 },
			{ "kiboArenaBodyType", 64 }
		};
	}
}
