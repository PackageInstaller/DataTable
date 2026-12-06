using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IPHBEHDEJNM : IMessage<IPHBEHDEJNM>, IMessage, IEquatable<IPHBEHDEJNM>, IDeepCloneable<IPHBEHDEJNM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IPHBEHDEJNM> MMNJJHHIGGP = new MessageParser<IPHBEHDEJNM>(() => new IPHBEHDEJNM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ENGEFBLEPOA = 1;

	private uint GGFMOJOJDPO;

	public const int LGJGEALGIBK = 2;

	private uint JCGGNJMJEHE;

	public const int KDNDIOKOEIB = 3;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IPHBEHDEJNM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildReflection.Descriptor.MessageTypes.get_Item(68);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MFLABPHCKND
	{
		get
		{
			return GGFMOJOJDPO;
		}
		set
		{
			GGFMOJOJDPO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPHBEHDEJNM(IPHBEHDEJNM FAGMGGJEEDO)
		: this()
	{
		GGFMOJOJDPO = FAGMGGJEEDO.GGFMOJOJDPO;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IPHBEHDEJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MFLABPHCKND != 0)
			{
				MFLABPHCKND = FAGMGGJEEDO.MFLABPHCKND;
			}
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MFLABPHCKND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IPHBEHDEJNM Clone()
	{
		return new IPHBEHDEJNM(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MFLABPHCKND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MFLABPHCKND);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		CCBJIGCMCBH.WriteTo(ref PIDKCNDGKEF, LEGBHHEPBIF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IPHBEHDEJNM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IPHBEHDEJNM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MFLABPHCKND != FAGMGGJEEDO.MFLABPHCKND)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				MFLABPHCKND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CCBJIGCMCBH.AddEntriesFrom(ref NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 21964u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IPHBEHDEJNM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MFLABPHCKND != 0)
		{
			num ^= MFLABPHCKND.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= NLDIEBOKMDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
