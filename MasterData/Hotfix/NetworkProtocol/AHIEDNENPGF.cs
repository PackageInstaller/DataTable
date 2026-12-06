using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AHIEDNENPGF : IMessage<AHIEDNENPGF>, IMessage, IEquatable<AHIEDNENPGF>, IDeepCloneable<AHIEDNENPGF>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AHIEDNENPGF> MMNJJHHIGGP = new MessageParser<AHIEDNENPGF>(() => new AHIEDNENPGF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MGFBHAMEFGN = 1;

	private uint JFNCNLLOBAA;

	public const int LHIFNNNOGNE = 2;

	private static readonly FieldCodec<uint> JGHEJGBHOFF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PLNLFFCOFFC = new RepeatedField<uint>();

	public const int HHJCFHPNNAI = 3;

	private static readonly MapField<uint, JHDIIKMDBDH>.Codec APIMBAMBAGG = new MapField<uint, JHDIIKMDBDH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JHDIIKMDBDH.IDHIIDONIOL), 26u);

	private readonly MapField<uint, JHDIIKMDBDH> NJHIAOMGEPF = new MapField<uint, JHDIIKMDBDH>();

	public const int OLMLNIBGLCE = 4;

	private static readonly MapField<uint, uint>.Codec DNODOHGDKCL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> LMMHHBOOLHO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AHIEDNENPGF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LMCKFHOGJDO
	{
		get
		{
			return JFNCNLLOBAA;
		}
		set
		{
			JFNCNLLOBAA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FNBBNBMIJLN => PLNLFFCOFFC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JHDIIKMDBDH> AJLDGBIEKIH => NJHIAOMGEPF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> EIDGGLBKLJP => LMMHHBOOLHO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AHIEDNENPGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
		{
			return false;
		}
		if (!PLNLFFCOFFC.Equals(FAGMGGJEEDO.PLNLFFCOFFC))
		{
			return false;
		}
		if (!AJLDGBIEKIH.Equals(FAGMGGJEEDO.AJLDGBIEKIH))
		{
			return false;
		}
		if (!EIDGGLBKLJP.Equals(FAGMGGJEEDO.EIDGGLBKLJP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHIEDNENPGF Clone()
	{
		return new AHIEDNENPGF(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (LMCKFHOGJDO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
		}
		PLNLFFCOFFC.WriteTo(ref PIDKCNDGKEF, JGHEJGBHOFF);
		NJHIAOMGEPF.WriteTo(ref PIDKCNDGKEF, APIMBAMBAGG);
		LMMHHBOOLHO.WriteTo(ref PIDKCNDGKEF, DNODOHGDKCL);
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
		if (LMCKFHOGJDO != 0)
		{
			num ^= LMCKFHOGJDO.GetHashCode();
		}
		num ^= PLNLFFCOFFC.GetHashCode();
		num ^= AJLDGBIEKIH.GetHashCode();
		num ^= EIDGGLBKLJP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AHIEDNENPGF);
	}

	public uint KGGCAEPMFHB()
	{
		return 22140u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AHIEDNENPGF(AHIEDNENPGF FAGMGGJEEDO)
		: this()
	{
		JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
		PLNLFFCOFFC = FAGMGGJEEDO.PLNLFFCOFFC.Clone();
		NJHIAOMGEPF = FAGMGGJEEDO.NJHIAOMGEPF.Clone();
		LMMHHBOOLHO = FAGMGGJEEDO.LMMHHBOOLHO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AHIEDNENPGF()
	{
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
				LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PLNLFFCOFFC.AddEntriesFrom(ref NJLELAOLJLP, JGHEJGBHOFF);
				break;
			case 26u:
				NJHIAOMGEPF.AddEntriesFrom(ref NJLELAOLJLP, APIMBAMBAGG);
				break;
			case 34u:
				LMMHHBOOLHO.AddEntriesFrom(ref NJLELAOLJLP, DNODOHGDKCL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AHIEDNENPGF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
			{
				LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
			}
			PLNLFFCOFFC.Add(FAGMGGJEEDO.PLNLFFCOFFC);
			NJHIAOMGEPF.Add(FAGMGGJEEDO.NJHIAOMGEPF);
			LMMHHBOOLHO.Add(FAGMGGJEEDO.LMMHHBOOLHO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (LMCKFHOGJDO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
		}
		num += PLNLFFCOFFC.CalculateSize(JGHEJGBHOFF);
		num += NJHIAOMGEPF.CalculateSize(APIMBAMBAGG);
		num += LMMHHBOOLHO.CalculateSize(DNODOHGDKCL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
