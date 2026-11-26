using System.Collections.Generic;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur.WorldHud;

public class ScanPetInfoToken : IHudSysViewToken, WorldHudDefine.IUserTokenData, IClass
{
	public uint grade;

	public uint geneSize;

	public uint rank;

	public List<NewGeneInfo> gene;

	public EntityHandle owner { get; set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		owner = null;
		grade = 0u;
		geneSize = 0u;
		gene = null;
		rank = 0u;
	}
}
