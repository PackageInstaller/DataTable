using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class KKNPMFFIBLA : IMessage<KKNPMFFIBLA>, IMessage, IEquatable<KKNPMFFIBLA>, IDeepCloneable<KKNPMFFIBLA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<KKNPMFFIBLA> MMNJJHHIGGP = new MessageParser<KKNPMFFIBLA>(() => new KKNPMFFIBLA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IBJFOJOJCPA = 1;

	private NDICICOELBD HNPCIJCPDIB;

	public const int ALBLOAKGMAJ = 2;

	private static readonly FieldCodec<uint> JJDCLAHIEFI = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GDLAINEBOOM = new RepeatedField<uint>();

	public const int HCBOEMCMNIK = 3;

	private static readonly FieldCodec<NKONNFBHNPD> CKOEIJHNFGJ = FieldCodec.ForMessage(26u, NKONNFBHNPD.IDHIIDONIOL);

	private readonly RepeatedField<NKONNFBHNPD> LIHLPDLNLLA = new RepeatedField<NKONNFBHNPD>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KKNPMFFIBLA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ControlRoomReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDICICOELBD ONGIJBPKOLF
	{
		get
		{
			return HNPCIJCPDIB;
		}
		set
		{
			HNPCIJCPDIB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AHECBGOILFI => GDLAINEBOOM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NKONNFBHNPD> OLNKDEBFBDK => LIHLPDLNLLA;

	public uint KGGCAEPMFHB()
	{
		return 22025u;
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
				if (HNPCIJCPDIB == null)
				{
					ONGIJBPKOLF = new NDICICOELBD();
				}
				NJLELAOLJLP.ReadMessage(ONGIJBPKOLF);
				break;
			case 16u:
			case 18u:
				GDLAINEBOOM.AddEntriesFrom(ref NJLELAOLJLP, JJDCLAHIEFI);
				break;
			case 26u:
				LIHLPDLNLLA.AddEntriesFrom(ref NJLELAOLJLP, CKOEIJHNFGJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KKNPMFFIBLA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (HNPCIJCPDIB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ONGIJBPKOLF);
		}
		num += GDLAINEBOOM.CalculateSize(JJDCLAHIEFI);
		num += LIHLPDLNLLA.CalculateSize(CKOEIJHNFGJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKNPMFFIBLA Clone()
	{
		return new KKNPMFFIBLA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HNPCIJCPDIB != null)
		{
			num ^= ONGIJBPKOLF.GetHashCode();
		}
		num ^= GDLAINEBOOM.GetHashCode();
		num ^= LIHLPDLNLLA.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KKNPMFFIBLA(KKNPMFFIBLA FAGMGGJEEDO)
		: this()
	{
		HNPCIJCPDIB = ((FAGMGGJEEDO.HNPCIJCPDIB != null) ? FAGMGGJEEDO.HNPCIJCPDIB.Clone() : null);
		GDLAINEBOOM = FAGMGGJEEDO.GDLAINEBOOM.Clone();
		LIHLPDLNLLA = FAGMGGJEEDO.LIHLPDLNLLA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KKNPMFFIBLA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KKNPMFFIBLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ONGIJBPKOLF, FAGMGGJEEDO.ONGIJBPKOLF))
		{
			return false;
		}
		if (!GDLAINEBOOM.Equals(FAGMGGJEEDO.GDLAINEBOOM))
		{
			return false;
		}
		if (!LIHLPDLNLLA.Equals(FAGMGGJEEDO.LIHLPDLNLLA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HNPCIJCPDIB != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ONGIJBPKOLF);
		}
		GDLAINEBOOM.WriteTo(ref PIDKCNDGKEF, JJDCLAHIEFI);
		LIHLPDLNLLA.WriteTo(ref PIDKCNDGKEF, CKOEIJHNFGJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KKNPMFFIBLA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HNPCIJCPDIB != null)
		{
			if (HNPCIJCPDIB == null)
			{
				ONGIJBPKOLF = new NDICICOELBD();
			}
			ONGIJBPKOLF.MergeFrom(FAGMGGJEEDO.ONGIJBPKOLF);
		}
		GDLAINEBOOM.Add(FAGMGGJEEDO.GDLAINEBOOM);
		LIHLPDLNLLA.Add(FAGMGGJEEDO.LIHLPDLNLLA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
