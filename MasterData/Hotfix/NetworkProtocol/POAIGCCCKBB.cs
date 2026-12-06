using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class POAIGCCCKBB : IMessage<POAIGCCCKBB>, IMessage, IEquatable<POAIGCCCKBB>, IDeepCloneable<POAIGCCCKBB>, IBufferMessage
{
	private static readonly MessageParser<POAIGCCCKBB> MMNJJHHIGGP = new MessageParser<POAIGCCCKBB>(() => new POAIGCCCKBB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 2;

	private static readonly MapField<uint, uint>.Codec PEACOKGJPPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> IMBJECEMFPI = new MapField<uint, uint>();

	public const int FAGBFNPDFDF = 3;

	private static readonly FieldCodec<uint> LIGOJCOJLON = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> KNAOBDCICOI = new RepeatedField<uint>();

	public const int NNMLHABOPHF = 4;

	private uint EPOFHIFJKLP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<POAIGCCCKBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(109);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLDCFFCHHMK => IMBJECEMFPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FKFHDCDGCHC => KNAOBDCICOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GGMMCNGHAFF
	{
		get
		{
			return EPOFHIFJKLP;
		}
		set
		{
			EPOFHIFJKLP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public POAIGCCCKBB(POAIGCCCKBB FAGMGGJEEDO)
		: this()
	{
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KNAOBDCICOI = FAGMGGJEEDO.KNAOBDCICOI.Clone();
		EPOFHIFJKLP = FAGMGGJEEDO.EPOFHIFJKLP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POAIGCCCKBB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public POAIGCCCKBB Clone()
	{
		return new POAIGCCCKBB(this);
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
			case 18u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
				break;
			case 24u:
			case 26u:
				KNAOBDCICOI.AddEntriesFrom(ref NJLELAOLJLP, LIGOJCOJLON);
				break;
			case 32u:
				GGMMCNGHAFF = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
		KNAOBDCICOI.WriteTo(ref PIDKCNDGKEF, LIGOJCOJLON);
		if (GGMMCNGHAFF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GGMMCNGHAFF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(POAIGCCCKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			KNAOBDCICOI.Add(FAGMGGJEEDO.KNAOBDCICOI);
			if (FAGMGGJEEDO.GGMMCNGHAFF != 0)
			{
				GGMMCNGHAFF = FAGMGGJEEDO.GGMMCNGHAFF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
		num += KNAOBDCICOI.CalculateSize(LIGOJCOJLON);
		if (GGMMCNGHAFF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GGMMCNGHAFF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OLDCFFCHHMK.GetHashCode();
		num ^= KNAOBDCICOI.GetHashCode();
		if (GGMMCNGHAFF != 0)
		{
			num ^= GGMMCNGHAFF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(POAIGCCCKBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
		{
			return false;
		}
		if (!KNAOBDCICOI.Equals(FAGMGGJEEDO.KNAOBDCICOI))
		{
			return false;
		}
		if (GGMMCNGHAFF != FAGMGGJEEDO.GGMMCNGHAFF)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POAIGCCCKBB);
	}
}
