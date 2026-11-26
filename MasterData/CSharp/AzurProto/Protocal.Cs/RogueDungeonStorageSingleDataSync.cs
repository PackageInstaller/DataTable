using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueDungeonStorageSingleDataSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mode;

	private string __pbn__internalKey;

	[ProtoMember(1, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "internal_key")]
	[DefaultValue("")]
	public string internalKey
	{
		get
		{
			return __pbn__internalKey ?? "";
		}
		set
		{
			__pbn__internalKey = value;
		}
	}

	[ProtoMember(3, Name = "summary_data")]
	public DungeonSummaryData summaryData { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public void SetInternalKey(string internalKey)
	{
		if (!ProtoPoolBase.CheckDefault(internalKey))
		{
			this.internalKey = internalKey;
		}
	}

	public bool ShouldSerializeInternalKey()
	{
		return __pbn__internalKey != null;
	}

	public void ResetInternalKey()
	{
		__pbn__internalKey = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetInternalKey();
		if (summaryData != null)
		{
			ProtoFactory.Recycle(summaryData);
			summaryData = null;
		}
	}
}
