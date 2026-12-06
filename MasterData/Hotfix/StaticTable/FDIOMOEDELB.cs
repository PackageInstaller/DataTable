using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FDIOMOEDELB : FNJFJGIKAEC, IMessage<FDIOMOEDELB>, IMessage, IEquatable<FDIOMOEDELB>, IDeepCloneable<FDIOMOEDELB>
{
	private static readonly MessageParser<FDIOMOEDELB> MMNJJHHIGGP = new MessageParser<FDIOMOEDELB>(() => new FDIOMOEDELB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int HFNEDOLDPOE = 2;

	private uint JCJCNHJNLHA;

	public const int MDCFIHIILLO = 3;

	private string LJKNFLPAMMN = "";

	public const int LPCKKEKKAGK = 4;

	private uint MEKEJGJDFKF;

	[DebuggerNonUserCode]
	public static MessageParser<FDIOMOEDELB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DeeplinkReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	public string CGLOBFDDGLJ
	{
		get
		{
			return LJKNFLPAMMN;
		}
		set
		{
			LJKNFLPAMMN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint KKGLEBGLMLO
	{
		get
		{
			return MEKEJGJDFKF;
		}
		set
		{
			MEKEJGJDFKF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string HDJGHIGNODI => CGLOBFDDGLJ;

	public uint HJKPCMBFLKK => KKGLEBGLMLO;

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
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CGLOBFDDGLJ);
		}
		if (KKGLEBGLMLO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KKGLEBGLMLO);
		}
		return num;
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
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(CGLOBFDDGLJ);
		}
		if (KKGLEBGLMLO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(KKGLEBGLMLO);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDIOMOEDELB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.CGLOBFDDGLJ.Length != 0)
			{
				CGLOBFDDGLJ = FAGMGGJEEDO.CGLOBFDDGLJ;
			}
			if (FAGMGGJEEDO.KKGLEBGLMLO != 0)
			{
				KKGLEBGLMLO = FAGMGGJEEDO.KKGLEBGLMLO;
			}
		}
	}

	[DebuggerNonUserCode]
	public FDIOMOEDELB(FDIOMOEDELB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		LJKNFLPAMMN = FAGMGGJEEDO.LJKNFLPAMMN;
		MEKEJGJDFKF = FAGMGGJEEDO.MEKEJGJDFKF;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDIOMOEDELB);
	}

	[DebuggerNonUserCode]
	public FDIOMOEDELB Clone()
	{
		return new FDIOMOEDELB(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (CGLOBFDDGLJ.Length != 0)
		{
			num ^= CGLOBFDDGLJ.GetHashCode();
		}
		if (KKGLEBGLMLO != 0)
		{
			num ^= KKGLEBGLMLO.GetHashCode();
		}
		return num;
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				CGLOBFDDGLJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				KKGLEBGLMLO = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public FDIOMOEDELB()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FDIOMOEDELB FAGMGGJEEDO)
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
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (CGLOBFDDGLJ != FAGMGGJEEDO.CGLOBFDDGLJ)
		{
			return false;
		}
		if (KKGLEBGLMLO != FAGMGGJEEDO.KKGLEBGLMLO)
		{
			return false;
		}
		return true;
	}
}
