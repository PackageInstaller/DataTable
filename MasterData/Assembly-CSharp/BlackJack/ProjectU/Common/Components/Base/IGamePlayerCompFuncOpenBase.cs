using System;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public interface IGamePlayerCompFuncOpenBase : IGamePlayerComp, IGamePlayerFuncOpenBase
{
	event Action<GameFunctionType> EventGameFuncOpen;
}
