using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class KFFHFBDADEM : FNJFJGIKAEC, IMessage<KFFHFBDADEM>, IMessage, IEquatable<KFFHFBDADEM>, IDeepCloneable<KFFHFBDADEM>
{
	private static readonly MessageParser<KFFHFBDADEM> MMNJJHHIGGP = new MessageParser<KFFHFBDADEM>(() => new KFFHFBDADEM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CBJPOENHIHP = 2;

	private uint MJBCDIEELCI;

	public const int HFNEDOLDPOE = 3;

	private uint JCJCNHJNLHA;

	public const int PHAOAMBFJGF = 4;

	private string IKOLJKDFDJN = "";

	public const int HGDPAEDOMCG = 5;

	private double NPLJLMHKGDE;

	[DebuggerNonUserCode]
	public static MessageParser<KFFHFBDADEM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChessPlayerBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint BACOFLHIHAM
	{
		get
		{
			return MJBCDIEELCI;
		}
		set
		{
			MJBCDIEELCI = value;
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
	public string DEPBMCKGAFK
	{
		get
		{
			return IKOLJKDFDJN;
		}
		set
		{
			IKOLJKDFDJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public double OIHOGHDOJED
	{
		get
		{
			return NPLJLMHKGDE;
		}
		set
		{
			NPLJLMHKGDE = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint LLKLNEIEIJE => BACOFLHIHAM;

	public uint NLNIODAMACF => BJHCINKIEBB;

	public string DKMFGACBMON => DEPBMCKGAFK;

	public double HKBKMKOIBMD => OIHOGHDOJED;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (BACOFLHIHAM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BACOFLHIHAM);
		}
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (DEPBMCKGAFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DEPBMCKGAFK);
		}
		if (OIHOGHDOJED != 0.0)
		{
			num += 9;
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
				BACOFLHIHAM = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				DEPBMCKGAFK = NJLELAOLJLP.ReadString();
				break;
			case 41u:
				OIHOGHDOJED = NJLELAOLJLP.ReadDouble();
				break;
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
		if (BACOFLHIHAM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BACOFLHIHAM);
		}
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (DEPBMCKGAFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(DEPBMCKGAFK);
		}
		if (OIHOGHDOJED != 0.0)
		{
			PIDKCNDGKEF.WriteRawTag(41);
			PIDKCNDGKEF.WriteDouble(OIHOGHDOJED);
		}
	}

	[DebuggerNonUserCode]
	public KFFHFBDADEM()
	{
	}

	[DebuggerNonUserCode]
	public KFFHFBDADEM(KFFHFBDADEM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJBCDIEELCI = FAGMGGJEEDO.MJBCDIEELCI;
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		IKOLJKDFDJN = FAGMGGJEEDO.IKOLJKDFDJN;
		NPLJLMHKGDE = FAGMGGJEEDO.NPLJLMHKGDE;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFFHFBDADEM);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(KFFHFBDADEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.BACOFLHIHAM != 0)
			{
				BACOFLHIHAM = FAGMGGJEEDO.BACOFLHIHAM;
			}
			if (FAGMGGJEEDO.BJHCINKIEBB != 0)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			if (FAGMGGJEEDO.DEPBMCKGAFK.Length != 0)
			{
				DEPBMCKGAFK = FAGMGGJEEDO.DEPBMCKGAFK;
			}
			if (FAGMGGJEEDO.OIHOGHDOJED != 0.0)
			{
				OIHOGHDOJED = FAGMGGJEEDO.OIHOGHDOJED;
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
		if (BACOFLHIHAM != 0)
		{
			num ^= BACOFLHIHAM.GetHashCode();
		}
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (DEPBMCKGAFK.Length != 0)
		{
			num ^= DEPBMCKGAFK.GetHashCode();
		}
		if (OIHOGHDOJED != 0.0)
		{
			num ^= OIHOGHDOJED.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public KFFHFBDADEM Clone()
	{
		return new KFFHFBDADEM(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(KFFHFBDADEM FAGMGGJEEDO)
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
		if (BACOFLHIHAM != FAGMGGJEEDO.BACOFLHIHAM)
		{
			return false;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (DEPBMCKGAFK != FAGMGGJEEDO.DEPBMCKGAFK)
		{
			return false;
		}
		if (OIHOGHDOJED != FAGMGGJEEDO.OIHOGHDOJED)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
