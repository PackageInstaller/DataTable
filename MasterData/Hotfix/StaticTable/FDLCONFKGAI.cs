using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class FDLCONFKGAI : FNJFJGIKAEC, IMessage<FDLCONFKGAI>, IMessage, IEquatable<FDLCONFKGAI>, IDeepCloneable<FDLCONFKGAI>
{
	private static readonly MessageParser<FDLCONFKGAI> MMNJJHHIGGP = new MessageParser<FDLCONFKGAI>(() => new FDLCONFKGAI());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NJDHGBOIJAO = 2;

	private JPKBLHJDOAI ABBMPKCHOPF;

	public const int FJDKEPCKHLH = 3;

	private JPKBLHJDOAI IAICPOBJEEO;

	[DebuggerNonUserCode]
	public static MessageParser<FDLCONFKGAI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InformationDetailTextReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MOIJMGEGPOB
	{
		get
		{
			return ABBMPKCHOPF;
		}
		set
		{
			ABBMPKCHOPF = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KFAFMPJFHJN
	{
		get
		{
			return IAICPOBJEEO;
		}
		set
		{
			IAICPOBJEEO = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI DDKBBJHLEMK => MOIJMGEGPOB;

	public JPKBLHJDOAI JDNNCFFEILB => KFAFMPJFHJN;

	[DebuggerNonUserCode]
	public FDLCONFKGAI Clone()
	{
		return new FDLCONFKGAI(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ABBMPKCHOPF != null)
		{
			num ^= MOIJMGEGPOB.GetHashCode();
		}
		if (IAICPOBJEEO != null)
		{
			num ^= KFAFMPJFHJN.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public FDLCONFKGAI()
	{
	}

	[DebuggerNonUserCode]
	public FDLCONFKGAI(FDLCONFKGAI FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MOIJMGEGPOB = ((FAGMGGJEEDO.ABBMPKCHOPF != null) ? FAGMGGJEEDO.MOIJMGEGPOB.Clone() : null);
		KFAFMPJFHJN = ((FAGMGGJEEDO.IAICPOBJEEO != null) ? FAGMGGJEEDO.KFAFMPJFHJN.Clone() : null);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ABBMPKCHOPF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOIJMGEGPOB);
		}
		if (IAICPOBJEEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KFAFMPJFHJN);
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
			case 18u:
				if (ABBMPKCHOPF == null)
				{
					ABBMPKCHOPF = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(ABBMPKCHOPF);
				break;
			case 26u:
				if (IAICPOBJEEO == null)
				{
					IAICPOBJEEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IAICPOBJEEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FDLCONFKGAI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ABBMPKCHOPF != null)
		{
			if (ABBMPKCHOPF == null)
			{
				ABBMPKCHOPF = new JPKBLHJDOAI();
			}
			MOIJMGEGPOB.MergeFrom(FAGMGGJEEDO.MOIJMGEGPOB);
		}
		if (FAGMGGJEEDO.IAICPOBJEEO != null)
		{
			if (IAICPOBJEEO == null)
			{
				IAICPOBJEEO = new JPKBLHJDOAI();
			}
			KFAFMPJFHJN.MergeFrom(FAGMGGJEEDO.KFAFMPJFHJN);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FDLCONFKGAI FAGMGGJEEDO)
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
		if (!object.Equals(MOIJMGEGPOB, FAGMGGJEEDO.MOIJMGEGPOB))
		{
			return false;
		}
		if (!object.Equals(KFAFMPJFHJN, FAGMGGJEEDO.KFAFMPJFHJN))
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ABBMPKCHOPF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MOIJMGEGPOB);
		}
		if (IAICPOBJEEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(KFAFMPJFHJN);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDLCONFKGAI);
	}
}
