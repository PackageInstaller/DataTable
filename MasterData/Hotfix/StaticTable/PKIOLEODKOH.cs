using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKIOLEODKOH : FNJFJGIKAEC, IMessage<PKIOLEODKOH>, IMessage, IEquatable<PKIOLEODKOH>, IDeepCloneable<PKIOLEODKOH>
{
	private static readonly MessageParser<PKIOLEODKOH> MMNJJHHIGGP = new MessageParser<PKIOLEODKOH>(() => new PKIOLEODKOH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MJOJOCCODOF = 2;

	private static readonly FieldCodec<uint> JIMAMEGCJMB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> OKCIGEFNANL = new RepeatedField<uint>();

	public const int HBIAMGFJIPP = 3;

	private string NLIPHGEKMKE = "";

	[DebuggerNonUserCode]
	public static MessageParser<PKIOLEODKOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatMythicConfigReflection.Descriptor.MessageTypes.get_Item(0);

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
	public RepeatedField<uint> MKFKIGOPDGB => OKCIGEFNANL;

	[DebuggerNonUserCode]
	public string KJMKNIGOMGO
	{
		get
		{
			return NLIPHGEKMKE;
		}
		set
		{
			NLIPHGEKMKE = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public RepeatedField<uint> FGFDEEDIBAO => MKFKIGOPDGB;

	public string BMDGEEILGFI => KJMKNIGOMGO;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public PKIOLEODKOH Clone()
	{
		return new PKIOLEODKOH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKIOLEODKOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			OKCIGEFNANL.Add(FAGMGGJEEDO.OKCIGEFNANL);
			if (FAGMGGJEEDO.KJMKNIGOMGO.Length != 0)
			{
				KJMKNIGOMGO = FAGMGGJEEDO.KJMKNIGOMGO;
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
		OKCIGEFNANL.WriteTo(PIDKCNDGKEF, JIMAMEGCJMB);
		if (KJMKNIGOMGO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KJMKNIGOMGO);
		}
	}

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
		num ^= OKCIGEFNANL.GetHashCode();
		if (KJMKNIGOMGO.Length != 0)
		{
			num ^= KJMKNIGOMGO.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += OKCIGEFNANL.CalculateSize(JIMAMEGCJMB);
		if (KJMKNIGOMGO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KJMKNIGOMGO);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKIOLEODKOH);
	}

	[DebuggerNonUserCode]
	public bool Equals(PKIOLEODKOH FAGMGGJEEDO)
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
		if (!OKCIGEFNANL.Equals(FAGMGGJEEDO.OKCIGEFNANL))
		{
			return false;
		}
		if (KJMKNIGOMGO != FAGMGGJEEDO.KJMKNIGOMGO)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public PKIOLEODKOH()
	{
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
			case 16u:
			case 18u:
				OKCIGEFNANL.AddEntriesFrom(NJLELAOLJLP, JIMAMEGCJMB);
				break;
			case 26u:
				KJMKNIGOMGO = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public PKIOLEODKOH(PKIOLEODKOH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OKCIGEFNANL = FAGMGGJEEDO.OKCIGEFNANL.Clone();
		NLIPHGEKMKE = FAGMGGJEEDO.NLIPHGEKMKE;
	}
}
