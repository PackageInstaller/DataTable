using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KCHHBJBMPMF : FNJFJGIKAEC, IMessage<KCHHBJBMPMF>, IMessage, IEquatable<KCHHBJBMPMF>, IDeepCloneable<KCHHBJBMPMF>
{
	private static readonly MessageParser<KCHHBJBMPMF> MMNJJHHIGGP = new MessageParser<KCHHBJBMPMF>(() => new KCHHBJBMPMF());

	public const int BNKKNAFEJLO = 1;

	private uint ICFBKCJAPOK;

	public const int ANFKIPLNPDE = 2;

	private uint CAEEKINBBGP;

	[DebuggerNonUserCode]
	public static MessageParser<KCHHBJBMPMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneExploreLevelReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint KJCIKGFCDEP
	{
		get
		{
			return ICFBKCJAPOK;
		}
		set
		{
			ICFBKCJAPOK = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KMOKIHPCHLI
	{
		get
		{
			return CAEEKINBBGP;
		}
		set
		{
			CAEEKINBBGP = value;
		}
	}

	public uint CGBPBKEOHLI => KJCIKGFCDEP;

	public uint HJNANNBLEPE => KMOKIHPCHLI;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (KJCIKGFCDEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KJCIKGFCDEP);
		}
		if (KMOKIHPCHLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KMOKIHPCHLI);
		}
	}

	public override long GetID()
	{
		return KJCIKGFCDEP;
	}

	[DebuggerNonUserCode]
	public bool Equals(KCHHBJBMPMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KJCIKGFCDEP != FAGMGGJEEDO.KJCIKGFCDEP)
		{
			return false;
		}
		if (KMOKIHPCHLI != FAGMGGJEEDO.KMOKIHPCHLI)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KJCIKGFCDEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KJCIKGFCDEP);
		}
		if (KMOKIHPCHLI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMOKIHPCHLI);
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
				KJCIKGFCDEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KMOKIHPCHLI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public KCHHBJBMPMF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KJCIKGFCDEP != 0)
		{
			num ^= KJCIKGFCDEP.GetHashCode();
		}
		if (KMOKIHPCHLI != 0)
		{
			num ^= KMOKIHPCHLI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KCHHBJBMPMF Clone()
	{
		return new KCHHBJBMPMF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCHHBJBMPMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KJCIKGFCDEP != 0)
			{
				KJCIKGFCDEP = FAGMGGJEEDO.KJCIKGFCDEP;
			}
			if (FAGMGGJEEDO.KMOKIHPCHLI != 0)
			{
				KMOKIHPCHLI = FAGMGGJEEDO.KMOKIHPCHLI;
			}
		}
	}

	[DebuggerNonUserCode]
	public KCHHBJBMPMF(KCHHBJBMPMF FAGMGGJEEDO)
		: this()
	{
		ICFBKCJAPOK = FAGMGGJEEDO.ICFBKCJAPOK;
		CAEEKINBBGP = FAGMGGJEEDO.CAEEKINBBGP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCHHBJBMPMF);
	}
}
