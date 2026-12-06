using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PBFNPOOBGGK : FNJFJGIKAEC, IMessage<PBFNPOOBGGK>, IMessage, IEquatable<PBFNPOOBGGK>, IDeepCloneable<PBFNPOOBGGK>
{
	private static readonly MessageParser<PBFNPOOBGGK> MMNJJHHIGGP = new MessageParser<PBFNPOOBGGK>(() => new PBFNPOOBGGK());

	public const int HKPNFNGHJCA = 1;

	private uint JBHFEKPACAE;

	public const int IICKFJMAJPL = 2;

	private string LBCLLGCEHPF = "";

	public const int BJHLAHIHJKH = 3;

	private bool KPABPGEJOOM;

	public const int FPFJOAEAGNI = 4;

	private bool FEEKGKKLJNG;

	[DebuggerNonUserCode]
	public static MessageParser<PBFNPOOBGGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCookDineTypeCReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint OMAMNPMLDHC
	{
		get
		{
			return JBHFEKPACAE;
		}
		set
		{
			JBHFEKPACAE = value;
		}
	}

	[DebuggerNonUserCode]
	public string IIGFHPBHOCL
	{
		get
		{
			return LBCLLGCEHPF;
		}
		set
		{
			LBCLLGCEHPF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool HFPONDHCKON
	{
		get
		{
			return KPABPGEJOOM;
		}
		set
		{
			KPABPGEJOOM = value;
		}
	}

	[DebuggerNonUserCode]
	public bool PODCPDJMOHE
	{
		get
		{
			return FEEKGKKLJNG;
		}
		set
		{
			FEEKGKKLJNG = value;
		}
	}

	public uint CGPBKDAGEHO => OMAMNPMLDHC;

	public string KDOFGHLOOCC => IIGFHPBHOCL;

	public bool KAMEGJIFELG => HFPONDHCKON;

	public bool KOPHPMLKGOG => PODCPDJMOHE;

	[DebuggerNonUserCode]
	public bool Equals(PBFNPOOBGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMAMNPMLDHC != FAGMGGJEEDO.OMAMNPMLDHC)
		{
			return false;
		}
		if (IIGFHPBHOCL != FAGMGGJEEDO.IIGFHPBHOCL)
		{
			return false;
		}
		if (HFPONDHCKON != FAGMGGJEEDO.HFPONDHCKON)
		{
			return false;
		}
		if (PODCPDJMOHE != FAGMGGJEEDO.PODCPDJMOHE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMAMNPMLDHC != 0)
		{
			num ^= OMAMNPMLDHC.GetHashCode();
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num ^= IIGFHPBHOCL.GetHashCode();
		}
		if (HFPONDHCKON)
		{
			num ^= HFPONDHCKON.GetHashCode();
		}
		if (PODCPDJMOHE)
		{
			num ^= PODCPDJMOHE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMAMNPMLDHC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMAMNPMLDHC);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(IIGFHPBHOCL);
		}
		if (HFPONDHCKON)
		{
			num += 2;
		}
		if (PODCPDJMOHE)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public PBFNPOOBGGK()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMAMNPMLDHC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMAMNPMLDHC);
		}
		if (IIGFHPBHOCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(IIGFHPBHOCL);
		}
		if (HFPONDHCKON)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(HFPONDHCKON);
		}
		if (PODCPDJMOHE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(PODCPDJMOHE);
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
				OMAMNPMLDHC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IIGFHPBHOCL = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				HFPONDHCKON = NJLELAOLJLP.ReadBool();
				break;
			case 32u:
				PODCPDJMOHE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PBFNPOOBGGK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return OMAMNPMLDHC;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PBFNPOOBGGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMAMNPMLDHC != 0)
			{
				OMAMNPMLDHC = FAGMGGJEEDO.OMAMNPMLDHC;
			}
			if (FAGMGGJEEDO.IIGFHPBHOCL.Length != 0)
			{
				IIGFHPBHOCL = FAGMGGJEEDO.IIGFHPBHOCL;
			}
			if (FAGMGGJEEDO.HFPONDHCKON)
			{
				HFPONDHCKON = FAGMGGJEEDO.HFPONDHCKON;
			}
			if (FAGMGGJEEDO.PODCPDJMOHE)
			{
				PODCPDJMOHE = FAGMGGJEEDO.PODCPDJMOHE;
			}
		}
	}

	[DebuggerNonUserCode]
	public PBFNPOOBGGK Clone()
	{
		return new PBFNPOOBGGK(this);
	}

	[DebuggerNonUserCode]
	public PBFNPOOBGGK(PBFNPOOBGGK FAGMGGJEEDO)
		: this()
	{
		JBHFEKPACAE = FAGMGGJEEDO.JBHFEKPACAE;
		LBCLLGCEHPF = FAGMGGJEEDO.LBCLLGCEHPF;
		KPABPGEJOOM = FAGMGGJEEDO.KPABPGEJOOM;
		FEEKGKKLJNG = FAGMGGJEEDO.FEEKGKKLJNG;
	}
}
