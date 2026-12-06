using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LBADOFKCMAH : FNJFJGIKAEC, IMessage<LBADOFKCMAH>, IMessage, IEquatable<LBADOFKCMAH>, IDeepCloneable<LBADOFKCMAH>
{
	private static readonly MessageParser<LBADOFKCMAH> MMNJJHHIGGP = new MessageParser<LBADOFKCMAH>(() => new LBADOFKCMAH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IFLAIJMBCOE = 2;

	private JPKBLHJDOAI DJNNLILANDA;

	public const int OPODFHJHDKG = 3;

	private static readonly FieldCodec<uint> MLCJHHHCMAD = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OAMKDEKNPEM = new RepeatedField<uint>();

	public const int OLFCFOKBDHJ = 4;

	private bool BIBAGHCOFIB;

	public const int INGCJGFCBAA = 5;

	private uint AODDBLAIDHL;

	[DebuggerNonUserCode]
	public static MessageParser<LBADOFKCMAH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsShortcutKeyReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI ICBMOLFPHOF
	{
		get
		{
			return DJNNLILANDA;
		}
		set
		{
			DJNNLILANDA = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HHFLFKCMEMO => OAMKDEKNPEM;

	[DebuggerNonUserCode]
	public bool ANAKLDFOFBN
	{
		get
		{
			return BIBAGHCOFIB;
		}
		set
		{
			BIBAGHCOFIB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint JCNGOJPEOHD
	{
		get
		{
			return AODDBLAIDHL;
		}
		set
		{
			AODDBLAIDHL = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI MLIFPOFBLAD => ICBMOLFPHOF;

	public RepeatedField<uint> EGOIPEKFEBE => HHFLFKCMEMO;

	public bool MMPEEBPDGOB => ANAKLDFOFBN;

	public uint OHJLECHDIDJ => JCNGOJPEOHD;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DJNNLILANDA != null)
		{
			num ^= ICBMOLFPHOF.GetHashCode();
		}
		num ^= OAMKDEKNPEM.GetHashCode();
		if (ANAKLDFOFBN)
		{
			num ^= ANAKLDFOFBN.GetHashCode();
		}
		if (JCNGOJPEOHD != 0)
		{
			num ^= JCNGOJPEOHD.GetHashCode();
		}
		return num;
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
	public LBADOFKCMAH Clone()
	{
		return new LBADOFKCMAH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(LBADOFKCMAH FAGMGGJEEDO)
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
		if (!object.Equals(ICBMOLFPHOF, FAGMGGJEEDO.ICBMOLFPHOF))
		{
			return false;
		}
		if (!OAMKDEKNPEM.Equals(FAGMGGJEEDO.OAMKDEKNPEM))
		{
			return false;
		}
		if (ANAKLDFOFBN != FAGMGGJEEDO.ANAKLDFOFBN)
		{
			return false;
		}
		if (JCNGOJPEOHD != FAGMGGJEEDO.JCNGOJPEOHD)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DJNNLILANDA != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(ICBMOLFPHOF);
		}
		OAMKDEKNPEM.WriteTo(PIDKCNDGKEF, MLCJHHHCMAD);
		if (ANAKLDFOFBN)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(ANAKLDFOFBN);
		}
		if (JCNGOJPEOHD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(JCNGOJPEOHD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LBADOFKCMAH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LBADOFKCMAH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.DJNNLILANDA != null)
		{
			if (DJNNLILANDA == null)
			{
				DJNNLILANDA = new JPKBLHJDOAI();
			}
			ICBMOLFPHOF.MergeFrom(FAGMGGJEEDO.ICBMOLFPHOF);
		}
		OAMKDEKNPEM.Add(FAGMGGJEEDO.OAMKDEKNPEM);
		if (FAGMGGJEEDO.ANAKLDFOFBN)
		{
			ANAKLDFOFBN = FAGMGGJEEDO.ANAKLDFOFBN;
		}
		if (FAGMGGJEEDO.JCNGOJPEOHD != 0)
		{
			JCNGOJPEOHD = FAGMGGJEEDO.JCNGOJPEOHD;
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
		if (DJNNLILANDA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICBMOLFPHOF);
		}
		num += OAMKDEKNPEM.CalculateSize(MLCJHHHCMAD);
		if (ANAKLDFOFBN)
		{
			num += 2;
		}
		if (JCNGOJPEOHD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JCNGOJPEOHD);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (DJNNLILANDA == null)
				{
					DJNNLILANDA = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(DJNNLILANDA);
				break;
			case 24u:
			case 26u:
				OAMKDEKNPEM.AddEntriesFrom(NJLELAOLJLP, MLCJHHHCMAD);
				break;
			case 32u:
				ANAKLDFOFBN = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				JCNGOJPEOHD = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public LBADOFKCMAH(LBADOFKCMAH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ICBMOLFPHOF = ((FAGMGGJEEDO.DJNNLILANDA != null) ? FAGMGGJEEDO.ICBMOLFPHOF.Clone() : null);
		OAMKDEKNPEM = FAGMGGJEEDO.OAMKDEKNPEM.Clone();
		BIBAGHCOFIB = FAGMGGJEEDO.BIBAGHCOFIB;
		AODDBLAIDHL = FAGMGGJEEDO.AODDBLAIDHL;
	}

	[DebuggerNonUserCode]
	public LBADOFKCMAH()
	{
	}
}
