using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KHNCJGKDEIH : IMessage<KHNCJGKDEIH>, IMessage, IEquatable<KHNCJGKDEIH>, IDeepCloneable<KHNCJGKDEIH>, IBufferMessage
{
	private static readonly MessageParser<KHNCJGKDEIH> MMNJJHHIGGP = new MessageParser<KHNCJGKDEIH>(() => new KHNCJGKDEIH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 4;

	private uint BCMPLBCHPBF;

	public const int FMDGPIKOMPE = 2;

	private static readonly MapField<uint, bool>.Codec BCPMDFMGKGF = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> PINJOBDGPBC = new MapField<uint, bool>();

	public const int LLAEEEHOMPF = 1;

	private static readonly FieldCodec<HAGNAHECNKC> BNKLBEICLMC = FieldCodec.ForMessage(10u, HAGNAHECNKC.IDHIIDONIOL);

	private readonly RepeatedField<HAGNAHECNKC> MDCEPJPIAGM = new RepeatedField<HAGNAHECNKC>();

	public const int OGPFDHBFEDF = 3;

	private uint KBGADEJDHAM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KHNCJGKDEIH> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RobotChatReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> JBCHBEDGOPP => PINJOBDGPBC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<HAGNAHECNKC> CKHKCNPHGLN => MDCEPJPIAGM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CFHAKDCANFM
	{
		get
		{
			return KBGADEJDHAM;
		}
		set
		{
			KBGADEJDHAM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KHNCJGKDEIH Clone()
	{
		return new KHNCJGKDEIH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		num ^= JBCHBEDGOPP.GetHashCode();
		num ^= MDCEPJPIAGM.GetHashCode();
		if (CFHAKDCANFM != 0)
		{
			num ^= CFHAKDCANFM.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MDCEPJPIAGM.WriteTo(ref PIDKCNDGKEF, BNKLBEICLMC);
		PINJOBDGPBC.WriteTo(ref PIDKCNDGKEF, BCPMDFMGKGF);
		if (CFHAKDCANFM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CFHAKDCANFM);
		}
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KHNCJGKDEIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			PINJOBDGPBC.Add(FAGMGGJEEDO.PINJOBDGPBC);
			MDCEPJPIAGM.Add(FAGMGGJEEDO.MDCEPJPIAGM);
			if (FAGMGGJEEDO.CFHAKDCANFM != 0)
			{
				CFHAKDCANFM = FAGMGGJEEDO.CFHAKDCANFM;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KHNCJGKDEIH);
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
			case 10u:
				MDCEPJPIAGM.AddEntriesFrom(ref NJLELAOLJLP, BNKLBEICLMC);
				break;
			case 18u:
				PINJOBDGPBC.AddEntriesFrom(ref NJLELAOLJLP, BCPMDFMGKGF);
				break;
			case 24u:
				CFHAKDCANFM = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHNCJGKDEIH()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		num += PINJOBDGPBC.CalculateSize(BCPMDFMGKGF);
		num += MDCEPJPIAGM.CalculateSize(BNKLBEICLMC);
		if (CFHAKDCANFM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CFHAKDCANFM);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHNCJGKDEIH(KHNCJGKDEIH FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		PINJOBDGPBC = FAGMGGJEEDO.PINJOBDGPBC.Clone();
		MDCEPJPIAGM = FAGMGGJEEDO.MDCEPJPIAGM.Clone();
		KBGADEJDHAM = FAGMGGJEEDO.KBGADEJDHAM;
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
	public bool Equals(KHNCJGKDEIH FAGMGGJEEDO)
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
		if (!JBCHBEDGOPP.Equals(FAGMGGJEEDO.JBCHBEDGOPP))
		{
			return false;
		}
		if (!MDCEPJPIAGM.Equals(FAGMGGJEEDO.MDCEPJPIAGM))
		{
			return false;
		}
		if (CFHAKDCANFM != FAGMGGJEEDO.CFHAKDCANFM)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
