using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJHMCBKNEHA : FNJFJGIKAEC, IMessage<DJHMCBKNEHA>, IMessage, IEquatable<DJHMCBKNEHA>, IDeepCloneable<DJHMCBKNEHA>
{
	private static readonly MessageParser<DJHMCBKNEHA> MMNJJHHIGGP = new MessageParser<DJHMCBKNEHA>(() => new DJHMCBKNEHA());

	public const int OBINEADKPKA = 1;

	private uint EEPKKLFPLCJ;

	public const int GPCEIBOOHKH = 2;

	private JPKBLHJDOAI HPNJPBNCAFG;

	public const int AAKJPINANBF = 3;

	private static readonly FieldCodec<uint> EAILLAELHIP = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> EMBDCAJICBO = new RepeatedField<uint>();

	public const int KHJLDEGMBPK = 4;

	private uint NONADLJIBJH;

	[DebuggerNonUserCode]
	public static MessageParser<DJHMCBKNEHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneQuestTargetGroupReflection.Descriptor.MessageTypes.get_Item(0);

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

	public uint PGKEDALCCNF => CEIIOJGHBMB;

	public JPKBLHJDOAI AFPNLEODIBB => HGBIHEGJKLA;

	public RepeatedField<uint> BFIHPLNJDPL => NANMNJOCJPM;

	public uint HDLBLNMJEIF => IEHIOEDNFAH;

	[DebuggerNonUserCode]
	public void MergeFrom(DJHMCBKNEHA FAGMGGJEEDO)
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
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return CEIIOJGHBMB;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJHMCBKNEHA);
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
	}

	[DebuggerNonUserCode]
	public DJHMCBKNEHA()
	{
	}

	[DebuggerNonUserCode]
	public DJHMCBKNEHA Clone()
	{
		return new DJHMCBKNEHA(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DJHMCBKNEHA FAGMGGJEEDO)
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
		return true;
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
			}
		}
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
		return num;
	}

	[DebuggerNonUserCode]
	public DJHMCBKNEHA(DJHMCBKNEHA FAGMGGJEEDO)
		: this()
	{
		EEPKKLFPLCJ = FAGMGGJEEDO.EEPKKLFPLCJ;
		HGBIHEGJKLA = ((FAGMGGJEEDO.HPNJPBNCAFG != null) ? FAGMGGJEEDO.HGBIHEGJKLA.Clone() : null);
		EMBDCAJICBO = FAGMGGJEEDO.EMBDCAJICBO.Clone();
		NONADLJIBJH = FAGMGGJEEDO.NONADLJIBJH;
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
		return num;
	}
}
