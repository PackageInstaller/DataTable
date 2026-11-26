using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCExchangeObj : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__settleNum;

	[ProtoMember(1, Name = "obj_info")]
	public List<ExchangeObjInfo> objInfoes { get; } = new List<ExchangeObjInfo>();

	[ProtoMember(2, Name = "settle_num")]
	public uint settleNum
	{
		get
		{
			return __pbn__settleNum.GetValueOrDefault();
		}
		set
		{
			__pbn__settleNum = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSettleNum(uint settleNum)
	{
		if (!ProtoPoolBase.CheckDefault(settleNum))
		{
			this.settleNum = settleNum;
		}
	}

	public bool ShouldSerializeSettleNum()
	{
		return __pbn__settleNum.HasValue;
	}

	public void ResetSettleNum()
	{
		__pbn__settleNum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (ExchangeObjInfo objInfo in objInfoes)
		{
			if (objInfo != null)
			{
				ProtoFactory.Recycle(objInfo);
			}
		}
		objInfoes.Clear();
		ResetSettleNum();
	}
}
