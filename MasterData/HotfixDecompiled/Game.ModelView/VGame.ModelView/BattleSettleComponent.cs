namespace VGame.ModelView
{
	public class BattleSettleComponent : Entity, IAwake, IDestroy
	{
		public BattleSettleData SettleData;

		public AssetScopeBinder.LoaderLease SettlementLease;

		public Task<GameObject> SettlementScenePrefabTask;
	}
}
