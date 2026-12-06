using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class LPMCCMKHJHE : IMessage<LPMCCMKHJHE>, IMessage, IEquatable<LPMCCMKHJHE>, IDeepCloneable<LPMCCMKHJHE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<LPMCCMKHJHE> MMNJJHHIGGP = new MessageParser<LPMCCMKHJHE>(() => new LPMCCMKHJHE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HJBJNINBLDH = 1;

	private uint CKJADDOFCEI;

	public const int FDKHLMIMDFN = 2;

	private ulong KNMOEHPGIFE;

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int KFNENIJEKEM = 4;

	private static readonly MapField<uint, uint>.Codec HNOOCCEGIDM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> BEPDLNODGLL = new MapField<uint, uint>();

	public const int OIACHKLOIMP = 5;

	private static readonly FieldCodec<uint> EBDBIBEKGCK = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KNPIOKBIEJD = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LPMCCMKHJHE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FFEKGHBPMJC
	{
		get
		{
			return CKJADDOFCEI;
		}
		set
		{
			CKJADDOFCEI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public MapField<uint, uint> BNMLADOLKFO => BEPDLNODGLL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DJNGLPLAJHI => KNPIOKBIEJD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LPMCCMKHJHE);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11117u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FFEKGHBPMJC != 0)
		{
			num ^= FFEKGHBPMJC.GetHashCode();
		}
		if (NIGNAOPNOIE != 0L)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		num ^= BNMLADOLKFO.GetHashCode();
		num ^= KNPIOKBIEJD.GetHashCode();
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
				FFEKGHBPMJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt64();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				BEPDLNODGLL.AddEntriesFrom(ref NJLELAOLJLP, HNOOCCEGIDM);
				break;
			case 40u:
			case 42u:
				KNPIOKBIEJD.AddEntriesFrom(ref NJLELAOLJLP, EBDBIBEKGCK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FFEKGHBPMJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFEKGHBPMJC);
		}
		if (NIGNAOPNOIE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(NIGNAOPNOIE);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		num += BEPDLNODGLL.CalculateSize(HNOOCCEGIDM);
		num += KNPIOKBIEJD.CalculateSize(EBDBIBEKGCK);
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
		if (FFEKGHBPMJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FFEKGHBPMJC);
		}
		if (NIGNAOPNOIE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt64(NIGNAOPNOIE);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		BEPDLNODGLL.WriteTo(ref PIDKCNDGKEF, HNOOCCEGIDM);
		KNPIOKBIEJD.WriteTo(ref PIDKCNDGKEF, EBDBIBEKGCK);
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
	public bool Equals(LPMCCMKHJHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FFEKGHBPMJC != FAGMGGJEEDO.FFEKGHBPMJC)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (!BNMLADOLKFO.Equals(FAGMGGJEEDO.BNMLADOLKFO))
		{
			return false;
		}
		if (!KNPIOKBIEJD.Equals(FAGMGGJEEDO.KNPIOKBIEJD))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LPMCCMKHJHE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FFEKGHBPMJC != 0)
			{
				FFEKGHBPMJC = FAGMGGJEEDO.FFEKGHBPMJC;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0L)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
			BEPDLNODGLL.Add(FAGMGGJEEDO.BEPDLNODGLL);
			KNPIOKBIEJD.Add(FAGMGGJEEDO.KNPIOKBIEJD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPMCCMKHJHE(LPMCCMKHJHE FAGMGGJEEDO)
		: this()
	{
		CKJADDOFCEI = FAGMGGJEEDO.CKJADDOFCEI;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		BEPDLNODGLL = FAGMGGJEEDO.BEPDLNODGLL.Clone();
		KNPIOKBIEJD = FAGMGGJEEDO.KNPIOKBIEJD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LPMCCMKHJHE Clone()
	{
		return new LPMCCMKHJHE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LPMCCMKHJHE()
	{
	}
}
