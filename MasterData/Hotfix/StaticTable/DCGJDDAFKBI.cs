using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class DCGJDDAFKBI : FNJFJGIKAEC, IMessage<DCGJDDAFKBI>, IMessage, IEquatable<DCGJDDAFKBI>, IDeepCloneable<DCGJDDAFKBI>
{
	private static readonly MessageParser<DCGJDDAFKBI> MMNJJHHIGGP = new MessageParser<DCGJDDAFKBI>(() => new DCGJDDAFKBI());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int IJPHHHFONLD = 2;

	private uint BNPFECJGOCG;

	public const int MIHLPOEKNJG = 3;

	private uint OFFJOCAMDKO;

	public const int PBBJHMHDOIM = 4;

	private JPKBLHJDOAI BKMLKFIACIM;

	public const int CHHAKBDELKP = 5;

	private uint BPBDIOKAKLE;

	public const int LAPIAMBKNOC = 6;

	private JPKBLHJDOAI NLHNPKODGHJ;

	public const int LJFEODDKJDM = 7;

	private uint LFFONKEBMGN;

	public const int GNKPGMBMODO = 8;

	private JPKBLHJDOAI HMEPNLEJACH;

	public const int BIKDLGDJMCN = 9;

	private uint KMJGBILEOPE;

	public const int HNGADAKCFHD = 10;

	private JPKBLHJDOAI DLKKFNMNPOM;

	public const int JFINDHKANMD = 11;

	private uint OIAOIJFIHLG;

	[DebuggerNonUserCode]
	public static MessageParser<DCGJDDAFKBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => CombatSettingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BNMIMODLHDJ
	{
		get
		{
			return BNPFECJGOCG;
		}
		set
		{
			BNPFECJGOCG = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KGFOJLHIEBC
	{
		get
		{
			return OFFJOCAMDKO;
		}
		set
		{
			OFFJOCAMDKO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI JOEJBMOPFCB
	{
		get
		{
			return BKMLKFIACIM;
		}
		set
		{
			BKMLKFIACIM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PGNLLCLPIPJ
	{
		get
		{
			return BPBDIOKAKLE;
		}
		set
		{
			BPBDIOKAKLE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FCKIJKDPHDK
	{
		get
		{
			return NLHNPKODGHJ;
		}
		set
		{
			NLHNPKODGHJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CAEOPINMABG
	{
		get
		{
			return LFFONKEBMGN;
		}
		set
		{
			LFFONKEBMGN = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI LFPLNOOPDDE
	{
		get
		{
			return HMEPNLEJACH;
		}
		set
		{
			HMEPNLEJACH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JOCEBBCHNMH
	{
		get
		{
			return KMJGBILEOPE;
		}
		set
		{
			KMJGBILEOPE = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI BJMDPOBJALK
	{
		get
		{
			return DLKKFNMNPOM;
		}
		set
		{
			DLKKFNMNPOM = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GJEEKJDPICO
	{
		get
		{
			return OIAOIJFIHLG;
		}
		set
		{
			OIAOIJFIHLG = value;
		}
	}

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public uint NBFLLOOIEMA => BNMIMODLHDJ;

	public uint DEGFCCGNODK => KGFOJLHIEBC;

	public JPKBLHJDOAI GFNCCBEFNLH => JOEJBMOPFCB;

	public uint AEDJIIJLAGA => PGNLLCLPIPJ;

	public JPKBLHJDOAI PIIKPKJJPNL => FCKIJKDPHDK;

	public uint LCACIDOODFE => CAEOPINMABG;

	public JPKBLHJDOAI KNMLAFOKNLM => LFPLNOOPDDE;

	public uint MMDIFMNMIDN => JOCEBBCHNMH;

	public JPKBLHJDOAI LLPBMOILFBM => BJMDPOBJALK;

	public uint OBALNHOLHHD => GJEEKJDPICO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (BNMIMODLHDJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BNMIMODLHDJ);
		}
		if (KGFOJLHIEBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KGFOJLHIEBC);
		}
		if (BKMLKFIACIM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JOEJBMOPFCB);
		}
		if (PGNLLCLPIPJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PGNLLCLPIPJ);
		}
		if (NLHNPKODGHJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCKIJKDPHDK);
		}
		if (CAEOPINMABG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAEOPINMABG);
		}
		if (HMEPNLEJACH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFPLNOOPDDE);
		}
		if (JOCEBBCHNMH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOCEBBCHNMH);
		}
		if (DLKKFNMNPOM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJMDPOBJALK);
		}
		if (GJEEKJDPICO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GJEEKJDPICO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (BNMIMODLHDJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BNMIMODLHDJ);
		}
		if (KGFOJLHIEBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KGFOJLHIEBC);
		}
		if (BKMLKFIACIM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(JOEJBMOPFCB);
		}
		if (PGNLLCLPIPJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(PGNLLCLPIPJ);
		}
		if (NLHNPKODGHJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FCKIJKDPHDK);
		}
		if (CAEOPINMABG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(CAEOPINMABG);
		}
		if (HMEPNLEJACH != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(LFPLNOOPDDE);
		}
		if (JOCEBBCHNMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(JOCEBBCHNMH);
		}
		if (DLKKFNMNPOM != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(BJMDPOBJALK);
		}
		if (GJEEKJDPICO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(GJEEKJDPICO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DCGJDDAFKBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
		{
			JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
		}
		if (FAGMGGJEEDO.BNMIMODLHDJ != 0)
		{
			BNMIMODLHDJ = FAGMGGJEEDO.BNMIMODLHDJ;
		}
		if (FAGMGGJEEDO.KGFOJLHIEBC != 0)
		{
			KGFOJLHIEBC = FAGMGGJEEDO.KGFOJLHIEBC;
		}
		if (FAGMGGJEEDO.BKMLKFIACIM != null)
		{
			if (BKMLKFIACIM == null)
			{
				BKMLKFIACIM = new JPKBLHJDOAI();
			}
			JOEJBMOPFCB.MergeFrom(FAGMGGJEEDO.JOEJBMOPFCB);
		}
		if (FAGMGGJEEDO.PGNLLCLPIPJ != 0)
		{
			PGNLLCLPIPJ = FAGMGGJEEDO.PGNLLCLPIPJ;
		}
		if (FAGMGGJEEDO.NLHNPKODGHJ != null)
		{
			if (NLHNPKODGHJ == null)
			{
				NLHNPKODGHJ = new JPKBLHJDOAI();
			}
			FCKIJKDPHDK.MergeFrom(FAGMGGJEEDO.FCKIJKDPHDK);
		}
		if (FAGMGGJEEDO.CAEOPINMABG != 0)
		{
			CAEOPINMABG = FAGMGGJEEDO.CAEOPINMABG;
		}
		if (FAGMGGJEEDO.HMEPNLEJACH != null)
		{
			if (HMEPNLEJACH == null)
			{
				HMEPNLEJACH = new JPKBLHJDOAI();
			}
			LFPLNOOPDDE.MergeFrom(FAGMGGJEEDO.LFPLNOOPDDE);
		}
		if (FAGMGGJEEDO.JOCEBBCHNMH != 0)
		{
			JOCEBBCHNMH = FAGMGGJEEDO.JOCEBBCHNMH;
		}
		if (FAGMGGJEEDO.DLKKFNMNPOM != null)
		{
			if (DLKKFNMNPOM == null)
			{
				DLKKFNMNPOM = new JPKBLHJDOAI();
			}
			BJMDPOBJALK.MergeFrom(FAGMGGJEEDO.BJMDPOBJALK);
		}
		if (FAGMGGJEEDO.GJEEKJDPICO != 0)
		{
			GJEEKJDPICO = FAGMGGJEEDO.GJEEKJDPICO;
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DCGJDDAFKBI);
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BNMIMODLHDJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KGFOJLHIEBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (BKMLKFIACIM == null)
				{
					BKMLKFIACIM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BKMLKFIACIM);
				break;
			case 40u:
				PGNLLCLPIPJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (NLHNPKODGHJ == null)
				{
					NLHNPKODGHJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(NLHNPKODGHJ);
				break;
			case 56u:
				CAEOPINMABG = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				if (HMEPNLEJACH == null)
				{
					HMEPNLEJACH = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HMEPNLEJACH);
				break;
			case 72u:
				JOCEBBCHNMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (DLKKFNMNPOM == null)
				{
					DLKKFNMNPOM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DLKKFNMNPOM);
				break;
			case 88u:
				GJEEKJDPICO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (BNMIMODLHDJ != 0)
		{
			num ^= BNMIMODLHDJ.GetHashCode();
		}
		if (KGFOJLHIEBC != 0)
		{
			num ^= KGFOJLHIEBC.GetHashCode();
		}
		if (BKMLKFIACIM != null)
		{
			num ^= JOEJBMOPFCB.GetHashCode();
		}
		if (PGNLLCLPIPJ != 0)
		{
			num ^= PGNLLCLPIPJ.GetHashCode();
		}
		if (NLHNPKODGHJ != null)
		{
			num ^= FCKIJKDPHDK.GetHashCode();
		}
		if (CAEOPINMABG != 0)
		{
			num ^= CAEOPINMABG.GetHashCode();
		}
		if (HMEPNLEJACH != null)
		{
			num ^= LFPLNOOPDDE.GetHashCode();
		}
		if (JOCEBBCHNMH != 0)
		{
			num ^= JOCEBBCHNMH.GetHashCode();
		}
		if (DLKKFNMNPOM != null)
		{
			num ^= BJMDPOBJALK.GetHashCode();
		}
		if (GJEEKJDPICO != 0)
		{
			num ^= GJEEKJDPICO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DCGJDDAFKBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (BNMIMODLHDJ != FAGMGGJEEDO.BNMIMODLHDJ)
		{
			return false;
		}
		if (KGFOJLHIEBC != FAGMGGJEEDO.KGFOJLHIEBC)
		{
			return false;
		}
		if (!object.Equals(JOEJBMOPFCB, FAGMGGJEEDO.JOEJBMOPFCB))
		{
			return false;
		}
		if (PGNLLCLPIPJ != FAGMGGJEEDO.PGNLLCLPIPJ)
		{
			return false;
		}
		if (!object.Equals(FCKIJKDPHDK, FAGMGGJEEDO.FCKIJKDPHDK))
		{
			return false;
		}
		if (CAEOPINMABG != FAGMGGJEEDO.CAEOPINMABG)
		{
			return false;
		}
		if (!object.Equals(LFPLNOOPDDE, FAGMGGJEEDO.LFPLNOOPDDE))
		{
			return false;
		}
		if (JOCEBBCHNMH != FAGMGGJEEDO.JOCEBBCHNMH)
		{
			return false;
		}
		if (!object.Equals(BJMDPOBJALK, FAGMGGJEEDO.BJMDPOBJALK))
		{
			return false;
		}
		if (GJEEKJDPICO != FAGMGGJEEDO.GJEEKJDPICO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DCGJDDAFKBI(DCGJDDAFKBI FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		BNPFECJGOCG = FAGMGGJEEDO.BNPFECJGOCG;
		OFFJOCAMDKO = FAGMGGJEEDO.OFFJOCAMDKO;
		JOEJBMOPFCB = ((FAGMGGJEEDO.BKMLKFIACIM != null) ? FAGMGGJEEDO.JOEJBMOPFCB.Clone() : null);
		BPBDIOKAKLE = FAGMGGJEEDO.BPBDIOKAKLE;
		FCKIJKDPHDK = ((FAGMGGJEEDO.NLHNPKODGHJ != null) ? FAGMGGJEEDO.FCKIJKDPHDK.Clone() : null);
		LFFONKEBMGN = FAGMGGJEEDO.LFFONKEBMGN;
		LFPLNOOPDDE = ((FAGMGGJEEDO.HMEPNLEJACH != null) ? FAGMGGJEEDO.LFPLNOOPDDE.Clone() : null);
		KMJGBILEOPE = FAGMGGJEEDO.KMJGBILEOPE;
		BJMDPOBJALK = ((FAGMGGJEEDO.DLKKFNMNPOM != null) ? FAGMGGJEEDO.BJMDPOBJALK.Clone() : null);
		OIAOIJFIHLG = FAGMGGJEEDO.OIAOIJFIHLG;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public DCGJDDAFKBI()
	{
	}

	[DebuggerNonUserCode]
	public DCGJDDAFKBI Clone()
	{
		return new DCGJDDAFKBI(this);
	}
}
