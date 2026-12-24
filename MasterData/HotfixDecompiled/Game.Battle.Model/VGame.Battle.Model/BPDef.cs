namespace VGame.Battle.Model
{
	public class BPDef
	{
		public static int ParryID_Light = 1;

		public static int ParryID_Mid = 2;

		public static int ParryID_Heavy = 3;

		public static int HurtID = 5;

		public static int HurtFloatID = 6;

		public static int SwordPlayID = 7;

		public static int BreakDefense = 11;

		public static int DodgeID = 12;

		public static int TurnStartEvtID = ExprUtility.Add((-825284718), (825285719));

		public static int TurnEndEvtID = 1002;

		public static int RoundStartEvtID = 1003;

		public static int RoundEndEvtID = 1004;

		public static int PerformStartEvtID = 1005;

		public static int PerformEndEvtID = 1006;

		public static int SpChapterStartEvtID = 1007;

		public static int SpChapterEndEvtID = 1008;

		public static int AttackStartEvtID = 1009;

		public static int AttackEndEvtID = 1010;

		public static int ComboBreakEvtID = 1011;

		public static int OutOfRange = 1012;

		public static int PreUseAP = 1013;

		public static int PostUseAP = 1014;

		public static int BattleBegin = 1015;

		public static int TimeOut = 1016;

		public static int BattleEnd = 1017;

		public static int SpChapterTurnEnd = 1018;

		public static int ChangeExecutant = 1758830708 ^ 0x68D5A38F;

		public static int RoundPauseEvtID = 1020;

		public static int RoundResumeEvtID = 1021;

		public static int PreAttackStartEvtID = 1022;

		public static int PreAttackEndEvtID = 1036;

		public static int TryRoundEndEvtID = 1037;

		public static int CheckExecutant = 37;

		public static int CheckCombo = 38;

		public static int TriggerHealHp = ExprUtility.Xor((-1719841873), (-1719841917));

		public static int TriggerHealGuard = 47;

		public static int AttackHit = 61;

		public static int AtkInputOverEvtID = 1023;

		public static int PVPBattleBeginEvtID = 1024;

		public static int CharacterEnterEvtID = 1029;

		public static int CharacterExitEvtID = 1030;

		public static int NormalGetExecutantEvtID = 1031;

		public static int NormalLostExecutantEvtID = 1032;

		public static int ForceGetExecutantEvtID = 1033;

		public static int ForceLostExecutantEvtID = 1034;

		public static int SkillInEnemyTurnEvtID = ExprUtility.Multiply((-195848731), (1441895215));

		public static int PreAgainstEvtID = 51;

		public static int FirstAgainstWin = 1038;

		public static int PreFirstAgainstCheck = 1039;

		public static int PreAgainstCheck = 1077267027 ^ 0x4035CE43;

		public const int TokenBuffSuppressed = 1044;

		public const int TokenBuffUnsuppressed = 1045;

		public static int OneHitEvtID = ExprUtility.Xor((2107430259), (2107430211));

		public static int ManaFullEvtID = 50;

		public static int TriggerAgainstEvtID = 1028;

		public static int PreDamage = 39;

		public static int PostDamage = ExprUtility.Add((878968331), (-878968291));

		public static int PreHealGuard = 45;

		public static int PostHealGuard = ExprUtility.Xor((-1358065151), (-1358065105));

		public static int PreHealHp = 42;

		public static int PostHealHp = 43;

		public static int PreUsePP = 53;

		public static int PostUsePP = ExprUtility.Xor((-246486711), (-246486657));

		public static int OnCrush = 49;

		public static int OnFocus = 52;

		public static int OnUnAvoid = 58;

		public const int SkillBeginEvtID = 30001;

		public const int SkillEndEvtID = 30004;
	}
}
