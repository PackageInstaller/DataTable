using Lens.Framework;
using Lens.Gameplay.UI;

namespace Azur.Gameplay.PlayerModule;

public abstract class MultiTeamExternalData : IClass
{
	public EMultiTeamType TeamType { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	protected MultiTeamExternalData(EMultiTeamType teamType)
	{
		TeamType = teamType;
	}

	protected MultiTeamExternalData()
	{
	}

	public abstract void Dispose();

	public void OnReset()
	{
	}
}
