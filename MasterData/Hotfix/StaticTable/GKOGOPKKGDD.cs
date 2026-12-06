using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GKOGOPKKGDD : FNJFJGIKAEC, IMessage<GKOGOPKKGDD>, IMessage, IEquatable<GKOGOPKKGDD>, IDeepCloneable<GKOGOPKKGDD>
{
	private static readonly MessageParser<GKOGOPKKGDD> MMNJJHHIGGP = new MessageParser<GKOGOPKKGDD>(() => new GKOGOPKKGDD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IBDLGBKMFOF = 2;

	private uint GGPINILDIIJ;

	public const int DLGLBLBPFNP = 3;

	private uint HLOHLCDGMDN;

	public const int BJDABKEAOHE = 4;

	private uint LJKGNDJNMAO;

	public const int JOLOFMMNNJC = 5;

	private uint FCDOIHIFDHP;

	public const int GIHFLJLLEFI = 6;

	private uint ANNHEMAAEJH;

	public const int GBKBCCLEIBD = 7;

	private static readonly FieldCodec<uint> IPOMHJHNICA = FieldCodec.ForUInt32(58u);

	private readonly RepeatedField<uint> IEAPAPFOGAN = new RepeatedField<uint>();

	public const int AADCOHAAILO = 8;

	private static readonly FieldCodec<uint> KLKEIOAMAIP = FieldCodec.ForUInt32(66u);

	private readonly RepeatedField<uint> ONGIEEODPHJ = new RepeatedField<uint>();

	public const int PMJDIJKJNFI = 9;

	private static readonly FieldCodec<uint> NJCGAGMAIHM = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> CDJGEIPDNJB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<GKOGOPKKGDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzExploreModeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint NLDJNJEKPPF
	{
		get
		{
			return GGPINILDIIJ;
		}
		set
		{
			GGPINILDIIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MMDABBJGEAC
	{
		get
		{
			return HLOHLCDGMDN;
		}
		set
		{
			HLOHLCDGMDN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GAFNAEMDKKJ
	{
		get
		{
			return LJKGNDJNMAO;
		}
		set
		{
			LJKGNDJNMAO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HBFNKCBOBAE
	{
		get
		{
			return FCDOIHIFDHP;
		}
		set
		{
			FCDOIHIFDHP = value;
		}
	}

	[DebuggerNonUserCode]
	public uint OHGONFABLCE
	{
		get
		{
			return ANNHEMAAEJH;
		}
		set
		{
			ANNHEMAAEJH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> FKDIKPMEMJP => IEAPAPFOGAN;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LIJECOEJCGM => ONGIEEODPHJ;

	[DebuggerNonUserCode]
	public RepeatedField<uint> LAOGGLGCPKD => CDJGEIPDNJB;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CIHCCAJCJCH => NLDJNJEKPPF;

	public uint CNIAKPFKFJF => MMDABBJGEAC;

	public uint KMCDNGDMNHO => GAFNAEMDKKJ;

	public uint PDAFKFDDGMI => HBFNKCBOBAE;

	public uint LEIOGCNAAGJ => OHGONFABLCE;

	public RepeatedField<uint> AKIIMOGABEI => FKDIKPMEMJP;

	public RepeatedField<uint> AJPEAEKBKPN => LIJECOEJCGM;

	public RepeatedField<uint> PAEGOHCIHAK => LAOGGLGCPKD;

	[DebuggerNonUserCode]
	public void MergeFrom(GKOGOPKKGDD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLDJNJEKPPF != 0)
			{
				NLDJNJEKPPF = FAGMGGJEEDO.NLDJNJEKPPF;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.GAFNAEMDKKJ != 0)
			{
				GAFNAEMDKKJ = FAGMGGJEEDO.GAFNAEMDKKJ;
			}
			if (FAGMGGJEEDO.HBFNKCBOBAE != 0)
			{
				HBFNKCBOBAE = FAGMGGJEEDO.HBFNKCBOBAE;
			}
			if (FAGMGGJEEDO.OHGONFABLCE != 0)
			{
				OHGONFABLCE = FAGMGGJEEDO.OHGONFABLCE;
			}
			IEAPAPFOGAN.Add(FAGMGGJEEDO.IEAPAPFOGAN);
			ONGIEEODPHJ.Add(FAGMGGJEEDO.ONGIEEODPHJ);
			CDJGEIPDNJB.Add(FAGMGGJEEDO.CDJGEIPDNJB);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GKOGOPKKGDD FAGMGGJEEDO)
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
		if (NLDJNJEKPPF != FAGMGGJEEDO.NLDJNJEKPPF)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (GAFNAEMDKKJ != FAGMGGJEEDO.GAFNAEMDKKJ)
		{
			return false;
		}
		if (HBFNKCBOBAE != FAGMGGJEEDO.HBFNKCBOBAE)
		{
			return false;
		}
		if (OHGONFABLCE != FAGMGGJEEDO.OHGONFABLCE)
		{
			return false;
		}
		if (!IEAPAPFOGAN.Equals(FAGMGGJEEDO.IEAPAPFOGAN))
		{
			return false;
		}
		if (!ONGIEEODPHJ.Equals(FAGMGGJEEDO.ONGIEEODPHJ))
		{
			return false;
		}
		if (!CDJGEIPDNJB.Equals(FAGMGGJEEDO.CDJGEIPDNJB))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NLDJNJEKPPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLDJNJEKPPF);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MMDABBJGEAC);
		}
		if (GAFNAEMDKKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GAFNAEMDKKJ);
		}
		if (HBFNKCBOBAE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(HBFNKCBOBAE);
		}
		if (OHGONFABLCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(OHGONFABLCE);
		}
		IEAPAPFOGAN.WriteTo(PIDKCNDGKEF, IPOMHJHNICA);
		ONGIEEODPHJ.WriteTo(PIDKCNDGKEF, KLKEIOAMAIP);
		CDJGEIPDNJB.WriteTo(PIDKCNDGKEF, NJCGAGMAIHM);
	}

	[DebuggerNonUserCode]
	public GKOGOPKKGDD(GKOGOPKKGDD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GGPINILDIIJ = FAGMGGJEEDO.GGPINILDIIJ;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		LJKGNDJNMAO = FAGMGGJEEDO.LJKGNDJNMAO;
		FCDOIHIFDHP = FAGMGGJEEDO.FCDOIHIFDHP;
		ANNHEMAAEJH = FAGMGGJEEDO.ANNHEMAAEJH;
		IEAPAPFOGAN = FAGMGGJEEDO.IEAPAPFOGAN.Clone();
		ONGIEEODPHJ = FAGMGGJEEDO.ONGIEEODPHJ.Clone();
		CDJGEIPDNJB = FAGMGGJEEDO.CDJGEIPDNJB.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GKOGOPKKGDD);
	}

	[DebuggerNonUserCode]
	public GKOGOPKKGDD Clone()
	{
		return new GKOGOPKKGDD(this);
	}

	[DebuggerNonUserCode]
	public GKOGOPKKGDD()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NLDJNJEKPPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLDJNJEKPPF);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMDABBJGEAC);
		}
		if (GAFNAEMDKKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GAFNAEMDKKJ);
		}
		if (HBFNKCBOBAE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HBFNKCBOBAE);
		}
		if (OHGONFABLCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OHGONFABLCE);
		}
		num += IEAPAPFOGAN.CalculateSize(IPOMHJHNICA);
		num += ONGIEEODPHJ.CalculateSize(KLKEIOAMAIP);
		return num + CDJGEIPDNJB.CalculateSize(NJCGAGMAIHM);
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
		if (NLDJNJEKPPF != 0)
		{
			num ^= NLDJNJEKPPF.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (GAFNAEMDKKJ != 0)
		{
			num ^= GAFNAEMDKKJ.GetHashCode();
		}
		if (HBFNKCBOBAE != 0)
		{
			num ^= HBFNKCBOBAE.GetHashCode();
		}
		if (OHGONFABLCE != 0)
		{
			num ^= OHGONFABLCE.GetHashCode();
		}
		num ^= IEAPAPFOGAN.GetHashCode();
		num ^= ONGIEEODPHJ.GetHashCode();
		return num ^ CDJGEIPDNJB.GetHashCode();
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
				NLDJNJEKPPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GAFNAEMDKKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				HBFNKCBOBAE = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				OHGONFABLCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
			case 58u:
				IEAPAPFOGAN.AddEntriesFrom(NJLELAOLJLP, IPOMHJHNICA);
				break;
			case 64u:
			case 66u:
				ONGIEEODPHJ.AddEntriesFrom(NJLELAOLJLP, KLKEIOAMAIP);
				break;
			case 72u:
			case 74u:
				CDJGEIPDNJB.AddEntriesFrom(NJLELAOLJLP, NJCGAGMAIHM);
				break;
			}
		}
	}
}
