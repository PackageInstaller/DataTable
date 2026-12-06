using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HMLOEKHEHDH : FNJFJGIKAEC, IMessage<HMLOEKHEHDH>, IMessage, IEquatable<HMLOEKHEHDH>, IDeepCloneable<HMLOEKHEHDH>
{
	private static readonly MessageParser<HMLOEKHEHDH> MMNJJHHIGGP = new MessageParser<HMLOEKHEHDH>(() => new HMLOEKHEHDH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int AHONNCLMKDC = 2;

	private JPKBLHJDOAI PCPFMOOIDEM;

	[DebuggerNonUserCode]
	public static MessageParser<HMLOEKHEHDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OutfitCollectionTabReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI OOMPMKEGHFJ
	{
		get
		{
			return PCPFMOOIDEM;
		}
		set
		{
			PCPFMOOIDEM = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI DDBPIHKDGCM => OOMPMKEGHFJ;

	[DebuggerNonUserCode]
	public HMLOEKHEHDH Clone()
	{
		return new HMLOEKHEHDH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMLOEKHEHDH);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (PCPFMOOIDEM != null)
		{
			num ^= OOMPMKEGHFJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PCPFMOOIDEM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OOMPMKEGHFJ);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (PCPFMOOIDEM == null)
				{
					PCPFMOOIDEM = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(PCPFMOOIDEM);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMLOEKHEHDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.PCPFMOOIDEM != null)
		{
			if (PCPFMOOIDEM == null)
			{
				PCPFMOOIDEM = new JPKBLHJDOAI();
			}
			OOMPMKEGHFJ.MergeFrom(FAGMGGJEEDO.OOMPMKEGHFJ);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(HMLOEKHEHDH FAGMGGJEEDO)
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
		if (!object.Equals(OOMPMKEGHFJ, FAGMGGJEEDO.OOMPMKEGHFJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HMLOEKHEHDH()
	{
	}

	[DebuggerNonUserCode]
	public HMLOEKHEHDH(HMLOEKHEHDH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OOMPMKEGHFJ = ((FAGMGGJEEDO.PCPFMOOIDEM != null) ? FAGMGGJEEDO.OOMPMKEGHFJ.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PCPFMOOIDEM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OOMPMKEGHFJ);
		}
		return num;
	}
}
