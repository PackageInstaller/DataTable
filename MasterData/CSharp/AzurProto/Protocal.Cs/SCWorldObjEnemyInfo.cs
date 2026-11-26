using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCWorldObjEnemyInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__playId;

	[ProtoMember(1, Name = "monster_info")]
	public PuzzleBattleInfo monsterInfo { get; set; }

	[ProtoMember(2, Name = "play_id")]
	public uint playId
	{
		get
		{
			return __pbn__playId.GetValueOrDefault();
		}
		set
		{
			__pbn__playId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPlayId(uint playId)
	{
		if (!ProtoPoolBase.CheckDefault(playId))
		{
			this.playId = playId;
		}
	}

	public bool ShouldSerializePlayId()
	{
		return __pbn__playId.HasValue;
	}

	public void ResetPlayId()
	{
		__pbn__playId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (monsterInfo != null)
		{
			ProtoFactory.Recycle(monsterInfo);
			monsterInfo = null;
		}
		ResetPlayId();
	}
}
