using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GGAILGGFCGM : IMessage<GGAILGGFCGM>, IMessage, IEquatable<GGAILGGFCGM>, IDeepCloneable<GGAILGGFCGM>, IBufferMessage
{
	private static readonly MessageParser<GGAILGGFCGM> MMNJJHHIGGP = new MessageParser<GGAILGGFCGM>(() => new GGAILGGFCGM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MAIFHCKKJLB = 1;

	private uint JDGLHNCLAJN;

	public const int MOGOFOIIAAJ = 2;

	private long FHEMJAGGHFC;

	public const int AIMHGOJHAKA = 3;

	private static readonly FieldCodec<KBOOHBNIKKI> OIDONDEGPCP = FieldCodec.ForMessage(26u, KBOOHBNIKKI.IDHIIDONIOL);

	private readonly RepeatedField<KBOOHBNIKKI> HHAHFOIKKIO = new RepeatedField<KBOOHBNIKKI>();

	public const int IEDKFAIIGKH = 4;

	private bool LNJJPEFOBKE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GGAILGGFCGM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BaseReflection.Descriptor.MessageTypes.get_Item(16);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GLKDHFFBLPE
	{
		get
		{
			return JDGLHNCLAJN;
		}
		set
		{
			JDGLHNCLAJN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long FDDBIAHOGAP
	{
		get
		{
			return FHEMJAGGHFC;
		}
		set
		{
			FHEMJAGGHFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<KBOOHBNIKKI> ACCDNIIHALP => HHAHFOIKKIO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool AEKKIFDNCHB
	{
		get
		{
			return LNJJPEFOBKE;
		}
		set
		{
			LNJJPEFOBKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GGAILGGFCGM(GGAILGGFCGM FAGMGGJEEDO)
		: this()
	{
		JDGLHNCLAJN = FAGMGGJEEDO.JDGLHNCLAJN;
		FHEMJAGGHFC = FAGMGGJEEDO.FHEMJAGGHFC;
		HHAHFOIKKIO = FAGMGGJEEDO.HHAHFOIKKIO.Clone();
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGAILGGFCGM Clone()
	{
		return new GGAILGGFCGM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GLKDHFFBLPE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GLKDHFFBLPE);
		}
		if (FDDBIAHOGAP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(FDDBIAHOGAP);
		}
		HHAHFOIKKIO.WriteTo(ref PIDKCNDGKEF, OIDONDEGPCP);
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GGAILGGFCGM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GLKDHFFBLPE != 0)
		{
			num ^= GLKDHFFBLPE.GetHashCode();
		}
		if (FDDBIAHOGAP != 0L)
		{
			num ^= FDDBIAHOGAP.GetHashCode();
		}
		num ^= HHAHFOIKKIO.GetHashCode();
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			case 8u:
				GLKDHFFBLPE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FDDBIAHOGAP = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				HHAHFOIKKIO.AddEntriesFrom(ref NJLELAOLJLP, OIDONDEGPCP);
				break;
			case 32u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GGAILGGFCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GLKDHFFBLPE != FAGMGGJEEDO.GLKDHFFBLPE)
		{
			return false;
		}
		if (FDDBIAHOGAP != FAGMGGJEEDO.FDDBIAHOGAP)
		{
			return false;
		}
		if (!HHAHFOIKKIO.Equals(FAGMGGJEEDO.HHAHFOIKKIO))
		{
			return false;
		}
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GLKDHFFBLPE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLKDHFFBLPE);
		}
		if (FDDBIAHOGAP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FDDBIAHOGAP);
		}
		num += HHAHFOIKKIO.CalculateSize(OIDONDEGPCP);
		if (AEKKIFDNCHB)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGAILGGFCGM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GGAILGGFCGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GLKDHFFBLPE != 0)
			{
				GLKDHFFBLPE = FAGMGGJEEDO.GLKDHFFBLPE;
			}
			if (FAGMGGJEEDO.FDDBIAHOGAP != 0L)
			{
				FDDBIAHOGAP = FAGMGGJEEDO.FDDBIAHOGAP;
			}
			HHAHFOIKKIO.Add(FAGMGGJEEDO.HHAHFOIKKIO);
			if (FAGMGGJEEDO.AEKKIFDNCHB)
			{
				AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
