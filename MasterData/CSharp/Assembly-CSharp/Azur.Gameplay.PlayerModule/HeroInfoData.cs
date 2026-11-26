using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.PlayerModule;

public class HeroInfoData
{
	public int index;

	public HeroCreateData data;

	public bool isForce;

	public InjectData.ChampionFormationData champData;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		index = 0;
		ClassManager.Free(data);
		data = null;
		champData = null;
		isForce = false;
	}
}
