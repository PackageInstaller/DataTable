using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PagePetTrainResultOptions : UIOptions
{
	public ulong TrainPetGuid;

	public ulong PartnerPetGuid;

	public int PartnerConfigId;

	public int PartnerSpecialColor;

	public bool IsSuccess;

	public uint DeltaAttrId;

	public int DeltaValue;

	public int PreviousLevel;

	public int CurrentLevel;

	public Rewards Reward;
}
