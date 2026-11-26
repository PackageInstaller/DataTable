using Azur.Gameplay.Core;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.World.Proxy;

public class KiBoDuelProxy : SceneProxy, IDungeonProxy
{
	protected override void OnCreate()
	{
		base.OnCreate();
	}

	protected override void OnDispose(VarList varList)
	{
		base.OnDispose(varList);
	}

	protected override void OnStart()
	{
		base.OnStart();
	}

	protected override void OnScenePrepared(VarList args)
	{
		base.OnScenePrepared(args);
	}

	public int GetDungeonId()
	{
		return AzurWorld.KiBoDuelSceneMgr.GetCurrentLevel();
	}

	public void UpdateBlackboardValue(VarList data)
	{
	}
}
