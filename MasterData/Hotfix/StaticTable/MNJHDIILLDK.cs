using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MNJHDIILLDK : FNJFJGIKAEC, IMessage<MNJHDIILLDK>, IMessage, IEquatable<MNJHDIILLDK>, IDeepCloneable<MNJHDIILLDK>
{
	private static readonly MessageParser<MNJHDIILLDK> MMNJJHHIGGP = new MessageParser<MNJHDIILLDK>(() => new MNJHDIILLDK());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int NECNOFPNLIJ = 2;

	private string LANALCOGJDC = "";

	public const int COAIOEOCEJL = 3;

	private string MKGIPOGHEPC = "";

	public const int DPCGDCCECEK = 4;

	private static readonly MapField<uint, uint>.Codec HDHJIAPADOD = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForUInt32(16u), 34u);

	private readonly MapField<uint, uint> MPAFKKOMDFK = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MNJHDIILLDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovEnemyHitConfigReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint JFDCJHCLCCB
	{
		get
		{
			return ICJFMKKBMCI;
		}
		set
		{
			ICJFMKKBMCI = value;
		}
	}

	[DebuggerNonUserCode]
	public string NPNNHOABEEE
	{
		get
		{
			return LANALCOGJDC;
		}
		set
		{
			LANALCOGJDC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string ANIGDBPNDFE
	{
		get
		{
			return MKGIPOGHEPC;
		}
		set
		{
			MKGIPOGHEPC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, uint> KOAFJLOINMN => MPAFKKOMDFK;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public string JKHGACPNEMP => NPNNHOABEEE;

	public string ELNHEKLHDIE => ANIGDBPNDFE;

	public MapField<uint, uint> LPMJINJEHIA => KOAFJLOINMN;

	[DebuggerNonUserCode]
	public bool Equals(MNJHDIILLDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (JFDCJHCLCCB != FAGMGGJEEDO.JFDCJHCLCCB)
		{
			return false;
		}
		if (NPNNHOABEEE != FAGMGGJEEDO.NPNNHOABEEE)
		{
			return false;
		}
		if (ANIGDBPNDFE != FAGMGGJEEDO.ANIGDBPNDFE)
		{
			return false;
		}
		if (!KOAFJLOINMN.Equals(FAGMGGJEEDO.KOAFJLOINMN))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MNJHDIILLDK()
	{
	}

	[DebuggerNonUserCode]
	public MNJHDIILLDK Clone()
	{
		return new MNJHDIILLDK(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num ^= NPNNHOABEEE.GetHashCode();
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num ^= ANIGDBPNDFE.GetHashCode();
		}
		return num ^ KOAFJLOINMN.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MNJHDIILLDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.NPNNHOABEEE.Length != 0)
			{
				NPNNHOABEEE = FAGMGGJEEDO.NPNNHOABEEE;
			}
			if (FAGMGGJEEDO.ANIGDBPNDFE.Length != 0)
			{
				ANIGDBPNDFE = FAGMGGJEEDO.ANIGDBPNDFE;
			}
			MPAFKKOMDFK.Add(FAGMGGJEEDO.MPAFKKOMDFK);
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				NPNNHOABEEE = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				ANIGDBPNDFE = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MPAFKKOMDFK.AddEntriesFrom(NJLELAOLJLP, HDHJIAPADOD);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNJHDIILLDK);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(ANIGDBPNDFE);
		}
		MPAFKKOMDFK.WriteTo(PIDKCNDGKEF, HDHJIAPADOD);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (NPNNHOABEEE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NPNNHOABEEE);
		}
		if (ANIGDBPNDFE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ANIGDBPNDFE);
		}
		return num + MPAFKKOMDFK.CalculateSize(HDHJIAPADOD);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public MNJHDIILLDK(MNJHDIILLDK FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		LANALCOGJDC = FAGMGGJEEDO.LANALCOGJDC;
		MKGIPOGHEPC = FAGMGGJEEDO.MKGIPOGHEPC;
		MPAFKKOMDFK = FAGMGGJEEDO.MPAFKKOMDFK.Clone();
	}
}
