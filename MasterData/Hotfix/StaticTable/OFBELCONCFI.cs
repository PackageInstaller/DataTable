using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OFBELCONCFI : FNJFJGIKAEC, IMessage<OFBELCONCFI>, IMessage, IEquatable<OFBELCONCFI>, IDeepCloneable<OFBELCONCFI>
{
	private static readonly MessageParser<OFBELCONCFI> MMNJJHHIGGP = new MessageParser<OFBELCONCFI>(() => new OFBELCONCFI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DCINKPOCKMD = 2;

	private string JFDIAEKEIIJ = "";

	public const int LOJEJIKCFCC = 3;

	private uint GCLPHCDFLII;

	public const int LBLCLFKMDMC = 4;

	private uint PEOKDKHAGCH;

	public const int AAIJMDGDDCO = 5;

	private uint PMHPAFBOLEM;

	[DebuggerNonUserCode]
	public static MessageParser<OFBELCONCFI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TimeConditionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string JIEGOGLNIIL
	{
		get
		{
			return JFDIAEKEIIJ;
		}
		set
		{
			JFDIAEKEIIJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KDBPKNFMCPI
	{
		get
		{
			return GCLPHCDFLII;
		}
		set
		{
			GCLPHCDFLII = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MKNNAMPNPJG
	{
		get
		{
			return PEOKDKHAGCH;
		}
		set
		{
			PEOKDKHAGCH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint FIOLHEIAFMJ
	{
		get
		{
			return PMHPAFBOLEM;
		}
		set
		{
			PMHPAFBOLEM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string NEDINJHPFON => JIEGOGLNIIL;

	public uint JCIPBPBIDDP => KDBPKNFMCPI;

	public uint MNIBGGGKHNH => MKNNAMPNPJG;

	public uint CPNOAIGBLOH => FIOLHEIAFMJ;

	[DebuggerNonUserCode]
	public OFBELCONCFI(OFBELCONCFI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JFDIAEKEIIJ = FAGMGGJEEDO.JFDIAEKEIIJ;
		GCLPHCDFLII = FAGMGGJEEDO.GCLPHCDFLII;
		PEOKDKHAGCH = FAGMGGJEEDO.PEOKDKHAGCH;
		PMHPAFBOLEM = FAGMGGJEEDO.PMHPAFBOLEM;
	}

	[DebuggerNonUserCode]
	public OFBELCONCFI Clone()
	{
		return new OFBELCONCFI(this);
	}

	[DebuggerNonUserCode]
	public OFBELCONCFI()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OFBELCONCFI);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (JIEGOGLNIIL.Length != 0)
		{
			num ^= JIEGOGLNIIL.GetHashCode();
		}
		if (KDBPKNFMCPI != 0)
		{
			num ^= KDBPKNFMCPI.GetHashCode();
		}
		if (MKNNAMPNPJG != 0)
		{
			num ^= MKNNAMPNPJG.GetHashCode();
		}
		if (FIOLHEIAFMJ != 0)
		{
			num ^= FIOLHEIAFMJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OFBELCONCFI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.JIEGOGLNIIL.Length != 0)
			{
				JIEGOGLNIIL = FAGMGGJEEDO.JIEGOGLNIIL;
			}
			if (FAGMGGJEEDO.KDBPKNFMCPI != 0)
			{
				KDBPKNFMCPI = FAGMGGJEEDO.KDBPKNFMCPI;
			}
			if (FAGMGGJEEDO.MKNNAMPNPJG != 0)
			{
				MKNNAMPNPJG = FAGMGGJEEDO.MKNNAMPNPJG;
			}
			if (FAGMGGJEEDO.FIOLHEIAFMJ != 0)
			{
				FIOLHEIAFMJ = FAGMGGJEEDO.FIOLHEIAFMJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (JIEGOGLNIIL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JIEGOGLNIIL);
		}
		if (KDBPKNFMCPI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KDBPKNFMCPI);
		}
		if (MKNNAMPNPJG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MKNNAMPNPJG);
		}
		if (FIOLHEIAFMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FIOLHEIAFMJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(OFBELCONCFI FAGMGGJEEDO)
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
		if (JIEGOGLNIIL != FAGMGGJEEDO.JIEGOGLNIIL)
		{
			return false;
		}
		if (KDBPKNFMCPI != FAGMGGJEEDO.KDBPKNFMCPI)
		{
			return false;
		}
		if (MKNNAMPNPJG != FAGMGGJEEDO.MKNNAMPNPJG)
		{
			return false;
		}
		if (FIOLHEIAFMJ != FAGMGGJEEDO.FIOLHEIAFMJ)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
			case 18u:
				JIEGOGLNIIL = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				KDBPKNFMCPI = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				MKNNAMPNPJG = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FIOLHEIAFMJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (JIEGOGLNIIL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(JIEGOGLNIIL);
		}
		if (KDBPKNFMCPI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KDBPKNFMCPI);
		}
		if (MKNNAMPNPJG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(MKNNAMPNPJG);
		}
		if (FIOLHEIAFMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(FIOLHEIAFMJ);
		}
	}
}
