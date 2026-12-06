using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PLAKKCAIDHL : IMessage<PLAKKCAIDHL>, IMessage, IEquatable<PLAKKCAIDHL>, IDeepCloneable<PLAKKCAIDHL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PLAKKCAIDHL> MMNJJHHIGGP = new MessageParser<PLAKKCAIDHL>(() => new PLAKKCAIDHL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IEAHLCIAPEL = 1;

	private uint KAFIPENOOAF;

	public const int LOOEMEHOFIF = 2;

	private static readonly FieldCodec<ulong> OCACGECBCJN = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> IDLOOGLINAH = new RepeatedField<ulong>();

	public const int LDELACJEAHH = 3;

	private static readonly FieldCodec<CKNBAEMJBAB> FGLHNFMDNBO = FieldCodec.ForMessage(26u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> HCHMGIIPJAG = new RepeatedField<CKNBAEMJBAB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PLAKKCAIDHL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OIOGIAAKIGN
	{
		get
		{
			return KAFIPENOOAF;
		}
		set
		{
			KAFIPENOOAF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> ILPHFBAEMLG => IDLOOGLINAH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CKNBAEMJBAB> AINLKIFCIBG => HCHMGIIPJAG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIOGIAAKIGN != 0)
		{
			num ^= OIOGIAAKIGN.GetHashCode();
		}
		num ^= IDLOOGLINAH.GetHashCode();
		num ^= HCHMGIIPJAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
			case 8u:
				OIOGIAAKIGN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				IDLOOGLINAH.AddEntriesFrom(ref NJLELAOLJLP, OCACGECBCJN);
				break;
			case 26u:
				HCHMGIIPJAG.AddEntriesFrom(ref NJLELAOLJLP, FGLHNFMDNBO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OIOGIAAKIGN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIOGIAAKIGN);
		}
		num += IDLOOGLINAH.CalculateSize(OCACGECBCJN);
		num += HCHMGIIPJAG.CalculateSize(FGLHNFMDNBO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PLAKKCAIDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIOGIAAKIGN != FAGMGGJEEDO.OIOGIAAKIGN)
		{
			return false;
		}
		if (!IDLOOGLINAH.Equals(FAGMGGJEEDO.IDLOOGLINAH))
		{
			return false;
		}
		if (!HCHMGIIPJAG.Equals(FAGMGGJEEDO.HCHMGIIPJAG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12116u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIOGIAAKIGN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIOGIAAKIGN);
		}
		IDLOOGLINAH.WriteTo(ref PIDKCNDGKEF, OCACGECBCJN);
		HCHMGIIPJAG.WriteTo(ref PIDKCNDGKEF, FGLHNFMDNBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PLAKKCAIDHL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIOGIAAKIGN != 0)
			{
				OIOGIAAKIGN = FAGMGGJEEDO.OIOGIAAKIGN;
			}
			IDLOOGLINAH.Add(FAGMGGJEEDO.IDLOOGLINAH);
			HCHMGIIPJAG.Add(FAGMGGJEEDO.HCHMGIIPJAG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLAKKCAIDHL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PLAKKCAIDHL(PLAKKCAIDHL FAGMGGJEEDO)
		: this()
	{
		KAFIPENOOAF = FAGMGGJEEDO.KAFIPENOOAF;
		IDLOOGLINAH = FAGMGGJEEDO.IDLOOGLINAH.Clone();
		HCHMGIIPJAG = FAGMGGJEEDO.HCHMGIIPJAG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PLAKKCAIDHL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PLAKKCAIDHL Clone()
	{
		return new PLAKKCAIDHL(this);
	}
}
