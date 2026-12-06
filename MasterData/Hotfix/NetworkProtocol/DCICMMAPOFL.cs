using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DCICMMAPOFL : IMessage<DCICMMAPOFL>, IMessage, IEquatable<DCICMMAPOFL>, IDeepCloneable<DCICMMAPOFL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DCICMMAPOFL> MMNJJHHIGGP = new MessageParser<DCICMMAPOFL>(() => new DCICMMAPOFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JLIALFANFIH = 1;

	private uint OLGEBNIFGMM;

	public const int NHKKNJBDNEC = 2;

	private static readonly FieldCodec<uint> DKPKGCLBDDF = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> BBLDHDLCNHG = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DCICMMAPOFL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPJCOJKLLMD
	{
		get
		{
			return OLGEBNIFGMM;
		}
		set
		{
			OLGEBNIFGMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> MJGPKJOKKMB => BBLDHDLCNHG;

	public uint KGGCAEPMFHB()
	{
		return 23206u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DCICMMAPOFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BPJCOJKLLMD != FAGMGGJEEDO.BPJCOJKLLMD)
		{
			return false;
		}
		if (!BBLDHDLCNHG.Equals(FAGMGGJEEDO.BBLDHDLCNHG))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCICMMAPOFL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BPJCOJKLLMD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BPJCOJKLLMD);
		}
		BBLDHDLCNHG.WriteTo(ref PIDKCNDGKEF, DKPKGCLBDDF);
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
	public void MergeFrom(DCICMMAPOFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BPJCOJKLLMD != 0)
			{
				BPJCOJKLLMD = FAGMGGJEEDO.BPJCOJKLLMD;
			}
			BBLDHDLCNHG.Add(FAGMGGJEEDO.BBLDHDLCNHG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DCICMMAPOFL Clone()
	{
		return new DCICMMAPOFL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BPJCOJKLLMD != 0)
		{
			num ^= BPJCOJKLLMD.GetHashCode();
		}
		num ^= BBLDHDLCNHG.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BPJCOJKLLMD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPJCOJKLLMD);
		}
		num += BBLDHDLCNHG.CalculateSize(DKPKGCLBDDF);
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCICMMAPOFL);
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
				BPJCOJKLLMD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				BBLDHDLCNHG.AddEntriesFrom(ref NJLELAOLJLP, DKPKGCLBDDF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DCICMMAPOFL(DCICMMAPOFL FAGMGGJEEDO)
		: this()
	{
		OLGEBNIFGMM = FAGMGGJEEDO.OLGEBNIFGMM;
		BBLDHDLCNHG = FAGMGGJEEDO.BBLDHDLCNHG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
