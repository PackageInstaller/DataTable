namespace VGame.Battle.Model.UniScript.Define
{
	public class ScriptDefine
	{
		[UniTypeCollect(UniCollectType.Basic, 0)]
		public static List<System.Type> s_preferedTypes = new List<System.Type>
		{
			typeof(bool),
			typeof(int),
			typeof(long),
			typeof(FP),
			typeof(string),
			typeof(TSVector2),
			typeof(TSVector),
			typeof(TSVector4),
			typeof(TSQuaternion),
			typeof(Unit),
			typeof(StoryVariable)
		};

		[UniTypeCollect(UniCollectType.BasicExtraForList, 0)]
		public static List<System.Type> s_preferedExtraTypesForList = new List<System.Type>
		{
			typeof(TSRect),
			typeof(object),
			typeof(DetailChess),
			typeof(DetailBoard),
			typeof(IUniAgent),
			typeof(Entity),
			typeof(TeamEntity),
			typeof(SimpleBuff),
			typeof(SerializableUnit),
			typeof(CSubSkill)
		};

		[UniTypeCollect(UniCollectType.BasicExtra, 0)]
		public static List<System.Type> s_preferedExtraTypes = new List<System.Type>
		{
			typeof(BehaviourTree.DerivedSerializationData),
			typeof(Flow)
		};

		[UniTypeCollect(UniCollectType.Enum, 0)]
		public static List<System.Type> s_enumTypes = new List<System.Type>
		{
			typeof(cfg.numeric.ENumericId),
			typeof(cfg.numeric.ENumericPart),
			typeof(cfg.action.EActionType),
			typeof(cfg.skill.EDodgeType),
			typeof(cfg.skill.EAttackType),
			typeof(EBreakDefenseStatus),
			typeof(ETriggerTarget),
			typeof(cfg.script.ENumericCmpType),
			typeof(cfg.script.ERoundCheckType),
			typeof(cfg.battle_point_event.EBPTag),
			typeof(cfg.Board.ECellType),
			typeof(cfg.script.EOwnerType),
			typeof(cfg.Board.EChessTag),
			typeof(CT_CheckChess.CheckTagType),
			typeof(cfg.passive.EPSkillEvent),
			typeof(cfg.passive.EPSkillEventTag),
			typeof(EBuffViewState),
			typeof(EBuffValueState),
			typeof(cfg.token.ETokenType),
			typeof(cfg.token.ETokenPartType),
			typeof(BattleLogTag),
			typeof(cfg.battle_point_event.EStateTag),
			typeof(BattleSkillType),
			typeof(cfg.numeric.EValueAddType),
			typeof(cfg.skill.EAttackDirType),
			typeof(cfg.Board.ECellBuff),
			typeof(cfg.script.ECheckUnitTarget),
			typeof(cfg.numeric.EExpression),
			typeof(EPreBattleState),
			typeof(EUIEvent),
			typeof(EInputKey),
			typeof(cfg.token.ETokenFlag),
			typeof(EPuppetFollowMode),
			typeof(EOpStage),
			typeof(cfg.ip_character.IPCharacterEnum),
			typeof(AT_FoundFlashEx.ESearchTargetType),
			typeof(EColliderCheckType),
			typeof(cfg.passive.EAgainstTag),
			typeof(eTeamTacticType),
			typeof(EFlashTarget),
			typeof(ECheckDefenderType),
			typeof(cfg.skill.EAttackResult),
			typeof(EDamageShareMode),
			typeof(ETokenTransferRole),
			typeof(cfg.Perform.EActionTag),
			typeof(cfg.character.ECharacterTag),
			typeof(EBuffUIViewType)
		};

		[UniTypeCollect(UniCollectType.Blackboard, 0)]
		public static List<System.Type> s_blackboardTypes = new List<System.Type>
		{
			typeof(FP),
			typeof(TSVector),
			typeof(object),
			typeof(List<FP>)
		};
	}
}
