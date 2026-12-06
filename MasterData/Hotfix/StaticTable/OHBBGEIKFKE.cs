using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class OHBBGEIKFKE : FNJFJGIKAEC, IMessage<OHBBGEIKFKE>, IMessage, IEquatable<OHBBGEIKFKE>, IDeepCloneable<OHBBGEIKFKE>
{
	private static readonly MessageParser<OHBBGEIKFKE> MMNJJHHIGGP = new MessageParser<OHBBGEIKFKE>(() => new OHBBGEIKFKE());

	public const int FDKHLMIMDFN = 1;

	private uint KNMOEHPGIFE;

	public const int OHANCGINIIJ = 2;

	private uint ECEDMPNIKGA;

	public const int MKNIKICPGDO = 3;

	private JPKBLHJDOAI IMEMCJGFPPE;

	[DebuggerNonUserCode]
	public static MessageParser<OHBBGEIKFKE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageTaskGroupReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint NIGNAOPNOIE
	{
		get
		{
			return KNMOEHPGIFE;
		}
		set
		{
			KNMOEHPGIFE = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HMMNLNCAAOB
	{
		get
		{
			return ECEDMPNIKGA;
		}
		set
		{
			ECEDMPNIKGA = value;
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

	public uint KCIPJFKDOHH => NIGNAOPNOIE;

	public uint IOCFGHHEOEM => HMMNLNCAAOB;

	public JPKBLHJDOAI DPFGPFKGCJO => MJCCJIAMGLI;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (NIGNAOPNOIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NIGNAOPNOIE);
		}
		if (HMMNLNCAAOB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HMMNLNCAAOB);
		}
		if (IMEMCJGFPPE != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MJCCJIAMGLI);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (NIGNAOPNOIE != 0)
		{
			num ^= NIGNAOPNOIE.GetHashCode();
		}
		if (HMMNLNCAAOB != 0)
		{
			num ^= HMMNLNCAAOB.GetHashCode();
		}
		if (IMEMCJGFPPE != null)
		{
			num ^= MJCCJIAMGLI.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return NIGNAOPNOIE;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OHBBGEIKFKE);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public OHBBGEIKFKE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OHBBGEIKFKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NIGNAOPNOIE != FAGMGGJEEDO.NIGNAOPNOIE)
		{
			return false;
		}
		if (HMMNLNCAAOB != FAGMGGJEEDO.HMMNLNCAAOB)
		{
			return false;
		}
		if (!object.Equals(MJCCJIAMGLI, FAGMGGJEEDO.MJCCJIAMGLI))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (NIGNAOPNOIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(NIGNAOPNOIE);
		}
		if (HMMNLNCAAOB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HMMNLNCAAOB);
		}
		if (IMEMCJGFPPE != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MJCCJIAMGLI);
		}
	}

	[DebuggerNonUserCode]
	public OHBBGEIKFKE Clone()
	{
		return new OHBBGEIKFKE(this);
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
				NIGNAOPNOIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HMMNLNCAAOB = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (IMEMCJGFPPE == null)
				{
					IMEMCJGFPPE = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IMEMCJGFPPE);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public OHBBGEIKFKE(OHBBGEIKFKE FAGMGGJEEDO)
		: this()
	{
		KNMOEHPGIFE = FAGMGGJEEDO.KNMOEHPGIFE;
		ECEDMPNIKGA = FAGMGGJEEDO.ECEDMPNIKGA;
		MJCCJIAMGLI = ((FAGMGGJEEDO.IMEMCJGFPPE != null) ? FAGMGGJEEDO.MJCCJIAMGLI.Clone() : null);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OHBBGEIKFKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NIGNAOPNOIE != 0)
		{
			NIGNAOPNOIE = FAGMGGJEEDO.NIGNAOPNOIE;
		}
		if (FAGMGGJEEDO.HMMNLNCAAOB != 0)
		{
			HMMNLNCAAOB = FAGMGGJEEDO.HMMNLNCAAOB;
		}
		if (FAGMGGJEEDO.IMEMCJGFPPE != null)
		{
			if (IMEMCJGFPPE == null)
			{
				IMEMCJGFPPE = new JPKBLHJDOAI();
			}
			MJCCJIAMGLI.MergeFrom(FAGMGGJEEDO.MJCCJIAMGLI);
		}
	}
}
