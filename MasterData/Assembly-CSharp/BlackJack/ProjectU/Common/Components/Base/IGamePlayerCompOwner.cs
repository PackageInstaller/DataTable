namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompOwner : IDataContainerProvider, IGamePlayerContextEnvProvider, IRectificationFuncParamContainer
{
	T _0024ikD<T>(string _1) where T : class, IGamePlayerComp;

	IGamePlayerEnvBase _0024IkD();
}
