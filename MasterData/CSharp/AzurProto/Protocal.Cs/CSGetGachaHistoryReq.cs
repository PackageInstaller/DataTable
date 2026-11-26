using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSGetGachaHistoryReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__gachaType;

	private ulong? __pbn__cursor;

	private uint? __pbn__selectNum;

	[ProtoMember(1, Name = "gacha_type")]
	public uint gachaType
	{
		get
		{
			return __pbn__gachaType.GetValueOrDefault();
		}
		set
		{
			__pbn__gachaType = value;
		}
	}

	[ProtoMember(2, Name = "cursor")]
	public ulong cursor
	{
		get
		{
			return __pbn__cursor.GetValueOrDefault();
		}
		set
		{
			__pbn__cursor = value;
		}
	}

	[ProtoMember(3, Name = "select_num")]
	public uint selectNum
	{
		get
		{
			return __pbn__selectNum.GetValueOrDefault();
		}
		set
		{
			__pbn__selectNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGachaType(uint gachaType)
	{
		if (!ProtoPoolBase.CheckDefault(gachaType))
		{
			this.gachaType = gachaType;
		}
	}

	public bool ShouldSerializeGachaType()
	{
		return __pbn__gachaType.HasValue;
	}

	public void ResetGachaType()
	{
		__pbn__gachaType = null;
	}

	public void SetCursor(ulong cursor)
	{
		if (!ProtoPoolBase.CheckDefault(cursor))
		{
			this.cursor = cursor;
		}
	}

	public bool ShouldSerializeCursor()
	{
		return __pbn__cursor.HasValue;
	}

	public void ResetCursor()
	{
		__pbn__cursor = null;
	}

	public void SetSelectNum(uint selectNum)
	{
		if (!ProtoPoolBase.CheckDefault(selectNum))
		{
			this.selectNum = selectNum;
		}
	}

	public bool ShouldSerializeSelectNum()
	{
		return __pbn__selectNum.HasValue;
	}

	public void ResetSelectNum()
	{
		__pbn__selectNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGachaType();
		ResetCursor();
		ResetSelectNum();
	}
}
