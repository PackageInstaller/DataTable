using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class AIFNJHJFEJB : FNJFJGIKAEC, IMessage<AIFNJHJFEJB>, IMessage, IEquatable<AIFNJHJFEJB>, IDeepCloneable<AIFNJHJFEJB>
{
	private static readonly MessageParser<AIFNJHJFEJB> MMNJJHHIGGP = new MessageParser<AIFNJHJFEJB>(() => new AIFNJHJFEJB());

	public const int IBBIHMDJMON = 1;

	private uint PCFPMIJGFPO;

	public const int OHAOBHMFELF = 2;

	private uint KBMGFNOLEBI;

	public const int EGJGPEKJGAC = 3;

	private uint JGLLFPGKIFK;

	public const int GDNCIFHDOGE = 4;

	private uint DBNCHFHJCDK;

	public const int MGCFHHCEEIC = 5;

	private uint OIEJMLKHCJG;

	[DebuggerNonUserCode]
	public static MessageParser<AIFNJHJFEJB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjElementGridReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NJAPFKJDJBP
	{
		get
		{
			return PCFPMIJGFPO;
		}
		set
		{
			PCFPMIJGFPO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DDENELJEHNO
	{
		get
		{
			return KBMGFNOLEBI;
		}
		set
		{
			KBMGFNOLEBI = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KAKMDPLONFJ
	{
		get
		{
			return JGLLFPGKIFK;
		}
		set
		{
			JGLLFPGKIFK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BIBLIFIELFN
	{
		get
		{
			return DBNCHFHJCDK;
		}
		set
		{
			DBNCHFHJCDK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FBJFCGMJFHK
	{
		get
		{
			return OIEJMLKHCJG;
		}
		set
		{
			OIEJMLKHCJG = value;
		}
	}

	public uint FOFDDIEMHCJ => NJAPFKJDJBP;

	public uint BPIOCGBOBMD => DDENELJEHNO;

	public uint IGENALFBJBD => KAKMDPLONFJ;

	public uint AJDIKOFOEIA => BIBLIFIELFN;

	public uint AJCAJOAADOC => FBJFCGMJFHK;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AIFNJHJFEJB);
	}

	public override long GetID()
	{
		return NJAPFKJDJBP;
	}

	[DebuggerNonUserCode]
	public AIFNJHJFEJB()
	{
	}

	[DebuggerNonUserCode]
	public AIFNJHJFEJB(AIFNJHJFEJB FAGMGGJEEDO)
		: this()
	{
		PCFPMIJGFPO = FAGMGGJEEDO.PCFPMIJGFPO;
		KBMGFNOLEBI = FAGMGGJEEDO.KBMGFNOLEBI;
		JGLLFPGKIFK = FAGMGGJEEDO.JGLLFPGKIFK;
		DBNCHFHJCDK = FAGMGGJEEDO.DBNCHFHJCDK;
		OIEJMLKHCJG = FAGMGGJEEDO.OIEJMLKHCJG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(AIFNJHJFEJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NJAPFKJDJBP != FAGMGGJEEDO.NJAPFKJDJBP)
		{
			return false;
		}
		if (DDENELJEHNO != FAGMGGJEEDO.DDENELJEHNO)
		{
			return false;
		}
		if (KAKMDPLONFJ != FAGMGGJEEDO.KAKMDPLONFJ)
		{
			return false;
		}
		if (BIBLIFIELFN != FAGMGGJEEDO.BIBLIFIELFN)
		{
			return false;
		}
		if (FBJFCGMJFHK != FAGMGGJEEDO.FBJFCGMJFHK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AIFNJHJFEJB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.NJAPFKJDJBP != 0)
			{
				NJAPFKJDJBP = FAGMGGJEEDO.NJAPFKJDJBP;
			}
			if (FAGMGGJEEDO.DDENELJEHNO != 0)
			{
				DDENELJEHNO = FAGMGGJEEDO.DDENELJEHNO;
			}
			if (FAGMGGJEEDO.KAKMDPLONFJ != 0)
			{
				KAKMDPLONFJ = FAGMGGJEEDO.KAKMDPLONFJ;
			}
			if (FAGMGGJEEDO.BIBLIFIELFN != 0)
			{
				BIBLIFIELFN = FAGMGGJEEDO.BIBLIFIELFN;
			}
			if (FAGMGGJEEDO.FBJFCGMJFHK != 0)
			{
				FBJFCGMJFHK = FAGMGGJEEDO.FBJFCGMJFHK;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NJAPFKJDJBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NJAPFKJDJBP);
		}
		if (DDENELJEHNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DDENELJEHNO);
		}
		if (KAKMDPLONFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KAKMDPLONFJ);
		}
		if (BIBLIFIELFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(BIBLIFIELFN);
		}
		if (FBJFCGMJFHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FBJFCGMJFHK);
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
				NJAPFKJDJBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DDENELJEHNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KAKMDPLONFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				BIBLIFIELFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FBJFCGMJFHK = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public AIFNJHJFEJB Clone()
	{
		return new AIFNJHJFEJB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NJAPFKJDJBP != 0)
		{
			num ^= NJAPFKJDJBP.GetHashCode();
		}
		if (DDENELJEHNO != 0)
		{
			num ^= DDENELJEHNO.GetHashCode();
		}
		if (KAKMDPLONFJ != 0)
		{
			num ^= KAKMDPLONFJ.GetHashCode();
		}
		if (BIBLIFIELFN != 0)
		{
			num ^= BIBLIFIELFN.GetHashCode();
		}
		if (FBJFCGMJFHK != 0)
		{
			num ^= FBJFCGMJFHK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NJAPFKJDJBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NJAPFKJDJBP);
		}
		if (DDENELJEHNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DDENELJEHNO);
		}
		if (KAKMDPLONFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAKMDPLONFJ);
		}
		if (BIBLIFIELFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BIBLIFIELFN);
		}
		if (FBJFCGMJFHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBJFCGMJFHK);
		}
		return num;
	}
}
