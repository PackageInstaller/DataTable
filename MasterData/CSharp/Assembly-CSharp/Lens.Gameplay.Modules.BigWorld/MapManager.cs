using Lens.Framework.Core;
using Lens.Gameplay.Managers.WorldScene;

namespace Lens.Gameplay.Modules.BigWorld;

public class MapManager : Singleton<MapManager>
{
	private const int hiddenLayer = 13;

	public override void Initialize(Options options = null)
	{
		base.Initialize(options);
	}

	public static void SetSceneVisible(bool show)
	{
		if (show)
		{
			WorldSceneManager.Show();
		}
		else
		{
			WorldSceneManager.Hide();
		}
	}
}
