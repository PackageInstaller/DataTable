using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KLOPPJPPCHB : FNJFJGIKAEC, IMessage<KLOPPJPPCHB>, IMessage, IEquatable<KLOPPJPPCHB>, IDeepCloneable<KLOPPJPPCHB>
{
	private static readonly MessageParser<KLOPPJPPCHB> MMNJJHHIGGP = new MessageParser<KLOPPJPPCHB>(() => new KLOPPJPPCHB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KDFOIHFAAOO = 2;

	private uint NPLLNEFOLKK;

	public const int BAPBGIKALDO = 3;

	private uint ANAOPHHLIGH;

	public const int DDLLOEHJAKM = 4;

	private uint OAFEPJHHDPC;

	public const int IKFMCPALIEB = 5;

	private JPKBLHJDOAI FJAHILDMLCF;

	public const int LEAAFPAMFKP = 6;

	private uint LAKLKLNCAEA;

	public const int HPMIDAOMILA = 7;

	private JPKBLHJDOAI ACLHKMKMCCB;

	public const int IEFMPCFNOCB = 8;

	private uint NLDLGIEGLLH;

	public const int FBALMNOPBGE = 9;

	private JPKBLHJDOAI EJGENCHLEJJ;

	[DebuggerNonUserCode]
	public static MessageParser<KLOPPJPPCHB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SeasonTalentGlobalReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint IFAGJBMDIEC
	{
		get
		{
			return NPLLNEFOLKK;
		}
		set
		{
			NPLLNEFOLKK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint LJNFGOIKPHP
	{
		get
		{
			return ANAOPHHLIGH;
		}
		set
		{
			ANAOPHHLIGH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DJHKJMIDAPF
	{
		get
		{
			return OAFEPJHHDPC;
		}
		set
		{
			OAFEPJHHDPC = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PEMEMGEDBHI
	{
		get
		{
			return FJAHILDMLCF;
		}
		set
		{
			FJAHILDMLCF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKGHEFMMLKO
	{
		get
		{
			return LAKLKLNCAEA;
		}
		set
		{
			LAKLKLNCAEA = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI PLPFMDNJKNB
	{
		get
		{
			return ACLHKMKMCCB;
		}
		set
		{
			ACLHKMKMCCB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint PEPEKAAPMCK
	{
		get
		{
			return NLDLGIEGLLH;
		}
		set
		{
			NLDLGIEGLLH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI ABADCAADFGM
	{
		get
		{
			return EJGENCHLEJJ;
		}
		set
		{
			EJGENCHLEJJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CPMLMDFEJNM => IFAGJBMDIEC;

	public uint INFKOHEBHIJ => LJNFGOIKPHP;

	public uint KBOMFBBIHBF => DJHKJMIDAPF;

	public JPKBLHJDOAI PCPLGNNPMAE => PEMEMGEDBHI;

	public uint MKHDEPGKBNM => MKGHEFMMLKO;

	public JPKBLHJDOAI IBDLPMAFNLN => PLPFMDNJKNB;

	public uint FLCEOPPHIDF => PEPEKAAPMCK;

	public JPKBLHJDOAI POGNAJJOLKC => ABADCAADFGM;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLOPPJPPCHB);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IFAGJBMDIEC != 0)
		{
			num ^= IFAGJBMDIEC.GetHashCode();
		}
		if (LJNFGOIKPHP != 0)
		{
			num ^= LJNFGOIKPHP.GetHashCode();
		}
		if (DJHKJMIDAPF != 0)
		{
			num ^= DJHKJMIDAPF.GetHashCode();
		}
		if (FJAHILDMLCF != null)
		{
			num ^= PEMEMGEDBHI.GetHashCode();
		}
		if (MKGHEFMMLKO != 0)
		{
			num ^= MKGHEFMMLKO.GetHashCode();
		}
		if (ACLHKMKMCCB != null)
		{
			num ^= PLPFMDNJKNB.GetHashCode();
		}
		if (PEPEKAAPMCK != 0)
		{
			num ^= PEPEKAAPMCK.GetHashCode();
		}
		if (EJGENCHLEJJ != null)
		{
			num ^= ABADCAADFGM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KLOPPJPPCHB(KLOPPJPPCHB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NPLLNEFOLKK = FAGMGGJEEDO.NPLLNEFOLKK;
		ANAOPHHLIGH = FAGMGGJEEDO.ANAOPHHLIGH;
		OAFEPJHHDPC = FAGMGGJEEDO.OAFEPJHHDPC;
		PEMEMGEDBHI = ((FAGMGGJEEDO.FJAHILDMLCF != null) ? FAGMGGJEEDO.PEMEMGEDBHI.Clone() : null);
		LAKLKLNCAEA = FAGMGGJEEDO.LAKLKLNCAEA;
		PLPFMDNJKNB = ((FAGMGGJEEDO.ACLHKMKMCCB != null) ? FAGMGGJEEDO.PLPFMDNJKNB.Clone() : null);
		NLDLGIEGLLH = FAGMGGJEEDO.NLDLGIEGLLH;
		ABADCAADFGM = ((FAGMGGJEEDO.EJGENCHLEJJ != null) ? FAGMGGJEEDO.ABADCAADFGM.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (IFAGJBMDIEC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IFAGJBMDIEC);
		}
		if (LJNFGOIKPHP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LJNFGOIKPHP);
		}
		if (DJHKJMIDAPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DJHKJMIDAPF);
		}
		if (FJAHILDMLCF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEMEMGEDBHI);
		}
		if (MKGHEFMMLKO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKGHEFMMLKO);
		}
		if (ACLHKMKMCCB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PLPFMDNJKNB);
		}
		if (PEPEKAAPMCK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEPEKAAPMCK);
		}
		if (EJGENCHLEJJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ABADCAADFGM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KLOPPJPPCHB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IFAGJBMDIEC != 0)
		{
			IFAGJBMDIEC = FAGMGGJEEDO.IFAGJBMDIEC;
		}
		if (FAGMGGJEEDO.LJNFGOIKPHP != 0)
		{
			LJNFGOIKPHP = FAGMGGJEEDO.LJNFGOIKPHP;
		}
		if (FAGMGGJEEDO.DJHKJMIDAPF != 0)
		{
			DJHKJMIDAPF = FAGMGGJEEDO.DJHKJMIDAPF;
		}
		if (FAGMGGJEEDO.FJAHILDMLCF != null)
		{
			if (FJAHILDMLCF == null)
			{
				FJAHILDMLCF = new JPKBLHJDOAI();
			}
			PEMEMGEDBHI.MergeFrom(FAGMGGJEEDO.PEMEMGEDBHI);
		}
		if (FAGMGGJEEDO.MKGHEFMMLKO != 0)
		{
			MKGHEFMMLKO = FAGMGGJEEDO.MKGHEFMMLKO;
		}
		if (FAGMGGJEEDO.ACLHKMKMCCB != null)
		{
			if (ACLHKMKMCCB == null)
			{
				ACLHKMKMCCB = new JPKBLHJDOAI();
			}
			PLPFMDNJKNB.MergeFrom(FAGMGGJEEDO.PLPFMDNJKNB);
		}
		if (FAGMGGJEEDO.PEPEKAAPMCK != 0)
		{
			PEPEKAAPMCK = FAGMGGJEEDO.PEPEKAAPMCK;
		}
		if (FAGMGGJEEDO.EJGENCHLEJJ != null)
		{
			if (EJGENCHLEJJ == null)
			{
				EJGENCHLEJJ = new JPKBLHJDOAI();
			}
			ABADCAADFGM.MergeFrom(FAGMGGJEEDO.ABADCAADFGM);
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
				IFAGJBMDIEC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				LJNFGOIKPHP = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				DJHKJMIDAPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (FJAHILDMLCF == null)
				{
					FJAHILDMLCF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(FJAHILDMLCF);
				break;
			case 48u:
				MKGHEFMMLKO = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (ACLHKMKMCCB == null)
				{
					ACLHKMKMCCB = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ACLHKMKMCCB);
				break;
			case 64u:
				PEPEKAAPMCK = NJLELAOLJLP.ReadUInt32();
				break;
			case 74u:
				if (EJGENCHLEJJ == null)
				{
					EJGENCHLEJJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(EJGENCHLEJJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KLOPPJPPCHB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IFAGJBMDIEC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(IFAGJBMDIEC);
		}
		if (LJNFGOIKPHP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LJNFGOIKPHP);
		}
		if (DJHKJMIDAPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(DJHKJMIDAPF);
		}
		if (FJAHILDMLCF != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(PEMEMGEDBHI);
		}
		if (MKGHEFMMLKO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MKGHEFMMLKO);
		}
		if (ACLHKMKMCCB != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(PLPFMDNJKNB);
		}
		if (PEPEKAAPMCK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(PEPEKAAPMCK);
		}
		if (EJGENCHLEJJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(ABADCAADFGM);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public KLOPPJPPCHB Clone()
	{
		return new KLOPPJPPCHB(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KLOPPJPPCHB FAGMGGJEEDO)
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
		if (IFAGJBMDIEC != FAGMGGJEEDO.IFAGJBMDIEC)
		{
			return false;
		}
		if (LJNFGOIKPHP != FAGMGGJEEDO.LJNFGOIKPHP)
		{
			return false;
		}
		if (DJHKJMIDAPF != FAGMGGJEEDO.DJHKJMIDAPF)
		{
			return false;
		}
		if (!object.Equals(PEMEMGEDBHI, FAGMGGJEEDO.PEMEMGEDBHI))
		{
			return false;
		}
		if (MKGHEFMMLKO != FAGMGGJEEDO.MKGHEFMMLKO)
		{
			return false;
		}
		if (!object.Equals(PLPFMDNJKNB, FAGMGGJEEDO.PLPFMDNJKNB))
		{
			return false;
		}
		if (PEPEKAAPMCK != FAGMGGJEEDO.PEPEKAAPMCK)
		{
			return false;
		}
		if (!object.Equals(ABADCAADFGM, FAGMGGJEEDO.ABADCAADFGM))
		{
			return false;
		}
		return true;
	}
}
