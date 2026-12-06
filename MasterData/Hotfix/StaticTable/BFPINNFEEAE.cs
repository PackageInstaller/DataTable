using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFPINNFEEAE : FNJFJGIKAEC, IMessage<BFPINNFEEAE>, IMessage, IEquatable<BFPINNFEEAE>, IDeepCloneable<BFPINNFEEAE>
{
	private static readonly MessageParser<BFPINNFEEAE> MMNJJHHIGGP = new MessageParser<BFPINNFEEAE>(() => new BFPINNFEEAE());

	public const int AHIIGKAKOEP = 1;

	private uint ICJFMKKBMCI;

	public const int FMFHGKDNEAJ = 2;

	private uint JAOBBNCLJOL;

	public const int JLBGNMAEDKL = 3;

	private static readonly FieldCodec<uint> KAHBLNJDOJH = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GPKKEGHGHPN = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<BFPINNFEEAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Slg2DzCoverConvertReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint APOFOPFDKFB
	{
		get
		{
			return JAOBBNCLJOL;
		}
		set
		{
			JAOBBNCLJOL = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> HLEOEABEIKF => GPKKEGHGHPN;

	public uint LKKDKMMMOKM => JFDCJHCLCCB;

	public uint FGJONAMPKLH => APOFOPFDKFB;

	public RepeatedField<uint> IPNNDGGKOGB => HLEOEABEIKF;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (JFDCJHCLCCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(JFDCJHCLCCB);
		}
		if (APOFOPFDKFB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(APOFOPFDKFB);
		}
		GPKKEGHGHPN.WriteTo(PIDKCNDGKEF, KAHBLNJDOJH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (JFDCJHCLCCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JFDCJHCLCCB);
		}
		if (APOFOPFDKFB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(APOFOPFDKFB);
		}
		return num + GPKKEGHGHPN.CalculateSize(KAHBLNJDOJH);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFPINNFEEAE);
	}

	[DebuggerNonUserCode]
	public BFPINNFEEAE(BFPINNFEEAE FAGMGGJEEDO)
		: this()
	{
		ICJFMKKBMCI = FAGMGGJEEDO.ICJFMKKBMCI;
		JAOBBNCLJOL = FAGMGGJEEDO.JAOBBNCLJOL;
		GPKKEGHGHPN = FAGMGGJEEDO.GPKKEGHGHPN.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (JFDCJHCLCCB != 0)
		{
			num ^= JFDCJHCLCCB.GetHashCode();
		}
		if (APOFOPFDKFB != 0)
		{
			num ^= APOFOPFDKFB.GetHashCode();
		}
		return num ^ GPKKEGHGHPN.GetHashCode();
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
				JFDCJHCLCCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				APOFOPFDKFB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GPKKEGHGHPN.AddEntriesFrom(NJLELAOLJLP, KAHBLNJDOJH);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BFPINNFEEAE Clone()
	{
		return new BFPINNFEEAE(this);
	}

	public override long GetID()
	{
		return JFDCJHCLCCB;
	}

	[DebuggerNonUserCode]
	public BFPINNFEEAE()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFPINNFEEAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.JFDCJHCLCCB != 0)
			{
				JFDCJHCLCCB = FAGMGGJEEDO.JFDCJHCLCCB;
			}
			if (FAGMGGJEEDO.APOFOPFDKFB != 0)
			{
				APOFOPFDKFB = FAGMGGJEEDO.APOFOPFDKFB;
			}
			GPKKEGHGHPN.Add(FAGMGGJEEDO.GPKKEGHGHPN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(BFPINNFEEAE FAGMGGJEEDO)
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
		if (APOFOPFDKFB != FAGMGGJEEDO.APOFOPFDKFB)
		{
			return false;
		}
		if (!GPKKEGHGHPN.Equals(FAGMGGJEEDO.GPKKEGHGHPN))
		{
			return false;
		}
		return true;
	}
}
