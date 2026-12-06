using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OFNIGEHPCFI : IMessage<OFNIGEHPCFI>, IMessage, IEquatable<OFNIGEHPCFI>, IDeepCloneable<OFNIGEHPCFI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<OFNIGEHPCFI> MMNJJHHIGGP = new MessageParser<OFNIGEHPCFI>(() => new OFNIGEHPCFI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIADNHMBMGA = 1;

	private bool PPBBIBNBKCF;

	public const int LOOEMEHOFIF = 2;

	private static readonly FieldCodec<ulong> OCACGECBCJN = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> IDLOOGLINAH = new RepeatedField<ulong>();

	public const int LDELACJEAHH = 3;

	private static readonly FieldCodec<CKNBAEMJBAB> FGLHNFMDNBO = FieldCodec.ForMessage(26u, CKNBAEMJBAB.IDHIIDONIOL);

	private readonly RepeatedField<CKNBAEMJBAB> HCHMGIIPJAG = new RepeatedField<CKNBAEMJBAB>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<OFNIGEHPCFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(14);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DKLPOPFPKMI
	{
		get
		{
			return PPBBIBNBKCF;
		}
		set
		{
			PPBBIBNBKCF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> ILPHFBAEMLG => IDLOOGLINAH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<CKNBAEMJBAB> AINLKIFCIBG => HCHMGIIPJAG;

	public uint KGGCAEPMFHB()
	{
		return 12110u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OFNIGEHPCFI(OFNIGEHPCFI FAGMGGJEEDO)
		: this()
	{
		PPBBIBNBKCF = FAGMGGJEEDO.PPBBIBNBKCF;
		IDLOOGLINAH = FAGMGGJEEDO.IDLOOGLINAH.Clone();
		HCHMGIIPJAG = FAGMGGJEEDO.HCHMGIIPJAG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(OFNIGEHPCFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.DKLPOPFPKMI)
			{
				DKLPOPFPKMI = FAGMGGJEEDO.DKLPOPFPKMI;
			}
			IDLOOGLINAH.Add(FAGMGGJEEDO.IDLOOGLINAH);
			HCHMGIIPJAG.Add(FAGMGGJEEDO.HCHMGIIPJAG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (DKLPOPFPKMI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(DKLPOPFPKMI);
		}
		IDLOOGLINAH.WriteTo(ref PIDKCNDGKEF, OCACGECBCJN);
		HCHMGIIPJAG.WriteTo(ref PIDKCNDGKEF, FGLHNFMDNBO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (DKLPOPFPKMI)
		{
			num += 2;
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFNIGEHPCFI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public bool Equals(OFNIGEHPCFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (DKLPOPFPKMI != FAGMGGJEEDO.DKLPOPFPKMI)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OFNIGEHPCFI Clone()
	{
		return new OFNIGEHPCFI(this);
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
			case 8u:
				DKLPOPFPKMI = NJLELAOLJLP.ReadBool();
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
	public OFNIGEHPCFI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (DKLPOPFPKMI)
		{
			num ^= DKLPOPFPKMI.GetHashCode();
		}
		num ^= IDLOOGLINAH.GetHashCode();
		num ^= HCHMGIIPJAG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
