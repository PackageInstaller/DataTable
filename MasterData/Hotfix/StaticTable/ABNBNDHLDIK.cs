using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ABNBNDHLDIK : FNJFJGIKAEC, IMessage<ABNBNDHLDIK>, IMessage, IEquatable<ABNBNDHLDIK>, IDeepCloneable<ABNBNDHLDIK>
{
	private static readonly MessageParser<ABNBNDHLDIK> MMNJJHHIGGP = new MessageParser<ABNBNDHLDIK>(() => new ABNBNDHLDIK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OFNKAMFPONJ = 2;

	private string MJCGALBKIIO = "";

	[DebuggerNonUserCode]
	public static MessageParser<ABNBNDHLDIK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UiPathReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string LNICIIFNKFK
	{
		get
		{
			return MJCGALBKIIO;
		}
		set
		{
			MJCGALBKIIO = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PCPPGKAKJPG => LNICIIFNKFK;

	[DebuggerNonUserCode]
	public ABNBNDHLDIK Clone()
	{
		return new ABNBNDHLDIK(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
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
		if (LNICIIFNKFK.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(LNICIIFNKFK);
		}
	}

	[DebuggerNonUserCode]
	public ABNBNDHLDIK(ABNBNDHLDIK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MJCGALBKIIO = FAGMGGJEEDO.MJCGALBKIIO;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (LNICIIFNKFK.Length != 0)
		{
			num ^= LNICIIFNKFK.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ABNBNDHLDIK()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ABNBNDHLDIK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.LNICIIFNKFK.Length != 0)
			{
				LNICIIFNKFK = FAGMGGJEEDO.LNICIIFNKFK;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ABNBNDHLDIK FAGMGGJEEDO)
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
		if (LNICIIFNKFK != FAGMGGJEEDO.LNICIIFNKFK)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ABNBNDHLDIK);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (LNICIIFNKFK.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LNICIIFNKFK);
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
				LNICIIFNKFK = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
