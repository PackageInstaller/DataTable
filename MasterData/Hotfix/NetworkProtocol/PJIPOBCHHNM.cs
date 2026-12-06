using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PJIPOBCHHNM : IMessage<PJIPOBCHHNM>, IMessage, IEquatable<PJIPOBCHHNM>, IDeepCloneable<PJIPOBCHHNM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PJIPOBCHHNM> MMNJJHHIGGP = new MessageParser<PJIPOBCHHNM>(() => new PJIPOBCHHNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OGLAIJFCCMC = 1;

	private uint DKPKAHOMFFC;

	public const int ILEKMAOLNAO = 2;

	private static readonly FieldCodec<uint> HAPNKMAAHMD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> APLNJEKHIMI = new RepeatedField<uint>();

	public const int JFBHHKKJJCB = 3;

	private uint LCOIBLJAOHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PJIPOBCHHNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(64);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJJDGJBHGNC
	{
		get
		{
			return DKPKAHOMFFC;
		}
		set
		{
			DKPKAHOMFFC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DMLJAMJDABL => APLNJEKHIMI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IFGDPOMAJAG
	{
		get
		{
			return LCOIBLJAOHL;
		}
		set
		{
			LCOIBLJAOHL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PJIPOBCHHNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJJDGJBHGNC != FAGMGGJEEDO.BJJDGJBHGNC)
		{
			return false;
		}
		if (!APLNJEKHIMI.Equals(FAGMGGJEEDO.APLNJEKHIMI))
		{
			return false;
		}
		if (IFGDPOMAJAG != FAGMGGJEEDO.IFGDPOMAJAG)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJJDGJBHGNC != 0)
		{
			num ^= BJJDGJBHGNC.GetHashCode();
		}
		num ^= APLNJEKHIMI.GetHashCode();
		if (IFGDPOMAJAG != 0)
		{
			num ^= IFGDPOMAJAG.GetHashCode();
		}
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
		return Equals(FAGMGGJEEDO as PJIPOBCHHNM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(PJIPOBCHHNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJJDGJBHGNC != 0)
			{
				BJJDGJBHGNC = FAGMGGJEEDO.BJJDGJBHGNC;
			}
			APLNJEKHIMI.Add(FAGMGGJEEDO.APLNJEKHIMI);
			if (FAGMGGJEEDO.IFGDPOMAJAG != 0)
			{
				IFGDPOMAJAG = FAGMGGJEEDO.IFGDPOMAJAG;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJJDGJBHGNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJJDGJBHGNC);
		}
		APLNJEKHIMI.WriteTo(ref PIDKCNDGKEF, HAPNKMAAHMD);
		if (IFGDPOMAJAG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(IFGDPOMAJAG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10362u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PJIPOBCHHNM(PJIPOBCHHNM FAGMGGJEEDO)
		: this()
	{
		DKPKAHOMFFC = FAGMGGJEEDO.DKPKAHOMFFC;
		APLNJEKHIMI = FAGMGGJEEDO.APLNJEKHIMI.Clone();
		LCOIBLJAOHL = FAGMGGJEEDO.LCOIBLJAOHL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJIPOBCHHNM()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJIPOBCHHNM Clone()
	{
		return new PJIPOBCHHNM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJJDGJBHGNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJJDGJBHGNC);
		}
		num += APLNJEKHIMI.CalculateSize(HAPNKMAAHMD);
		if (IFGDPOMAJAG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFGDPOMAJAG);
		}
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
				BJJDGJBHGNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				APLNJEKHIMI.AddEntriesFrom(ref NJLELAOLJLP, HAPNKMAAHMD);
				break;
			case 24u:
				IFGDPOMAJAG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}
}
