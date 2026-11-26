using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCFishSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__curRod;

	private uint? __pbn__curBait;

	[ProtoMember(1, Name = "handbooks")]
	public List<FishHandbook> handbooks { get; } = new List<FishHandbook>();

	[ProtoMember(2, Name = "cur_rod")]
	public uint curRod
	{
		get
		{
			return __pbn__curRod.GetValueOrDefault();
		}
		set
		{
			__pbn__curRod = value;
		}
	}

	[ProtoMember(3, Name = "cur_bait")]
	public uint curBait
	{
		get
		{
			return __pbn__curBait.GetValueOrDefault();
		}
		set
		{
			__pbn__curBait = value;
		}
	}

	[ProtoMember(4, Name = "event_handbooks")]
	public List<FishEventHandbook> eventHandbooks { get; } = new List<FishEventHandbook>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCurRod(uint curRod)
	{
		if (!ProtoPoolBase.CheckDefault(curRod))
		{
			this.curRod = curRod;
		}
	}

	public bool ShouldSerializeCurRod()
	{
		return __pbn__curRod.HasValue;
	}

	public void ResetCurRod()
	{
		__pbn__curRod = null;
	}

	public void SetCurBait(uint curBait)
	{
		if (!ProtoPoolBase.CheckDefault(curBait))
		{
			this.curBait = curBait;
		}
	}

	public bool ShouldSerializeCurBait()
	{
		return __pbn__curBait.HasValue;
	}

	public void ResetCurBait()
	{
		__pbn__curBait = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (FishHandbook handbook in handbooks)
		{
			if (handbook != null)
			{
				ProtoFactory.Recycle(handbook);
			}
		}
		handbooks.Clear();
		ResetCurRod();
		ResetCurBait();
		foreach (FishEventHandbook eventHandbook in eventHandbooks)
		{
			if (eventHandbook != null)
			{
				ProtoFactory.Recycle(eventHandbook);
			}
		}
		eventHandbooks.Clear();
	}
}
