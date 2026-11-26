using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class ReputationItem
{
	public int ForceId;

	public int ReputationValue;

	public int Level;

	public void Populate(ReputationInfo sData)
	{
		ForceId = (int)sData.repId;
		ReputationValue = (int)sData.value;
		Level = (int)sData.level;
	}
}
