using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HKMGIEMCJNA : IMessage<HKMGIEMCJNA>, IMessage, IEquatable<HKMGIEMCJNA>, IDeepCloneable<HKMGIEMCJNA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HKMGIEMCJNA> MMNJJHHIGGP = new MessageParser<HKMGIEMCJNA>(() => new HKMGIEMCJNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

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
	public static MessageParser<HKMGIEMCJNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(51);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> FKFHDCDGCHC => KNAOBDCICOI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public HKMGIEMCJNA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HKMGIEMCJNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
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
	public HKMGIEMCJNA(HKMGIEMCJNA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KNAOBDCICOI = FAGMGGJEEDO.KNAOBDCICOI.Clone();
		EPOFHIFJKLP = FAGMGGJEEDO.EPOFHIFJKLP;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HKMGIEMCJNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			KNAOBDCICOI.Add(FAGMGGJEEDO.KNAOBDCICOI);
			if (FAGMGGJEEDO.GGMMCNGHAFF != 0)
			{
				GGMMCNGHAFF = FAGMGGJEEDO.GGMMCNGHAFF;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKMGIEMCJNA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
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

	public uint KGGCAEPMFHB()
	{
		return 11073u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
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
	public HKMGIEMCJNA Clone()
	{
		return new HKMGIEMCJNA(this);
	}
}
