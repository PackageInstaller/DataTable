using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DFGPFMGIGFB : IMessage<DFGPFMGIGFB>, IMessage, IEquatable<DFGPFMGIGFB>, IDeepCloneable<DFGPFMGIGFB>, IBufferMessage
{
	private static readonly MessageParser<DFGPFMGIGFB> MMNJJHHIGGP = new MessageParser<DFGPFMGIGFB>(() => new DFGPFMGIGFB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int FPBFEMEAENC = 3;

	private ulong FFBDCNBGFPM;

	public const int CHFKAHFLKNC = 4;

	private static readonly FieldCodec<FFKNHLIEHKE> NEEFIIFMNCP = FieldCodec.ForMessage(34u, FFKNHLIEHKE.IDHIIDONIOL);

	private readonly RepeatedField<FFKNHLIEHKE> NOMODNLBLEK = new RepeatedField<FFKNHLIEHKE>();

	public const int LHJBCCHLLHB = 5;

	private uint OABFILPBLDD;

	public const int DFJOGBLNOCN = 6;

	private bool HOEBPPEGHNM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFGPFMGIGFB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattlepassReflection.Descriptor.MessageTypes.get_Item(4);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong GIHKAGKCKEL
	{
		get
		{
			return FFBDCNBGFPM;
		}
		set
		{
			FFBDCNBGFPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FFKNHLIEHKE> HJKADFGPCFE => NOMODNLBLEK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool ANDNFGMNNPC
	{
		get
		{
			return HOEBPPEGHNM;
		}
		set
		{
			HOEBPPEGHNM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFGPFMGIGFB FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (GIHKAGKCKEL != FAGMGGJEEDO.GIHKAGKCKEL)
		{
			return false;
		}
		if (!NOMODNLBLEK.Equals(FAGMGGJEEDO.NOMODNLBLEK))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (ANDNFGMNNPC != FAGMGGJEEDO.ANDNFGMNNPC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFGPFMGIGFB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (GIHKAGKCKEL != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(GIHKAGKCKEL);
		}
		num += NOMODNLBLEK.CalculateSize(NEEFIIFMNCP);
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (ANDNFGMNNPC)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DFGPFMGIGFB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
			{
				MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
			}
			if (FAGMGGJEEDO.GIHKAGKCKEL != 0L)
			{
				GIHKAGKCKEL = FAGMGGJEEDO.GIHKAGKCKEL;
			}
			NOMODNLBLEK.Add(FAGMGGJEEDO.NOMODNLBLEK);
			if (FAGMGGJEEDO.BFNMHCFDELN != 0)
			{
				BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
			}
			if (FAGMGGJEEDO.ANDNFGMNNPC)
			{
				ANDNFGMNNPC = FAGMGGJEEDO.ANDNFGMNNPC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DFGPFMGIGFB()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGPFMGIGFB(DFGPFMGIGFB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		FFBDCNBGFPM = FAGMGGJEEDO.FFBDCNBGFPM;
		NOMODNLBLEK = FAGMGGJEEDO.NOMODNLBLEK.Clone();
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		HOEBPPEGHNM = FAGMGGJEEDO.HOEBPPEGHNM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (GIHKAGKCKEL != 0L)
		{
			num ^= GIHKAGKCKEL.GetHashCode();
		}
		num ^= NOMODNLBLEK.GetHashCode();
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (ANDNFGMNNPC)
		{
			num ^= ANDNFGMNNPC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFGPFMGIGFB Clone()
	{
		return new DFGPFMGIGFB(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GIHKAGKCKEL = NJLELAOLJLP.ReadUInt64();
				break;
			case 34u:
				NOMODNLBLEK.AddEntriesFrom(ref NJLELAOLJLP, NEEFIIFMNCP);
				break;
			case 40u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				ANDNFGMNNPC = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (GIHKAGKCKEL != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt64(GIHKAGKCKEL);
		}
		NOMODNLBLEK.WriteTo(ref PIDKCNDGKEF, NEEFIIFMNCP);
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (ANDNFGMNNPC)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(ANDNFGMNNPC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
