using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class EMCLHOOCEKI : IMessage<EMCLHOOCEKI>, IMessage, IEquatable<EMCLHOOCEKI>, IDeepCloneable<EMCLHOOCEKI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<EMCLHOOCEKI> MMNJJHHIGGP = new MessageParser<EMCLHOOCEKI>(() => new EMCLHOOCEKI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int LJGGHNHHPIM = 2;

	private uint HJEGDGOMLNL;

	public const int APIBCBIAAGK = 3;

	private static readonly FieldCodec<uint> LLBPJCABHPG = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FGFGGBCJABB = new RepeatedField<uint>();

	public const int LKJGILAMFOC = 4;

	private static readonly FieldCodec<uint> NJOKCHMOFCF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CKJEJLJDIGJ = new RepeatedField<uint>();

	public const int CNIKMCPJPDC = 5;

	private uint GHANMPCNLEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<EMCLHOOCEKI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(103);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GKCIGCHBGCD
	{
		get
		{
			return HJEGDGOMLNL;
		}
		set
		{
			HJEGDGOMLNL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DIBGGMDKABI => FGFGGBCJABB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DCNPFHNDPMN => CKJEJLJDIGJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLHGPCNCBDJ
	{
		get
		{
			return GHANMPCNLEG;
		}
		set
		{
			GHANMPCNLEG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(EMCLHOOCEKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (GKCIGCHBGCD != FAGMGGJEEDO.GKCIGCHBGCD)
		{
			return false;
		}
		if (!FGFGGBCJABB.Equals(FAGMGGJEEDO.FGFGGBCJABB))
		{
			return false;
		}
		if (!CKJEJLJDIGJ.Equals(FAGMGGJEEDO.CKJEJLJDIGJ))
		{
			return false;
		}
		if (FLHGPCNCBDJ != FAGMGGJEEDO.FLHGPCNCBDJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (GKCIGCHBGCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GKCIGCHBGCD);
		}
		FGFGGBCJABB.WriteTo(ref PIDKCNDGKEF, LLBPJCABHPG);
		CKJEJLJDIGJ.WriteTo(ref PIDKCNDGKEF, NJOKCHMOFCF);
		if (FLHGPCNCBDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FLHGPCNCBDJ);
		}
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
			case 8u:
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				GKCIGCHBGCD = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				FGFGGBCJABB.AddEntriesFrom(ref NJLELAOLJLP, LLBPJCABHPG);
				break;
			case 32u:
			case 34u:
				CKJEJLJDIGJ.AddEntriesFrom(ref NJLELAOLJLP, NJOKCHMOFCF);
				break;
			case 40u:
				FLHGPCNCBDJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCLHOOCEKI Clone()
	{
		return new EMCLHOOCEKI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (GKCIGCHBGCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCIGCHBGCD);
		}
		num += FGFGGBCJABB.CalculateSize(LLBPJCABHPG);
		num += CKJEJLJDIGJ.CalculateSize(NJOKCHMOFCF);
		if (FLHGPCNCBDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLHGPCNCBDJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11177u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMCLHOOCEKI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCLHOOCEKI()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EMCLHOOCEKI(EMCLHOOCEKI FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		HJEGDGOMLNL = FAGMGGJEEDO.HJEGDGOMLNL;
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB.Clone();
		CKJEJLJDIGJ = FAGMGGJEEDO.CKJEJLJDIGJ.Clone();
		GHANMPCNLEG = FAGMGGJEEDO.GHANMPCNLEG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EMCLHOOCEKI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.GKCIGCHBGCD != 0)
			{
				GKCIGCHBGCD = FAGMGGJEEDO.GKCIGCHBGCD;
			}
			FGFGGBCJABB.Add(FAGMGGJEEDO.FGFGGBCJABB);
			CKJEJLJDIGJ.Add(FAGMGGJEEDO.CKJEJLJDIGJ);
			if (FAGMGGJEEDO.FLHGPCNCBDJ != 0)
			{
				FLHGPCNCBDJ = FAGMGGJEEDO.FLHGPCNCBDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (GKCIGCHBGCD != 0)
		{
			num ^= GKCIGCHBGCD.GetHashCode();
		}
		num ^= FGFGGBCJABB.GetHashCode();
		num ^= CKJEJLJDIGJ.GetHashCode();
		if (FLHGPCNCBDJ != 0)
		{
			num ^= FLHGPCNCBDJ.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
