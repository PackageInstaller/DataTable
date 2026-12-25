using System;

namespace BlackJack.BJFramework.Runtime;

public interface IGameManagerLogicExtension
{
	void OnLoadConfigDataEnd(Action<bool> p1);

	void OnLoadDynamicAssemblyEnd();

	void OnClear4Relogin();

	void Tick();
}
