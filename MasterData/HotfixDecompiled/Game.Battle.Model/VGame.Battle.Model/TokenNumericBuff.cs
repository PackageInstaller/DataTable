namespace VGame.Battle.Model
{
	public class TokenNumericBuff
	{
		public cfg.token.CToken Config;

		public Dictionary<NumericComponent, List<ModifierHandle>> Targets = new Dictionary<NumericComponent, List<ModifierHandle>>();
	}
}
