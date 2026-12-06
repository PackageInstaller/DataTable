using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BIGHEDHMJFP : FNJFJGIKAEC, IMessage<BIGHEDHMJFP>, IMessage, IEquatable<BIGHEDHMJFP>, IDeepCloneable<BIGHEDHMJFP>
{
	private static readonly MessageParser<BIGHEDHMJFP> MMNJJHHIGGP = new MessageParser<BIGHEDHMJFP>(() => new BIGHEDHMJFP());

	public const int EJHIGEIJKDK = 1;

	private uint BOLKGHMIINA;

	public const int NCEGFJIFKAK = 2;

	private uint ABOGEHNEPOL;

	[DebuggerNonUserCode]
	public static MessageParser<BIGHEDHMJFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeSubReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GLDNBCBEKBC
	{
		get
		{
			return BOLKGHMIINA;
		}
		set
		{
			BOLKGHMIINA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CKLACOGPBOM
	{
		get
		{
			return ABOGEHNEPOL;
		}
		set
		{
			ABOGEHNEPOL = value;
		}
	}

	public uint EJAINCBCOHJ => GLDNBCBEKBC;

	public uint APLNPAKBEMJ => CKLACOGPBOM;

	[DebuggerNonUserCode]
	public void MergeFrom(BIGHEDHMJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GLDNBCBEKBC != 0)
			{
				GLDNBCBEKBC = FAGMGGJEEDO.GLDNBCBEKBC;
			}
			if (FAGMGGJEEDO.CKLACOGPBOM != 0)
			{
				CKLACOGPBOM = FAGMGGJEEDO.CKLACOGPBOM;
			}
		}
	}

	public override long GetID()
	{
		return GLDNBCBEKBC;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GLDNBCBEKBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLDNBCBEKBC);
		}
		if (CKLACOGPBOM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CKLACOGPBOM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BIGHEDHMJFP Clone()
	{
		return new BIGHEDHMJFP(this);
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
				GLDNBCBEKBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CKLACOGPBOM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BIGHEDHMJFP);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GLDNBCBEKBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GLDNBCBEKBC);
		}
		if (CKLACOGPBOM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CKLACOGPBOM);
		}
	}

	[DebuggerNonUserCode]
	public BIGHEDHMJFP()
	{
	}

	[DebuggerNonUserCode]
	public BIGHEDHMJFP(BIGHEDHMJFP FAGMGGJEEDO)
		: this()
	{
		BOLKGHMIINA = FAGMGGJEEDO.BOLKGHMIINA;
		ABOGEHNEPOL = FAGMGGJEEDO.ABOGEHNEPOL;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GLDNBCBEKBC != 0)
		{
			num ^= GLDNBCBEKBC.GetHashCode();
		}
		if (CKLACOGPBOM != 0)
		{
			num ^= CKLACOGPBOM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BIGHEDHMJFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GLDNBCBEKBC != FAGMGGJEEDO.GLDNBCBEKBC)
		{
			return false;
		}
		if (CKLACOGPBOM != FAGMGGJEEDO.CKLACOGPBOM)
		{
			return false;
		}
		return true;
	}
}
