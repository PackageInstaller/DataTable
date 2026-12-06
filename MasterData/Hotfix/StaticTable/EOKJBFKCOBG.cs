using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EOKJBFKCOBG : FNJFJGIKAEC, IMessage<EOKJBFKCOBG>, IMessage, IEquatable<EOKJBFKCOBG>, IDeepCloneable<EOKJBFKCOBG>
{
	private static readonly MessageParser<EOKJBFKCOBG> MMNJJHHIGGP = new MessageParser<EOKJBFKCOBG>(() => new EOKJBFKCOBG());

	public const int OIOIAIJKDPD = 1;

	private uint PBIAOLFIJOP;

	public const int NCPNFIPGNKH = 2;

	private static readonly FieldCodec<uint> DKLODCEKAHB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> GBOPPIAIPMP = new RepeatedField<uint>();

	public const int IJPJPAMDJNE = 3;

	private static readonly MapField<uint, uint>.Codec LGAIJGJNKKE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 26u);

	private readonly MapField<uint, uint> BCKPJAIENMK = new MapField<uint, uint>();

	public const int CKCFGMGDKJK = 4;

	private uint JFMMEICGNKC;

	public const int MBKDANLEPDK = 5;

	private uint GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public static MessageParser<EOKJBFKCOBG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => WeaponModPackageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HFECNFHCGGM
	{
		get
		{
			return PBIAOLFIJOP;
		}
		set
		{
			PBIAOLFIJOP = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> JBIKOJNGKIP => GBOPPIAIPMP;

	[DebuggerNonUserCode]
	public MapField<uint, uint> AGOJPOMBPDK => BCKPJAIENMK;

	[DebuggerNonUserCode]
	public uint MLEILJEDDDI
	{
		get
		{
			return JFMMEICGNKC;
		}
		set
		{
			JFMMEICGNKC = value;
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

	public uint CICBJAGANKJ => HFECNFHCGGM;

	public RepeatedField<uint> CJKKIJMKKHP => JBIKOJNGKIP;

	public MapField<uint, uint> CFMHCDOJPNJ => AGOJPOMBPDK;

	public uint KBLLONENJPE => MLEILJEDDDI;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public void MergeFrom(EOKJBFKCOBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HFECNFHCGGM != 0)
			{
				HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
			}
			GBOPPIAIPMP.Add(FAGMGGJEEDO.GBOPPIAIPMP);
			BCKPJAIENMK.Add(FAGMGGJEEDO.BCKPJAIENMK);
			if (FAGMGGJEEDO.MLEILJEDDDI != 0)
			{
				MLEILJEDDDI = FAGMGGJEEDO.MLEILJEDDDI;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EOKJBFKCOBG Clone()
	{
		return new EOKJBFKCOBG(this);
	}

	public override long GetID()
	{
		return HFECNFHCGGM;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HFECNFHCGGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
		}
		GBOPPIAIPMP.WriteTo(PIDKCNDGKEF, DKLODCEKAHB);
		BCKPJAIENMK.WriteTo(PIDKCNDGKEF, LGAIJGJNKKE);
		if (MLEILJEDDDI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MLEILJEDDDI);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HFECNFHCGGM != 0)
		{
			num ^= HFECNFHCGGM.GetHashCode();
		}
		num ^= GBOPPIAIPMP.GetHashCode();
		num ^= AGOJPOMBPDK.GetHashCode();
		if (MLEILJEDDDI != 0)
		{
			num ^= MLEILJEDDDI.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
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
				HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				GBOPPIAIPMP.AddEntriesFrom(NJLELAOLJLP, DKLODCEKAHB);
				break;
			case 26u:
				BCKPJAIENMK.AddEntriesFrom(NJLELAOLJLP, LGAIJGJNKKE);
				break;
			case 32u:
				MLEILJEDDDI = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EOKJBFKCOBG()
	{
	}

	[DebuggerNonUserCode]
	public EOKJBFKCOBG(EOKJBFKCOBG FAGMGGJEEDO)
		: this()
	{
		PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
		GBOPPIAIPMP = FAGMGGJEEDO.GBOPPIAIPMP.Clone();
		BCKPJAIENMK = FAGMGGJEEDO.BCKPJAIENMK.Clone();
		JFMMEICGNKC = FAGMGGJEEDO.JFMMEICGNKC;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
	}

	[DebuggerNonUserCode]
	public bool Equals(EOKJBFKCOBG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
		{
			return false;
		}
		if (!GBOPPIAIPMP.Equals(FAGMGGJEEDO.GBOPPIAIPMP))
		{
			return false;
		}
		if (!AGOJPOMBPDK.Equals(FAGMGGJEEDO.AGOJPOMBPDK))
		{
			return false;
		}
		if (MLEILJEDDDI != FAGMGGJEEDO.MLEILJEDDDI)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EOKJBFKCOBG);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HFECNFHCGGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
		}
		num += GBOPPIAIPMP.CalculateSize(DKLODCEKAHB);
		num += BCKPJAIENMK.CalculateSize(LGAIJGJNKKE);
		if (MLEILJEDDDI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MLEILJEDDDI);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		return num;
	}
}
