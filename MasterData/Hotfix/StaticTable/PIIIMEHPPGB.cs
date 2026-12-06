using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PIIIMEHPPGB : FNJFJGIKAEC, IMessage<PIIIMEHPPGB>, IMessage, IEquatable<PIIIMEHPPGB>, IDeepCloneable<PIIIMEHPPGB>
{
	private static readonly MessageParser<PIIIMEHPPGB> MMNJJHHIGGP = new MessageParser<PIIIMEHPPGB>(() => new PIIIMEHPPGB());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int ODIEHIADGMA = 2;

	private uint EAKBONDPAIC;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int PIIEBEMDEMH = 4;

	private uint EGPFIMGONIF;

	public const int NCINFPFKICI = 5;

	private string JIOBJNKOKNA = "";

	public const int CNIENCLALDL = 6;

	private string NFLIBCHKOEM = "";

	public const int BGKOLIOFAJK = 7;

	private string LFNJFGIMFHM = "";

	public const int DLIDOPPJGDH = 8;

	private string HCBJODBMHIK = "";

	public const int MBKDANLEPDK = 9;

	private string GCMIOPOCHGH = "";

	[DebuggerNonUserCode]
	public static MessageParser<PIIIMEHPPGB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsIobjDepotV1Reflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[DebuggerNonUserCode]
	public int MMDABBJGEAC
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
	public uint PLELINGNBKM
	{
		get
		{
			return EGPFIMGONIF;
		}
		set
		{
			EGPFIMGONIF = value;
		}
	}

	[DebuggerNonUserCode]
	public string BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OJCMHBFMPAM
	{
		get
		{
			return NFLIBCHKOEM;
		}
		set
		{
			NFLIBCHKOEM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MBBACMGANGM
	{
		get
		{
			return LFNJFGIMFHM;
		}
		set
		{
			LFNJFGIMFHM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint DAIHIDLLBGH => CAPFJNDIMAF;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string NLEPJEHDPIN => OJCMHBFMPAM;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string PAPJDGEPNMB => NLCEOGLCJCH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
		}
		if (MMDABBJGEAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt32(MMDABBJGEAC);
		}
		if (PLELINGNBKM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PLELINGNBKM);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(BMPKMJAHGJB);
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(OJCMHBFMPAM);
		}
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(NLCEOGLCJCH);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PIIIMEHPPGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
			{
				CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
			}
			if (FAGMGGJEEDO.MMDABBJGEAC != 0)
			{
				MMDABBJGEAC = FAGMGGJEEDO.MMDABBJGEAC;
			}
			if (FAGMGGJEEDO.PLELINGNBKM != 0)
			{
				PLELINGNBKM = FAGMGGJEEDO.PLELINGNBKM;
			}
			if (FAGMGGJEEDO.BMPKMJAHGJB.Length != 0)
			{
				BMPKMJAHGJB = FAGMGGJEEDO.BMPKMJAHGJB;
			}
			if (FAGMGGJEEDO.OJCMHBFMPAM.Length != 0)
			{
				OJCMHBFMPAM = FAGMGGJEEDO.OJCMHBFMPAM;
			}
			if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
			{
				DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH.Length != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PIIIMEHPPGB);
	}

	[DebuggerNonUserCode]
	public bool Equals(PIIIMEHPPGB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		if (MMDABBJGEAC != FAGMGGJEEDO.MMDABBJGEAC)
		{
			return false;
		}
		if (PLELINGNBKM != FAGMGGJEEDO.PLELINGNBKM)
		{
			return false;
		}
		if (BMPKMJAHGJB != FAGMGGJEEDO.BMPKMJAHGJB)
		{
			return false;
		}
		if (OJCMHBFMPAM != FAGMGGJEEDO.OJCMHBFMPAM)
		{
			return false;
		}
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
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
	public PIIIMEHPPGB(PIIIMEHPPGB FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		NFLIBCHKOEM = FAGMGGJEEDO.NFLIBCHKOEM;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
	}

	[DebuggerNonUserCode]
	public PIIIMEHPPGB Clone()
	{
		return new PIIIMEHPPGB(this);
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MMDABBJGEAC = NJLELAOLJLP.ReadInt32();
				break;
			case 32u:
				PLELINGNBKM = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				BMPKMJAHGJB = NJLELAOLJLP.ReadString();
				break;
			case 50u:
				OJCMHBFMPAM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PIIIMEHPPGB()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (MMDABBJGEAC != 0)
		{
			num ^= MMDABBJGEAC.GetHashCode();
		}
		if (PLELINGNBKM != 0)
		{
			num ^= PLELINGNBKM.GetHashCode();
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			num ^= OJCMHBFMPAM.GetHashCode();
		}
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (MMDABBJGEAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MMDABBJGEAC);
		}
		if (PLELINGNBKM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLELINGNBKM);
		}
		if (BMPKMJAHGJB.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BMPKMJAHGJB);
		}
		if (OJCMHBFMPAM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJCMHBFMPAM);
		}
		if (MBBACMGANGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (NLCEOGLCJCH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NLCEOGLCJCH);
		}
		return num;
	}
}
