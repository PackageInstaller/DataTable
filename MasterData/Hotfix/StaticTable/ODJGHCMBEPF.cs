using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODJGHCMBEPF : FNJFJGIKAEC, IMessage<ODJGHCMBEPF>, IMessage, IEquatable<ODJGHCMBEPF>, IDeepCloneable<ODJGHCMBEPF>
{
	private static readonly MessageParser<ODJGHCMBEPF> MMNJJHHIGGP = new MessageParser<ODJGHCMBEPF>(() => new ODJGHCMBEPF());

	public const int OBINEADKPKA = 1;

	private uint EEPKKLFPLCJ;

	public const int GPCEIBOOHKH = 2;

	private JPKBLHJDOAI HPNJPBNCAFG;

	public const int AAKJPINANBF = 3;

	private static readonly FieldCodec<uint> EAILLAELHIP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EMBDCAJICBO = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 4;

	private uint NONADLJIBJH;

	public const int CMMMGFPHENK = 5;

	private JPKBLHJDOAI MJPLBEANPIK;

	public const int DBMMNLAALIB = 6;

	private static readonly MapField<uint, int>.Codec FGEANDOJNDP = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForInt32(16u), 50u);

	private readonly MapField<uint, int> OFDBKFGJGHH = new MapField<uint, int>();

	[DebuggerNonUserCode]
	public static MessageParser<ODJGHCMBEPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsQuestTargetGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CEIIOJGHBMB
	{
		get
		{
			return EEPKKLFPLCJ;
		}
		set
		{
			EEPKKLFPLCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI HGBIHEGJKLA
	{
		get
		{
			return HPNJPBNCAFG;
		}
		set
		{
			HPNJPBNCAFG = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NANMNJOCJPM => EMBDCAJICBO;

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

	[DebuggerNonUserCode]
	public JPKBLHJDOAI EEGKGILMINN
	{
		get
		{
			return MJPLBEANPIK;
		}
		set
		{
			MJPLBEANPIK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, int> BCGFLIAEHBE => OFDBKFGJGHH;

	public uint PGKEDALCCNF => CEIIOJGHBMB;

	public JPKBLHJDOAI AFPNLEODIBB => HGBIHEGJKLA;

	public RepeatedField<uint> BFIHPLNJDPL => NANMNJOCJPM;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	public JPKBLHJDOAI JDIADFGICHN => EEGKGILMINN;

	public MapField<uint, int> BABKPDILFGO => BCGFLIAEHBE;

	[DebuggerNonUserCode]
	public ODJGHCMBEPF()
	{
	}

	public override long GetID()
	{
		return CEIIOJGHBMB;
	}

	[DebuggerNonUserCode]
	public bool Equals(ODJGHCMBEPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CEIIOJGHBMB != FAGMGGJEEDO.CEIIOJGHBMB)
		{
			return false;
		}
		if (!object.Equals(HGBIHEGJKLA, FAGMGGJEEDO.HGBIHEGJKLA))
		{
			return false;
		}
		if (!EMBDCAJICBO.Equals(FAGMGGJEEDO.EMBDCAJICBO))
		{
			return false;
		}
		if (IEHIOEDNFAH != FAGMGGJEEDO.IEHIOEDNFAH)
		{
			return false;
		}
		if (!object.Equals(EEGKGILMINN, FAGMGGJEEDO.EEGKGILMINN))
		{
			return false;
		}
		if (!BCGFLIAEHBE.Equals(FAGMGGJEEDO.BCGFLIAEHBE))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODJGHCMBEPF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CEIIOJGHBMB != 0)
		{
			num ^= CEIIOJGHBMB.GetHashCode();
		}
		if (HPNJPBNCAFG != null)
		{
			num ^= HGBIHEGJKLA.GetHashCode();
		}
		num ^= EMBDCAJICBO.GetHashCode();
		if (IEHIOEDNFAH != 0)
		{
			num ^= IEHIOEDNFAH.GetHashCode();
		}
		if (MJPLBEANPIK != null)
		{
			num ^= EEGKGILMINN.GetHashCode();
		}
		return num ^ BCGFLIAEHBE.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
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
				CEIIOJGHBMB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (HPNJPBNCAFG == null)
				{
					HPNJPBNCAFG = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(HPNJPBNCAFG);
				break;
			case 24u:
			case 26u:
				EMBDCAJICBO.AddEntriesFrom(NJLELAOLJLP, EAILLAELHIP);
				break;
			case 32u:
				IEHIOEDNFAH = NJLELAOLJLP.ReadUInt32();
				break;
			case 42u:
				if (MJPLBEANPIK == null)
				{
					MJPLBEANPIK = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(MJPLBEANPIK);
				break;
			case 50u:
				OFDBKFGJGHH.AddEntriesFrom(NJLELAOLJLP, FGEANDOJNDP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CEIIOJGHBMB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CEIIOJGHBMB);
		}
		if (HPNJPBNCAFG != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HGBIHEGJKLA);
		}
		EMBDCAJICBO.WriteTo(PIDKCNDGKEF, EAILLAELHIP);
		if (IEHIOEDNFAH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IEHIOEDNFAH);
		}
		if (MJPLBEANPIK != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(EEGKGILMINN);
		}
		OFDBKFGJGHH.WriteTo(PIDKCNDGKEF, FGEANDOJNDP);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODJGHCMBEPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.CEIIOJGHBMB != 0)
		{
			CEIIOJGHBMB = FAGMGGJEEDO.CEIIOJGHBMB;
		}
		if (FAGMGGJEEDO.HPNJPBNCAFG != null)
		{
			if (HPNJPBNCAFG == null)
			{
				HPNJPBNCAFG = new JPKBLHJDOAI();
			}
			HGBIHEGJKLA.MergeFrom(FAGMGGJEEDO.HGBIHEGJKLA);
		}
		EMBDCAJICBO.Add(FAGMGGJEEDO.EMBDCAJICBO);
		if (FAGMGGJEEDO.IEHIOEDNFAH != 0)
		{
			IEHIOEDNFAH = FAGMGGJEEDO.IEHIOEDNFAH;
		}
		if (FAGMGGJEEDO.MJPLBEANPIK != null)
		{
			if (MJPLBEANPIK == null)
			{
				MJPLBEANPIK = new JPKBLHJDOAI();
			}
			EEGKGILMINN.MergeFrom(FAGMGGJEEDO.EEGKGILMINN);
		}
		OFDBKFGJGHH.Add(FAGMGGJEEDO.OFDBKFGJGHH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CEIIOJGHBMB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CEIIOJGHBMB);
		}
		if (HPNJPBNCAFG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HGBIHEGJKLA);
		}
		num += EMBDCAJICBO.CalculateSize(EAILLAELHIP);
		if (IEHIOEDNFAH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEHIOEDNFAH);
		}
		if (MJPLBEANPIK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEGKGILMINN);
		}
		return num + OFDBKFGJGHH.CalculateSize(FGEANDOJNDP);
	}

	[DebuggerNonUserCode]
	public ODJGHCMBEPF Clone()
	{
		return new ODJGHCMBEPF(this);
	}

	[DebuggerNonUserCode]
	public ODJGHCMBEPF(ODJGHCMBEPF FAGMGGJEEDO)
		: this()
	{
		EEPKKLFPLCJ = FAGMGGJEEDO.EEPKKLFPLCJ;
		HGBIHEGJKLA = ((FAGMGGJEEDO.HPNJPBNCAFG != null) ? FAGMGGJEEDO.HGBIHEGJKLA.Clone() : null);
		EMBDCAJICBO = FAGMGGJEEDO.EMBDCAJICBO.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
		EEGKGILMINN = ((FAGMGGJEEDO.MJPLBEANPIK != null) ? FAGMGGJEEDO.EEGKGILMINN.Clone() : null);
		OFDBKFGJGHH = FAGMGGJEEDO.OFDBKFGJGHH.Clone();
	}
}
