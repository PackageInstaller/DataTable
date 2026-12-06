using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JOCEDONEGPP : IMessage<JOCEDONEGPP>, IMessage, IEquatable<JOCEDONEGPP>, IDeepCloneable<JOCEDONEGPP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JOCEDONEGPP> MMNJJHHIGGP = new MessageParser<JOCEDONEGPP>(() => new JOCEDONEGPP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OEMNBEAJAHI = 1;

	private uint JIBDBINBDPO;

	public const int ACJOIOJCNFI = 2;

	private static readonly MapField<uint, uint>.Codec OKIJNAADGFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> OHHNPFCDMGA = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOCEDONEGPP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BCHKCJMBCJF
	{
		get
		{
			return JIBDBINBDPO;
		}
		set
		{
			JIBDBINBDPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> JINKPHMFNAN => OHHNPFCDMGA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BCHKCJMBCJF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BCHKCJMBCJF);
		}
		OHHNPFCDMGA.WriteTo(ref PIDKCNDGKEF, OKIJNAADGFM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCEDONEGPP Clone()
	{
		return new JOCEDONEGPP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BCHKCJMBCJF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BCHKCJMBCJF);
		}
		num += OHHNPFCDMGA.CalculateSize(OKIJNAADGFM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10401u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCEDONEGPP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(JOCEDONEGPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BCHKCJMBCJF != FAGMGGJEEDO.BCHKCJMBCJF)
		{
			return false;
		}
		if (!JINKPHMFNAN.Equals(FAGMGGJEEDO.JINKPHMFNAN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOCEDONEGPP(JOCEDONEGPP FAGMGGJEEDO)
		: this()
	{
		JIBDBINBDPO = FAGMGGJEEDO.JIBDBINBDPO;
		OHHNPFCDMGA = FAGMGGJEEDO.OHHNPFCDMGA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JOCEDONEGPP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BCHKCJMBCJF != 0)
			{
				BCHKCJMBCJF = FAGMGGJEEDO.BCHKCJMBCJF;
			}
			OHHNPFCDMGA.Add(FAGMGGJEEDO.OHHNPFCDMGA);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BCHKCJMBCJF != 0)
		{
			num ^= BCHKCJMBCJF.GetHashCode();
		}
		num ^= JINKPHMFNAN.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOCEDONEGPP);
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
				BCHKCJMBCJF = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OHHNPFCDMGA.AddEntriesFrom(ref NJLELAOLJLP, OKIJNAADGFM);
				break;
			}
		}
	}
}
