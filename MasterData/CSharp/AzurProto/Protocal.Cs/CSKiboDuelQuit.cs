using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboDuelQuit : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__time;

	[ProtoMember(1, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(2, Name = "stat")]
	public KiboDuelStat stat { get; set; }

	[ProtoMember(3, Name = "ai_stat")]
	public KiboDuelStat aiStat { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTime();
		if (stat != null)
		{
			ProtoFactory.Recycle(stat);
			stat = null;
		}
		if (aiStat != null)
		{
			ProtoFactory.Recycle(aiStat);
			aiStat = null;
		}
	}
}
