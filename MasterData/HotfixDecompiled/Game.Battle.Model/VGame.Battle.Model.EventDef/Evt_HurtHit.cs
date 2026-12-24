namespace VGame.Battle.Model.EventDef
{
	public struct Evt_HurtHit
	{
		public Unit Attacker;

		public int AttackerId;

		public Unit Defender;

		public int DefenderId;

		public ColliderInfo HurtCollider;

		public CSubSkill SubSkill;

		public TSVector AttackerPosition;

		public TSQuaternion AttackerRotation;

		public TSVector DefenderPosition;

		public TSQuaternion DefenderRotation;

		public int AttackPoint;

		public FP HurtPosCorrect;

		public TSVector HurtCenter;

		public TSQuaternion HurtRotation;

		public TSVector HurtSize;

		public TSVector SelfPosOffset;

		public int SkillGraphId;

		public int SubSkillIndex;
	}
}
