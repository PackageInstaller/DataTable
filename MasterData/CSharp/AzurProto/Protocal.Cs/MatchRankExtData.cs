using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MatchRankExtData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__historyBattleNum;

	[ProtoMember(1, Name = "history_battle_num")]
	public ulong historyBattleNum
	{
		get
		{
			return __pbn__historyBattleNum.GetValueOrDefault();
		}
		set
		{
			__pbn__historyBattleNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHistoryBattleNum(ulong historyBattleNum)
	{
		if (!ProtoPoolBase.CheckDefault(historyBattleNum))
		{
			this.historyBattleNum = historyBattleNum;
		}
	}

	public bool ShouldSerializeHistoryBattleNum()
	{
		return __pbn__historyBattleNum.HasValue;
	}

	public void ResetHistoryBattleNum()
	{
		__pbn__historyBattleNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHistoryBattleNum();
	}
}
