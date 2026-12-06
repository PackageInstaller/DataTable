using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LNAPIEODEEL : FNJFJGIKAEC, IMessage<LNAPIEODEEL>, IMessage, IEquatable<LNAPIEODEEL>, IDeepCloneable<LNAPIEODEEL>
{
	private static readonly MessageParser<LNAPIEODEEL> MMNJJHHIGGP = new MessageParser<LNAPIEODEEL>(() => new LNAPIEODEEL());

	public const int JLHJFJBJOIJ = 1;

	private uint LFFOCFMPIMM;

	public const int FAFHGFABFHI = 2;

	private string CKDDDDLDCHF = "";

	public const int CAPHNECNMFL = 3;

	private string NALAPEHBBNJ = "";

	public const int EDBEAMBLPHP = 4;

	private string JEFDLOLDKGP = "";

	public const int GFMCFFIBJAO = 5;

	private uint GJMLECLOIOD;

	public const int OBNPAGPIAAA = 6;

	private uint OEIEPPKICOO;

	public const int OADBNJMDDCI = 7;

	private uint JJDKIDIMOLK;

	public const int MKNKKHONMCO = 8;

	private string DGIGCCLPEGP = "";

	public const int BDIKDPEFNDM = 9;

	private string KMGLPDEIEOL = "";

	public const int EPBOLAOGCGM = 10;

	private uint IIJHDKOJHFH;

	public const int LHFILLBOLMD = 11;

	private uint NBCIIJJLEDH;

	[DebuggerNonUserCode]
	public static MessageParser<LNAPIEODEEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ResourcesBarReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AOJFJLPGCDP
	{
		get
		{
			return LFFOCFMPIMM;
		}
		set
		{
			LFFOCFMPIMM = value;
		}
	}

	[DebuggerNonUserCode]
	public string KDIMCMLFLMH
	{
		get
		{
			return CKDDDDLDCHF;
		}
		set
		{
			CKDDDDLDCHF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BJFDOJOFELG
	{
		get
		{
			return NALAPEHBBNJ;
		}
		set
		{
			NALAPEHBBNJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OENBIMDCJNH
	{
		get
		{
			return JEFDLOLDKGP;
		}
		set
		{
			JEFDLOLDKGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint LFPLAOOIIHC
	{
		get
		{
			return GJMLECLOIOD;
		}
		set
		{
			GJMLECLOIOD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LEJKIPMNPJH
	{
		get
		{
			return OEIEPPKICOO;
		}
		set
		{
			OEIEPPKICOO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint AEPNEFPEBLP
	{
		get
		{
			return JJDKIDIMOLK;
		}
		set
		{
			JJDKIDIMOLK = value;
		}
	}

	[DebuggerNonUserCode]
	public string PEDEOFJGIJI
	{
		get
		{
			return DGIGCCLPEGP;
		}
		set
		{
			DGIGCCLPEGP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string FMAFNOGHPHD
	{
		get
		{
			return KMGLPDEIEOL;
		}
		set
		{
			KMGLPDEIEOL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint CEDNNFGAGCH
	{
		get
		{
			return IIJHDKOJHFH;
		}
		set
		{
			IIJHDKOJHFH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FFACIAEIGOI
	{
		get
		{
			return NBCIIJJLEDH;
		}
		set
		{
			NBCIIJJLEDH = value;
		}
	}

	public uint KHGLOCJNNNC => AOJFJLPGCDP;

	public string KLPGHIAFNLC => KDIMCMLFLMH;

	public string HLIPHBIPNJE => BJFDOJOFELG;

	public string AIJEKLCCMAE => OENBIMDCJNH;

	public uint DEMILDDLMBN => LFPLAOOIIHC;

	public uint PCMHOPPBGHO => LEJKIPMNPJH;

	public uint NPABCKBIPFH => AEPNEFPEBLP;

	public string LAIDIEOKCAB => PEDEOFJGIJI;

	public string NCPFDPNKMNC => FMAFNOGHPHD;

	public uint DPILHEMFMBE => CEDNNFGAGCH;

	public uint BGJPLOADJFO => FFACIAEIGOI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AOJFJLPGCDP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AOJFJLPGCDP);
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KDIMCMLFLMH);
		}
		if (BJFDOJOFELG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BJFDOJOFELG);
		}
		if (OENBIMDCJNH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OENBIMDCJNH);
		}
		if (LFPLAOOIIHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFPLAOOIIHC);
		}
		if (LEJKIPMNPJH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEJKIPMNPJH);
		}
		if (AEPNEFPEBLP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEPNEFPEBLP);
		}
		if (PEDEOFJGIJI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PEDEOFJGIJI);
		}
		if (FMAFNOGHPHD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FMAFNOGHPHD);
		}
		if (CEDNNFGAGCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEDNNFGAGCH);
		}
		if (FFACIAEIGOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FFACIAEIGOI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LNAPIEODEEL);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AOJFJLPGCDP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AOJFJLPGCDP);
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(KDIMCMLFLMH);
		}
		if (BJFDOJOFELG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BJFDOJOFELG);
		}
		if (OENBIMDCJNH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OENBIMDCJNH);
		}
		if (LFPLAOOIIHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LFPLAOOIIHC);
		}
		if (LEJKIPMNPJH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(LEJKIPMNPJH);
		}
		if (AEPNEFPEBLP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(AEPNEFPEBLP);
		}
		if (PEDEOFJGIJI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PEDEOFJGIJI);
		}
		if (FMAFNOGHPHD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteString(FMAFNOGHPHD);
		}
		if (CEDNNFGAGCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(CEDNNFGAGCH);
		}
		if (FFACIAEIGOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(FFACIAEIGOI);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LNAPIEODEEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AOJFJLPGCDP != 0)
			{
				AOJFJLPGCDP = FAGMGGJEEDO.AOJFJLPGCDP;
			}
			if (FAGMGGJEEDO.KDIMCMLFLMH.Length != 0)
			{
				KDIMCMLFLMH = FAGMGGJEEDO.KDIMCMLFLMH;
			}
			if (FAGMGGJEEDO.BJFDOJOFELG.Length != 0)
			{
				BJFDOJOFELG = FAGMGGJEEDO.BJFDOJOFELG;
			}
			if (FAGMGGJEEDO.OENBIMDCJNH.Length != 0)
			{
				OENBIMDCJNH = FAGMGGJEEDO.OENBIMDCJNH;
			}
			if (FAGMGGJEEDO.LFPLAOOIIHC != 0)
			{
				LFPLAOOIIHC = FAGMGGJEEDO.LFPLAOOIIHC;
			}
			if (FAGMGGJEEDO.LEJKIPMNPJH != 0)
			{
				LEJKIPMNPJH = FAGMGGJEEDO.LEJKIPMNPJH;
			}
			if (FAGMGGJEEDO.AEPNEFPEBLP != 0)
			{
				AEPNEFPEBLP = FAGMGGJEEDO.AEPNEFPEBLP;
			}
			if (FAGMGGJEEDO.PEDEOFJGIJI.Length != 0)
			{
				PEDEOFJGIJI = FAGMGGJEEDO.PEDEOFJGIJI;
			}
			if (FAGMGGJEEDO.FMAFNOGHPHD.Length != 0)
			{
				FMAFNOGHPHD = FAGMGGJEEDO.FMAFNOGHPHD;
			}
			if (FAGMGGJEEDO.CEDNNFGAGCH != 0)
			{
				CEDNNFGAGCH = FAGMGGJEEDO.CEDNNFGAGCH;
			}
			if (FAGMGGJEEDO.FFACIAEIGOI != 0)
			{
				FFACIAEIGOI = FAGMGGJEEDO.FFACIAEIGOI;
			}
		}
	}

	[DebuggerNonUserCode]
	public LNAPIEODEEL(LNAPIEODEEL FAGMGGJEEDO)
		: this()
	{
		LFFOCFMPIMM = FAGMGGJEEDO.LFFOCFMPIMM;
		CKDDDDLDCHF = FAGMGGJEEDO.CKDDDDLDCHF;
		NALAPEHBBNJ = FAGMGGJEEDO.NALAPEHBBNJ;
		JEFDLOLDKGP = FAGMGGJEEDO.JEFDLOLDKGP;
		GJMLECLOIOD = FAGMGGJEEDO.GJMLECLOIOD;
		OEIEPPKICOO = FAGMGGJEEDO.OEIEPPKICOO;
		JJDKIDIMOLK = FAGMGGJEEDO.JJDKIDIMOLK;
		DGIGCCLPEGP = FAGMGGJEEDO.DGIGCCLPEGP;
		KMGLPDEIEOL = FAGMGGJEEDO.KMGLPDEIEOL;
		IIJHDKOJHFH = FAGMGGJEEDO.IIJHDKOJHFH;
		NBCIIJJLEDH = FAGMGGJEEDO.NBCIIJJLEDH;
	}

	public override long GetID()
	{
		return AOJFJLPGCDP;
	}

	[DebuggerNonUserCode]
	public LNAPIEODEEL Clone()
	{
		return new LNAPIEODEEL(this);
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
				AOJFJLPGCDP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KDIMCMLFLMH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BJFDOJOFELG = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OENBIMDCJNH = NJLELAOLJLP.ReadString();
				break;
			case 40u:
				LFPLAOOIIHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				LEJKIPMNPJH = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				AEPNEFPEBLP = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PEDEOFJGIJI = NJLELAOLJLP.ReadString();
				break;
			case 74u:
				FMAFNOGHPHD = NJLELAOLJLP.ReadString();
				break;
			case 80u:
				CEDNNFGAGCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				FFACIAEIGOI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LNAPIEODEEL()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(LNAPIEODEEL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AOJFJLPGCDP != FAGMGGJEEDO.AOJFJLPGCDP)
		{
			return false;
		}
		if (KDIMCMLFLMH != FAGMGGJEEDO.KDIMCMLFLMH)
		{
			return false;
		}
		if (BJFDOJOFELG != FAGMGGJEEDO.BJFDOJOFELG)
		{
			return false;
		}
		if (OENBIMDCJNH != FAGMGGJEEDO.OENBIMDCJNH)
		{
			return false;
		}
		if (LFPLAOOIIHC != FAGMGGJEEDO.LFPLAOOIIHC)
		{
			return false;
		}
		if (LEJKIPMNPJH != FAGMGGJEEDO.LEJKIPMNPJH)
		{
			return false;
		}
		if (AEPNEFPEBLP != FAGMGGJEEDO.AEPNEFPEBLP)
		{
			return false;
		}
		if (PEDEOFJGIJI != FAGMGGJEEDO.PEDEOFJGIJI)
		{
			return false;
		}
		if (FMAFNOGHPHD != FAGMGGJEEDO.FMAFNOGHPHD)
		{
			return false;
		}
		if (CEDNNFGAGCH != FAGMGGJEEDO.CEDNNFGAGCH)
		{
			return false;
		}
		if (FFACIAEIGOI != FAGMGGJEEDO.FFACIAEIGOI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AOJFJLPGCDP != 0)
		{
			num ^= AOJFJLPGCDP.GetHashCode();
		}
		if (KDIMCMLFLMH.Length != 0)
		{
			num ^= KDIMCMLFLMH.GetHashCode();
		}
		if (BJFDOJOFELG.Length != 0)
		{
			num ^= BJFDOJOFELG.GetHashCode();
		}
		if (OENBIMDCJNH.Length != 0)
		{
			num ^= OENBIMDCJNH.GetHashCode();
		}
		if (LFPLAOOIIHC != 0)
		{
			num ^= LFPLAOOIIHC.GetHashCode();
		}
		if (LEJKIPMNPJH != 0)
		{
			num ^= LEJKIPMNPJH.GetHashCode();
		}
		if (AEPNEFPEBLP != 0)
		{
			num ^= AEPNEFPEBLP.GetHashCode();
		}
		if (PEDEOFJGIJI.Length != 0)
		{
			num ^= PEDEOFJGIJI.GetHashCode();
		}
		if (FMAFNOGHPHD.Length != 0)
		{
			num ^= FMAFNOGHPHD.GetHashCode();
		}
		if (CEDNNFGAGCH != 0)
		{
			num ^= CEDNNFGAGCH.GetHashCode();
		}
		if (FFACIAEIGOI != 0)
		{
			num ^= FFACIAEIGOI.GetHashCode();
		}
		return num;
	}
}
