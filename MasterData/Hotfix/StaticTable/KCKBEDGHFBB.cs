using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class KCKBEDGHFBB : FNJFJGIKAEC, IMessage<KCKBEDGHFBB>, IMessage, IEquatable<KCKBEDGHFBB>, IDeepCloneable<KCKBEDGHFBB>
{
	private static readonly MessageParser<KCKBEDGHFBB> MMNJJHHIGGP = new MessageParser<KCKBEDGHFBB>(() => new KCKBEDGHFBB());

	public const int JEKHOIJPCPI = 1;

	private uint PJHMMDAFNKL;

	public const int FDKHLMIMDFN = 2;

	private uint KNMOEHPGIFE;

	public const int LOAPFBHDOMJ = 3;

	private uint OBENDHOHDBJ;

	public const int CFMLOBADGDO = 4;

	private uint HLCJAAABDJN;

	public const int AMNBKBFBCCM = 5;

	private uint MGCEAPBEDBF;

	public const int KDNDIOKOEIB = 6;

	private static readonly MapField<uint, uint>.Codec LEGBHHEPBIF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 50u);

	private readonly MapField<uint, uint> CCBJIGCMCBH = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<KCKBEDGHFBB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyRankingReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint GEMNABNBKMI
	{
		get
		{
			return PJHMMDAFNKL;
		}
		set
		{
			PJHMMDAFNKL = value;
		}
	}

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
	public uint AHLAFIEFBED
	{
		get
		{
			return OBENDHOHDBJ;
		}
		set
		{
			OBENDHOHDBJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KKPFGDDHIEH
	{
		get
		{
			return HLCJAAABDJN;
		}
		set
		{
			HLCJAAABDJN = value;
		}
	}

	[DebuggerNonUserCode]
	public uint KHPAMLGGHEG
	{
		get
		{
			return MGCEAPBEDBF;
		}
		set
		{
			MGCEAPBEDBF = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> NLDIEBOKMDP => CCBJIGCMCBH;

	public uint BELBBODPENA => GEMNABNBKMI;

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint FABLLFFFNCE => AHLAFIEFBED;

	public uint JDMIAJNAPCL => KKPFGDDHIEH;

	public uint MLFDFGLEBCA => KHPAMLGGHEG;

	public MapField<uint, uint> AGIAEBKPEIM => NLDIEBOKMDP;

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
				GEMNABNBKMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				AHLAFIEFBED = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				KKPFGDDHIEH = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				KHPAMLGGHEG = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				CCBJIGCMCBH.AddEntriesFrom(NJLELAOLJLP, LEGBHHEPBIF);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KCKBEDGHFBB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (GEMNABNBKMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEMNABNBKMI);
		}
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (AHLAFIEFBED != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AHLAFIEFBED);
		}
		if (KKPFGDDHIEH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKPFGDDHIEH);
		}
		if (KHPAMLGGHEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHPAMLGGHEG);
		}
		return num + CCBJIGCMCBH.CalculateSize(LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GEMNABNBKMI != 0)
		{
			num ^= GEMNABNBKMI.GetHashCode();
		}
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (AHLAFIEFBED != 0)
		{
			num ^= AHLAFIEFBED.GetHashCode();
		}
		if (KKPFGDDHIEH != 0)
		{
			num ^= KKPFGDDHIEH.GetHashCode();
		}
		if (KHPAMLGGHEG != 0)
		{
			num ^= KHPAMLGGHEG.GetHashCode();
		}
		return num ^ NLDIEBOKMDP.GetHashCode();
	}

	[DebuggerNonUserCode]
	public KCKBEDGHFBB Clone()
	{
		return new KCKBEDGHFBB(this);
	}

	public override long GetID()
	{
		return GEMNABNBKMI;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (GEMNABNBKMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(GEMNABNBKMI);
		}
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (AHLAFIEFBED != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AHLAFIEFBED);
		}
		if (KKPFGDDHIEH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KKPFGDDHIEH);
		}
		if (KHPAMLGGHEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(KHPAMLGGHEG);
		}
		CCBJIGCMCBH.WriteTo(PIDKCNDGKEF, LEGBHHEPBIF);
	}

	[DebuggerNonUserCode]
	public KCKBEDGHFBB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(KCKBEDGHFBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GEMNABNBKMI != FAGMGGJEEDO.GEMNABNBKMI)
		{
			return false;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (AHLAFIEFBED != FAGMGGJEEDO.AHLAFIEFBED)
		{
			return false;
		}
		if (KKPFGDDHIEH != FAGMGGJEEDO.KKPFGDDHIEH)
		{
			return false;
		}
		if (KHPAMLGGHEG != FAGMGGJEEDO.KHPAMLGGHEG)
		{
			return false;
		}
		if (!NLDIEBOKMDP.Equals(FAGMGGJEEDO.NLDIEBOKMDP))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public KCKBEDGHFBB(KCKBEDGHFBB FAGMGGJEEDO)
		: this()
	{
		PJHMMDAFNKL = FAGMGGJEEDO.PJHMMDAFNKL;
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		OBENDHOHDBJ = FAGMGGJEEDO.OBENDHOHDBJ;
		HLCJAAABDJN = FAGMGGJEEDO.HLCJAAABDJN;
		MGCEAPBEDBF = FAGMGGJEEDO.MGCEAPBEDBF;
		CCBJIGCMCBH = FAGMGGJEEDO.CCBJIGCMCBH.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KCKBEDGHFBB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GEMNABNBKMI != 0)
			{
				GEMNABNBKMI = FAGMGGJEEDO.GEMNABNBKMI;
			}
			if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
			{
				NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
			}
			if (FAGMGGJEEDO.AHLAFIEFBED != 0)
			{
				AHLAFIEFBED = FAGMGGJEEDO.AHLAFIEFBED;
			}
			if (FAGMGGJEEDO.KKPFGDDHIEH != 0)
			{
				KKPFGDDHIEH = FAGMGGJEEDO.KKPFGDDHIEH;
			}
			if (FAGMGGJEEDO.KHPAMLGGHEG != 0)
			{
				KHPAMLGGHEG = FAGMGGJEEDO.KHPAMLGGHEG;
			}
			CCBJIGCMCBH.Add(FAGMGGJEEDO.CCBJIGCMCBH);
		}
	}
}
