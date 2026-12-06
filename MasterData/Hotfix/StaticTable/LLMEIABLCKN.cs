using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class LLMEIABLCKN : FNJFJGIKAEC, IMessage<LLMEIABLCKN>, IMessage, IEquatable<LLMEIABLCKN>, IDeepCloneable<LLMEIABLCKN>
{
	private static readonly MessageParser<LLMEIABLCKN> MMNJJHHIGGP = new MessageParser<LLMEIABLCKN>(() => new LLMEIABLCKN());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ABOJGDNINEC = 2;

	private uint KPBFEIPBHNH;

	public const int ONPBAOGLFOI = 3;

	private uint HMDPMBKMOPF;

	[DebuggerNonUserCode]
	public static MessageParser<LLMEIABLCKN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEndlessMissionReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint PEGLOIMPMMI
	{
		get
		{
			return KPBFEIPBHNH;
		}
		set
		{
			KPBFEIPBHNH = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BGDDCEAIJEA
	{
		get
		{
			return HMDPMBKMOPF;
		}
		set
		{
			HMDPMBKMOPF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PLCBKOLGFOP => PEGLOIMPMMI;

	public uint EMJHDCKDBJI => BGDDCEAIJEA;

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
				PEGLOIMPMMI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BGDDCEAIJEA = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (PEGLOIMPMMI != 0)
		{
			num ^= PEGLOIMPMMI.GetHashCode();
		}
		if (BGDDCEAIJEA != 0)
		{
			num ^= BGDDCEAIJEA.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LLMEIABLCKN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.PEGLOIMPMMI != 0)
			{
				PEGLOIMPMMI = FAGMGGJEEDO.PEGLOIMPMMI;
			}
			if (FAGMGGJEEDO.BGDDCEAIJEA != 0)
			{
				BGDDCEAIJEA = FAGMGGJEEDO.BGDDCEAIJEA;
			}
		}
	}

	[DebuggerNonUserCode]
	public LLMEIABLCKN()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (PEGLOIMPMMI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PEGLOIMPMMI);
		}
		if (BGDDCEAIJEA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BGDDCEAIJEA);
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public LLMEIABLCKN(LLMEIABLCKN FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KPBFEIPBHNH = FAGMGGJEEDO.KPBFEIPBHNH;
		HMDPMBKMOPF = FAGMGGJEEDO.HMDPMBKMOPF;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (PEGLOIMPMMI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PEGLOIMPMMI);
		}
		if (BGDDCEAIJEA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BGDDCEAIJEA);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LLMEIABLCKN FAGMGGJEEDO)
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
		if (PEGLOIMPMMI != FAGMGGJEEDO.PEGLOIMPMMI)
		{
			return false;
		}
		if (BGDDCEAIJEA != FAGMGGJEEDO.BGDDCEAIJEA)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public LLMEIABLCKN Clone()
	{
		return new LLMEIABLCKN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LLMEIABLCKN);
	}
}
