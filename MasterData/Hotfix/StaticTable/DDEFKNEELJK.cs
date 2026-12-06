using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DDEFKNEELJK : FNJFJGIKAEC, IMessage<DDEFKNEELJK>, IMessage, IEquatable<DDEFKNEELJK>, IDeepCloneable<DDEFKNEELJK>
{
	private static readonly MessageParser<DDEFKNEELJK> MMNJJHHIGGP = new MessageParser<DDEFKNEELJK>(() => new DDEFKNEELJK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GGOECJMOCLC = 2;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int DBOCCJKIKBE = 3;

	private uint GHMHEGOFLCK;

	public const int KIHIFFMLFGJ = 4;

	private static readonly MapField<uint, uint>.Codec FJJAEPOAPFM = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> AIDPMEBABOO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<DDEFKNEELJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemLimitReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public uint CBEOGLFFEKK
	{
		get
		{
			return GHMHEGOFLCK;
		}
		set
		{
			GHMHEGOFLCK = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> AJHEPPGFBFC => AIDPMEBABOO;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public uint GPOMDCDLLJJ => CBEOGLFFEKK;

	public MapField<uint, uint> CNCCNOFGELO => AJHEPPGFBFC;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBEOGLFFEKK != 0)
		{
			num ^= CBEOGLFFEKK.GetHashCode();
		}
		return num ^ AJHEPPGFBFC.GetHashCode();
	}

	[DebuggerNonUserCode]
	public DDEFKNEELJK Clone()
	{
		return new DDEFKNEELJK(this);
	}

	[DebuggerNonUserCode]
	public DDEFKNEELJK(DDEFKNEELJK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		GHMHEGOFLCK = FAGMGGJEEDO.GHMHEGOFLCK;
		AIDPMEBABOO = FAGMGGJEEDO.AIDPMEBABOO.Clone();
	}

	[DebuggerNonUserCode]
	public DDEFKNEELJK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(DDEFKNEELJK FAGMGGJEEDO)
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
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (CBEOGLFFEKK != FAGMGGJEEDO.CBEOGLFFEKK)
		{
			return false;
		}
		if (!AJHEPPGFBFC.Equals(FAGMGGJEEDO.AJHEPPGFBFC))
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DDEFKNEELJK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DDEFKNEELJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		if (FAGMGGJEEDO.CBEOGLFFEKK != 0)
		{
			CBEOGLFFEKK = FAGMGGJEEDO.CBEOGLFFEKK;
		}
		AIDPMEBABOO.Add(FAGMGGJEEDO.AIDPMEBABOO);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		if (CBEOGLFFEKK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBEOGLFFEKK);
		}
		return num + AIDPMEBABOO.CalculateSize(FJJAEPOAPFM);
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
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 24u:
				CBEOGLFFEKK = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				AIDPMEBABOO.AddEntriesFrom(NJLELAOLJLP, FJJAEPOAPFM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		if (CBEOGLFFEKK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBEOGLFFEKK);
		}
		AIDPMEBABOO.WriteTo(PIDKCNDGKEF, FJJAEPOAPFM);
	}
}
