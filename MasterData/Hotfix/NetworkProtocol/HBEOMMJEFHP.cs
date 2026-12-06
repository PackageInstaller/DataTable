using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HBEOMMJEFHP : IMessage<HBEOMMJEFHP>, IMessage, IEquatable<HBEOMMJEFHP>, IDeepCloneable<HBEOMMJEFHP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HBEOMMJEFHP> MMNJJHHIGGP = new MessageParser<HBEOMMJEFHP>(() => new HBEOMMJEFHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LIJGGEGJANO = 1;

	private int HGPEKBFNPLL;

	public const int CDCIICGFHAC = 2;

	private static readonly MapField<uint, uint>.Codec FOEJJFPODAD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> FLKBLCADFFD = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HBEOMMJEFHP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(113);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int BNGGGICOKPO
	{
		get
		{
			return HGPEKBFNPLL;
		}
		set
		{
			HGPEKBFNPLL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> ACCKFBHMHNN => FLKBLCADFFD;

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
				BNGGGICOKPO = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				FLKBLCADFFD.AddEntriesFrom(ref NJLELAOLJLP, FOEJJFPODAD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BNGGGICOKPO != 0)
		{
			num ^= BNGGGICOKPO.GetHashCode();
		}
		num ^= ACCKFBHMHNN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HBEOMMJEFHP Clone()
	{
		return new HBEOMMJEFHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HBEOMMJEFHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BNGGGICOKPO != 0)
			{
				BNGGGICOKPO = FAGMGGJEEDO.BNGGGICOKPO;
			}
			FLKBLCADFFD.Add(FAGMGGJEEDO.FLKBLCADFFD);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBEOMMJEFHP()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BNGGGICOKPO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(BNGGGICOKPO);
		}
		FLKBLCADFFD.WriteTo(ref PIDKCNDGKEF, FOEJJFPODAD);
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HBEOMMJEFHP);
	}

	public uint KGGCAEPMFHB()
	{
		return 26021u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HBEOMMJEFHP(HBEOMMJEFHP FAGMGGJEEDO)
		: this()
	{
		HGPEKBFNPLL = FAGMGGJEEDO.HGPEKBFNPLL;
		FLKBLCADFFD = FAGMGGJEEDO.FLKBLCADFFD.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HBEOMMJEFHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BNGGGICOKPO != FAGMGGJEEDO.BNGGGICOKPO)
		{
			return false;
		}
		if (!ACCKFBHMHNN.Equals(FAGMGGJEEDO.ACCKFBHMHNN))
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
		if (BNGGGICOKPO != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BNGGGICOKPO);
		}
		num += FLKBLCADFFD.CalculateSize(FOEJJFPODAD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
