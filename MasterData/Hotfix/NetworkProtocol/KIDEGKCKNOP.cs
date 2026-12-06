using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KIDEGKCKNOP : IMessage<KIDEGKCKNOP>, IMessage, IEquatable<KIDEGKCKNOP>, IDeepCloneable<KIDEGKCKNOP>, IBufferMessage
{
	private static readonly MessageParser<KIDEGKCKNOP> MMNJJHHIGGP = new MessageParser<KIDEGKCKNOP>(() => new KIDEGKCKNOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IFDGBIKAIDP = 1;

	private uint ECGNGHNHPJI;

	public const int JJGNCFOENJC = 2;

	private long KFFMFAAPMEB;

	public const int AFGMHBGNJGJ = 3;

	private static readonly FieldCodec<BNDOBNBJFBP> DBKPEEBAODP = FieldCodec.ForMessage(26u, BNDOBNBJFBP.IDHIIDONIOL);

	private readonly RepeatedField<BNDOBNBJFBP> PFKMENHJJGC = new RepeatedField<BNDOBNBJFBP>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KIDEGKCKNOP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovCombatReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BOEJKPDMCBH
	{
		get
		{
			return ECGNGHNHPJI;
		}
		set
		{
			ECGNGHNHPJI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long IBNGMANAFFF
	{
		get
		{
			return KFFMFAAPMEB;
		}
		set
		{
			KFFMFAAPMEB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BNDOBNBJFBP> GPHDCFACILF => PFKMENHJJGC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KIDEGKCKNOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
			{
				BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
			}
			if (FAGMGGJEEDO.IBNGMANAFFF != 0L)
			{
				IBNGMANAFFF = FAGMGGJEEDO.IBNGMANAFFF;
			}
			PFKMENHJJGC.Add(FAGMGGJEEDO.PFKMENHJJGC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KIDEGKCKNOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
		{
			return false;
		}
		if (IBNGMANAFFF != FAGMGGJEEDO.IBNGMANAFFF)
		{
			return false;
		}
		if (!PFKMENHJJGC.Equals(FAGMGGJEEDO.PFKMENHJJGC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BOEJKPDMCBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
		}
		if (IBNGMANAFFF != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IBNGMANAFFF);
		}
		num += PFKMENHJJGC.CalculateSize(DBKPEEBAODP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KIDEGKCKNOP);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOEJKPDMCBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
		}
		if (IBNGMANAFFF != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(IBNGMANAFFF);
		}
		PFKMENHJJGC.WriteTo(ref PIDKCNDGKEF, DBKPEEBAODP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public KIDEGKCKNOP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIDEGKCKNOP(KIDEGKCKNOP FAGMGGJEEDO)
		: this()
	{
		ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
		KFFMFAAPMEB = FAGMGGJEEDO.KFFMFAAPMEB;
		PFKMENHJJGC = FAGMGGJEEDO.PFKMENHJJGC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				IBNGMANAFFF = NJLELAOLJLP.ReadInt64();
				break;
			case 26u:
				PFKMENHJJGC.AddEntriesFrom(ref NJLELAOLJLP, DBKPEEBAODP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KIDEGKCKNOP Clone()
	{
		return new KIDEGKCKNOP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOEJKPDMCBH != 0)
		{
			num ^= BOEJKPDMCBH.GetHashCode();
		}
		if (IBNGMANAFFF != 0L)
		{
			num ^= IBNGMANAFFF.GetHashCode();
		}
		num ^= PFKMENHJJGC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
