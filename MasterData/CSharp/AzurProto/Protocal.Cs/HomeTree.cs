using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeTree : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__stage;

	private uint? __pbn__process;

	private bool? __pbn__isNew;

	[ProtoMember(1, Name = "stage")]
	public uint stage
	{
		get
		{
			return __pbn__stage.GetValueOrDefault();
		}
		set
		{
			__pbn__stage = value;
		}
	}

	[ProtoMember(2, Name = "process")]
	public uint process
	{
		get
		{
			return __pbn__process.GetValueOrDefault();
		}
		set
		{
			__pbn__process = value;
		}
	}

	[ProtoMember(3, Name = "is_new")]
	public bool isNew
	{
		get
		{
			return __pbn__isNew == true;
		}
		set
		{
			__pbn__isNew = value;
		}
	}

	[ProtoMember(4, Name = "sub_process")]
	public uint[] subProcesses { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStage(uint stage)
	{
		if (!ProtoPoolBase.CheckDefault(stage))
		{
			this.stage = stage;
		}
	}

	public bool ShouldSerializeStage()
	{
		return __pbn__stage.HasValue;
	}

	public void ResetStage()
	{
		__pbn__stage = null;
	}

	public void SetProcess(uint process)
	{
		if (!ProtoPoolBase.CheckDefault(process))
		{
			this.process = process;
		}
	}

	public bool ShouldSerializeProcess()
	{
		return __pbn__process.HasValue;
	}

	public void ResetProcess()
	{
		__pbn__process = null;
	}

	public void SetIsNew(bool isNew)
	{
		if (!ProtoPoolBase.CheckDefault(isNew))
		{
			this.isNew = isNew;
		}
	}

	public bool ShouldSerializeIsNew()
	{
		return __pbn__isNew.HasValue;
	}

	public void ResetIsNew()
	{
		__pbn__isNew = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStage();
		ResetProcess();
		ResetIsNew();
		subProcesses = null;
	}
}
