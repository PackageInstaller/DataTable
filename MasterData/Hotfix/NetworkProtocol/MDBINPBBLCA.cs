using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MDBINPBBLCA : IMessage<MDBINPBBLCA>, IMessage, IEquatable<MDBINPBBLCA>, IDeepCloneable<MDBINPBBLCA>, IBufferMessage
{
	private static readonly MessageParser<MDBINPBBLCA> MMNJJHHIGGP = new MessageParser<MDBINPBBLCA>(() => new MDBINPBBLCA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private long NAJBBPEDLOM;

	public const int HDGEJIKBAFB = 2;

	private uint BOHEOLMNBFB;

	public const int BANLADMLDAP = 3;

	private static readonly FieldCodec<DJFHBGFDMKJ> BBEEEGMGOND = FieldCodec.ForMessage(26u, DJFHBGFDMKJ.IDHIIDONIOL);

	private readonly RepeatedField<DJFHBGFDMKJ> KLOFMIDCCFA = new RepeatedField<DJFHBGFDMKJ>();

	public const int PCKLJFINPFC = 4;

	private static readonly MapField<int, int>.Codec CGKIMGNOCFA = new MapField<int, int>.Codec(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> CFCBCIHMGJO = new MapField<int, int>();

	public const int CFCKFKEIHOK = 5;

	private static readonly FieldCodec<uint> PGGOPPFGELH = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> DBCIAABINIP = new RepeatedField<uint>();

	public const int IMKHJDLJJOA = 6;

	private int AMHDGPMMEFH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<MDBINPBBLCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DPPGABCPGDH.AJBGJDMNCDO.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MHJJDFIJHEK
	{
		get
		{
			return BOHEOLMNBFB;
		}
		set
		{
			BOHEOLMNBFB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DJFHBGFDMKJ> HBIMIOOGKMF => KLOFMIDCCFA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> POBKJLPPEFL => CFCBCIHMGJO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EJDJJAOGPIC => DBCIAABINIP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HPMLIOLJFFH
	{
		get
		{
			return AMHDGPMMEFH;
		}
		set
		{
			AMHDGPMMEFH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(BJHIGAPDGBP);
		}
		if (MHJJDFIJHEK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MHJJDFIJHEK);
		}
		KLOFMIDCCFA.WriteTo(ref PIDKCNDGKEF, BBEEEGMGOND);
		CFCBCIHMGJO.WriteTo(ref PIDKCNDGKEF, CGKIMGNOCFA);
		DBCIAABINIP.WriteTo(ref PIDKCNDGKEF, PGGOPPFGELH);
		if (HPMLIOLJFFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteInt32(HPMLIOLJFFH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MDBINPBBLCA()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MDBINPBBLCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MHJJDFIJHEK != 0)
			{
				MHJJDFIJHEK = FAGMGGJEEDO.MHJJDFIJHEK;
			}
			KLOFMIDCCFA.Add(FAGMGGJEEDO.KLOFMIDCCFA);
			CFCBCIHMGJO.Add(FAGMGGJEEDO.CFCBCIHMGJO);
			DBCIAABINIP.Add(FAGMGGJEEDO.DBCIAABINIP);
			if (FAGMGGJEEDO.HPMLIOLJFFH != 0)
			{
				HPMLIOLJFFH = FAGMGGJEEDO.HPMLIOLJFFH;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MHJJDFIJHEK != 0)
		{
			num ^= MHJJDFIJHEK.GetHashCode();
		}
		num ^= KLOFMIDCCFA.GetHashCode();
		num ^= POBKJLPPEFL.GetHashCode();
		num ^= DBCIAABINIP.GetHashCode();
		if (HPMLIOLJFFH != 0)
		{
			num ^= HPMLIOLJFFH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDBINPBBLCA Clone()
	{
		return new MDBINPBBLCA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MDBINPBBLCA(MDBINPBBLCA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BOHEOLMNBFB = FAGMGGJEEDO.BOHEOLMNBFB;
		KLOFMIDCCFA = FAGMGGJEEDO.KLOFMIDCCFA.Clone();
		CFCBCIHMGJO = FAGMGGJEEDO.CFCBCIHMGJO.Clone();
		DBCIAABINIP = FAGMGGJEEDO.DBCIAABINIP.Clone();
		AMHDGPMMEFH = FAGMGGJEEDO.AMHDGPMMEFH;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BJHIGAPDGBP);
		}
		if (MHJJDFIJHEK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MHJJDFIJHEK);
		}
		num += KLOFMIDCCFA.CalculateSize(BBEEEGMGOND);
		num += CFCBCIHMGJO.CalculateSize(CGKIMGNOCFA);
		num += DBCIAABINIP.CalculateSize(PGGOPPFGELH);
		if (HPMLIOLJFFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HPMLIOLJFFH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MDBINPBBLCA);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				MHJJDFIJHEK = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				KLOFMIDCCFA.AddEntriesFrom(ref NJLELAOLJLP, BBEEEGMGOND);
				break;
			case 34u:
				CFCBCIHMGJO.AddEntriesFrom(ref NJLELAOLJLP, CGKIMGNOCFA);
				break;
			case 40u:
			case 42u:
				DBCIAABINIP.AddEntriesFrom(ref NJLELAOLJLP, PGGOPPFGELH);
				break;
			case 48u:
				HPMLIOLJFFH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(MDBINPBBLCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (MHJJDFIJHEK != FAGMGGJEEDO.MHJJDFIJHEK)
		{
			return false;
		}
		if (!KLOFMIDCCFA.Equals(FAGMGGJEEDO.KLOFMIDCCFA))
		{
			return false;
		}
		if (!POBKJLPPEFL.Equals(FAGMGGJEEDO.POBKJLPPEFL))
		{
			return false;
		}
		if (!DBCIAABINIP.Equals(FAGMGGJEEDO.DBCIAABINIP))
		{
			return false;
		}
		if (HPMLIOLJFFH != FAGMGGJEEDO.HPMLIOLJFFH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
