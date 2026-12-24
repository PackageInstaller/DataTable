namespace VGame.Battle.Model
{
	public class BuffViewComponent : Entity, IAwake, IDestroy, IReset, IBattleLogicComponent
	{
		public Dictionary<long, BuffViewInfo> allBuffs;

		public cfg.token.ETokenType PreModifyType;

		public int PreModifyNum;

		public static int curHandlerMax;
	}
}
