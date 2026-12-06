using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EPDHJBBJMGM : FNJFJGIKAEC, IMessage<EPDHJBBJMGM>, IMessage, IEquatable<EPDHJBBJMGM>, IDeepCloneable<EPDHJBBJMGM>
{
	private static readonly MessageParser<EPDHJBBJMGM> MMNJJHHIGGP = new MessageParser<EPDHJBBJMGM>(() => new EPDHJBBJMGM());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int PIIEBEMDEMH = 4;

	private uint EGPFIMGONIF;

	public const int NCINFPFKICI = 5;

	private string JIOBJNKOKNA = "";

	public const int BGKOLIOFAJK = 6;

	private string LFNJFGIMFHM = "";

	public const int BJJEOJJOPFA = 7;

	private string GFNNAJFHEPI = "";

	public const int DIHLDIJBCHJ = 8;

	private string FFEELNDFJDA = "";

	[DebuggerNonUserCode]
	public static MessageParser<EPDHJBBJMGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsNpcDepotV1Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public string PPANAODJOAE
	{
		get
		{
			return GFNNAJFHEPI;
		}
		set
		{
			GFNNAJFHEPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DEEAIMMGHKF
	{
		get
		{
			return FFEELNDFJDA;
		}
		set
		{
			FFEELNDFJDA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public string OPADFCOKLIM => BMPKMJAHGJB;

	public string LLKOLAIIBDB => MBBACMGANGM;

	public string BDPHGJHJDIA => PPANAODJOAE;

	public string MIPIEKOMDPF => DEEAIMMGHKF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EEKPIJAHOFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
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
		if (MBBACMGANGM.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(MBBACMGANGM);
		}
		if (PPANAODJOAE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(PPANAODJOAE);
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DEEAIMMGHKF);
		}
	}

	[DebuggerNonUserCode]
	public EPDHJBBJMGM Clone()
	{
		return new EPDHJBBJMGM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(EPDHJBBJMGM FAGMGGJEEDO)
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
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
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
		if (MBBACMGANGM != FAGMGGJEEDO.MBBACMGANGM)
		{
			return false;
		}
		if (PPANAODJOAE != FAGMGGJEEDO.PPANAODJOAE)
		{
			return false;
		}
		if (DEEAIMMGHKF != FAGMGGJEEDO.DEEAIMMGHKF)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EPDHJBBJMGM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EPDHJBBJMGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EEKPIJAHOFK != 0)
			{
				EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
			}
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
			if (FAGMGGJEEDO.MBBACMGANGM.Length != 0)
			{
				MBBACMGANGM = FAGMGGJEEDO.MBBACMGANGM;
			}
			if (FAGMGGJEEDO.PPANAODJOAE.Length != 0)
			{
				PPANAODJOAE = FAGMGGJEEDO.PPANAODJOAE;
			}
			if (FAGMGGJEEDO.DEEAIMMGHKF.Length != 0)
			{
				DEEAIMMGHKF = FAGMGGJEEDO.DEEAIMMGHKF;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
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
		if (MBBACMGANGM.Length != 0)
		{
			num ^= MBBACMGANGM.GetHashCode();
		}
		if (PPANAODJOAE.Length != 0)
		{
			num ^= PPANAODJOAE.GetHashCode();
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			num ^= DEEAIMMGHKF.GetHashCode();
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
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
				MBBACMGANGM = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				PPANAODJOAE = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DEEAIMMGHKF = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EPDHJBBJMGM(EPDHJBBJMGM FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		JIOBJNKOKNA = FAGMGGJEEDO.JIOBJNKOKNA;
		LFNJFGIMFHM = FAGMGGJEEDO.LFNJFGIMFHM;
		GFNNAJFHEPI = FAGMGGJEEDO.GFNNAJFHEPI;
		FFEELNDFJDA = FAGMGGJEEDO.FFEELNDFJDA;
	}

	[DebuggerNonUserCode]
	public EPDHJBBJMGM()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EEKPIJAHOFK);
		}
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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
		if (MBBACMGANGM.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MBBACMGANGM);
		}
		if (PPANAODJOAE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPANAODJOAE);
		}
		if (DEEAIMMGHKF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DEEAIMMGHKF);
		}
		return num;
	}

	public override long GetID()
	{
		return EEKPIJAHOFK;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
