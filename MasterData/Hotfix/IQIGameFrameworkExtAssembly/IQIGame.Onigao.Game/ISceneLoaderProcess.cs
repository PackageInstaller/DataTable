using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

namespace IQIGame.Onigao.Game;

public interface ISceneLoaderProcess
{
	bool isSingleForceLoadSame { get; }

	bool isAddUICamera2Stack { get; }

	string bgPath { get; }

	string GetABScenePath(string sceneName);

	void OnAsyncLoadProgress(float ratio);

	void AddAsyncPreload(Func<UniTask> preloadFunc);

	List<UniTask> GetAsyncPreloads();

	void ClearAsyncPreloads();

	void ShowSceneLoadingWindow();

	void CloseSceneLoadingWindow();
}
