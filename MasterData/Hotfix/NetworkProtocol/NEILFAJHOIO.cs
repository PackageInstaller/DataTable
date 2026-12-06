using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class NEILFAJHOIO : IMessage<NEILFAJHOIO>, IMessage, IEquatable<NEILFAJHOIO>, IDeepCloneable<NEILFAJHOIO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<NEILFAJHOIO> MMNJJHHIGGP = new MessageParser<NEILFAJHOIO>(() => new NEILFAJHOIO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JPJGMKPMCFB = 4;

	private bool DBGIFFDLGML;

	public const int AKKEFFMBFKG = 1;

	private uint PPGIDNMIKCH;

	public const int LKPBJFDBGIJ = 2;

	private static readonly MapField<uint, uint>.Codec LOGPEKHBDLM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> BBNALJPIKLN = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NEILFAJHOIO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpHighReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NNLNCDFHMCM => BBNALJPIKLN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NEILFAJHOIO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEILFAJHOIO(NEILFAJHOIO FAGMGGJEEDO)
		: this()
	{
		DBGIFFDLGML = FAGMGGJEEDO.DBGIFFDLGML;
		PPGIDNMIKCH = FAGMGGJEEDO.PPGIDNMIKCH;
		BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NEILFAJHOIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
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

	public uint KGGCAEPMFHB()
	{
		return 20106u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NEILFAJHOIO()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NEILFAJHOIO Clone()
	{
		return new NEILFAJHOIO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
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
			case 32u:
				LJHKDMHGAMB = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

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
	public override int GetHashCode()
	{
		int num = 1;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NEILFAJHOIO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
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
}
