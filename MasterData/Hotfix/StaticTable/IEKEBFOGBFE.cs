using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IEKEBFOGBFE : FNJFJGIKAEC, IMessage<IEKEBFOGBFE>, IMessage, IEquatable<IEKEBFOGBFE>, IDeepCloneable<IEKEBFOGBFE>
{
	private static readonly MessageParser<IEKEBFOGBFE> MMNJJHHIGGP = new MessageParser<IEKEBFOGBFE>(() => new IEKEBFOGBFE());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MBKDANLEPDK = 3;

	private uint GCMIOPOCHGH;

	public const int KDNDIOKOEIB = 4;

	private static readonly FieldCodec<uint> ODAHKIECKLP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> CCBJIGCMCBH = new RepeatedField<uint>();

	public const int IOILAPBPLLB = 5;

	private static readonly FieldCodec<uint> POJFBKIAIKB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KMGPGPMLHCL = new RepeatedField<uint>();

	public const int NPPMLPOOFJN = 6;

	private static readonly FieldCodec<string> MAGGPKHOGPL = FieldCodec.ForString(50u);

	private readonly RepeatedField<string> IDNEGJCDCJP = new RepeatedField<string>();

	public const int IKDJKIMLHFK = 7;

	private uint IJLCNFMGBLD;

	[DebuggerNonUserCode]
	public static MessageParser<IEKEBFOGBFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSystemEndlessRewardReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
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
	public RepeatedField<uint> NLDIEBOKMDP => CCBJIGCMCBH;

	[DebuggerNonUserCode]
	public RepeatedField<uint> PGCIBMAGMCI => KMGPGPMLHCL;

	[DebuggerNonUserCode]
	public RepeatedField<string> AJAIOLPNDBK => IDNEGJCDCJP;

	[DebuggerNonUserCode]
	public uint KJFMCPPHGKL
	{
		get
		{
			return IJLCNFMGBLD;
		}
		set
		{
			IJLCNFMGBLD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<uint> AGIAEBKPEIM => NLDIEBOKMDP;

	public RepeatedField<uint> BJJPGFPPOLL => PGCIBMAGMCI;

	public RepeatedField<string> OEKGENMFAKJ => AJAIOLPNDBK;

	public uint OAOOLMFMFNO => KJFMCPPHGKL;

	[DebuggerNonUserCode]
	public bool Equals(IEKEBFOGBFE FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!CCBJIGCMCBH.Equals(FAGMGGJEEDO.CCBJIGCMCBH))
		{
			return false;
		}
		if (!KMGPGPMLHCL.Equals(FAGMGGJEEDO.KMGPGPMLHCL))
		{
			return false;
		}
		if (!IDNEGJCDCJP.Equals(FAGMGGJEEDO.IDNEGJCDCJP))
		{
			return false;
		}
		if (KJFMCPPHGKL != FAGMGGJEEDO.KJFMCPPHGKL)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IEKEBFOGBFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
			KMGPGPMLHCL.Add(FAGMGGJEEDO.KMGPGPMLHCL);
			IDNEGJCDCJP.Add(FAGMGGJEEDO.IDNEGJCDCJP);
			if (FAGMGGJEEDO.KJFMCPPHGKL != 0)
			{
				KJFMCPPHGKL = FAGMGGJEEDO.KJFMCPPHGKL;
			}
		}
	}

	[DebuggerNonUserCode]
	public IEKEBFOGBFE(IEKEBFOGBFE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
		KMGPGPMLHCL = FAGMGGJEEDO.KMGPGPMLHCL.Clone();
		IDNEGJCDCJP = FAGMGGJEEDO.IDNEGJCDCJP.Clone();
		IJLCNFMGBLD = FAGMGGJEEDO.IJLCNFMGBLD;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IEKEBFOGBFE);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, ODAHKIECKLP);
		KMGPGPMLHCL.WriteTo(PIDKCNDGKEF, POJFBKIAIKB);
		IDNEGJCDCJP.WriteTo(PIDKCNDGKEF, MAGGPKHOGPL);
		if (KJFMCPPHGKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(KJFMCPPHGKL);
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
			case 16u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, ODAHKIECKLP);
				break;
			case 40u:
			case 42u:
				KMGPGPMLHCL.AddEntriesFrom(NJLELAOLJLP, POJFBKIAIKB);
				break;
			case 50u:
				IDNEGJCDCJP.AddEntriesFrom(NJLELAOLJLP, MAGGPKHOGPL);
				break;
			case 56u:
				KJFMCPPHGKL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		num += CCBJIGCMCBH.CalculateSize(ODAHKIECKLP);
		num += KMGPGPMLHCL.CalculateSize(POJFBKIAIKB);
		num += IDNEGJCDCJP.CalculateSize(MAGGPKHOGPL);
		if (KJFMCPPHGKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJFMCPPHGKL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IEKEBFOGBFE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= CCBJIGCMCBH.GetHashCode();
		num ^= KMGPGPMLHCL.GetHashCode();
		num ^= IDNEGJCDCJP.GetHashCode();
		if (KJFMCPPHGKL != 0)
		{
			num ^= KJFMCPPHGKL.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IEKEBFOGBFE Clone()
	{
		return new IEKEBFOGBFE(this);
	}
}
