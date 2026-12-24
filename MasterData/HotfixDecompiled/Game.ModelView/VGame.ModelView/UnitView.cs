namespace VGame.ModelView
{
	public class UnitView : Entity, IAwake, ITransform, IPauseState
	{
		public bool SyncTransform;

		public bool Teleported;

		public long SyncTick = -1;

		public TSVector PrevPosition;

		public TSQuaternion PrevRotation;

		public int LogicId { get; set; }

		public int ParentLogicId { get; set; }

		public int RootLogicId { get; set; }

		public int ConfigId { get; set; }

		public EEntityType Type { get; set; }

		public int Group { get; set; }

		public int TeamCode { get; set; }

		public bool Hidden { get; set; }

		public bool EnterFxPending { get; set; }

		public bool EnterFxOutBattle { get; set; }

		public bool CreatingGameObject { get; set; }

		public bool Pause { get; set; }

		public bool Freeze { get; set; }

		public FP FixedTime { get; set; }

		public FP InterpolatedTime { get; set; }

		public Timeline ActiveTimeline { get; set; }

		public bool CutBlend { get; set; }

		public bool ChangeColor { get; set; }

		public FP Guard { get; set; }

		public FP GuardMax { get; set; }

		public TSVector HurtHitPos { get; set; }

		public TSVector HurtHitOffset { get; set; }

		public TSQuaternion HurtHitRot { get; set; }

		public int HurtWeaponOwnerId { get; set; }

		public TSVector AttackHeadPos { get; set; }

		public EVTypeWeaponType AttackWeaponType { get; set; }

		public TSVector Position { get; set; }

		public TSQuaternion Rotation { get; set; }

		public TSVector LocalScale { get; set; }

		public FP PrevPoseTime { get; set; }

		public FP PoseTime { get; set; }

		public bool PauseOrFreeze
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return ((UnitView)(this)).Freeze;
					case 1:
						return (byte)(1) != 0;
					}
					num = ((!((UnitView)(this)).Pause) ? 2 : 1);
				}
			}
		}

		public CUnit Config => ((TbCharacter)(((Tables)(CfgManager.tables)).TbCharacter)).GetOrDefault((((UnitView)(this)).ConfigId));

		public T GetConfig<T>() where T : CUnit
		{
			return ((UnitView)(this)).Config as T;
		}

		public unsafe TSVector TransformPoint(TSVector p)
		{
			TSMatrix4x4 tSMatrix4x = TSMatrix4x4.TRS((((UnitView)(this)).Position), (((UnitView)(this)).Rotation), (((UnitView)(this)).LocalScale));
			return ((TSMatrix4x4*)((nint)(&tSMatrix4x)))->MultiplyPoint3x4((p));
		}

		public unsafe TSVector InverseTransformPoint(TSVector p)
		{
			TSMatrix4x4 tSMatrix4x = TSMatrix4x4.Inverse((TSMatrix4x4.TRS((((UnitView)(this)).Position), (((UnitView)(this)).Rotation), (((UnitView)(this)).LocalScale))));
			return ((TSMatrix4x4*)((nint)(&tSMatrix4x)))->MultiplyPoint3x4((p));
		}
	}
}
