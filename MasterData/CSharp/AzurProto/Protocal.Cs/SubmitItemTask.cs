using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SubmitItemTask : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curOrder;

	private bool? __pbn__finish;

	[ProtoMember(1, Name = "cur_order")]
	public uint curOrder
	{
		get
		{
			return __pbn__curOrder.GetValueOrDefault();
		}
		set
		{
			__pbn__curOrder = value;
		}
	}

	[ProtoMember(2, Name = "finish")]
	public bool finish
	{
		get
		{
			return __pbn__finish == true;
		}
		set
		{
			__pbn__finish = value;
		}
	}

	[ProtoMember(3, Name = "data_list")]
	public List<SubmitItemData> dataLists { get; } = new List<SubmitItemData>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurOrder(uint curOrder)
	{
		if (!ProtoPoolBase.CheckDefault(curOrder))
		{
			this.curOrder = curOrder;
		}
	}

	public bool ShouldSerializeCurOrder()
	{
		return __pbn__curOrder.HasValue;
	}

	public void ResetCurOrder()
	{
		__pbn__curOrder = null;
	}

	public void SetFinish(bool finish)
	{
		if (!ProtoPoolBase.CheckDefault(finish))
		{
			this.finish = finish;
		}
	}

	public bool ShouldSerializeFinish()
	{
		return __pbn__finish.HasValue;
	}

	public void ResetFinish()
	{
		__pbn__finish = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCurOrder();
		ResetFinish();
		foreach (SubmitItemData dataList in dataLists)
		{
			if (dataList != null)
			{
				ProtoFactory.Recycle(dataList);
			}
		}
		dataLists.Clear();
	}
}
