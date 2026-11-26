using System.Collections.Generic;

namespace Lens.Gameplay.Home;

public class HomeMicroServer : IHomeSeverHandle
{
	private List<BaseHomeSeverModule> m_BaseModuleList;

	public bool IsAsServer { get; private set; }

	public bool IsOpenServer { get; private set; }

	public HomeSeverModule_Build BuildModule { get; private set; }

	public HomeSeverModule_Crop CropModule { get; private set; }

	public HomeSeverModule_Npc NpcModule { get; private set; }

	public HomeSeverModule_Pet PetModule { get; private set; }

	public HomeSeverModule_Player PlayerModule { get; private set; }

	private void OnCreateModule()
	{
		BuildModule = new HomeSeverModule_Build();
		CropModule = new HomeSeverModule_Crop();
		NpcModule = new HomeSeverModule_Npc();
		PetModule = new HomeSeverModule_Pet();
		PlayerModule = new HomeSeverModule_Player();
		m_BaseModuleList = new List<BaseHomeSeverModule> { BuildModule, CropModule, NpcModule, PetModule, PlayerModule };
		foreach (BaseHomeSeverModule baseModule in m_BaseModuleList)
		{
			baseModule.Initialize(this);
		}
	}

	private void OnInit()
	{
	}

	private void OnInitServer()
	{
	}

	private void OnOpenServer()
	{
		IsAsServer = true;
	}

	private void OnCloseServer()
	{
		IsAsServer = false;
	}

	public void OnDispose()
	{
	}
}
