namespace IQIGame.Onigao.Game;

public abstract class CFSMConditionFunc<TEntity, TData> : BaseConditionFunc where TEntity : ICFSMEntity where TData : CFSMData
{
	public TEntity entity => (TEntity)fsm.entity;

	public TData data => (TData)fsm.data;
}
