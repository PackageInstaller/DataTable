namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOwner : IDataContainerProvider, IGamePlayerContextEnvProvider, IRectificationFuncParamContainer
{
	T _0024aQD<T>(string p1) where T : class, IGamePlayerComp;

	IGamePlayerEnvBase _0024AQD();
}
