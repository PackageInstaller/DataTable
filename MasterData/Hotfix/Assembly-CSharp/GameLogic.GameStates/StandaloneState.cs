using Framework.Helper;
using Framework.State;
using GameLogic.GameModules.CharacterModule;
using GameLogic.GameModules.PlayerModule;

namespace GameLogic.GameStates;

public class StandaloneState : IState
{
	public string Name()
	{
		return GetType().Name;
	}

	public void OnEnter()
	{
		Singleton<PlayerDataCacheManager>.Get().Init();
		MonoSingleton<VGMain>.Get().Init();
		Singleton<CharacterManager>.Create();
		switch (MonoSingleton<VGMain>.Get().BootMode)
		{
		case VGMain.Mode.Dev_ActorPreview:
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1001);
			break;
		case VGMain.Mode.Standalone_Arena:
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1002);
			break;
		case VGMain.Mode.Notice_Setting:
			MonoSingleton<WorldSceneMgr>.Get().LoadWorld(1003);
			break;
		case VGMain.Mode.Comic_Show_Temp:
			break;
		}
	}

	public void Update()
	{
	}

	public void OnExit()
	{
	}

	public void OnOverlap()
	{
	}

	public void OnResume()
	{
	}
}
