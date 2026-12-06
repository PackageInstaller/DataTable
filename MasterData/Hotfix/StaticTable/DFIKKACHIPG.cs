using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFIKKACHIPG : FNJFJGIKAEC, IMessage<DFIKKACHIPG>, IMessage, IEquatable<DFIKKACHIPG>, IDeepCloneable<DFIKKACHIPG>
{
	private static readonly MessageParser<DFIKKACHIPG> MMNJJHHIGGP = new MessageParser<DFIKKACHIPG>(() => new DFIKKACHIPG());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int MKNIKICPGDO = 3;

	private JPKBLHJDOAI IMEMCJGFPPE;

	public const int EKKDKBDEMCM = 4;

	private uint GFILHINHPKD;

	public const int CDACGPNDGLM = 5;

	private static readonly FieldCodec<uint> PCDJJANFNNA = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> CEHEJCOMMDA = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 6;

	private uint NONADLJIBJH;

	[DebuggerNonUserCode]
	public static MessageParser<DFIKKACHIPG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PptGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MJCCJIAMGLI
	{
		get
		{
			return IMEMCJGFPPE;
		}
		set
		{
			IMEMCJGFPPE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KAAJGHLDADN
	{
		get
		{
			return GFILHINHPKD;
		}
		set
		{
			GFILHINHPKD = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> MMKGGBLDOPP => CEHEJCOMMDA;

	[DebuggerNonUserCode]
	public uint IEHIOEDNFAH
	{
		get
		{
			return NONADLJIBJH;
		}
		set
		{
			NONADLJIBJH = value;
		}
	}

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	public uint MNHAHNPNCGH => KAAJGHLDADN;

	public RepeatedField<uint> GHBFHJFHFAO => MMKGGBLDOPP;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	[DebuggerNonUserCode]
	public void MergeFrom(DFIKKACHIPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
		if (FAGMGGJEEDO.KAAJGHLDADN != 0)
		{
			KAAJGHLDADN = FAGMGGJEEDO.KAAJGHLDADN;
		}
		CEHEJCOMMDA.Add(FAGMGGJEEDO.CEHEJCOMMDA);
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		if (KAAJGHLDADN != 0)
		{
			num ^= KAAJGHLDADN.GetHashCode();
		}
		num ^= CEHEJCOMMDA.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(DFIKKACHIPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		if (KAAJGHLDADN != FAGMGGJEEDO.KAAJGHLDADN)
		{
			return false;
		}
		if (!CEHEJCOMMDA.Equals(FAGMGGJEEDO.CEHEJCOMMDA))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public DFIKKACHIPG()
	{
	}

	[DebuggerNonUserCode]
	public DFIKKACHIPG Clone()
	{
		return new DFIKKACHIPG(this);
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		if (KAAJGHLDADN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KAAJGHLDADN);
		}
		num += CEHEJCOMMDA.CalculateSize(PCDJJANFNNA);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
		if (KAAJGHLDADN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KAAJGHLDADN);
		}
		CEHEJCOMMDA.WriteTo(PIDKCNDGKEF, PCDJJANFNNA);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
	}

	[DebuggerNonUserCode]
	public DFIKKACHIPG(DFIKKACHIPG FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
		GFILHINHPKD = FAGMGGJEEDO.GFILHINHPKD;
		CEHEJCOMMDA = FAGMGGJEEDO.CEHEJCOMMDA.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			case 32u:
				KAAJGHLDADN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
			case 42u:
				CEHEJCOMMDA.AddEntriesFrom(NJLELAOLJLP, PCDJJANFNNA);
				break;
			case 48u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFIKKACHIPG);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
