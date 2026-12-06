using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JFBFKDAPMJG : FNJFJGIKAEC, IMessage<JFBFKDAPMJG>, IMessage, IEquatable<JFBFKDAPMJG>, IDeepCloneable<JFBFKDAPMJG>
{
	private static readonly MessageParser<JFBFKDAPMJG> MMNJJHHIGGP = new MessageParser<JFBFKDAPMJG>(() => new JFBFKDAPMJG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KGOOPKKHJIJ = 2;

	private string EPBFAALGPLM = "";

	public const int BEFLBOBPLJE = 3;

	private static readonly MapField<uint, uint>.Codec EIJPHIMNGBN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> OEBPNPNJIHO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JFBFKDAPMJG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RogueShopPlanCofigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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
	public string LGEAAOGJMOG
	{
		get
		{
			return EPBFAALGPLM;
		}
		set
		{
			EPBFAALGPLM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> FAHAHLNFAMI => OEBPNPNJIHO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string MFLNAOLJMBG => LGEAAOGJMOG;

	public MapField<uint, uint> AKHHEBJOFLH => FAHAHLNFAMI;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LGEAAOGJMOG.Length != 0)
		{
			num ^= LGEAAOGJMOG.GetHashCode();
		}
		return num ^ FAHAHLNFAMI.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JFBFKDAPMJG(JFBFKDAPMJG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EPBFAALGPLM = FAGMGGJEEDO.EPBFAALGPLM;
		OEBPNPNJIHO = FAGMGGJEEDO.OEBPNPNJIHO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JFBFKDAPMJG);
	}

	[DebuggerNonUserCode]
	public bool Equals(JFBFKDAPMJG FAGMGGJEEDO)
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
		if (LGEAAOGJMOG != FAGMGGJEEDO.LGEAAOGJMOG)
		{
			return false;
		}
		if (!FAHAHLNFAMI.Equals(FAGMGGJEEDO.FAHAHLNFAMI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LGEAAOGJMOG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LGEAAOGJMOG);
		}
		return num + OEBPNPNJIHO.CalculateSize(EIJPHIMNGBN);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JFBFKDAPMJG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LGEAAOGJMOG.Length != 0)
			{
				LGEAAOGJMOG = FAGMGGJEEDO.LGEAAOGJMOG;
			}
			OEBPNPNJIHO.Add(FAGMGGJEEDO.OEBPNPNJIHO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LGEAAOGJMOG = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OEBPNPNJIHO.AddEntriesFrom(NJLELAOLJLP, EIJPHIMNGBN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JFBFKDAPMJG Clone()
	{
		return new JFBFKDAPMJG(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (LGEAAOGJMOG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LGEAAOGJMOG);
		}
		OEBPNPNJIHO.WriteTo(PIDKCNDGKEF, EIJPHIMNGBN);
	}

	[DebuggerNonUserCode]
	public JFBFKDAPMJG()
	{
	}
}
