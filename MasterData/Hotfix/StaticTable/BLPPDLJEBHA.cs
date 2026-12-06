using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BLPPDLJEBHA : FNJFJGIKAEC, IMessage<BLPPDLJEBHA>, IMessage, IEquatable<BLPPDLJEBHA>, IDeepCloneable<BLPPDLJEBHA>
{
	private static readonly MessageParser<BLPPDLJEBHA> MMNJJHHIGGP = new MessageParser<BLPPDLJEBHA>(() => new BLPPDLJEBHA());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int DAAHBHAHIJH = 2;

	private uint FOKCFINJGKH;

	public const int IBFFMALNJPF = 3;

	private JPKBLHJDOAI GDLGCOBKJFN;

	[DebuggerNonUserCode]
	public static MessageParser<BLPPDLJEBHA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyNoticeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MBKFFKOCKMJ
	{
		get
		{
			return FOKCFINJGKH;
		}
		set
		{
			FOKCFINJGKH = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI FJLGGINHONK
	{
		get
		{
			return GDLGCOBKJFN;
		}
		set
		{
			GDLGCOBKJFN = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OBGCPFEDHGN => MBKFFKOCKMJ;

	public JPKBLHJDOAI ABLMLBODJHA => FJLGGINHONK;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BLPPDLJEBHA);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MBKFFKOCKMJ != 0)
		{
			num ^= MBKFFKOCKMJ.GetHashCode();
		}
		if (GDLGCOBKJFN != null)
		{
			num ^= FJLGGINHONK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BLPPDLJEBHA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MBKFFKOCKMJ != 0)
		{
			MBKFFKOCKMJ = FAGMGGJEEDO.MBKFFKOCKMJ;
		}
		if (FAGMGGJEEDO.GDLGCOBKJFN != null)
		{
			if (GDLGCOBKJFN == null)
			{
				GDLGCOBKJFN = new JPKBLHJDOAI();
			}
			FJLGGINHONK.MergeFrom(FAGMGGJEEDO.FJLGGINHONK);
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
		if (MBKFFKOCKMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MBKFFKOCKMJ);
		}
		if (GDLGCOBKJFN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FJLGGINHONK);
		}
	}

	[DebuggerNonUserCode]
	public BLPPDLJEBHA(BLPPDLJEBHA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		FOKCFINJGKH = FAGMGGJEEDO.FOKCFINJGKH;
		FJLGGINHONK = ((FAGMGGJEEDO.GDLGCOBKJFN != null) ? FAGMGGJEEDO.FJLGGINHONK.Clone() : null);
	}

	[DebuggerNonUserCode]
	public bool Equals(BLPPDLJEBHA FAGMGGJEEDO)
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
		if (MBKFFKOCKMJ != FAGMGGJEEDO.MBKFFKOCKMJ)
		{
			return false;
		}
		if (!object.Equals(FJLGGINHONK, FAGMGGJEEDO.FJLGGINHONK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BLPPDLJEBHA()
	{
	}

	[DebuggerNonUserCode]
	public BLPPDLJEBHA Clone()
	{
		return new BLPPDLJEBHA(this);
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
				MBKFFKOCKMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (GDLGCOBKJFN == null)
				{
					GDLGCOBKJFN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(GDLGCOBKJFN);
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MBKFFKOCKMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MBKFFKOCKMJ);
		}
		if (GDLGCOBKJFN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJLGGINHONK);
		}
		return num;
	}
}
