using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DJKDMEIMOOI : IMessage<DJKDMEIMOOI>, IMessage, IEquatable<DJKDMEIMOOI>, IDeepCloneable<DJKDMEIMOOI>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DJKDMEIMOOI> MMNJJHHIGGP = new MessageParser<DJKDMEIMOOI>(() => new DJKDMEIMOOI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OKMLHDAHKMB = 1;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	public const int DGKFGMBHAKN = 2;

	private uint NMODLCLKJMJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DJKDMEIMOOI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(132);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LPCLHAAFECG
	{
		get
		{
			return NMODLCLKJMJ;
		}
		set
		{
			NMODLCLKJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJKDMEIMOOI Clone()
	{
		return new DJKDMEIMOOI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DJKDMEIMOOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		if (LPCLHAAFECG != FAGMGGJEEDO.LPCLHAAFECG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 12604u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CDLGLPAMBLK.GetHashCode();
		if (LPCLHAAFECG != 0)
		{
			num ^= LPCLHAAFECG.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		if (LPCLHAAFECG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(LPCLHAAFECG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			case 16u:
				LPCLHAAFECG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
		if (LPCLHAAFECG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LPCLHAAFECG);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DJKDMEIMOOI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			if (FAGMGGJEEDO.LPCLHAAFECG != 0)
			{
				LPCLHAAFECG = FAGMGGJEEDO.LPCLHAAFECG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJKDMEIMOOI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DJKDMEIMOOI(DJKDMEIMOOI FAGMGGJEEDO)
		: this()
	{
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		NMODLCLKJMJ = FAGMGGJEEDO.NMODLCLKJMJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJKDMEIMOOI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
