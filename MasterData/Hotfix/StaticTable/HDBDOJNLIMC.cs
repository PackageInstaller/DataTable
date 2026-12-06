using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HDBDOJNLIMC : FNJFJGIKAEC, IMessage<HDBDOJNLIMC>, IMessage, IEquatable<HDBDOJNLIMC>, IDeepCloneable<HDBDOJNLIMC>
{
	private static readonly MessageParser<HDBDOJNLIMC> MMNJJHHIGGP = new MessageParser<HDBDOJNLIMC>(() => new HDBDOJNLIMC());

	public const int DPFHIFBOMON = 1;

	private uint MPDGFGNCCCF;

	public const int NLDGCBLOLOF = 2;

	private uint BPNFBODOAIK;

	public const int HCADNPFCBOA = 3;

	private uint KJHDPMEKIEL;

	public const int MDLGBJKNMMK = 4;

	private uint COJCBFKACCD;

	public const int FJBNJGOHDHE = 5;

	private bool FGOAFDKDELL;

	[DebuggerNonUserCode]
	public static MessageParser<HDBDOJNLIMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPointReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NDOJOCLFNJM
	{
		get
		{
			return MPDGFGNCCCF;
		}
		set
		{
			MPDGFGNCCCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DOAFPNNGGOP
	{
		get
		{
			return BPNFBODOAIK;
		}
		set
		{
			BPNFBODOAIK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NHPBMHOLNIJ
	{
		get
		{
			return KJHDPMEKIEL;
		}
		set
		{
			KJHDPMEKIEL = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AFCKCGOPEPP
	{
		get
		{
			return COJCBFKACCD;
		}
		set
		{
			COJCBFKACCD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool BMDDKOLDNMO
	{
		get
		{
			return FGOAFDKDELL;
		}
		set
		{
			FGOAFDKDELL = value;
		}
	}

	public uint ALHBKKJKIEO => NDOJOCLFNJM;

	public uint CHFEJNCMAAF => DOAFPNNGGOP;

	public uint CJNEODFGAGP => NHPBMHOLNIJ;

	public uint AFIBIPACKNA => AFCKCGOPEPP;

	public bool PCJHMGFPMNE => BMDDKOLDNMO;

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
				NDOJOCLFNJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DOAFPNNGGOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				NHPBMHOLNIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				AFCKCGOPEPP = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BMDDKOLDNMO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public HDBDOJNLIMC Clone()
	{
		return new HDBDOJNLIMC(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HDBDOJNLIMC);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NDOJOCLFNJM != 0)
		{
			num ^= NDOJOCLFNJM.GetHashCode();
		}
		if (DOAFPNNGGOP != 0)
		{
			num ^= DOAFPNNGGOP.GetHashCode();
		}
		if (NHPBMHOLNIJ != 0)
		{
			num ^= NHPBMHOLNIJ.GetHashCode();
		}
		if (AFCKCGOPEPP != 0)
		{
			num ^= AFCKCGOPEPP.GetHashCode();
		}
		if (BMDDKOLDNMO)
		{
			num ^= BMDDKOLDNMO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HDBDOJNLIMC()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HDBDOJNLIMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NDOJOCLFNJM != FAGMGGJEEDO.NDOJOCLFNJM)
		{
			return false;
		}
		if (DOAFPNNGGOP != FAGMGGJEEDO.DOAFPNNGGOP)
		{
			return false;
		}
		if (NHPBMHOLNIJ != FAGMGGJEEDO.NHPBMHOLNIJ)
		{
			return false;
		}
		if (AFCKCGOPEPP != FAGMGGJEEDO.AFCKCGOPEPP)
		{
			return false;
		}
		if (BMDDKOLDNMO != FAGMGGJEEDO.BMDDKOLDNMO)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return NDOJOCLFNJM;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HDBDOJNLIMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NDOJOCLFNJM != 0)
			{
				NDOJOCLFNJM = FAGMGGJEEDO.NDOJOCLFNJM;
			}
			if (FAGMGGJEEDO.DOAFPNNGGOP != 0)
			{
				DOAFPNNGGOP = FAGMGGJEEDO.DOAFPNNGGOP;
			}
			if (FAGMGGJEEDO.NHPBMHOLNIJ != 0)
			{
				NHPBMHOLNIJ = FAGMGGJEEDO.NHPBMHOLNIJ;
			}
			if (FAGMGGJEEDO.AFCKCGOPEPP != 0)
			{
				AFCKCGOPEPP = FAGMGGJEEDO.AFCKCGOPEPP;
			}
			if (FAGMGGJEEDO.BMDDKOLDNMO)
			{
				BMDDKOLDNMO = FAGMGGJEEDO.BMDDKOLDNMO;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NDOJOCLFNJM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NDOJOCLFNJM);
		}
		if (DOAFPNNGGOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DOAFPNNGGOP);
		}
		if (NHPBMHOLNIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NHPBMHOLNIJ);
		}
		if (AFCKCGOPEPP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AFCKCGOPEPP);
		}
		if (BMDDKOLDNMO)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NDOJOCLFNJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NDOJOCLFNJM);
		}
		if (DOAFPNNGGOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DOAFPNNGGOP);
		}
		if (NHPBMHOLNIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(NHPBMHOLNIJ);
		}
		if (AFCKCGOPEPP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(AFCKCGOPEPP);
		}
		if (BMDDKOLDNMO)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(BMDDKOLDNMO);
		}
	}

	[DebuggerNonUserCode]
	public HDBDOJNLIMC(HDBDOJNLIMC FAGMGGJEEDO)
		: this()
	{
		MPDGFGNCCCF = FAGMGGJEEDO.MPDGFGNCCCF;
		BPNFBODOAIK = FAGMGGJEEDO.BPNFBODOAIK;
		KJHDPMEKIEL = FAGMGGJEEDO.KJHDPMEKIEL;
		COJCBFKACCD = FAGMGGJEEDO.COJCBFKACCD;
		FGOAFDKDELL = FAGMGGJEEDO.FGOAFDKDELL;
	}
}
