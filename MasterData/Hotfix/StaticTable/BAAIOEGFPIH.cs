using System;
using System.Collections.Generic;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class BAAIOEGFPIH : FNJFJGIKAEC, IMessage<BAAIOEGFPIH>, IMessage, IEquatable<BAAIOEGFPIH>, IDeepCloneable<BAAIOEGFPIH>, OCKHJIPBLAO
{
	private static readonly MessageParser<BAAIOEGFPIH> MMNJJHHIGGP = new MessageParser<BAAIOEGFPIH>(() => new BAAIOEGFPIH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MNLHNPGJNLI = 2;

	private string OMBCMBOHNLL = "";

	public const int JNCELKOKPKN = 3;

	private string DMDJCHONBHJ = "";

	public Dictionary<int, List<int>> GNCCKJFNHBO;

	[DebuggerNonUserCode]
	public static MessageParser<BAAIOEGFPIH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EffectConditionGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string NGDEMDMCCEF
	{
		get
		{
			return OMBCMBOHNLL;
		}
		set
		{
			OMBCMBOHNLL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OBDKDKENEGP
	{
		get
		{
			return DMDJCHONBHJ;
		}
		set
		{
			DMDJCHONBHJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string EAFKAPIFECN => NGDEMDMCCEF;

	public string PJEOALPFDFO => OBDKDKENEGP;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public void Init()
	{
		GNCCKJFNHBO = new Dictionary<int, List<int>>();
		string[] array = EAFKAPIFECN.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		for (int i = 0; i < array.Length; i++)
		{
			if (!string.IsNullOrEmpty(array[i]))
			{
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				List<int> value = CICBDNJLIBA.CMBLJLNPHMB(array2[1]);
				int result = 0;
				if (!int.TryParse(array2[0], out result))
				{
					NKPCJIMOOLG.HCACLDKOOCC($"EffectConditionGroupData:{BJHIGAPDGBP},解析无效");
				}
				GNCCKJFNHBO.Add(result, value);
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
		if (NGDEMDMCCEF.Length != 0)
		{
			num ^= NGDEMDMCCEF.GetHashCode();
		}
		if (OBDKDKENEGP.Length != 0)
		{
			num ^= OBDKDKENEGP.GetHashCode();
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
		if (NGDEMDMCCEF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(NGDEMDMCCEF);
		}
		if (OBDKDKENEGP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(OBDKDKENEGP);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BAAIOEGFPIH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NGDEMDMCCEF.Length != 0)
			{
				NGDEMDMCCEF = FAGMGGJEEDO.NGDEMDMCCEF;
			}
			if (FAGMGGJEEDO.OBDKDKENEGP.Length != 0)
			{
				OBDKDKENEGP = FAGMGGJEEDO.OBDKDKENEGP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BAAIOEGFPIH);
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
				NGDEMDMCCEF = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				OBDKDKENEGP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public BAAIOEGFPIH(BAAIOEGFPIH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		OMBCMBOHNLL = FAGMGGJEEDO.OMBCMBOHNLL;
		DMDJCHONBHJ = FAGMGGJEEDO.DMDJCHONBHJ;
	}

	[DebuggerNonUserCode]
	public BAAIOEGFPIH Clone()
	{
		return new BAAIOEGFPIH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(BAAIOEGFPIH FAGMGGJEEDO)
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
		if (NGDEMDMCCEF != FAGMGGJEEDO.NGDEMDMCCEF)
		{
			return false;
		}
		if (OBDKDKENEGP != FAGMGGJEEDO.OBDKDKENEGP)
		{
			return false;
		}
		return true;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public BAAIOEGFPIH()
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
		if (NGDEMDMCCEF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGDEMDMCCEF);
		}
		if (OBDKDKENEGP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OBDKDKENEGP);
		}
		return num;
	}
}
