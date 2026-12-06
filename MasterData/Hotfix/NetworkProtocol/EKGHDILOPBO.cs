using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EKGHDILOPBO : IMessage<EKGHDILOPBO>, IMessage, IEquatable<EKGHDILOPBO>, IDeepCloneable<EKGHDILOPBO>, IBufferMessage
{
	private static readonly MessageParser<EKGHDILOPBO> MMNJJHHIGGP = new MessageParser<EKGHDILOPBO>(() => new EKGHDILOPBO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CFLCIHFONME = 1;

	private static readonly MapField<uint, uint>.Codec KFOJDGABBKM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> JFDLOMIDLCC = new MapField<uint, uint>();

	public const int IIMMFFGEEFN = 2;

	private static readonly FieldCodec<uint> GGPBFEBFAGJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> IDHIJHCONPB = new RepeatedField<uint>();

	public const int CNJGCOBFOCG = 3;

	private static readonly FieldCodec<uint> NHLOLGCAFCI = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FFDPDAGHKMC = new RepeatedField<uint>();

	public const int KHNIPECOPCO = 4;

	private uint EKHKPFLBFLD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EKGHDILOPBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(8);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> COAFCDIJBKA => JFDLOMIDLCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OEJKHFDHNKK => IDHIJHCONPB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MCFJMGMICFE => FFDPDAGHKMC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NIDAKCAHHHA
	{
		get
		{
			return EKHKPFLBFLD;
		}
		set
		{
			EKHKPFLBFLD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGHDILOPBO Clone()
	{
		return new EKGHDILOPBO(this);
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
				JFDLOMIDLCC.AddEntriesFrom(ref NJLELAOLJLP, KFOJDGABBKM);
				break;
			case 16u:
			case 18u:
				IDHIJHCONPB.AddEntriesFrom(ref NJLELAOLJLP, GGPBFEBFAGJ);
				break;
			case 24u:
			case 26u:
				FFDPDAGHKMC.AddEntriesFrom(ref NJLELAOLJLP, NHLOLGCAFCI);
				break;
			case 32u:
				NIDAKCAHHHA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EKGHDILOPBO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		JFDLOMIDLCC.WriteTo(ref PIDKCNDGKEF, KFOJDGABBKM);
		IDHIJHCONPB.WriteTo(ref PIDKCNDGKEF, GGPBFEBFAGJ);
		FFDPDAGHKMC.WriteTo(ref PIDKCNDGKEF, NHLOLGCAFCI);
		if (NIDAKCAHHHA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NIDAKCAHHHA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EKGHDILOPBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!COAFCDIJBKA.Equals(FAGMGGJEEDO.COAFCDIJBKA))
		{
			return false;
		}
		if (!IDHIJHCONPB.Equals(FAGMGGJEEDO.IDHIJHCONPB))
		{
			return false;
		}
		if (!FFDPDAGHKMC.Equals(FAGMGGJEEDO.FFDPDAGHKMC))
		{
			return false;
		}
		if (NIDAKCAHHHA != FAGMGGJEEDO.NIDAKCAHHHA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EKGHDILOPBO(EKGHDILOPBO FAGMGGJEEDO)
		: this()
	{
		JFDLOMIDLCC = FAGMGGJEEDO.JFDLOMIDLCC.Clone();
		IDHIJHCONPB = FAGMGGJEEDO.IDHIJHCONPB.Clone();
		FFDPDAGHKMC = FAGMGGJEEDO.FFDPDAGHKMC.Clone();
		EKHKPFLBFLD = FAGMGGJEEDO.EKHKPFLBFLD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= COAFCDIJBKA.GetHashCode();
		num ^= IDHIJHCONPB.GetHashCode();
		num ^= FFDPDAGHKMC.GetHashCode();
		if (NIDAKCAHHHA != 0)
		{
			num ^= NIDAKCAHHHA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EKGHDILOPBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			JFDLOMIDLCC.Add(FAGMGGJEEDO.JFDLOMIDLCC);
			IDHIJHCONPB.Add(FAGMGGJEEDO.IDHIJHCONPB);
			FFDPDAGHKMC.Add(FAGMGGJEEDO.FFDPDAGHKMC);
			if (FAGMGGJEEDO.NIDAKCAHHHA != 0)
			{
				NIDAKCAHHHA = FAGMGGJEEDO.NIDAKCAHHHA;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EKGHDILOPBO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += JFDLOMIDLCC.CalculateSize(KFOJDGABBKM);
		num += IDHIJHCONPB.CalculateSize(GGPBFEBFAGJ);
		num += FFDPDAGHKMC.CalculateSize(NHLOLGCAFCI);
		if (NIDAKCAHHHA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIDAKCAHHHA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
