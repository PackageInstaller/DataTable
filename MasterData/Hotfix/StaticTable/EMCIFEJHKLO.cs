using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class EMCIFEJHKLO : FNJFJGIKAEC, IMessage<EMCIFEJHKLO>, IMessage, IEquatable<EMCIFEJHKLO>, IDeepCloneable<EMCIFEJHKLO>
{
	private static readonly MessageParser<EMCIFEJHKLO> MMNJJHHIGGP = new MessageParser<EMCIFEJHKLO>(() => new EMCIFEJHKLO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NBFGKJIKNMN = 2;

	private uint OHLOCBFJNHA;

	[DebuggerNonUserCode]
	public static MessageParser<EMCIFEJHKLO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PlayerCardbgCollectionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint GLGAOEHNDPB
	{
		get
		{
			return OHLOCBFJNHA;
		}
		set
		{
			OHLOCBFJNHA = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOFHBELEBAE => GLGAOEHNDPB;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (GLGAOEHNDPB != 0)
		{
			num ^= GLGAOEHNDPB.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(EMCIFEJHKLO FAGMGGJEEDO)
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
		if (GLGAOEHNDPB != FAGMGGJEEDO.GLGAOEHNDPB)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EMCIFEJHKLO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.GLGAOEHNDPB != 0)
			{
				GLGAOEHNDPB = FAGMGGJEEDO.GLGAOEHNDPB;
			}
		}
	}

	[DebuggerNonUserCode]
	public EMCIFEJHKLO(EMCIFEJHKLO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OHLOCBFJNHA = FAGMGGJEEDO.OHLOCBFJNHA;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public EMCIFEJHKLO Clone()
	{
		return new EMCIFEJHKLO(this);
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
				GLGAOEHNDPB = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public EMCIFEJHKLO()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (GLGAOEHNDPB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(GLGAOEHNDPB);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GLGAOEHNDPB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GLGAOEHNDPB);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EMCIFEJHKLO);
	}
}
