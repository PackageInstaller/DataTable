using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class CNewGeneInfo : IStoreData<NewGeneInfo>
{
	public uint pos = 1u;

	public uint geneId = 2u;

	public uint geneLv = 3u;

	public void Populate(NewGeneInfo data)
	{
		pos = data.pos;
		geneId = data.geneId;
		geneLv = data.geneLv;
	}
}
