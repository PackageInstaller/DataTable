using System.Collections.Generic;
using Azur.Gameplay.Core;
using Lens.Framework;
using YooAsset;

namespace Azur.Gameplay.World.Proxy;

public class WhiteBoxProxy : SceneProxy
{
	private List<SceneHandle> m_WhiteBoxSceneHandles;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_WhiteBoxSceneHandles = new List<SceneHandle>();
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
		foreach (SceneHandle whiteBoxSceneHandle in m_WhiteBoxSceneHandles)
		{
			AzurAssets.UnloadSceneAsync(whiteBoxSceneHandle)?.WaitForAsyncComplete();
		}
		m_WhiteBoxSceneHandles.Clear();
		m_WhiteBoxSceneHandles = null;
	}

	protected override void OnScenePrepared(VarList args)
	{
		object obj = args.GetObject(0);
		if (obj != null)
		{
			List<SceneHandle> collection = obj as List<SceneHandle>;
			m_WhiteBoxSceneHandles.AddRange(collection);
		}
	}
}
