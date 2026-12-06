using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MHPGBDFAJDN : FNJFJGIKAEC, IMessage<MHPGBDFAJDN>, IMessage, IEquatable<MHPGBDFAJDN>, IDeepCloneable<MHPGBDFAJDN>
{
	private static readonly MessageParser<MHPGBDFAJDN> MMNJJHHIGGP = new MessageParser<MHPGBDFAJDN>(() => new MHPGBDFAJDN());

	public const int BEGBLHENJHM = 1;

	private uint LOFIGDBOIND;

	public const int GLCEODGAIGD = 2;

	private JPKBLHJDOAI LIMNJKFAJBE;

	public const int MMCABONCJLH = 3;

	private uint LCFNDCBLCGL;

	public const int MHLDFIPJGNL = 4;

	private static readonly MapField<uint, int>.Codec CJEPJKKOPCH = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 34u);

	private readonly MapField<uint, int> NNHBFCDALMN = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<MHPGBDFAJDN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestContentReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint AEBGIGLHENM
	{
		get
		{
			return LOFIGDBOIND;
		}
		set
		{
			LOFIGDBOIND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI APFFCLMCJAH
	{
		get
		{
			return LIMNJKFAJBE;
		}
		set
		{
			LIMNJKFAJBE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint GPKFJNBHPEA
	{
		get
		{
			return LCFNDCBLCGL;
		}
		set
		{
			LCFNDCBLCGL = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> LDGLCOBDDCL => NNHBFCDALMN;

	public uint PBCFNHDFBKI => AEBGIGLHENM;

	public JPKBLHJDOAI NJMEEHFJBDF => APFFCLMCJAH;

	public uint OGAPCCNCIOM => GPKFJNBHPEA;

	public MapField<uint, int> LIEMOGFEPHF => LDGLCOBDDCL;

	[DebuggerNonUserCode]
	public void MergeFrom(MHPGBDFAJDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.AEBGIGLHENM != 0)
		{
			AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
		}
		if (FAGMGGJEEDO.LIMNJKFAJBE != null)
		{
			if (LIMNJKFAJBE == null)
			{
				LIMNJKFAJBE = new JPKBLHJDOAI();
			}
			APFFCLMCJAH.MergeFrom(FAGMGGJEEDO.APFFCLMCJAH);
		}
		if (FAGMGGJEEDO.GPKFJNBHPEA != 0)
		{
			GPKFJNBHPEA = FAGMGGJEEDO.GPKFJNBHPEA;
		}
		NNHBFCDALMN.Add(FAGMGGJEEDO.NNHBFCDALMN);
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
				AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (LIMNJKFAJBE == null)
				{
					LIMNJKFAJBE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(LIMNJKFAJBE);
				break;
			case 24u:
				GPKFJNBHPEA = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NNHBFCDALMN.AddEntriesFrom(NJLELAOLJLP, CJEPJKKOPCH);
				break;
			}
		}
	}

	public override long GetID()
	{
		return AEBGIGLHENM;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (AEBGIGLHENM != 0)
		{
			num ^= AEBGIGLHENM.GetHashCode();
		}
		if (LIMNJKFAJBE != null)
		{
			num ^= APFFCLMCJAH.GetHashCode();
		}
		if (GPKFJNBHPEA != 0)
		{
			num ^= GPKFJNBHPEA.GetHashCode();
		}
		return num ^ LDGLCOBDDCL.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (AEBGIGLHENM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
		}
		if (LIMNJKFAJBE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(APFFCLMCJAH);
		}
		if (GPKFJNBHPEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GPKFJNBHPEA);
		}
		return num + NNHBFCDALMN.CalculateSize(CJEPJKKOPCH);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MHPGBDFAJDN);
	}

	[DebuggerNonUserCode]
	public MHPGBDFAJDN(MHPGBDFAJDN FAGMGGJEEDO)
		: this()
	{
		LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
		APFFCLMCJAH = ((FAGMGGJEEDO.LIMNJKFAJBE != null) ? FAGMGGJEEDO.APFFCLMCJAH.Clone() : null);
		LCFNDCBLCGL = FAGMGGJEEDO.LCFNDCBLCGL;
		NNHBFCDALMN = FAGMGGJEEDO.NNHBFCDALMN.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MHPGBDFAJDN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
		{
			return false;
		}
		if (!object.Equals(APFFCLMCJAH, FAGMGGJEEDO.APFFCLMCJAH))
		{
			return false;
		}
		if (GPKFJNBHPEA != FAGMGGJEEDO.GPKFJNBHPEA)
		{
			return false;
		}
		if (!LDGLCOBDDCL.Equals(FAGMGGJEEDO.LDGLCOBDDCL))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (AEBGIGLHENM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
		}
		if (LIMNJKFAJBE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(APFFCLMCJAH);
		}
		if (GPKFJNBHPEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GPKFJNBHPEA);
		}
		NNHBFCDALMN.WriteTo(PIDKCNDGKEF, CJEPJKKOPCH);
	}

	[DebuggerNonUserCode]
	public MHPGBDFAJDN()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MHPGBDFAJDN Clone()
	{
		return new MHPGBDFAJDN(this);
	}
}
