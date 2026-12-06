using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CEIFHFJPLJE : IMessage<CEIFHFJPLJE>, IMessage, IEquatable<CEIFHFJPLJE>, IDeepCloneable<CEIFHFJPLJE>, IBufferMessage
{
	private static readonly MessageParser<CEIFHFJPLJE> MMNJJHHIGGP = new MessageParser<CEIFHFJPLJE>(() => new CEIFHFJPLJE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AHPCCAMPION = 1;

	private uint FGKHLDKKLJL;

	public const int NKFOFIBMOOE = 2;

	private long GBGJLIJHFDL;

	public const int CBDOLPMDMBL = 4;

	private static readonly FieldCodec<INFKLANCKHF> IAFPABLIJAL = FieldCodec.ForMessage(34u, INFKLANCKHF.IDHIIDONIOL);

	private readonly RepeatedField<INFKLANCKHF> FDMGNBGPNKB = new RepeatedField<INFKLANCKHF>();

	public const int IPDDCBENGEB = 5;

	private int PDGDDFDBDON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CEIFHFJPLJE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(28);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IJKEAFKNBND
	{
		get
		{
			return FGKHLDKKLJL;
		}
		set
		{
			FGKHLDKKLJL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MCGICLOLOFP
	{
		get
		{
			return GBGJLIJHFDL;
		}
		set
		{
			GBGJLIJHFDL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<INFKLANCKHF> LNACJKKBFCK => FDMGNBGPNKB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KFFBCAPBBLD
	{
		get
		{
			return PDGDDFDBDON;
		}
		set
		{
			PDGDDFDBDON = value;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CEIFHFJPLJE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CEIFHFJPLJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.IJKEAFKNBND != 0)
			{
				IJKEAFKNBND = FAGMGGJEEDO.IJKEAFKNBND;
			}
			if (FAGMGGJEEDO.MCGICLOLOFP != 0L)
			{
				MCGICLOLOFP = FAGMGGJEEDO.MCGICLOLOFP;
			}
			FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
			if (FAGMGGJEEDO.KFFBCAPBBLD != 0)
			{
				KFFBCAPBBLD = FAGMGGJEEDO.KFFBCAPBBLD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEIFHFJPLJE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJKEAFKNBND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IJKEAFKNBND);
		}
		if (MCGICLOLOFP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(MCGICLOLOFP);
		}
		FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, IAFPABLIJAL);
		if (KFFBCAPBBLD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteInt32(KFFBCAPBBLD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CEIFHFJPLJE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IJKEAFKNBND != FAGMGGJEEDO.IJKEAFKNBND)
		{
			return false;
		}
		if (MCGICLOLOFP != FAGMGGJEEDO.MCGICLOLOFP)
		{
			return false;
		}
		if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
		{
			return false;
		}
		if (KFFBCAPBBLD != FAGMGGJEEDO.KFFBCAPBBLD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CEIFHFJPLJE Clone()
	{
		return new CEIFHFJPLJE(this);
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
				IJKEAFKNBND = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				MCGICLOLOFP = NJLELAOLJLP.ReadInt64();
				break;
			case 34u:
				FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, IAFPABLIJAL);
				break;
			case 40u:
				KFFBCAPBBLD = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IJKEAFKNBND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IJKEAFKNBND);
		}
		if (MCGICLOLOFP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MCGICLOLOFP);
		}
		num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
		if (KFFBCAPBBLD != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFFBCAPBBLD);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CEIFHFJPLJE(CEIFHFJPLJE FAGMGGJEEDO)
		: this()
	{
		FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL;
		GBGJLIJHFDL = FAGMGGJEEDO.GBGJLIJHFDL;
		FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
		PDGDDFDBDON = FAGMGGJEEDO.PDGDDFDBDON;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IJKEAFKNBND != 0)
		{
			num ^= IJKEAFKNBND.GetHashCode();
		}
		if (MCGICLOLOFP != 0L)
		{
			num ^= MCGICLOLOFP.GetHashCode();
		}
		num ^= FDMGNBGPNKB.GetHashCode();
		if (KFFBCAPBBLD != 0)
		{
			num ^= KFFBCAPBBLD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
