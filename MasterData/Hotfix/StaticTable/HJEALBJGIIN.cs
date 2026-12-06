using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HJEALBJGIIN : FNJFJGIKAEC, IMessage<HJEALBJGIIN>, IMessage, IEquatable<HJEALBJGIIN>, IDeepCloneable<HJEALBJGIIN>
{
	private static readonly MessageParser<HJEALBJGIIN> MMNJJHHIGGP = new MessageParser<HJEALBJGIIN>(() => new HJEALBJGIIN());

	public const int HFNEDOLDPOE = 1;

	private uint JCJCNHJNLHA;

	public const int MKNIKICPGDO = 2;

	private JPKBLHJDOAI IMEMCJGFPPE;

	public const int HJIOHLKDKDD = 3;

	private string AMPGOFNKJKN = "";

	[DebuggerNonUserCode]
	public static MessageParser<HJEALBJGIIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SupportChipSkillGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public string FIHIOOIEMPG
	{
		get
		{
			return AMPGOFNKJKN;
		}
		set
		{
			AMPGOFNKJKN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint NLNIODAMACF => BJHCINKIEBB;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	public string NEEMGOMLFFE => FIHIOOIEMPG;

	[DebuggerNonUserCode]
	public HJEALBJGIIN Clone()
	{
		return new HJEALBJGIIN(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHCINKIEBB != 0)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			num ^= FIHIOOIEMPG.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHCINKIEBB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHCINKIEBB);
		}
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(FIHIOOIEMPG);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HJEALBJGIIN);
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
				BJHCINKIEBB = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			case 26u:
				FIHIOOIEMPG = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHCINKIEBB;
	}

	[DebuggerNonUserCode]
	public HJEALBJGIIN(HJEALBJGIIN FAGMGGJEEDO)
		: this()
	{
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
		AMPGOFNKJKN = FAGMGGJEEDO.AMPGOFNKJKN;
	}

	[DebuggerNonUserCode]
	public bool Equals(HJEALBJGIIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		if (FIHIOOIEMPG != FAGMGGJEEDO.FIHIOOIEMPG)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HJEALBJGIIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHCINKIEBB != 0)
		{
			BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
		if (FAGMGGJEEDO.FIHIOOIEMPG.Length != 0)
		{
			FIHIOOIEMPG = FAGMGGJEEDO.FIHIOOIEMPG;
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHCINKIEBB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHCINKIEBB);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
		if (FIHIOOIEMPG.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(FIHIOOIEMPG);
		}
	}

	[DebuggerNonUserCode]
	public HJEALBJGIIN()
	{
	}
}
