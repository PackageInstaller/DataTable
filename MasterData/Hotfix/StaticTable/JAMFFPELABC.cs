using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JAMFFPELABC : FNJFJGIKAEC, IMessage<JAMFFPELABC>, IMessage, IEquatable<JAMFFPELABC>, IDeepCloneable<JAMFFPELABC>
{
	private static readonly MessageParser<JAMFFPELABC> MMNJJHHIGGP = new MessageParser<JAMFFPELABC>(() => new JAMFFPELABC());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LPDMKABEHLJ = 2;

	private uint PPEKMLDDNND;

	public const int KIKFNFNMGKB = 3;

	private string JMFOEKLGFCI = "";

	public const int CNJNAEMMBGO = 4;

	private uint FGMPGCMFEFJ;

	[DebuggerNonUserCode]
	public static MessageParser<JAMFFPELABC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyWelcomeReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[DebuggerNonUserCode]
	public string DFIBHFFIEDF
	{
		get
		{
			return JMFOEKLGFCI;
		}
		set
		{
			JMFOEKLGFCI = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public uint IGNCKCPHIOE
	{
		get
		{
			return FGMPGCMFEFJ;
		}
		set
		{
			FGMPGCMFEFJ = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public string HKPFCJPBJHF => DFIBHFFIEDF;

	public uint DKJKCIFAEDD => IGNCKCPHIOE;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num ^= DFIBHFFIEDF.GetHashCode();
		}
		if (IGNCKCPHIOE != 0)
		{
			num ^= IGNCKCPHIOE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JAMFFPELABC(JAMFFPELABC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		JMFOEKLGFCI = FAGMGGJEEDO.JMFOEKLGFCI;
		FGMPGCMFEFJ = FAGMGGJEEDO.FGMPGCMFEFJ;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JAMFFPELABC);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DFIBHFFIEDF);
		}
		if (IGNCKCPHIOE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(IGNCKCPHIOE);
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public JAMFFPELABC Clone()
	{
		return new JAMFFPELABC(this);
	}

	[DebuggerNonUserCode]
	public JAMFFPELABC()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JAMFFPELABC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.DFIBHFFIEDF.Length != 0)
			{
				DFIBHFFIEDF = FAGMGGJEEDO.DFIBHFFIEDF;
			}
			if (FAGMGGJEEDO.IGNCKCPHIOE != 0)
			{
				IGNCKCPHIOE = FAGMGGJEEDO.IGNCKCPHIOE;
			}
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
			case 16u:
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DFIBHFFIEDF = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				IGNCKCPHIOE = NJLELAOLJLP.ReadUInt32();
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
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (DFIBHFFIEDF.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DFIBHFFIEDF);
		}
		if (IGNCKCPHIOE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IGNCKCPHIOE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(JAMFFPELABC FAGMGGJEEDO)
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
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (DFIBHFFIEDF != FAGMGGJEEDO.DFIBHFFIEDF)
		{
			return false;
		}
		if (IGNCKCPHIOE != FAGMGGJEEDO.IGNCKCPHIOE)
		{
			return false;
		}
		return true;
	}
}
