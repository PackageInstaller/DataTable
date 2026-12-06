using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FJKEJJPHCKJ : FNJFJGIKAEC, IMessage<FJKEJJPHCKJ>, IMessage, IEquatable<FJKEJJPHCKJ>, IDeepCloneable<FJKEJJPHCKJ>
{
	private static readonly MessageParser<FJKEJJPHCKJ> MMNJJHHIGGP = new MessageParser<FJKEJJPHCKJ>(() => new FJKEJJPHCKJ());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KDCJGLIOJBH = 2;

	private uint DPMGHKCEOLG;

	[DebuggerNonUserCode]
	public static MessageParser<FJKEJJPHCKJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougePreciousTipsReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BMLABNCKIAC
	{
		get
		{
			return DPMGHKCEOLG;
		}
		set
		{
			DPMGHKCEOLG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint OOKPNJADNLK => BMLABNCKIAC;

	[DebuggerNonUserCode]
	public FJKEJJPHCKJ Clone()
	{
		return new FJKEJJPHCKJ(this);
	}

	[DebuggerNonUserCode]
	public FJKEJJPHCKJ()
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
				BMLABNCKIAC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJKEJJPHCKJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BMLABNCKIAC != 0)
			{
				BMLABNCKIAC = FAGMGGJEEDO.BMLABNCKIAC;
			}
		}
	}

	[DebuggerNonUserCode]
	public FJKEJJPHCKJ(FJKEJJPHCKJ FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		DPMGHKCEOLG = FAGMGGJEEDO.DPMGHKCEOLG;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJKEJJPHCKJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BMLABNCKIAC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BMLABNCKIAC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(FJKEJJPHCKJ FAGMGGJEEDO)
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
		if (BMLABNCKIAC != FAGMGGJEEDO.BMLABNCKIAC)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BMLABNCKIAC != 0)
		{
			num ^= BMLABNCKIAC.GetHashCode();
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
		if (BMLABNCKIAC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BMLABNCKIAC);
		}
	}
}
