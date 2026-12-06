using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AAHLAIHKOOP : IMessage<AAHLAIHKOOP>, IMessage, IEquatable<AAHLAIHKOOP>, IDeepCloneable<AAHLAIHKOOP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AAHLAIHKOOP> MMNJJHHIGGP = new MessageParser<AAHLAIHKOOP>(() => new AAHLAIHKOOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OONAOIIMBDB = 3;

	private long ICHOMKDFNLI;

	public const int JPJGMKPMCFB = 4;

	private bool DBGIFFDLGML;

	public const int AKKEFFMBFKG = 1;

	private uint PPGIDNMIKCH;

	public const int LKPBJFDBGIJ = 2;

	private static readonly MapField<uint, uint>.Codec LOGPEKHBDLM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BBNALJPIKLN = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AAHLAIHKOOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NIHNJNIKMHE
	{
		get
		{
			return ICHOMKDFNLI;
		}
		set
		{
			ICHOMKDFNLI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool LJHKDMHGAMB
	{
		get
		{
			return DBGIFFDLGML;
		}
		set
		{
			DBGIFFDLGML = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLLGIOPEADJ
	{
		get
		{
			return PPGIDNMIKCH;
		}
		set
		{
			PPGIDNMIKCH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NNLNCDFHMCM => BBNALJPIKLN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BLLGIOPEADJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BLLGIOPEADJ);
		}
		BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, LOGPEKHBDLM);
		if (NIHNJNIKMHE != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(NIHNJNIKMHE);
		}
		if (LJHKDMHGAMB)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LJHKDMHGAMB);
		}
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
	public int CalculateSize()
	{
		int num = 0;
		if (NIHNJNIKMHE != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NIHNJNIKMHE);
		}
		if (LJHKDMHGAMB)
		{
			num += 2;
		}
		if (BLLGIOPEADJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLLGIOPEADJ);
		}
		num += BBNALJPIKLN.CalculateSize(LOGPEKHBDLM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				BLLGIOPEADJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, LOGPEKHBDLM);
				break;
			case 24u:
				NIHNJNIKMHE = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				LJHKDMHGAMB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AAHLAIHKOOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIHNJNIKMHE != FAGMGGJEEDO.NIHNJNIKMHE)
		{
			return false;
		}
		if (LJHKDMHGAMB != FAGMGGJEEDO.LJHKDMHGAMB)
		{
			return false;
		}
		if (BLLGIOPEADJ != FAGMGGJEEDO.BLLGIOPEADJ)
		{
			return false;
		}
		if (!NNLNCDFHMCM.Equals(FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIHNJNIKMHE != 0L)
		{
			num ^= NIHNJNIKMHE.GetHashCode();
		}
		if (LJHKDMHGAMB)
		{
			num ^= LJHKDMHGAMB.GetHashCode();
		}
		if (BLLGIOPEADJ != 0)
		{
			num ^= BLLGIOPEADJ.GetHashCode();
		}
		num ^= NNLNCDFHMCM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 11507u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AAHLAIHKOOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NIHNJNIKMHE != 0L)
			{
				NIHNJNIKMHE = FAGMGGJEEDO.NIHNJNIKMHE;
			}
			if (FAGMGGJEEDO.LJHKDMHGAMB)
			{
				LJHKDMHGAMB = FAGMGGJEEDO.LJHKDMHGAMB;
			}
			if (FAGMGGJEEDO.BLLGIOPEADJ != 0)
			{
				BLLGIOPEADJ = FAGMGGJEEDO.BLLGIOPEADJ;
			}
			BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAHLAIHKOOP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AAHLAIHKOOP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AAHLAIHKOOP(AAHLAIHKOOP FAGMGGJEEDO)
		: this()
	{
		ICHOMKDFNLI = FAGMGGJEEDO.ICHOMKDFNLI;
		DBGIFFDLGML = FAGMGGJEEDO.DBGIFFDLGML;
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAHLAIHKOOP Clone()
	{
		return new AAHLAIHKOOP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
