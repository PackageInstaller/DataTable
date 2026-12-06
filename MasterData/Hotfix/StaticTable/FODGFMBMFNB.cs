using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FODGFMBMFNB : FNJFJGIKAEC, IMessage<FODGFMBMFNB>, IMessage, IEquatable<FODGFMBMFNB>, IDeepCloneable<FODGFMBMFNB>
{
	private static readonly MessageParser<FODGFMBMFNB> MMNJJHHIGGP = new MessageParser<FODGFMBMFNB>(() => new FODGFMBMFNB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int OJFGLEBFHAO = 3;

	private static readonly FieldCodec<int> GKOEJCCBIMC = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> GJMLLDADFHL = new RepeatedField<int>();

	public const int AGOLBDGMNEM = 4;

	private static readonly FieldCodec<int> IIJAFJAGNIF = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> KEBBFBFMNPD = new RepeatedField<int>();

	public const int PHCOGKFBBMI = 5;

	private uint NDKILNPPCJF;

	[DebuggerNonUserCode]
	public static MessageParser<FODGFMBMFNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageCellCombineReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> KAHFIGNOOLA => GJMLLDADFHL;

	[DebuggerNonUserCode]
	public RepeatedField<int> JMEICFJDPEA => KEBBFBFMNPD;

	[DebuggerNonUserCode]
	public uint JAEAGGNICAA
	{
		get
		{
			return NDKILNPPCJF;
		}
		set
		{
			NDKILNPPCJF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> MHMDDAPPKEC => KAHFIGNOOLA;

	public RepeatedField<int> CDCPPJFGNEH => JMEICFJDPEA;

	public uint EPFFCEBLEFK => JAEAGGNICAA;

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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GJMLLDADFHL.AddEntriesFrom(NJLELAOLJLP, GKOEJCCBIMC);
				break;
			case 32u:
			case 34u:
				KEBBFBFMNPD.AddEntriesFrom(NJLELAOLJLP, IIJAFJAGNIF);
				break;
			case 40u:
				JAEAGGNICAA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FODGFMBMFNB FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!GJMLLDADFHL.Equals(FAGMGGJEEDO.GJMLLDADFHL))
		{
			return false;
		}
		if (!KEBBFBFMNPD.Equals(FAGMGGJEEDO.KEBBFBFMNPD))
		{
			return false;
		}
		if (JAEAGGNICAA != FAGMGGJEEDO.JAEAGGNICAA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public FODGFMBMFNB(FODGFMBMFNB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		GJMLLDADFHL = FAGMGGJEEDO.GJMLLDADFHL.Clone();
		KEBBFBFMNPD = FAGMGGJEEDO.KEBBFBFMNPD.Clone();
		NDKILNPPCJF = FAGMGGJEEDO.NDKILNPPCJF;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FODGFMBMFNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			GJMLLDADFHL.Add(FAGMGGJEEDO.GJMLLDADFHL);
			KEBBFBFMNPD.Add(FAGMGGJEEDO.KEBBFBFMNPD);
			if (FAGMGGJEEDO.JAEAGGNICAA != 0)
			{
				JAEAGGNICAA = FAGMGGJEEDO.JAEAGGNICAA;
			}
		}
	}

	[DebuggerNonUserCode]
	public FODGFMBMFNB()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += GJMLLDADFHL.CalculateSize(GKOEJCCBIMC);
		num += KEBBFBFMNPD.CalculateSize(IIJAFJAGNIF);
		if (JAEAGGNICAA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JAEAGGNICAA);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FODGFMBMFNB Clone()
	{
		return new FODGFMBMFNB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FODGFMBMFNB);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		GJMLLDADFHL.WriteTo(PIDKCNDGKEF, GKOEJCCBIMC);
		KEBBFBFMNPD.WriteTo(PIDKCNDGKEF, IIJAFJAGNIF);
		if (JAEAGGNICAA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JAEAGGNICAA);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= GJMLLDADFHL.GetHashCode();
		num ^= KEBBFBFMNPD.GetHashCode();
		if (JAEAGGNICAA != 0)
		{
			num ^= JAEAGGNICAA.GetHashCode();
		}
		return num;
	}
}
