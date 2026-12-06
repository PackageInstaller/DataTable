using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class POOIFAGGJFC : FNJFJGIKAEC, IMessage<POOIFAGGJFC>, IMessage, IEquatable<POOIFAGGJFC>, IDeepCloneable<POOIFAGGJFC>
{
	private static readonly MessageParser<POOIFAGGJFC> MMNJJHHIGGP = new MessageParser<POOIFAGGJFC>(() => new POOIFAGGJFC());

	public const int PAIMCPPOHAI = 1;

	private uint BCMPLBCHPBF;

	public const int MIEOHHEGMIH = 2;

	private uint NAJBBPEDLOM;

	public const int DLGLBLBPFNP = 3;

	private int HLOHLCDGMDN;

	public const int PIIEBEMDEMH = 4;

	private uint EGPFIMGONIF;

	public const int DAMIIFLNKAH = 5;

	private uint OAKCAMDHIFP;

	public const int BBAJLOLIKEJ = 6;

	private string DNCGMMMAEPI = "";

	public const int JNEBMEPMGJE = 7;

	private string FNIAFHGMPKE = "";

	public const int HFBJEJGIBKD = 8;

	private string LFNCMOIHFMN = "";

	[DebuggerNonUserCode]
	public static MessageParser<POOIFAGGJFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovPoiDepotV1Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BHCAFDBINDE
	{
		get
		{
			return OAKCAMDHIFP;
		}
		set
		{
			OAKCAMDHIFP = value;
		}
	}

	[DebuggerNonUserCode]
	public string CMPBLLLLJFC
	{
		get
		{
			return DNCGMMMAEPI;
		}
		set
		{
			DNCGMMMAEPI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DNNOHGOLPOH
	{
		get
		{
			return FNIAFHGMPKE;
		}
		set
		{
			FNIAFHGMPKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string DHHDCBFEGND
	{
		get
		{
			return LFNCMOIHFMN;
		}
		set
		{
			LFNCMOIHFMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint FJLPDJOIEAI => EEKPIJAHOFK;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int CNIAKPFKFJF => MMDABBJGEAC;

	public uint GLIHMAIJMIF => PLELINGNBKM;

	public uint KIFFGOBMDIN => BHCAFDBINDE;

	public string JFBFPEFLJPM => CMPBLLLLJFC;

	public string PJAELKDPLOM => DNNOHGOLPOH;

	public string BMBDADADLDO => DHHDCBFEGND;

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
		if (BHCAFDBINDE != 0)
		{
			num ^= BHCAFDBINDE.GetHashCode();
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			num ^= CMPBLLLLJFC.GetHashCode();
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			num ^= DNNOHGOLPOH.GetHashCode();
		}
		if (DHHDCBFEGND.Length != 0)
		{
			num ^= DHHDCBFEGND.GetHashCode();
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

	[DebuggerNonUserCode]
	public POOIFAGGJFC Clone()
	{
		return new POOIFAGGJFC(this);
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
			case 40u:
				BHCAFDBINDE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CMPBLLLLJFC = NJLELAOLJLP.ReadString();
				break;
			case 58u:
				DNNOHGOLPOH = NJLELAOLJLP.ReadString();
				break;
			case 66u:
				DHHDCBFEGND = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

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
		if (BHCAFDBINDE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BHCAFDBINDE);
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteString(CMPBLLLLJFC);
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteString(DNNOHGOLPOH);
		}
		if (DHHDCBFEGND.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(DHHDCBFEGND);
		}
	}

	[DebuggerNonUserCode]
	public POOIFAGGJFC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(POOIFAGGJFC FAGMGGJEEDO)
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
			if (FAGMGGJEEDO.BHCAFDBINDE != 0)
			{
				BHCAFDBINDE = FAGMGGJEEDO.BHCAFDBINDE;
			}
			if (FAGMGGJEEDO.CMPBLLLLJFC.Length != 0)
			{
				CMPBLLLLJFC = FAGMGGJEEDO.CMPBLLLLJFC;
			}
			if (FAGMGGJEEDO.DNNOHGOLPOH.Length != 0)
			{
				DNNOHGOLPOH = FAGMGGJEEDO.DNNOHGOLPOH;
			}
			if (FAGMGGJEEDO.DHHDCBFEGND.Length != 0)
			{
				DHHDCBFEGND = FAGMGGJEEDO.DHHDCBFEGND;
			}
		}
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
		if (BHCAFDBINDE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BHCAFDBINDE);
		}
		if (CMPBLLLLJFC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMPBLLLLJFC);
		}
		if (DNNOHGOLPOH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DNNOHGOLPOH);
		}
		if (DHHDCBFEGND.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DHHDCBFEGND);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public POOIFAGGJFC(POOIFAGGJFC FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HLOHLCDGMDN = FAGMGGJEEDO.HLOHLCDGMDN;
		EGPFIMGONIF = FAGMGGJEEDO.EGPFIMGONIF;
		OAKCAMDHIFP = FAGMGGJEEDO.OAKCAMDHIFP;
		DNCGMMMAEPI = FAGMGGJEEDO.DNCGMMMAEPI;
		FNIAFHGMPKE = FAGMGGJEEDO.FNIAFHGMPKE;
		LFNCMOIHFMN = FAGMGGJEEDO.LFNCMOIHFMN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as POOIFAGGJFC);
	}

	[DebuggerNonUserCode]
	public bool Equals(POOIFAGGJFC FAGMGGJEEDO)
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
		if (BHCAFDBINDE != FAGMGGJEEDO.BHCAFDBINDE)
		{
			return false;
		}
		if (CMPBLLLLJFC != FAGMGGJEEDO.CMPBLLLLJFC)
		{
			return false;
		}
		if (DNNOHGOLPOH != FAGMGGJEEDO.DNNOHGOLPOH)
		{
			return false;
		}
		if (DHHDCBFEGND != FAGMGGJEEDO.DHHDCBFEGND)
		{
			return false;
		}
		return true;
	}
}
