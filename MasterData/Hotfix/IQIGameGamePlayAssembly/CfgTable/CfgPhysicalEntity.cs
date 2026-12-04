using IQIGame.Onigao.Framework.Serialization;

namespace CfgTable;

public class CfgPhysicalEntity
{
	public int Id { get; private set; }

	private string Remark { get; set; }

	public int EntityType { get; private set; }

	public string EntityAsset { get; private set; }

	public int DieDuration { get; private set; }

	public int InteractExtendedRange { get; private set; }

	public int DefaultSpeed { get; private set; }

	public int RotationTime { get; private set; }

	public string DefaultAudioSheet { get; private set; }

	public int GameArea { get; private set; }

	public bool ActivateWallActionPlay { get; private set; }

	public bool NoInteractiveIcon { get; private set; }

	public int MonsterChaseSpeed { get; private set; }

	public bool ShowDirection { get; private set; }

	public bool ShowViewRange { get; private set; }

	public int ViewTriggerAction { get; private set; }

	public int HitSound { get; private set; }

	public int ElevatorStartAudio { get; private set; }

	public int ElevatorRunAudio { get; private set; }

	public int ElevatorArriveAudio { get; private set; }

	public int ExtraInteractionDistance { get; private set; }

	public bool IsStationary { get; private set; }

	public bool InteractRequireHeroInSight { get; private set; }

	private CfgPhysicalEntity(ByteBuf _buf, _TbCommonPhysicalEntity _commonData)
	{
		Id = _buf.ReadInt();
		Remark = _buf.ReadString();
		EntityType = _buf.ReadInt();
		int index = _buf.ReadInt() - 1;
		EntityAsset = _commonData._field0.get_Item(index);
		DieDuration = _buf.ReadInt();
		InteractExtendedRange = _buf.ReadInt();
		DefaultSpeed = _buf.ReadInt();
		RotationTime = _buf.ReadInt();
		int index2 = _buf.ReadInt() - 1;
		DefaultAudioSheet = _commonData._field1.get_Item(index2);
		GameArea = _buf.ReadInt();
		ActivateWallActionPlay = _buf.ReadBool();
		NoInteractiveIcon = _buf.ReadBool();
		MonsterChaseSpeed = _buf.ReadInt();
		ShowDirection = _buf.ReadBool();
		ShowViewRange = _buf.ReadBool();
		ViewTriggerAction = _buf.ReadInt();
		HitSound = _buf.ReadInt();
		ElevatorStartAudio = _buf.ReadInt();
		ElevatorRunAudio = _buf.ReadInt();
		ElevatorArriveAudio = _buf.ReadInt();
		ExtraInteractionDistance = _buf.ReadInt();
		IsStationary = _buf.ReadBool();
		InteractRequireHeroInSight = _buf.ReadBool();
	}

	internal static CfgPhysicalEntity DeserializeCfgPhysicalEntity(ByteBuf _buf, _TbCommonPhysicalEntity _commonData)
	{
		return new CfgPhysicalEntity(_buf, _commonData);
	}
}
