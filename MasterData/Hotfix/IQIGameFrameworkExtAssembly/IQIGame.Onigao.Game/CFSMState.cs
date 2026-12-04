namespace IQIGame.Onigao.Game;

public abstract class CFSMState<TEntity, TData> : BaseCFSMState where TData : CFSMData
{
	public TEntity entity => (TEntity)fsm.entity;

	public TData data => (TData)fsm.data;
}
