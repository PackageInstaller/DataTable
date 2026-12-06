using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BDFHLHEJMNG : FNJFJGIKAEC, IMessage<BDFHLHEJMNG>, IMessage, IEquatable<BDFHLHEJMNG>, IDeepCloneable<BDFHLHEJMNG>
{
	private static readonly MessageParser<BDFHLHEJMNG> MMNJJHHIGGP = new MessageParser<BDFHLHEJMNG>(() => new BDFHLHEJMNG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int JFGCFIKHGCG = 2;

	private string HOCPPMJILGA = "";

	public const int GOAAKKGHJAH = 3;

	private string KEIPEDNIKOO = "";

	[DebuggerNonUserCode]
	public static MessageParser<BDFHLHEJMNG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BarrackEffectReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string OPGMMCKPDLJ
	{
		get
		{
			return HOCPPMJILGA;
		}
		set
		{
			HOCPPMJILGA = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BLLHJOOEFDC
	{
		get
		{
			return KEIPEDNIKOO;
		}
		set
		{
			KEIPEDNIKOO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string FGKOPCBALLI => OPGMMCKPDLJ;

	public string MMOIDFJDFAI => BLLHJOOEFDC;

	[DebuggerNonUserCode]
	public void MergeFrom(BDFHLHEJMNG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OPGMMCKPDLJ.Length != 0)
			{
				OPGMMCKPDLJ = FAGMGGJEEDO.OPGMMCKPDLJ;
			}
			if (FAGMGGJEEDO.BLLHJOOEFDC.Length != 0)
			{
				BLLHJOOEFDC = FAGMGGJEEDO.BLLHJOOEFDC;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDFHLHEJMNG);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num ^= OPGMMCKPDLJ.GetHashCode();
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			num ^= BLLHJOOEFDC.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public BDFHLHEJMNG(BDFHLHEJMNG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		HOCPPMJILGA = FAGMGGJEEDO.HOCPPMJILGA;
		KEIPEDNIKOO = FAGMGGJEEDO.KEIPEDNIKOO;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OPGMMCKPDLJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OPGMMCKPDLJ);
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BLLHJOOEFDC);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(BDFHLHEJMNG FAGMGGJEEDO)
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
		if (OPGMMCKPDLJ != FAGMGGJEEDO.OPGMMCKPDLJ)
		{
			return false;
		}
		if (BLLHJOOEFDC != FAGMGGJEEDO.BLLHJOOEFDC)
		{
			return false;
		}
		return true;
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
				OPGMMCKPDLJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				BLLHJOOEFDC = NJLELAOLJLP.ReadString();
				break;
			}
		}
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
		if (OPGMMCKPDLJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(OPGMMCKPDLJ);
		}
		if (BLLHJOOEFDC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(BLLHJOOEFDC);
		}
	}

	[DebuggerNonUserCode]
	public BDFHLHEJMNG Clone()
	{
		return new BDFHLHEJMNG(this);
	}

	[DebuggerNonUserCode]
	public BDFHLHEJMNG()
	{
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}
}
