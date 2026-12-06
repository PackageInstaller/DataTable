using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPABIHFABJM : FNJFJGIKAEC, IMessage<CPABIHFABJM>, IMessage, IEquatable<CPABIHFABJM>, IDeepCloneable<CPABIHFABJM>
{
	private static readonly MessageParser<CPABIHFABJM> MMNJJHHIGGP = new MessageParser<CPABIHFABJM>(() => new CPABIHFABJM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MBKDANLEPDK = 2;

	private int GCMIOPOCHGH;

	public const int HEPGFEMBPIL = 3;

	private static readonly FieldCodec<int> DHADJPNIAED = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> MPHPBFPGHAH = new RepeatedField<int>();

	public const int KPKNHBOFNKJ = 4;

	private uint ICBMAKDANBF;

	[DebuggerNonUserCode]
	public static MessageParser<CPABIHFABJM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DropBuffReflection.Descriptor.MessageTypes.get_Item(0);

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
	public int NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> IEHJOEJELFO => MPHPBFPGHAH;

	[DebuggerNonUserCode]
	public uint JJJJFNFNCAI
	{
		get
		{
			return ICBMAKDANBF;
		}
		set
		{
			ICBMAKDANBF = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public int PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> DHJIOFCGOEL => IEHJOEJELFO;

	public uint FJOHFBDLKDH => JJJJFNFNCAI;

	[DebuggerNonUserCode]
	public bool Equals(CPABIHFABJM FAGMGGJEEDO)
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
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!MPHPBFPGHAH.Equals(FAGMGGJEEDO.MPHPBFPGHAH))
		{
			return false;
		}
		if (JJJJFNFNCAI != FAGMGGJEEDO.JJJJFNFNCAI)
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
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadInt32();
				break;
			case 24u:
			case 26u:
				MPHPBFPGHAH.AddEntriesFrom(NJLELAOLJLP, DHADJPNIAED);
				break;
			case 32u:
				JJJJFNFNCAI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public CPABIHFABJM Clone()
	{
		return new CPABIHFABJM(this);
	}

	[DebuggerNonUserCode]
	public CPABIHFABJM(CPABIHFABJM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		MPHPBFPGHAH = FAGMGGJEEDO.MPHPBFPGHAH.Clone();
		ICBMAKDANBF = FAGMGGJEEDO.ICBMAKDANBF;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		num ^= MPHPBFPGHAH.GetHashCode();
		if (JJJJFNFNCAI != 0)
		{
			num ^= JJJJFNFNCAI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPABIHFABJM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
			{
				NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
			}
			MPHPBFPGHAH.Add(FAGMGGJEEDO.MPHPBFPGHAH);
			if (FAGMGGJEEDO.JJJJFNFNCAI != 0)
			{
				JJJJFNFNCAI = FAGMGGJEEDO.JJJJFNFNCAI;
			}
		}
	}

	[DebuggerNonUserCode]
	public CPABIHFABJM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPABIHFABJM);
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
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt32(NLCEOGLCJCH);
		}
		MPHPBFPGHAH.WriteTo(PIDKCNDGKEF, DHADJPNIAED);
		if (JJJJFNFNCAI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JJJJFNFNCAI);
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
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NLCEOGLCJCH);
		}
		num += MPHPBFPGHAH.CalculateSize(DHADJPNIAED);
		if (JJJJFNFNCAI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JJJJFNFNCAI);
		}
		return num;
	}
}
