using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DLIHDNJMPFL : IMessage<DLIHDNJMPFL>, IMessage, IEquatable<DLIHDNJMPFL>, IDeepCloneable<DLIHDNJMPFL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DLIHDNJMPFL> MMNJJHHIGGP = new MessageParser<DLIHDNJMPFL>(() => new DLIHDNJMPFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IHIDBJAENPP = 1;

	private static readonly FieldCodec<JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> JGDOOEFLKEF = FieldCodec.ForMessage(10u, JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA.IDHIIDONIOL);

	private readonly RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> FLPGACEGFFH = new RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA>();

	public const int CFLBNNMJGHN = 2;

	private static readonly MapField<uint, int>.Codec EKJCDKNPAEC = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 18u);

	private readonly MapField<uint, int> GCLNKLANMKB = new MapField<uint, int>();

	public const int DMIAPJGJEED = 3;

	private static readonly FieldCodec<uint> MCEMMDJLIPE = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> HNBJJKPFMDA = new RepeatedField<uint>();

	public const int KGPCHGCHNHO = 4;

	private static readonly FieldCodec<GFBMOEAPICE> BCHICJAIICI = FieldCodec.ForMessage(34u, GFBMOEAPICE.IDHIIDONIOL);

	private readonly RepeatedField<GFBMOEAPICE> ANMEGNPIBIN = new RepeatedField<GFBMOEAPICE>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DLIHDNJMPFL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(81);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMHJIGNADOP.FGKDCDDGFPB.NHLDMJHKJBA> KEIGMLBEOIO => FLPGACEGFFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, int> FJKBHHMLMHD => GCLNKLANMKB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LENNGJOLFLO => HNBJJKPFMDA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GFBMOEAPICE> EELOAIHMKKI => ANMEGNPIBIN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLIHDNJMPFL Clone()
	{
		return new DLIHDNJMPFL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DLIHDNJMPFL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FLPGACEGFFH.CalculateSize(JGDOOEFLKEF);
		num += GCLNKLANMKB.CalculateSize(EKJCDKNPAEC);
		num += HNBJJKPFMDA.CalculateSize(MCEMMDJLIPE);
		num += ANMEGNPIBIN.CalculateSize(BCHICJAIICI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FLPGACEGFFH.WriteTo(ref PIDKCNDGKEF, JGDOOEFLKEF);
		GCLNKLANMKB.WriteTo(ref PIDKCNDGKEF, EKJCDKNPAEC);
		HNBJJKPFMDA.WriteTo(ref PIDKCNDGKEF, MCEMMDJLIPE);
		ANMEGNPIBIN.WriteTo(ref PIDKCNDGKEF, BCHICJAIICI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				FLPGACEGFFH.AddEntriesFrom(ref NJLELAOLJLP, JGDOOEFLKEF);
				break;
			case 18u:
				GCLNKLANMKB.AddEntriesFrom(ref NJLELAOLJLP, EKJCDKNPAEC);
				break;
			case 24u:
			case 26u:
				HNBJJKPFMDA.AddEntriesFrom(ref NJLELAOLJLP, MCEMMDJLIPE);
				break;
			case 34u:
				ANMEGNPIBIN.AddEntriesFrom(ref NJLELAOLJLP, BCHICJAIICI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DLIHDNJMPFL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DLIHDNJMPFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FLPGACEGFFH.Equals(FAGMGGJEEDO.FLPGACEGFFH))
		{
			return false;
		}
		if (!FJKBHHMLMHD.Equals(FAGMGGJEEDO.FJKBHHMLMHD))
		{
			return false;
		}
		if (!HNBJJKPFMDA.Equals(FAGMGGJEEDO.HNBJJKPFMDA))
		{
			return false;
		}
		if (!ANMEGNPIBIN.Equals(FAGMGGJEEDO.ANMEGNPIBIN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 10377u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DLIHDNJMPFL(DLIHDNJMPFL FAGMGGJEEDO)
		: this()
	{
		FLPGACEGFFH = FAGMGGJEEDO.FLPGACEGFFH.Clone();
		GCLNKLANMKB = FAGMGGJEEDO.GCLNKLANMKB.Clone();
		HNBJJKPFMDA = FAGMGGJEEDO.HNBJJKPFMDA.Clone();
		ANMEGNPIBIN = FAGMGGJEEDO.ANMEGNPIBIN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DLIHDNJMPFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FLPGACEGFFH.Add(FAGMGGJEEDO.FLPGACEGFFH);
			GCLNKLANMKB.Add(FAGMGGJEEDO.GCLNKLANMKB);
			HNBJJKPFMDA.Add(FAGMGGJEEDO.HNBJJKPFMDA);
			ANMEGNPIBIN.Add(FAGMGGJEEDO.ANMEGNPIBIN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FLPGACEGFFH.GetHashCode();
		num ^= FJKBHHMLMHD.GetHashCode();
		num ^= HNBJJKPFMDA.GetHashCode();
		num ^= ANMEGNPIBIN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
