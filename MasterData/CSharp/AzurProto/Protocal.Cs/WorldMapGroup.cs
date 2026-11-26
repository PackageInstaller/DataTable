using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapGroup : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__control;

	[ProtoMember(1, Name = "heros")]
	public ulong[] heros { get; set; }

	[ProtoMember(2, Name = "control")]
	public ulong control
	{
		get
		{
			return __pbn__control.GetValueOrDefault();
		}
		set
		{
			__pbn__control = value;
		}
	}

	[ProtoMember(3, Name = "hero_mid")]
	public ulong[] heroMids { get; set; }

	[ProtoMember(4, Name = "pets")]
	public ulong[] pets { get; set; }

	[ProtoMember(6, Name = "pet_cfgid")]
	public uint[] petCfgids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetControl(ulong control)
	{
		if (!ProtoPoolBase.CheckDefault(control))
		{
			this.control = control;
		}
	}

	public bool ShouldSerializeControl()
	{
		return __pbn__control.HasValue;
	}

	public void ResetControl()
	{
		__pbn__control = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		heros = null;
		ResetControl();
		heroMids = null;
		pets = null;
		petCfgids = null;
	}
}
