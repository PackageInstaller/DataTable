using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGGGDLBGBOA : IMessage<JGGGDLBGBOA>, IMessage, IEquatable<JGGGDLBGBOA>, IDeepCloneable<JGGGDLBGBOA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGGGDLBGBOA> MMNJJHHIGGP = new MessageParser<JGGGDLBGBOA>(() => new JGGGDLBGBOA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int APIBCBIAAGK = 2;

	private uint FGFGGBCJABB;

	public const int LJGGHNHHPIM = 3;

	private uint HJEGDGOMLNL;

	public const int LKJGILAMFOC = 4;

	private static readonly FieldCodec<uint> NJOKCHMOFCF = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CKJEJLJDIGJ = new RepeatedField<uint>();

	public const int CNIKMCPJPDC = 5;

	private uint GHANMPCNLEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGGGDLBGBOA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(37);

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
	public uint DIBGGMDKABI
	{
		get
		{
			return FGFGGBCJABB;
		}
		set
		{
			FGFGGBCJABB = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DCNPFHNDPMN => CKJEJLJDIGJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22077u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGGGDLBGBOA);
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DIBGGMDKABI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GKCIGCHBGCD = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGGGDLBGBOA Clone()
	{
		return new JGGGDLBGBOA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JGGGDLBGBOA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.DIBGGMDKABI != 0)
			{
				DIBGGMDKABI = FAGMGGJEEDO.DIBGGMDKABI;
			}
			if (FAGMGGJEEDO.GKCIGCHBGCD != 0)
			{
				GKCIGCHBGCD = FAGMGGJEEDO.GKCIGCHBGCD;
			}
			CKJEJLJDIGJ.Add(FAGMGGJEEDO.CKJEJLJDIGJ);
			if (FAGMGGJEEDO.FLHGPCNCBDJ != 0)
			{
				FLHGPCNCBDJ = FAGMGGJEEDO.FLHGPCNCBDJ;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (DIBGGMDKABI != 0)
		{
			num ^= DIBGGMDKABI.GetHashCode();
		}
		if (GKCIGCHBGCD != 0)
		{
			num ^= GKCIGCHBGCD.GetHashCode();
		}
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
	public bool Equals(JGGGDLBGBOA FAGMGGJEEDO)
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
		if (DIBGGMDKABI != FAGMGGJEEDO.DIBGGMDKABI)
		{
			return false;
		}
		if (GKCIGCHBGCD != FAGMGGJEEDO.GKCIGCHBGCD)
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (DIBGGMDKABI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DIBGGMDKABI);
		}
		if (GKCIGCHBGCD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GKCIGCHBGCD);
		}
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGGDLBGBOA(JGGGDLBGBOA FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		FGFGGBCJABB = FAGMGGJEEDO.FGFGGBCJABB;
		HJEGDGOMLNL = FAGMGGJEEDO.HJEGDGOMLNL;
		CKJEJLJDIGJ = FAGMGGJEEDO.CKJEJLJDIGJ.Clone();
		GHANMPCNLEG = FAGMGGJEEDO.GHANMPCNLEG;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGGGDLBGBOA()
	{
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
		if (DIBGGMDKABI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DIBGGMDKABI);
		}
		if (GKCIGCHBGCD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GKCIGCHBGCD);
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
