using System.Collections.Generic;
using System.Linq;
using Protocal.Cs;

namespace Lens.Gameplay.UI.Home;

public class HomeTreeData : IStoreData<HomeTree>
{
	public int Stage;

	public int Progress;

	public bool IsShowEffect;

	public List<uint> SubProcesses;

	public void Populate(HomeTree data)
	{
		if (data != null)
		{
			int stage = Stage;
			Stage = (int)data.stage;
			Progress = (int)data.process;
			IsShowEffect = stage != Stage;
			SubProcesses = data.subProcesses?.ToList() ?? new List<uint>();
		}
	}
}
