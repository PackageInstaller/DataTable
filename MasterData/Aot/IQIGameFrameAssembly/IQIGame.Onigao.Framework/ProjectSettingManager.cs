using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class ProjectSettingManager : FrameMonoModule
{
	[SerializeField]
	private BuildInfo m_BuildInfo;

	public BuildInfo BuildInfo => m_BuildInfo;

	public void SetBuildInfo(BuildInfo info)
	{
		m_BuildInfo = info;
	}

	public bool IsSDKMode()
	{
		if (m_BuildInfo.SDKName != "Builtin")
		{
			return m_BuildInfo.SDKName != "Admin";
		}
		return false;
	}

	protected override void OnInit()
	{
		if (m_BuildInfo == null)
		{
			Debug.LogError("BuildInfo asset is null.");
		}
		else
		{
			Singleton<PCInputFrameworkManager>.Instance.Init();
		}
	}

	protected override void OnEnterGame()
	{
	}

	protected override void OnShutdown()
	{
	}
}
