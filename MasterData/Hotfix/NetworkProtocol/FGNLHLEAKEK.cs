using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FGNLHLEAKEK : IMessage<FGNLHLEAKEK>, IMessage, IEquatable<FGNLHLEAKEK>, IDeepCloneable<FGNLHLEAKEK>, IBufferMessage
{
	private static readonly MessageParser<FGNLHLEAKEK> MMNJJHHIGGP = new MessageParser<FGNLHLEAKEK>(() => new FGNLHLEAKEK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMHIEDPKOLI = 1;

	private static readonly MapField<uint, HILFKKKNJLI>.Codec EAHHHEENIIJ = new MapField<uint, HILFKKKNJLI>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HILFKKKNJLI.IDHIIDONIOL), 10u);

	private readonly MapField<uint, HILFKKKNJLI> FEENMAJJHJJ = new MapField<uint, HILFKKKNJLI>();

	public const int FEMFMMHEPND = 2;

	private static readonly FieldCodec<uint> MLHEIKFAFLH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GPALEMEOPNB = new RepeatedField<uint>();

	public const int GDGBHEOFEEC = 3;

	private static readonly FieldCodec<uint> NJDAGMBDGCJ = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OMDGHFEICFK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FGNLHLEAKEK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, HILFKKKNJLI> HPOFMLPILJM => FEENMAJJHJJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IGGMDFIFEJF => GPALEMEOPNB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GFCBODPNPKI => OMDGHFEICFK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGNLHLEAKEK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FEENMAJJHJJ.WriteTo(ref PIDKCNDGKEF, EAHHHEENIIJ);
		GPALEMEOPNB.WriteTo(ref PIDKCNDGKEF, MLHEIKFAFLH);
		OMDGHFEICFK.WriteTo(ref PIDKCNDGKEF, NJDAGMBDGCJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGNLHLEAKEK Clone()
	{
		return new FGNLHLEAKEK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGNLHLEAKEK(FGNLHLEAKEK FAGMGGJEEDO)
		: this()
	{
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		GPALEMEOPNB = FAGMGGJEEDO.GPALEMEOPNB.Clone();
		OMDGHFEICFK = FAGMGGJEEDO.OMDGHFEICFK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FGNLHLEAKEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HPOFMLPILJM.Equals(FAGMGGJEEDO.HPOFMLPILJM))
		{
			return false;
		}
		if (!GPALEMEOPNB.Equals(FAGMGGJEEDO.GPALEMEOPNB))
		{
			return false;
		}
		if (!OMDGHFEICFK.Equals(FAGMGGJEEDO.OMDGHFEICFK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FGNLHLEAKEK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			GPALEMEOPNB.Add(FAGMGGJEEDO.GPALEMEOPNB);
			OMDGHFEICFK.Add(FAGMGGJEEDO.OMDGHFEICFK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FEENMAJJHJJ.CalculateSize(EAHHHEENIIJ);
		num += GPALEMEOPNB.CalculateSize(MLHEIKFAFLH);
		num += OMDGHFEICFK.CalculateSize(NJDAGMBDGCJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGNLHLEAKEK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
				FEENMAJJHJJ.AddEntriesFrom(ref NJLELAOLJLP, EAHHHEENIIJ);
				break;
			case 16u:
			case 18u:
				GPALEMEOPNB.AddEntriesFrom(ref NJLELAOLJLP, MLHEIKFAFLH);
				break;
			case 24u:
			case 26u:
				OMDGHFEICFK.AddEntriesFrom(ref NJLELAOLJLP, NJDAGMBDGCJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HPOFMLPILJM.GetHashCode();
		num ^= GPALEMEOPNB.GetHashCode();
		num ^= OMDGHFEICFK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
