using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSaveDungeon : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__saveMode;

	[ProtoMember(1, Name = "save_mode")]
	public uint saveMode
	{
		get
		{
			return __pbn__saveMode.GetValueOrDefault();
		}
		set
		{
			__pbn__saveMode = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSaveMode(uint saveMode)
	{
		if (!ProtoPoolBase.CheckDefault(saveMode))
		{
			this.saveMode = saveMode;
		}
	}

	public bool ShouldSerializeSaveMode()
	{
		return __pbn__saveMode.HasValue;
	}

	public void ResetSaveMode()
	{
		__pbn__saveMode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSaveMode();
	}
}
