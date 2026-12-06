using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IGFLECBHDFD : FNJFJGIKAEC, IMessage<IGFLECBHDFD>, IMessage, IEquatable<IGFLECBHDFD>, IDeepCloneable<IGFLECBHDFD>
{
	private static readonly MessageParser<IGFLECBHDFD> MMNJJHHIGGP = new MessageParser<IGFLECBHDFD>(() => new IGFLECBHDFD());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CMMFHHFLDFE = 2;

	private uint IOCGOBLDNOB;

	public const int EEGMOAAGOMA = 3;

	private uint EKLHBHHEEEM;

	public const int HFOEIADPFPG = 4;

	private string DBNFABEGFGN = "";

	[DebuggerNonUserCode]
	public static MessageParser<IGFLECBHDFD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsWeaponModShowReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MFCPLPCDJOK
	{
		get
		{
			return IOCGOBLDNOB;
		}
		set
		{
			IOCGOBLDNOB = value;
		}
	}

	[DebuggerNonUserCode]
	public uint DCPIPPLDOFG
	{
		get
		{
			return EKLHBHHEEEM;
		}
		set
		{
			EKLHBHHEEEM = value;
		}
	}

	[DebuggerNonUserCode]
	public string OAHHPBPBHIC
	{
		get
		{
			return DBNFABEGFGN;
		}
		set
		{
			DBNFABEGFGN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint JPMFEGCIKGD => MFCPLPCDJOK;

	public uint HMAMJFBDMBD => DCPIPPLDOFG;

	public string KOEOHACHIOF => OAHHPBPBHIC;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IGFLECBHDFD);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MFCPLPCDJOK != 0)
		{
			num ^= MFCPLPCDJOK.GetHashCode();
		}
		if (DCPIPPLDOFG != 0)
		{
			num ^= DCPIPPLDOFG.GetHashCode();
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num ^= OAHHPBPBHIC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MFCPLPCDJOK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFCPLPCDJOK);
		}
		if (DCPIPPLDOFG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCPIPPLDOFG);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OAHHPBPBHIC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(IGFLECBHDFD FAGMGGJEEDO)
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
		if (MFCPLPCDJOK != FAGMGGJEEDO.MFCPLPCDJOK)
		{
			return false;
		}
		if (DCPIPPLDOFG != FAGMGGJEEDO.DCPIPPLDOFG)
		{
			return false;
		}
		if (OAHHPBPBHIC != FAGMGGJEEDO.OAHHPBPBHIC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public IGFLECBHDFD()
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
				MFCPLPCDJOK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				DCPIPPLDOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				OAHHPBPBHIC = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public IGFLECBHDFD Clone()
	{
		return new IGFLECBHDFD(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public IGFLECBHDFD(IGFLECBHDFD FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		IOCGOBLDNOB = FAGMGGJEEDO.IOCGOBLDNOB;
		EKLHBHHEEEM = FAGMGGJEEDO.EKLHBHHEEEM;
		DBNFABEGFGN = FAGMGGJEEDO.DBNFABEGFGN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IGFLECBHDFD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MFCPLPCDJOK != 0)
			{
				MFCPLPCDJOK = FAGMGGJEEDO.MFCPLPCDJOK;
			}
			if (FAGMGGJEEDO.DCPIPPLDOFG != 0)
			{
				DCPIPPLDOFG = FAGMGGJEEDO.DCPIPPLDOFG;
			}
			if (FAGMGGJEEDO.OAHHPBPBHIC.Length != 0)
			{
				OAHHPBPBHIC = FAGMGGJEEDO.OAHHPBPBHIC;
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
		if (MFCPLPCDJOK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MFCPLPCDJOK);
		}
		if (DCPIPPLDOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(DCPIPPLDOFG);
		}
		if (OAHHPBPBHIC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OAHHPBPBHIC);
		}
	}
}
