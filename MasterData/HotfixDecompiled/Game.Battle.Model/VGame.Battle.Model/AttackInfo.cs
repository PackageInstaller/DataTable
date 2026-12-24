namespace VGame.Battle.Model
{
	public class AttackInfo
	{
		public Unit Attacker;

		public TSVector AttackDirection;

		public bool IsBackHit;

		public bool Hit;

		public int SubSkillIndex;

		public int SkillId;

		public int ParryHitTimes;

		public CSubSkill SubSkillConfigClone = new CSubSkill();

		public CSubSkillParam curSkillParam;
	}
}
