using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class INNEGEABOHF : FNJFJGIKAEC, IMessage<INNEGEABOHF>, IMessage, IEquatable<INNEGEABOHF>, IDeepCloneable<INNEGEABOHF>
{
	private static readonly MessageParser<INNEGEABOHF> MMNJJHHIGGP = new MessageParser<INNEGEABOHF>(() => new INNEGEABOHF());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JBBLBLBIPDN = 2;

	private uint EPMFFFFHCIB;

	public const int ECEMLAFIKPH = 3;

	private string JBMOHEMHGJP = "";

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int HPHHCBLHPJA = 5;

	private uint OPAJEEIKGEJ;

	[DebuggerNonUserCode]
	public static MessageParser<INNEGEABOHF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyTutorialInputActionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PLACILCFEGI
	{
		get
		{
			return EPMFFFFHCIB;
		}
		set
		{
			EPMFFFFHCIB = value;
		}
	}

	[DebuggerNonUserCode]
	public string CMIBEOHMIBN
	{
		get
		{
			return JBMOHEMHGJP;
		}
		set
		{
			JBMOHEMHGJP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DHNALDGJOFA
	{
		get
		{
			return OPAJEEIKGEJ;
		}
		set
		{
			OPAJEEIKGEJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OFCANFNGNME => PLACILCFEGI;

	public string FPCBLHIOHJP => CMIBEOHMIBN;

	public uint MKLGCENPBKL => FHGFCABIMMN;

	public uint IGLFNONHEGA => DHNALDGJOFA;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(INNEGEABOHF FAGMGGJEEDO)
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
		if (PLACILCFEGI != FAGMGGJEEDO.PLACILCFEGI)
		{
			return false;
		}
		if (CMIBEOHMIBN != FAGMGGJEEDO.CMIBEOHMIBN)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (DHNALDGJOFA != FAGMGGJEEDO.DHNALDGJOFA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public INNEGEABOHF Clone()
	{
		return new INNEGEABOHF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(INNEGEABOHF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PLACILCFEGI != 0)
			{
				PLACILCFEGI = FAGMGGJEEDO.PLACILCFEGI;
			}
			if (FAGMGGJEEDO.CMIBEOHMIBN.Length != 0)
			{
				CMIBEOHMIBN = FAGMGGJEEDO.CMIBEOHMIBN;
			}
			if (FAGMGGJEEDO.FHGFCABIMMN != 0)
			{
				FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
			}
			if (FAGMGGJEEDO.DHNALDGJOFA != 0)
			{
				DHNALDGJOFA = FAGMGGJEEDO.DHNALDGJOFA;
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
		if (PLACILCFEGI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PLACILCFEGI);
		}
		if (CMIBEOHMIBN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CMIBEOHMIBN);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (DHNALDGJOFA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DHNALDGJOFA);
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
				PLACILCFEGI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CMIBEOHMIBN = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				DHNALDGJOFA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public INNEGEABOHF()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as INNEGEABOHF);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PLACILCFEGI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLACILCFEGI);
		}
		if (CMIBEOHMIBN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CMIBEOHMIBN);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (DHNALDGJOFA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DHNALDGJOFA);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public INNEGEABOHF(INNEGEABOHF FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EPMFFFFHCIB = FAGMGGJEEDO.EPMFFFFHCIB;
		JBMOHEMHGJP = FAGMGGJEEDO.JBMOHEMHGJP;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		OPAJEEIKGEJ = FAGMGGJEEDO.OPAJEEIKGEJ;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PLACILCFEGI != 0)
		{
			num ^= PLACILCFEGI.GetHashCode();
		}
		if (CMIBEOHMIBN.Length != 0)
		{
			num ^= CMIBEOHMIBN.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (DHNALDGJOFA != 0)
		{
			num ^= DHNALDGJOFA.GetHashCode();
		}
		return num;
	}
}
