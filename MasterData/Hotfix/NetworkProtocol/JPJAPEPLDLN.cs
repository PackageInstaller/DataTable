using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JPJAPEPLDLN : IMessage<JPJAPEPLDLN>, IMessage, IEquatable<JPJAPEPLDLN>, IDeepCloneable<JPJAPEPLDLN>, IBufferMessage
{
	private static readonly MessageParser<JPJAPEPLDLN> MMNJJHHIGGP = new MessageParser<JPJAPEPLDLN>(() => new JPJAPEPLDLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int ODBGDIFLLFF = 2;

	private long HBIBAJGOENO;

	public const int NNJKPJKPNOC = 4;

	private static readonly FieldCodec<FADGOELMKNG> FGILFNKNHIP = FieldCodec.ForMessage(34u, FADGOELMKNG.IDHIIDONIOL);

	private readonly RepeatedField<FADGOELMKNG> EIDJDBKMGAN = new RepeatedField<FADGOELMKNG>();

	public const int IDNLAFJOFNE = 5;

	private static readonly FieldCodec<uint> IFNHKDJMEAJ = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KEMDLFAEMDO = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JPJAPEPLDLN> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventEndlessTowerReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long HJOKEPJPFPD
	{
		get
		{
			return HBIBAJGOENO;
		}
		set
		{
			HBIBAJGOENO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FADGOELMKNG> OCAHJKLPGKK => EIDJDBKMGAN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> JKBICMBJBNH => KEMDLFAEMDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPJAPEPLDLN Clone()
	{
		return new JPJAPEPLDLN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPJAPEPLDLN()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (HJOKEPJPFPD != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(HJOKEPJPFPD);
		}
		num += EIDJDBKMGAN.CalculateSize(FGILFNKNHIP);
		num += KEMDLFAEMDO.CalculateSize(IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (HJOKEPJPFPD != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(HJOKEPJPFPD);
		}
		EIDJDBKMGAN.WriteTo(ref PIDKCNDGKEF, FGILFNKNHIP);
		KEMDLFAEMDO.WriteTo(ref PIDKCNDGKEF, IFNHKDJMEAJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public JPJAPEPLDLN(JPJAPEPLDLN FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		HBIBAJGOENO = FAGMGGJEEDO.HBIBAJGOENO;
		EIDJDBKMGAN = FAGMGGJEEDO.EIDJDBKMGAN.Clone();
		KEMDLFAEMDO = FAGMGGJEEDO.KEMDLFAEMDO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (HJOKEPJPFPD != 0L)
		{
			num ^= HJOKEPJPFPD.GetHashCode();
		}
		num ^= EIDJDBKMGAN.GetHashCode();
		num ^= KEMDLFAEMDO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPJAPEPLDLN);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPJAPEPLDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (HJOKEPJPFPD != FAGMGGJEEDO.HJOKEPJPFPD)
		{
			return false;
		}
		if (!EIDJDBKMGAN.Equals(FAGMGGJEEDO.EIDJDBKMGAN))
		{
			return false;
		}
		if (!KEMDLFAEMDO.Equals(FAGMGGJEEDO.KEMDLFAEMDO))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				HJOKEPJPFPD = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				EIDJDBKMGAN.AddEntriesFrom(ref NJLELAOLJLP, FGILFNKNHIP);
				break;
			case 40u:
			case 42u:
				KEMDLFAEMDO.AddEntriesFrom(ref NJLELAOLJLP, IFNHKDJMEAJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JPJAPEPLDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.HJOKEPJPFPD != 0L)
			{
				HJOKEPJPFPD = FAGMGGJEEDO.HJOKEPJPFPD;
			}
			EIDJDBKMGAN.Add(FAGMGGJEEDO.EIDJDBKMGAN);
			KEMDLFAEMDO.Add(FAGMGGJEEDO.KEMDLFAEMDO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
