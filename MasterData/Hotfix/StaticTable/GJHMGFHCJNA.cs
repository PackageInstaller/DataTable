using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class GJHMGFHCJNA : FNJFJGIKAEC, IMessage<GJHMGFHCJNA>, IMessage, IEquatable<GJHMGFHCJNA>, IDeepCloneable<GJHMGFHCJNA>
{
	private static readonly MessageParser<GJHMGFHCJNA> MMNJJHHIGGP = new MessageParser<GJHMGFHCJNA>(() => new GJHMGFHCJNA());

	public const int OPODFHJHDKG = 1;

	private uint OAMKDEKNPEM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int OMKBCFKNCBN = 3;

	private string ABKBBDKALHH = "";

	public const int JCHFKHCNDFL = 4;

	private bool HFLFDEMOEMJ;

	public const int AJPADKPKPBI = 5;

	private uint DPHOLFMCKHI;

	[DebuggerNonUserCode]
	public static MessageParser<GJHMGFHCJNA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsKeyCodeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint HHFLFKCMEMO
	{
		get
		{
			return OAMKDEKNPEM;
		}
		set
		{
			OAMKDEKNPEM = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public string GBPOMHDIGMH
	{
		get
		{
			return ABKBBDKALHH;
		}
		set
		{
			ABKBBDKALHH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool DNBNFKHCFNE
	{
		get
		{
			return HFLFDEMOEMJ;
		}
		set
		{
			HFLFDEMOEMJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint MOMEFAKPFBL
	{
		get
		{
			return DPHOLFMCKHI;
		}
		set
		{
			DPHOLFMCKHI = value;
		}
	}

	public uint EGOIPEKFEBE => HHFLFKCMEMO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public string JOFJPNIFPFM => GBPOMHDIGMH;

	public bool JLAHAPMMLPB => DNBNFKHCFNE;

	public uint IPHIGCPAMGO => MOMEFAKPFBL;

	[DebuggerNonUserCode]
	public GJHMGFHCJNA(GJHMGFHCJNA FAGMGGJEEDO)
		: this()
	{
		OAMKDEKNPEM = FAGMGGJEEDO.OAMKDEKNPEM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		ABKBBDKALHH = FAGMGGJEEDO.ABKBBDKALHH;
		HFLFDEMOEMJ = FAGMGGJEEDO.HFLFDEMOEMJ;
		DPHOLFMCKHI = FAGMGGJEEDO.DPHOLFMCKHI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (HHFLFKCMEMO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(HHFLFKCMEMO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (GBPOMHDIGMH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GBPOMHDIGMH);
		}
		if (DNBNFKHCFNE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(DNBNFKHCFNE);
		}
		if (MOMEFAKPFBL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(MOMEFAKPFBL);
		}
	}

	public override long GetID()
	{
		return HHFLFKCMEMO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (HHFLFKCMEMO != 0)
		{
			num ^= HHFLFKCMEMO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (GBPOMHDIGMH.Length != 0)
		{
			num ^= GBPOMHDIGMH.GetHashCode();
		}
		if (DNBNFKHCFNE)
		{
			num ^= DNBNFKHCFNE.GetHashCode();
		}
		if (MOMEFAKPFBL != 0)
		{
			num ^= MOMEFAKPFBL.GetHashCode();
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
				HHFLFKCMEMO = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 26u:
				GBPOMHDIGMH = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				DNBNFKHCFNE = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				MOMEFAKPFBL = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GJHMGFHCJNA);
	}

	[DebuggerNonUserCode]
	public bool Equals(GJHMGFHCJNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (HHFLFKCMEMO != FAGMGGJEEDO.HHFLFKCMEMO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (GBPOMHDIGMH != FAGMGGJEEDO.GBPOMHDIGMH)
		{
			return false;
		}
		if (DNBNFKHCFNE != FAGMGGJEEDO.DNBNFKHCFNE)
		{
			return false;
		}
		if (MOMEFAKPFBL != FAGMGGJEEDO.MOMEFAKPFBL)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public GJHMGFHCJNA()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GJHMGFHCJNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.HHFLFKCMEMO != 0)
		{
			HHFLFKCMEMO = FAGMGGJEEDO.HHFLFKCMEMO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.GBPOMHDIGMH.Length != 0)
		{
			GBPOMHDIGMH = FAGMGGJEEDO.GBPOMHDIGMH;
		}
		if (FAGMGGJEEDO.DNBNFKHCFNE)
		{
			DNBNFKHCFNE = FAGMGGJEEDO.DNBNFKHCFNE;
		}
		if (FAGMGGJEEDO.MOMEFAKPFBL != 0)
		{
			MOMEFAKPFBL = FAGMGGJEEDO.MOMEFAKPFBL;
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (HHFLFKCMEMO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HHFLFKCMEMO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (GBPOMHDIGMH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GBPOMHDIGMH);
		}
		if (DNBNFKHCFNE)
		{
			num += 2;
		}
		if (MOMEFAKPFBL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOMEFAKPFBL);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public GJHMGFHCJNA Clone()
	{
		return new GJHMGFHCJNA(this);
	}
}
