using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class MIFEONEIAMC : FNJFJGIKAEC, IMessage<MIFEONEIAMC>, IMessage, IEquatable<MIFEONEIAMC>, IDeepCloneable<MIFEONEIAMC>
{
	private static readonly MessageParser<MIFEONEIAMC> MMNJJHHIGGP = new MessageParser<MIFEONEIAMC>(() => new MIFEONEIAMC());

	public const int DPPEFOEOFPH = 1;

	private uint EEPAKKIOGMO;

	public const int GGGOPAHBIKD = 2;

	private string JOHODMKMPIP = "";

	public const int AKLEKCFJPFJ = 3;

	private JPKBLHJDOAI MLIPDAIFIOD;

	[DebuggerNonUserCode]
	public static MessageParser<MIFEONEIAMC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BackActivitySheetReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint LKFJHJDEBON
	{
		get
		{
			return EEPAKKIOGMO;
		}
		set
		{
			EEPAKKIOGMO = value;
		}
	}

	[DebuggerNonUserCode]
	public string OJJNOOKDLBH
	{
		get
		{
			return JOHODMKMPIP;
		}
		set
		{
			JOHODMKMPIP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOPLCJDKLKP
	{
		get
		{
			return MLIPDAIFIOD;
		}
		set
		{
			MLIPDAIFIOD = value;
		}
	}

	public uint GBEBKHIKMKC => LKFJHJDEBON;

	public string NEIACJHBCEN => OJJNOOKDLBH;

	public JPKBLHJDOAI GJIHAIIOOHP => GOPLCJDKLKP;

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
				LKFJHJDEBON = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				OJJNOOKDLBH = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (MLIPDAIFIOD == null)
				{
					MLIPDAIFIOD = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MLIPDAIFIOD);
				break;
			}
		}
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
		if (LKFJHJDEBON != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LKFJHJDEBON);
		}
		if (OJJNOOKDLBH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJJNOOKDLBH);
		}
		if (MLIPDAIFIOD != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOPLCJDKLKP);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(MIFEONEIAMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (LKFJHJDEBON != FAGMGGJEEDO.LKFJHJDEBON)
		{
			return false;
		}
		if (OJJNOOKDLBH != FAGMGGJEEDO.OJJNOOKDLBH)
		{
			return false;
		}
		if (!object.Equals(GOPLCJDKLKP, FAGMGGJEEDO.GOPLCJDKLKP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MIFEONEIAMC()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (LKFJHJDEBON != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(LKFJHJDEBON);
		}
		if (OJJNOOKDLBH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OJJNOOKDLBH);
		}
		if (MLIPDAIFIOD != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOPLCJDKLKP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MIFEONEIAMC);
	}

	[DebuggerNonUserCode]
	public MIFEONEIAMC Clone()
	{
		return new MIFEONEIAMC(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MIFEONEIAMC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.LKFJHJDEBON != 0)
		{
			LKFJHJDEBON = FAGMGGJEEDO.LKFJHJDEBON;
		}
		if (FAGMGGJEEDO.OJJNOOKDLBH.Length != 0)
		{
			OJJNOOKDLBH = FAGMGGJEEDO.OJJNOOKDLBH;
		}
		if (FAGMGGJEEDO.MLIPDAIFIOD != null)
		{
			if (MLIPDAIFIOD == null)
			{
				MLIPDAIFIOD = new JPKBLHJDOAI();
			}
			GOPLCJDKLKP.MergeFrom(FAGMGGJEEDO.GOPLCJDKLKP);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (LKFJHJDEBON != 0)
		{
			num ^= LKFJHJDEBON.GetHashCode();
		}
		if (OJJNOOKDLBH.Length != 0)
		{
			num ^= OJJNOOKDLBH.GetHashCode();
		}
		if (MLIPDAIFIOD != null)
		{
			num ^= GOPLCJDKLKP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MIFEONEIAMC(MIFEONEIAMC FAGMGGJEEDO)
		: this()
	{
		EEPAKKIOGMO = FAGMGGJEEDO.EEPAKKIOGMO;
		JOHODMKMPIP = FAGMGGJEEDO.JOHODMKMPIP;
		GOPLCJDKLKP = ((FAGMGGJEEDO.MLIPDAIFIOD != null) ? FAGMGGJEEDO.GOPLCJDKLKP.Clone() : null);
	}

	public override long GetID()
	{
		return LKFJHJDEBON;
	}
}
