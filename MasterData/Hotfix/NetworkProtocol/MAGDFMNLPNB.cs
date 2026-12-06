using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class MAGDFMNLPNB : IMessage<MAGDFMNLPNB>, IMessage, IEquatable<MAGDFMNLPNB>, IDeepCloneable<MAGDFMNLPNB>, IBufferMessage
{
	private static readonly MessageParser<MAGDFMNLPNB> MMNJJHHIGGP = new MessageParser<MAGDFMNLPNB>(() => new MAGDFMNLPNB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ICHJJHEGMOO = 1;

	private BBMLOHHJAGK JNDILBODIBP;

	public const int OAJICHKICDH = 8;

	private uint LIBKPCCDELO;

	public const int PMKJLGJOMAH = 11;

	private uint ONONIDPIDGJ;

	public const int CLGNNCPMCHK = 3;

	private uint DAALHBLFMMJ;

	public const int DHJJFEICMLB = 4;

	private uint JMCHBEMCMGO;

	public const int AJLGBIEPFJM = 6;

	private uint KLIJDGAEDFI;

	public const int JMJNOFAAGAM = 7;

	private uint BJMGMJDKEPM;

	public const int KIGEABAGLPP = 9;

	private static readonly FieldCodec<uint> EGEGJJJKOMM = FieldCodec.ForUInt32(74u);

	private readonly RepeatedField<uint> NKLEIMABNPG = new RepeatedField<uint>();

	public const int GOKCBEBCCII = 10;

	private static readonly MapField<uint, uint>.Codec PLOEFNHOMID = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 82u);

	private readonly MapField<uint, uint> CGDMPGNCLJO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MAGDFMNLPNB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(17);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BBMLOHHJAGK JMGELFPAEBM
	{
		get
		{
			return JNDILBODIBP;
		}
		set
		{
			JNDILBODIBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AICDPKPEFGB
	{
		get
		{
			return LIBKPCCDELO;
		}
		set
		{
			LIBKPCCDELO = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LLOIBDMHOEG
	{
		get
		{
			return ONONIDPIDGJ;
		}
		set
		{
			ONONIDPIDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LHLLFKNCAND
	{
		get
		{
			return DAALHBLFMMJ;
		}
		set
		{
			DAALHBLFMMJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NKHKNPCBOHL
	{
		get
		{
			return JMCHBEMCMGO;
		}
		set
		{
			JMCHBEMCMGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MJNNHCDDPJB
	{
		get
		{
			return KLIJDGAEDFI;
		}
		set
		{
			KLIJDGAEDFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LFKEEKAOOMA
	{
		get
		{
			return BJMGMJDKEPM;
		}
		set
		{
			BJMGMJDKEPM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> NCFBJMEFDDD => NKLEIMABNPG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> PIPFHBKADHJ => CGDMPGNCLJO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (JNDILBODIBP != null)
		{
			num ^= JMGELFPAEBM.GetHashCode();
		}
		if (AICDPKPEFGB != 0)
		{
			num ^= AICDPKPEFGB.GetHashCode();
		}
		if (LLOIBDMHOEG != 0)
		{
			num ^= LLOIBDMHOEG.GetHashCode();
		}
		if (LHLLFKNCAND != 0)
		{
			num ^= LHLLFKNCAND.GetHashCode();
		}
		if (NKHKNPCBOHL != 0)
		{
			num ^= NKHKNPCBOHL.GetHashCode();
		}
		if (MJNNHCDDPJB != 0)
		{
			num ^= MJNNHCDDPJB.GetHashCode();
		}
		if (LFKEEKAOOMA != 0)
		{
			num ^= LFKEEKAOOMA.GetHashCode();
		}
		num ^= NKLEIMABNPG.GetHashCode();
		num ^= PIPFHBKADHJ.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MAGDFMNLPNB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (JNDILBODIBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(JMGELFPAEBM);
		}
		if (LHLLFKNCAND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(LHLLFKNCAND);
		}
		if (NKHKNPCBOHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(NKHKNPCBOHL);
		}
		if (MJNNHCDDPJB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MJNNHCDDPJB);
		}
		if (LFKEEKAOOMA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(LFKEEKAOOMA);
		}
		if (AICDPKPEFGB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(AICDPKPEFGB);
		}
		NKLEIMABNPG.WriteTo(ref PIDKCNDGKEF, EGEGJJJKOMM);
		CGDMPGNCLJO.WriteTo(ref PIDKCNDGKEF, PLOEFNHOMID);
		if (LLOIBDMHOEG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt32(LLOIBDMHOEG);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MAGDFMNLPNB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAGDFMNLPNB Clone()
	{
		return new MAGDFMNLPNB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MAGDFMNLPNB(MAGDFMNLPNB FAGMGGJEEDO)
		: this()
	{
		JNDILBODIBP = ((FAGMGGJEEDO.JNDILBODIBP != null) ? FAGMGGJEEDO.JNDILBODIBP.Clone() : null);
		LIBKPCCDELO = FAGMGGJEEDO.LIBKPCCDELO;
		ONONIDPIDGJ = FAGMGGJEEDO.ONONIDPIDGJ;
		DAALHBLFMMJ = FAGMGGJEEDO.DAALHBLFMMJ;
		JMCHBEMCMGO = FAGMGGJEEDO.JMCHBEMCMGO;
		KLIJDGAEDFI = FAGMGGJEEDO.KLIJDGAEDFI;
		BJMGMJDKEPM = FAGMGGJEEDO.BJMGMJDKEPM;
		NKLEIMABNPG = FAGMGGJEEDO.NKLEIMABNPG.Clone();
		CGDMPGNCLJO = FAGMGGJEEDO.CGDMPGNCLJO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MAGDFMNLPNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.JNDILBODIBP != null)
		{
			if (JNDILBODIBP == null)
			{
				JMGELFPAEBM = new BBMLOHHJAGK();
			}
			JMGELFPAEBM.MergeFrom(FAGMGGJEEDO.JMGELFPAEBM);
		}
		if (FAGMGGJEEDO.AICDPKPEFGB != 0)
		{
			AICDPKPEFGB = FAGMGGJEEDO.AICDPKPEFGB;
		}
		if (FAGMGGJEEDO.LLOIBDMHOEG != 0)
		{
			LLOIBDMHOEG = FAGMGGJEEDO.LLOIBDMHOEG;
		}
		if (FAGMGGJEEDO.LHLLFKNCAND != 0)
		{
			LHLLFKNCAND = FAGMGGJEEDO.LHLLFKNCAND;
		}
		if (FAGMGGJEEDO.NKHKNPCBOHL != 0)
		{
			NKHKNPCBOHL = FAGMGGJEEDO.NKHKNPCBOHL;
		}
		if (FAGMGGJEEDO.MJNNHCDDPJB != 0)
		{
			MJNNHCDDPJB = FAGMGGJEEDO.MJNNHCDDPJB;
		}
		if (FAGMGGJEEDO.LFKEEKAOOMA != 0)
		{
			LFKEEKAOOMA = FAGMGGJEEDO.LFKEEKAOOMA;
		}
		NKLEIMABNPG.Add(FAGMGGJEEDO.NKLEIMABNPG);
		CGDMPGNCLJO.Add(FAGMGGJEEDO.CGDMPGNCLJO);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JNDILBODIBP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JMGELFPAEBM);
		}
		if (AICDPKPEFGB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AICDPKPEFGB);
		}
		if (LLOIBDMHOEG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LLOIBDMHOEG);
		}
		if (LHLLFKNCAND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LHLLFKNCAND);
		}
		if (NKHKNPCBOHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NKHKNPCBOHL);
		}
		if (MJNNHCDDPJB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MJNNHCDDPJB);
		}
		if (LFKEEKAOOMA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LFKEEKAOOMA);
		}
		num += NKLEIMABNPG.CalculateSize(EGEGJJJKOMM);
		num += CGDMPGNCLJO.CalculateSize(PLOEFNHOMID);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				if (JNDILBODIBP == null)
				{
					JMGELFPAEBM = new BBMLOHHJAGK();
				}
				NJLELAOLJLP.ReadMessage(JMGELFPAEBM);
				break;
			case 24u:
				LHLLFKNCAND = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				NKHKNPCBOHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MJNNHCDDPJB = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				LFKEEKAOOMA = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				AICDPKPEFGB = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
			case 74u:
				NKLEIMABNPG.AddEntriesFrom(ref NJLELAOLJLP, EGEGJJJKOMM);
				break;
			case 82u:
				CGDMPGNCLJO.AddEntriesFrom(ref NJLELAOLJLP, PLOEFNHOMID);
				break;
			case 88u:
				LLOIBDMHOEG = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MAGDFMNLPNB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(JMGELFPAEBM, FAGMGGJEEDO.JMGELFPAEBM))
		{
			return false;
		}
		if (AICDPKPEFGB != FAGMGGJEEDO.AICDPKPEFGB)
		{
			return false;
		}
		if (LLOIBDMHOEG != FAGMGGJEEDO.LLOIBDMHOEG)
		{
			return false;
		}
		if (LHLLFKNCAND != FAGMGGJEEDO.LHLLFKNCAND)
		{
			return false;
		}
		if (NKHKNPCBOHL != FAGMGGJEEDO.NKHKNPCBOHL)
		{
			return false;
		}
		if (MJNNHCDDPJB != FAGMGGJEEDO.MJNNHCDDPJB)
		{
			return false;
		}
		if (LFKEEKAOOMA != FAGMGGJEEDO.LFKEEKAOOMA)
		{
			return false;
		}
		if (!NKLEIMABNPG.Equals(FAGMGGJEEDO.NKLEIMABNPG))
		{
			return false;
		}
		if (!PIPFHBKADHJ.Equals(FAGMGGJEEDO.PIPFHBKADHJ))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
