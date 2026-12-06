using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JIMABAGCJDM : FNJFJGIKAEC, IMessage<JIMABAGCJDM>, IMessage, IEquatable<JIMABAGCJDM>, IDeepCloneable<JIMABAGCJDM>
{
	private static readonly MessageParser<JIMABAGCJDM> MMNJJHHIGGP = new MessageParser<JIMABAGCJDM>(() => new JIMABAGCJDM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int MKNIKICPGDO = 2;

	private JPKBLHJDOAI IMEMCJGFPPE;

	public const int HBGOFNHFGNK = 3;

	private string IJLNFFBALJC = "";

	[DebuggerNonUserCode]
	public static MessageParser<JIMABAGCJDM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneTalentGroupReflection.Descriptor.MessageTypes.get_Item(0);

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
	public JPKBLHJDOAI MJCCJIAMGLI
	{
		get
		{
			return IMEMCJGFPPE;
		}
		set
		{
			IMEMCJGFPPE = value;
		}
	}

	[DebuggerNonUserCode]
	public string GPCAEFFCAME
	{
		get
		{
			return IJLNFFBALJC;
		}
		set
		{
			IJLNFFBALJC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	public string HJANMMINPGN => GPCAEFFCAME;

	[DebuggerNonUserCode]
	public JIMABAGCJDM()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JIMABAGCJDM);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public bool Equals(JIMABAGCJDM FAGMGGJEEDO)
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
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		if (GPCAEFFCAME != FAGMGGJEEDO.GPCAEFFCAME)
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
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			case 26u:
				GPCAEFFCAME = NJLELAOLJLP.ReadString();
				break;
			}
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
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(GPCAEFFCAME);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		if (GPCAEFFCAME.Length != 0)
		{
			num ^= GPCAEFFCAME.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JIMABAGCJDM Clone()
	{
		return new JIMABAGCJDM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
		if (GPCAEFFCAME.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(GPCAEFFCAME);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JIMABAGCJDM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
		if (FAGMGGJEEDO.GPCAEFFCAME.Length != 0)
		{
			GPCAEFFCAME = FAGMGGJEEDO.GPCAEFFCAME;
		}
	}

	[DebuggerNonUserCode]
	public JIMABAGCJDM(JIMABAGCJDM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
		IJLNFFBALJC = FAGMGGJEEDO.IJLNFFBALJC;
	}
}
