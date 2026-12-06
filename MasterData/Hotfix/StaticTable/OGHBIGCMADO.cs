using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OGHBIGCMADO : FNJFJGIKAEC, IMessage<OGHBIGCMADO>, IMessage, IEquatable<OGHBIGCMADO>, IDeepCloneable<OGHBIGCMADO>
{
	private static readonly MessageParser<OGHBIGCMADO> MMNJJHHIGGP = new MessageParser<OGHBIGCMADO>(() => new OGHBIGCMADO());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JCPFIHABGJF = 2;

	private uint EBCFFIJJPBG;

	[DebuggerNonUserCode]
	public static MessageParser<OGHBIGCMADO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildBattlePointReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint FMGBEOFMIDM
	{
		get
		{
			return EBCFFIJJPBG;
		}
		set
		{
			EBCFFIJJPBG = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint PLBJLNMMDCI => FMGBEOFMIDM;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (FMGBEOFMIDM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FMGBEOFMIDM);
		}
	}

	[DebuggerNonUserCode]
	public OGHBIGCMADO(OGHBIGCMADO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EBCFFIJJPBG = FAGMGGJEEDO.EBCFFIJJPBG;
	}

	[DebuggerNonUserCode]
	public OGHBIGCMADO()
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
		if (FMGBEOFMIDM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FMGBEOFMIDM);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (FMGBEOFMIDM != 0)
		{
			num ^= FMGBEOFMIDM.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OGHBIGCMADO Clone()
	{
		return new OGHBIGCMADO(this);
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
				FMGBEOFMIDM = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(OGHBIGCMADO FAGMGGJEEDO)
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
		if (FMGBEOFMIDM != FAGMGGJEEDO.FMGBEOFMIDM)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OGHBIGCMADO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OGHBIGCMADO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.FMGBEOFMIDM != 0)
			{
				FMGBEOFMIDM = FAGMGGJEEDO.FMGBEOFMIDM;
			}
		}
	}
}
