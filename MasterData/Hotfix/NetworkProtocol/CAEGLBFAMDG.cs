using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CAEGLBFAMDG : IMessage<CAEGLBFAMDG>, IMessage, IEquatable<CAEGLBFAMDG>, IDeepCloneable<CAEGLBFAMDG>, IBufferMessage
{
	private static readonly MessageParser<CAEGLBFAMDG> MMNJJHHIGGP = new MessageParser<CAEGLBFAMDG>(() => new CAEGLBFAMDG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DLBKJPPCCOB = 1;

	private ByteString LOMMLHFDEBO = ByteString.Empty;

	public const int HPAHCMFIFJD = 2;

	private JKEGHMGGLNJ PAJMFFMEIHN;

	public const int KPBJLLDIGNH = 3;

	private PNMCEJPFFAN GEFODGEOGIA;

	public const int IAOLLEGKPBI = 4;

	private OHPOJLGMLGP PDDNJAMBHMO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CAEGLBFAMDG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString MDOEPDEILIN
	{
		get
		{
			return LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JKEGHMGGLNJ ILFMAOACBAK
	{
		get
		{
			return PAJMFFMEIHN;
		}
		set
		{
			PAJMFFMEIHN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PNMCEJPFFAN HIKFBINDGLG
	{
		get
		{
			return GEFODGEOGIA;
		}
		set
		{
			GEFODGEOGIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OHPOJLGMLGP EMHCAINDHKJ
	{
		get
		{
			return PDDNJAMBHMO;
		}
		set
		{
			PDDNJAMBHMO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MDOEPDEILIN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteBytes(MDOEPDEILIN);
		}
		if (PAJMFFMEIHN != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ILFMAOACBAK);
		}
		if (GEFODGEOGIA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(HIKFBINDGLG);
		}
		if (PDDNJAMBHMO != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(EMHCAINDHKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MDOEPDEILIN.Length != 0)
		{
			num ^= MDOEPDEILIN.GetHashCode();
		}
		if (PAJMFFMEIHN != null)
		{
			num ^= ILFMAOACBAK.GetHashCode();
		}
		if (GEFODGEOGIA != null)
		{
			num ^= HIKFBINDGLG.GetHashCode();
		}
		if (PDDNJAMBHMO != null)
		{
			num ^= EMHCAINDHKJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CAEGLBFAMDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MDOEPDEILIN != FAGMGGJEEDO.MDOEPDEILIN)
		{
			return false;
		}
		if (!object.Equals(ILFMAOACBAK, FAGMGGJEEDO.ILFMAOACBAK))
		{
			return false;
		}
		if (!object.Equals(HIKFBINDGLG, FAGMGGJEEDO.HIKFBINDGLG))
		{
			return false;
		}
		if (!object.Equals(EMHCAINDHKJ, FAGMGGJEEDO.EMHCAINDHKJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG Clone()
	{
		return new CAEGLBFAMDG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CAEGLBFAMDG(CAEGLBFAMDG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO;
		PAJMFFMEIHN = ((FAGMGGJEEDO.PAJMFFMEIHN != null) ? FAGMGGJEEDO.PAJMFFMEIHN.Clone() : null);
		GEFODGEOGIA = ((FAGMGGJEEDO.GEFODGEOGIA != null) ? FAGMGGJEEDO.GEFODGEOGIA.Clone() : null);
		PDDNJAMBHMO = ((FAGMGGJEEDO.PDDNJAMBHMO != null) ? FAGMGGJEEDO.PDDNJAMBHMO.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				MDOEPDEILIN = NJLELAOLJLP.ReadBytes();
				break;
			case 18u:
				if (PAJMFFMEIHN == null)
				{
					ILFMAOACBAK = new JKEGHMGGLNJ();
				}
				NJLELAOLJLP.ReadMessage(ILFMAOACBAK);
				break;
			case 26u:
				if (GEFODGEOGIA == null)
				{
					HIKFBINDGLG = new PNMCEJPFFAN();
				}
				NJLELAOLJLP.ReadMessage(HIKFBINDGLG);
				break;
			case 34u:
				if (PDDNJAMBHMO == null)
				{
					EMHCAINDHKJ = new OHPOJLGMLGP();
				}
				NJLELAOLJLP.ReadMessage(EMHCAINDHKJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CAEGLBFAMDG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MDOEPDEILIN.Length != 0)
		{
			MDOEPDEILIN = FAGMGGJEEDO.MDOEPDEILIN;
		}
		if (FAGMGGJEEDO.PAJMFFMEIHN != null)
		{
			if (PAJMFFMEIHN == null)
			{
				ILFMAOACBAK = new JKEGHMGGLNJ();
			}
			ILFMAOACBAK.MergeFrom(FAGMGGJEEDO.ILFMAOACBAK);
		}
		if (FAGMGGJEEDO.GEFODGEOGIA != null)
		{
			if (GEFODGEOGIA == null)
			{
				HIKFBINDGLG = new PNMCEJPFFAN();
			}
			HIKFBINDGLG.MergeFrom(FAGMGGJEEDO.HIKFBINDGLG);
		}
		if (FAGMGGJEEDO.PDDNJAMBHMO != null)
		{
			if (PDDNJAMBHMO == null)
			{
				EMHCAINDHKJ = new OHPOJLGMLGP();
			}
			EMHCAINDHKJ.MergeFrom(FAGMGGJEEDO.EMHCAINDHKJ);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CAEGLBFAMDG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAEGLBFAMDG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MDOEPDEILIN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(MDOEPDEILIN);
		}
		if (PAJMFFMEIHN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ILFMAOACBAK);
		}
		if (GEFODGEOGIA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HIKFBINDGLG);
		}
		if (PDDNJAMBHMO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EMHCAINDHKJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
