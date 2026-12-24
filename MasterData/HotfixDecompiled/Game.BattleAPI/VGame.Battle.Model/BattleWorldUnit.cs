namespace VGame.Battle.Model
{
	public struct BattleWorldUnit
	{
		public int LogicId;

		public int ConfigId;

		public EEntityType Type;

		public int Group;

		public int TeamCode;

		public TSVector Position;

		public TSQuaternion Rotation;

		public TSVector Scale;

		public bool Pause;

		public bool Freeze;

		public FP FixedTime;

		public FP Guard;

		public FP GuardMax;

		public int FormState;

		public int TeamId;

		public int MemberIndex;

		public int Style;

		public bool Silenced;

		public FP Mana;

		public FP ManaMax;

		public FP ManaPercent;

		public FP ForceBackStage;

		public FP FocusVal;

		public FP CrushVal;

		public FP DodgeVal;

		public FP BlockVal;

		public bool HasAttackVals;

		public int BuffStart;

		public int BuffCount;

		public int SkillStart;

		public int SkillCount;

		public int NumericStart;

		public int RootLogicId;

		public FP AvgVelocity;

		public int TokenStateStart;

		public int TokenStateCount;

		public int StateTagStart;

		public int StateTagCount;

		public int ChessId;

		public int LogicBuffStart;

		public int LogicBuffCount;

		public FP AttrTotalScore;

		public bool bLogicActive;

		public bool bSetLogicActive;

		public int ParentLogicId;

		public bool SyncTransform;

		public Timeline Timeline;

		public FP TimelineTime;

		public bool TimelinePaused;
	}
}
