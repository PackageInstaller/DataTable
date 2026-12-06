using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HNNANBFLGEE : IMessage<HNNANBFLGEE>, IMessage, IEquatable<HNNANBFLGEE>, IDeepCloneable<HNNANBFLGEE>, IBufferMessage
{
	private static readonly MessageParser<HNNANBFLGEE> MMNJJHHIGGP = new MessageParser<HNNANBFLGEE>(() => new HNNANBFLGEE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OHIGIOECIBF = 1;

	private uint HEEHDNHICJC;

	public const int BGGOENLNHNO = 2;

	private uint EOCPMHJCOAK;

	public const int OHNALGDJFEN = 3;

	private uint ADKDEMEMIHD;

	public const int GHDHEIFGAFF = 4;

	private uint FDLDHGPGBIL;

	public const int PIMDJPDJBBP = 5;

	private uint IPPPHCFBPIL;

	public const int FPCANOBDMGM = 6;

	private uint NICPEKEIAAE;

	public const int IEBPODKDKAN = 7;

	private uint EOAGBPCNAOJ;

	public const int NPOLBECDGOE = 8;

	private uint CDFLNPEHBJP;

	public const int IFEOGMPCMGI = 9;

	private uint GIDLFELJGHC;

	public const int HAGKBECPFBN = 10;

	private uint FNNLNPFOKJJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HNNANBFLGEE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(126);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HDGEPDJKDDF
	{
		get
		{
			return HEEHDNHICJC;
		}
		set
		{
			HEEHDNHICJC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NOACKCNOMGA
	{
		get
		{
			return EOCPMHJCOAK;
		}
		set
		{
			EOCPMHJCOAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PMMLJPJFJLK
	{
		get
		{
			return ADKDEMEMIHD;
		}
		set
		{
			ADKDEMEMIHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GPCJJJMPLCC
	{
		get
		{
			return FDLDHGPGBIL;
		}
		set
		{
			FDLDHGPGBIL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BLJDBBHNCCO
	{
		get
		{
			return IPPPHCFBPIL;
		}
		set
		{
			IPPPHCFBPIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint AAAEPFBFEGC
	{
		get
		{
			return NICPEKEIAAE;
		}
		set
		{
			NICPEKEIAAE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PLOOMHMLAGI
	{
		get
		{
			return EOAGBPCNAOJ;
		}
		set
		{
			EOAGBPCNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OKHIGDGKFKJ
	{
		get
		{
			return CDFLNPEHBJP;
		}
		set
		{
			CDFLNPEHBJP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HEDHBEJEKPF
	{
		get
		{
			return GIDLFELJGHC;
		}
		set
		{
			GIDLFELJGHC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JJLJGCBENFB
	{
		get
		{
			return FNNLNPFOKJJ;
		}
		set
		{
			FNNLNPFOKJJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNNANBFLGEE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (HDGEPDJKDDF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HDGEPDJKDDF);
		}
		if (NOACKCNOMGA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NOACKCNOMGA);
		}
		if (PMMLJPJFJLK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(PMMLJPJFJLK);
		}
		if (GPCJJJMPLCC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(GPCJJJMPLCC);
		}
		if (BLJDBBHNCCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BLJDBBHNCCO);
		}
		if (AAAEPFBFEGC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(AAAEPFBFEGC);
		}
		if (PLOOMHMLAGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(PLOOMHMLAGI);
		}
		if (OKHIGDGKFKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(OKHIGDGKFKJ);
		}
		if (HEDHBEJEKPF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(HEDHBEJEKPF);
		}
		if (JJLJGCBENFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(JJLJGCBENFB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HNNANBFLGEE Clone()
	{
		return new HNNANBFLGEE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNNANBFLGEE(HNNANBFLGEE FAGMGGJEEDO)
		: this()
	{
		HEEHDNHICJC = FAGMGGJEEDO.HEEHDNHICJC;
		EOCPMHJCOAK = FAGMGGJEEDO.EOCPMHJCOAK;
		ADKDEMEMIHD = FAGMGGJEEDO.ADKDEMEMIHD;
		FDLDHGPGBIL = FAGMGGJEEDO.FDLDHGPGBIL;
		IPPPHCFBPIL = FAGMGGJEEDO.IPPPHCFBPIL;
		NICPEKEIAAE = FAGMGGJEEDO.NICPEKEIAAE;
		EOAGBPCNAOJ = FAGMGGJEEDO.EOAGBPCNAOJ;
		CDFLNPEHBJP = FAGMGGJEEDO.CDFLNPEHBJP;
		GIDLFELJGHC = FAGMGGJEEDO.GIDLFELJGHC;
		FNNLNPFOKJJ = FAGMGGJEEDO.FNNLNPFOKJJ;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (HDGEPDJKDDF != 0)
		{
			num ^= HDGEPDJKDDF.GetHashCode();
		}
		if (NOACKCNOMGA != 0)
		{
			num ^= NOACKCNOMGA.GetHashCode();
		}
		if (PMMLJPJFJLK != 0)
		{
			num ^= PMMLJPJFJLK.GetHashCode();
		}
		if (GPCJJJMPLCC != 0)
		{
			num ^= GPCJJJMPLCC.GetHashCode();
		}
		if (BLJDBBHNCCO != 0)
		{
			num ^= BLJDBBHNCCO.GetHashCode();
		}
		if (AAAEPFBFEGC != 0)
		{
			num ^= AAAEPFBFEGC.GetHashCode();
		}
		if (PLOOMHMLAGI != 0)
		{
			num ^= PLOOMHMLAGI.GetHashCode();
		}
		if (OKHIGDGKFKJ != 0)
		{
			num ^= OKHIGDGKFKJ.GetHashCode();
		}
		if (HEDHBEJEKPF != 0)
		{
			num ^= HEDHBEJEKPF.GetHashCode();
		}
		if (JJLJGCBENFB != 0)
		{
			num ^= JJLJGCBENFB.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HNNANBFLGEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HDGEPDJKDDF != FAGMGGJEEDO.HDGEPDJKDDF)
		{
			return false;
		}
		if (NOACKCNOMGA != FAGMGGJEEDO.NOACKCNOMGA)
		{
			return false;
		}
		if (PMMLJPJFJLK != FAGMGGJEEDO.PMMLJPJFJLK)
		{
			return false;
		}
		if (GPCJJJMPLCC != FAGMGGJEEDO.GPCJJJMPLCC)
		{
			return false;
		}
		if (BLJDBBHNCCO != FAGMGGJEEDO.BLJDBBHNCCO)
		{
			return false;
		}
		if (AAAEPFBFEGC != FAGMGGJEEDO.AAAEPFBFEGC)
		{
			return false;
		}
		if (PLOOMHMLAGI != FAGMGGJEEDO.PLOOMHMLAGI)
		{
			return false;
		}
		if (OKHIGDGKFKJ != FAGMGGJEEDO.OKHIGDGKFKJ)
		{
			return false;
		}
		if (HEDHBEJEKPF != FAGMGGJEEDO.HEDHBEJEKPF)
		{
			return false;
		}
		if (JJLJGCBENFB != FAGMGGJEEDO.JJLJGCBENFB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				HDGEPDJKDDF = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NOACKCNOMGA = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				PMMLJPJFJLK = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				GPCJJJMPLCC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				BLJDBBHNCCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				AAAEPFBFEGC = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				PLOOMHMLAGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				OKHIGDGKFKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				HEDHBEJEKPF = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				JJLJGCBENFB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HNNANBFLGEE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HDGEPDJKDDF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDGEPDJKDDF);
		}
		if (NOACKCNOMGA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NOACKCNOMGA);
		}
		if (PMMLJPJFJLK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMMLJPJFJLK);
		}
		if (GPCJJJMPLCC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPCJJJMPLCC);
		}
		if (BLJDBBHNCCO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BLJDBBHNCCO);
		}
		if (AAAEPFBFEGC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AAAEPFBFEGC);
		}
		if (PLOOMHMLAGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOOMHMLAGI);
		}
		if (OKHIGDGKFKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OKHIGDGKFKJ);
		}
		if (HEDHBEJEKPF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HEDHBEJEKPF);
		}
		if (JJLJGCBENFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJLJGCBENFB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HNNANBFLGEE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.HDGEPDJKDDF != 0)
			{
				HDGEPDJKDDF = FAGMGGJEEDO.HDGEPDJKDDF;
			}
			if (FAGMGGJEEDO.NOACKCNOMGA != 0)
			{
				NOACKCNOMGA = FAGMGGJEEDO.NOACKCNOMGA;
			}
			if (FAGMGGJEEDO.PMMLJPJFJLK != 0)
			{
				PMMLJPJFJLK = FAGMGGJEEDO.PMMLJPJFJLK;
			}
			if (FAGMGGJEEDO.GPCJJJMPLCC != 0)
			{
				GPCJJJMPLCC = FAGMGGJEEDO.GPCJJJMPLCC;
			}
			if (FAGMGGJEEDO.BLJDBBHNCCO != 0)
			{
				BLJDBBHNCCO = FAGMGGJEEDO.BLJDBBHNCCO;
			}
			if (FAGMGGJEEDO.AAAEPFBFEGC != 0)
			{
				AAAEPFBFEGC = FAGMGGJEEDO.AAAEPFBFEGC;
			}
			if (FAGMGGJEEDO.PLOOMHMLAGI != 0)
			{
				PLOOMHMLAGI = FAGMGGJEEDO.PLOOMHMLAGI;
			}
			if (FAGMGGJEEDO.OKHIGDGKFKJ != 0)
			{
				OKHIGDGKFKJ = FAGMGGJEEDO.OKHIGDGKFKJ;
			}
			if (FAGMGGJEEDO.HEDHBEJEKPF != 0)
			{
				HEDHBEJEKPF = FAGMGGJEEDO.HEDHBEJEKPF;
			}
			if (FAGMGGJEEDO.JJLJGCBENFB != 0)
			{
				JJLJGCBENFB = FAGMGGJEEDO.JJLJGCBENFB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
