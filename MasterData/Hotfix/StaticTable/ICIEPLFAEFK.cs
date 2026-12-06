using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ICIEPLFAEFK : FNJFJGIKAEC, IMessage<ICIEPLFAEFK>, IMessage, IEquatable<ICIEPLFAEFK>, IDeepCloneable<ICIEPLFAEFK>
{
	private static readonly MessageParser<ICIEPLFAEFK> MMNJJHHIGGP = new MessageParser<ICIEPLFAEFK>(() => new ICIEPLFAEFK());

	public const int DACPKBFJEJK = 1;

	private uint BFPKBMJMIMO;

	public const int ABGAHPGFHCF = 2;

	private uint BNPIPLNDAAG;

	[DebuggerNonUserCode]
	public static MessageParser<ICIEPLFAEFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageExtendReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JOFKANPGNHN
	{
		get
		{
			return BFPKBMJMIMO;
		}
		set
		{
			BFPKBMJMIMO = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KBFDANCNGBG
	{
		get
		{
			return BNPIPLNDAAG;
		}
		set
		{
			BNPIPLNDAAG = value;
		}
	}

	public uint BHOIKAIOJIH => JOFKANPGNHN;

	public uint NKALCOLDABE => KBFDANCNGBG;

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
				JOFKANPGNHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				KBFDANCNGBG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JOFKANPGNHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JOFKANPGNHN);
		}
		if (KBFDANCNGBG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(KBFDANCNGBG);
		}
	}

	[DebuggerNonUserCode]
	public ICIEPLFAEFK(ICIEPLFAEFK FAGMGGJEEDO)
		: this()
	{
		BFPKBMJMIMO = FAGMGGJEEDO.BFPKBMJMIMO;
		BNPIPLNDAAG = FAGMGGJEEDO.BNPIPLNDAAG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JOFKANPGNHN != 0)
		{
			num ^= JOFKANPGNHN.GetHashCode();
		}
		if (KBFDANCNGBG != 0)
		{
			num ^= KBFDANCNGBG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(ICIEPLFAEFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JOFKANPGNHN != FAGMGGJEEDO.JOFKANPGNHN)
		{
			return false;
		}
		if (KBFDANCNGBG != FAGMGGJEEDO.KBFDANCNGBG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ICIEPLFAEFK()
	{
	}

	public override long GetID()
	{
		return JOFKANPGNHN;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JOFKANPGNHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JOFKANPGNHN);
		}
		if (KBFDANCNGBG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KBFDANCNGBG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ICIEPLFAEFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JOFKANPGNHN != 0)
			{
				JOFKANPGNHN = FAGMGGJEEDO.JOFKANPGNHN;
			}
			if (FAGMGGJEEDO.KBFDANCNGBG != 0)
			{
				KBFDANCNGBG = FAGMGGJEEDO.KBFDANCNGBG;
			}
		}
	}

	[DebuggerNonUserCode]
	public ICIEPLFAEFK Clone()
	{
		return new ICIEPLFAEFK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICIEPLFAEFK);
	}
}
