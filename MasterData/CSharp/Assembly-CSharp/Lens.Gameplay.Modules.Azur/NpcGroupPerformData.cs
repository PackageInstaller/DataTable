using Azur.Gameplay.Table;
using Azur.Gameplay.WorldAbility.Ecology;

namespace Lens.Gameplay.Modules.Azur;

public class NpcGroupPerformData : EcologyDataBase
{
	public enum EPerformType
	{
		BubbleChat = 1,
		TimelineControl,
		BluePrintControl,
		NpcGroupMove
	}

	public int configId { get; private set; }

	public EPerformType PerformType { get; private set; }

	public void Init(int configId)
	{
		this.configId = configId;
		PerformType = (EPerformType)TDBaseTable<TDNpcGroupAcitonTable, TDNpcGroupAciton, int>.GetData(configId).performType;
	}

	protected override void OnRelease()
	{
		configId = -1;
	}

	protected override EcologyActionType OnGetEcologyActionType()
	{
		return EcologyActionType.NpcGroupAction;
	}
}
