using System.Text;
using BlackJack.ProjectU;
using BlackJack.ProjectU.Scene;
using BlackJack.ProjectU.WorldMap;

public class CommandLineModuleCamera : CommandLineModule
{
	protected void Start()
	{
		commands.Add("scene", SceneCamera);
		commands.Add("world", WorldCamera);
	}

	public override void Help()
	{
		CommandLineCore.Print(new StringBuilder().ToString());
	}

	private void SceneCamera(string[] _1)
	{
		if (_1.Length >= 3)
		{
			string text = _1[2];
			float num = float.Parse(_1[3]);
			switch (text)
			{
			case "automovespeed":
				CameraConstDefine.m_sceneCameraAutoMoveSpeed = num;
				break;
			case "manualmovespeed":
				CameraConstDefine.m_sceneCameraManualMoveSpeedFactor = num;
				break;
			case "manualzoomspeed":
				CameraConstDefine.m_sceneCameraManualZoomSpeed = num;
				break;
			case "acceleration":
				CameraConstDefine.m_cameraCancelManualMoveAcceleration = num;
				break;
			}
			CommandLineCore.Print(text + ": " + num);
			MonoSingleton<BattleSceneCameraManager>.Instance.RefreshDefaultValue();
		}
	}

	private void WorldCamera(string[] _1)
	{
		if (_1.Length >= 3)
		{
			string text = _1[2];
			float num = float.Parse(_1[3]);
			switch (text)
			{
			case "automovespeed":
				CameraConstDefine.m_worldCameraAutoMoveSpeed = num;
				break;
			case "manualmovespeed":
				CameraConstDefine.m_worldCameraManualMoveSpeedFactor = num;
				break;
			case "manualzoomspeed":
				CameraConstDefine.m_worldCameraManualZoomSpeed = num;
				break;
			case "acceleration":
				CameraConstDefine.m_cameraCancelManualMoveAcceleration = num;
				break;
			}
			CommandLineCore.Print(text + ": " + num);
			MonoSingleton<WorldMapCameraManager>.Instance.RefreshDefaultValue();
		}
	}
}
