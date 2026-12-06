using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JANABEHGDCA : FNJFJGIKAEC, IMessage<JANABEHGDCA>, IMessage, IEquatable<JANABEHGDCA>, IDeepCloneable<JANABEHGDCA>
{
	private static readonly MessageParser<JANABEHGDCA> MMNJJHHIGGP = new MessageParser<JANABEHGDCA>(() => new JANABEHGDCA());

	public const int GDLHBJJDMIC = 1;

	private uint KGJPFIKJMLB;

	public const int LFPDHEBJILP = 2;

	private string NFPLLFDHMJH = "";

	public const int JALGIFOKCKG = 3;

	private string AAJDFKHNLLJ = "";

	[DebuggerNonUserCode]
	public static MessageParser<JANABEHGDCA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DzIobjShapeReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint FBEEBPBMAIC
	{
		get
		{
			return KGJPFIKJMLB;
		}
		set
		{
			KGJPFIKJMLB = value;
		}
	}

	[DebuggerNonUserCode]
	public string PIKAJCHFEGC
	{
		get
		{
			return NFPLLFDHMJH;
		}
		set
		{
			NFPLLFDHMJH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string GHPGFKLFHOK
	{
		get
		{
			return AAJDFKHNLLJ;
		}
		set
		{
			AAJDFKHNLLJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint CEHKPKKGEID => FBEEBPBMAIC;

	public string OCJLBLHEOEE => PIKAJCHFEGC;

	public string LHGPOMHIEOA => GHPGFKLFHOK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JANABEHGDCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.FBEEBPBMAIC != 0)
			{
				FBEEBPBMAIC = FAGMGGJEEDO.FBEEBPBMAIC;
			}
			if (FAGMGGJEEDO.PIKAJCHFEGC.Length != 0)
			{
				PIKAJCHFEGC = FAGMGGJEEDO.PIKAJCHFEGC;
			}
			if (FAGMGGJEEDO.GHPGFKLFHOK.Length != 0)
			{
				GHPGFKLFHOK = FAGMGGJEEDO.GHPGFKLFHOK;
			}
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
				FBEEBPBMAIC = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				PIKAJCHFEGC = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				GHPGFKLFHOK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JANABEHGDCA);
	}

	[DebuggerNonUserCode]
	public bool Equals(JANABEHGDCA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (FBEEBPBMAIC != FAGMGGJEEDO.FBEEBPBMAIC)
		{
			return false;
		}
		if (PIKAJCHFEGC != FAGMGGJEEDO.PIKAJCHFEGC)
		{
			return false;
		}
		if (GHPGFKLFHOK != FAGMGGJEEDO.GHPGFKLFHOK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (FBEEBPBMAIC != 0)
		{
			num ^= FBEEBPBMAIC.GetHashCode();
		}
		if (PIKAJCHFEGC.Length != 0)
		{
			num ^= PIKAJCHFEGC.GetHashCode();
		}
		if (GHPGFKLFHOK.Length != 0)
		{
			num ^= GHPGFKLFHOK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (FBEEBPBMAIC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(FBEEBPBMAIC);
		}
		if (PIKAJCHFEGC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PIKAJCHFEGC);
		}
		if (GHPGFKLFHOK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GHPGFKLFHOK);
		}
	}

	[DebuggerNonUserCode]
	public JANABEHGDCA()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (FBEEBPBMAIC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FBEEBPBMAIC);
		}
		if (PIKAJCHFEGC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PIKAJCHFEGC);
		}
		if (GHPGFKLFHOK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GHPGFKLFHOK);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JANABEHGDCA Clone()
	{
		return new JANABEHGDCA(this);
	}

	public override long GetID()
	{
		return FBEEBPBMAIC;
	}

	[DebuggerNonUserCode]
	public JANABEHGDCA(JANABEHGDCA FAGMGGJEEDO)
		: this()
	{
		KGJPFIKJMLB = FAGMGGJEEDO.KGJPFIKJMLB;
		NFPLLFDHMJH = FAGMGGJEEDO.NFPLLFDHMJH;
		AAJDFKHNLLJ = FAGMGGJEEDO.AAJDFKHNLLJ;
	}
}
