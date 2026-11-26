using System.Collections.Generic;

namespace Lens.Gameplay.Home;

public class HomeStepManager : IHomeStepHandle
{
	private List<BaseHomeStepModule> m_BaseModuleList;

	public bool IsHomeFamily { get; private set; }

	public bool IsInHome { get; private set; }

	public bool IsMicroServer { get; private set; }

	public HomeStepModule_Build BuildModule { get; private set; }

	private void OnCreateModule()
	{
		BuildModule = new HomeStepModule_Build();
		m_BaseModuleList = new List<BaseHomeStepModule> { BuildModule };
		foreach (BaseHomeStepModule baseModule in m_BaseModuleList)
		{
			baseModule.Initialize(this);
		}
	}

	public void OnInit()
	{
		IsHomeFamily = false;
		IsInHome = false;
	}

	public void OnHomeSceneInit()
	{
		IsInHome = true;
		foreach (BaseHomeStepModule baseModule in m_BaseModuleList)
		{
			baseModule.Initialize(this);
		}
	}

	public void OnEnterHomeScene()
	{
		foreach (BaseHomeStepModule baseModule in m_BaseModuleList)
		{
			baseModule.EnterScene();
		}
	}

	public void OnExitHomeScene()
	{
		IsInHome = false;
		foreach (BaseHomeStepModule baseModule in m_BaseModuleList)
		{
			baseModule.ExitScene();
		}
	}

	public void OnDispose()
	{
		IsHomeFamily = false;
		IsInHome = false;
	}
}
