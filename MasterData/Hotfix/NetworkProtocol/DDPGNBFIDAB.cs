using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class DDPGNBFIDAB : IMessage<DDPGNBFIDAB>, IMessage, IEquatable<DDPGNBFIDAB>, IDeepCloneable<DDPGNBFIDAB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<DDPGNBFIDAB> MMNJJHHIGGP = new MessageParser<DDPGNBFIDAB>(() => new DDPGNBFIDAB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int IFGPHMMACFH = 2;

	private uint EJOIEOGOBIB;

	public const int AGNPGPHKLIE = 3;

	private static readonly MapField<uint, uint>.Codec PEACOKGJPPJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> IMBJECEMFPI = new MapField<uint, uint>();

	public const int FAGBFNPDFDF = 4;

	private static readonly FieldCodec<ulong> LIGOJCOJLON = FieldCodec.ForUInt64(34u);

	private readonly RepeatedField<ulong> KNAOBDCICOI = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DDPGNBFIDAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunEquipReflection.Descriptor.MessageTypes.get_Item(16);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong BJHIGAPDGBP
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FADLKHOJKOF
	{
		get
		{
			return EJOIEOGOBIB;
		}
		set
		{
			EJOIEOGOBIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> OLDCFFCHHMK => IMBJECEMFPI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ulong> FKFHDCDGCHC => KNAOBDCICOI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (FADLKHOJKOF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FADLKHOJKOF);
		}
		num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
		num += KNAOBDCICOI.CalculateSize(LIGOJCOJLON);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DDPGNBFIDAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FADLKHOJKOF != 0)
			{
				FADLKHOJKOF = FAGMGGJEEDO.FADLKHOJKOF;
			}
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			KNAOBDCICOI.Add(FAGMGGJEEDO.KNAOBDCICOI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DDPGNBFIDAB FAGMGGJEEDO)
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
		if (FADLKHOJKOF != FAGMGGJEEDO.FADLKHOJKOF)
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
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FADLKHOJKOF != 0)
		{
			num ^= FADLKHOJKOF.GetHashCode();
		}
		num ^= OLDCFFCHHMK.GetHashCode();
		num ^= KNAOBDCICOI.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11034u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (FADLKHOJKOF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FADLKHOJKOF);
		}
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
		KNAOBDCICOI.WriteTo(ref PIDKCNDGKEF, LIGOJCOJLON);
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				FADLKHOJKOF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
				break;
			case 32u:
			case 34u:
				KNAOBDCICOI.AddEntriesFrom(ref NJLELAOLJLP, LIGOJCOJLON);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDPGNBFIDAB);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DDPGNBFIDAB(DDPGNBFIDAB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EJOIEOGOBIB = FAGMGGJEEDO.EJOIEOGOBIB;
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KNAOBDCICOI = FAGMGGJEEDO.KNAOBDCICOI.Clone();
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
	public DDPGNBFIDAB Clone()
	{
		return new DDPGNBFIDAB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DDPGNBFIDAB()
	{
	}
}
