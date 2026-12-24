namespace VGame.Battle.Model.EventDef
{
	public struct Evt_HurtHitEffect
	{
		public JumpTextType jumpTextType;

		public int AttackerId;

		public int DefenderId;

		public string EffectRes;

		public int EffectSoundId;

		public int RootAttackerId;

		public cfg.skill.EAttackResult AttackResult;

		public TSQuaternion AttackerRotation;

		public TSQuaternion RootAttackerRotation;

		public TSVector DefenderPosition;

		public int DefenderConfigId;

		public bool IsParry;

		public cfg.skill.EAttackDirType? AttackDir;

		public bool EffectIgnoreHitbox;

		public TSVector EffectOffset;

		public int EffectAngleX;

		public int EffectAngleY;

		public int EffectAngleZ;

		public bool PlayFocusFx;

		public bool PlayCrushFx;

		public BattleHitJumpText JumpText;
	}
}
