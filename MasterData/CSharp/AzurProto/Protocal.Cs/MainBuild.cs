using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MainBuild : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__home;

	private uint? __pbn__id;

	private ulong? __pbn__upgradeTime;

	private bool? __pbn__needDirty;

	[ProtoMember(1, Name = "home")]
	public uint home
	{
		get
		{
			return __pbn__home.GetValueOrDefault();
		}
		set
		{
			__pbn__home = value;
		}
	}

	[ProtoMember(2, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(3, Name = "upgrade_time")]
	public ulong upgradeTime
	{
		get
		{
			return __pbn__upgradeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__upgradeTime = value;
		}
	}

	[ProtoMember(4, Name = "need_dirty")]
	public bool needDirty
	{
		get
		{
			return __pbn__needDirty == true;
		}
		set
		{
			__pbn__needDirty = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetHome(uint home)
	{
		if (!ProtoPoolBase.CheckDefault(home))
		{
			this.home = home;
		}
	}

	public bool ShouldSerializeHome()
	{
		return __pbn__home.HasValue;
	}

	public void ResetHome()
	{
		__pbn__home = null;
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
	}

	public void SetUpgradeTime(ulong upgradeTime)
	{
		if (!ProtoPoolBase.CheckDefault(upgradeTime))
		{
			this.upgradeTime = upgradeTime;
		}
	}

	public bool ShouldSerializeUpgradeTime()
	{
		return __pbn__upgradeTime.HasValue;
	}

	public void ResetUpgradeTime()
	{
		__pbn__upgradeTime = null;
	}

	public void SetNeedDirty(bool needDirty)
	{
		if (!ProtoPoolBase.CheckDefault(needDirty))
		{
			this.needDirty = needDirty;
		}
	}

	public bool ShouldSerializeNeedDirty()
	{
		return __pbn__needDirty.HasValue;
	}

	public void ResetNeedDirty()
	{
		__pbn__needDirty = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetHome();
		ResetId();
		ResetUpgradeTime();
		ResetNeedDirty();
	}
}
