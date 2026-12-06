using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class PPALMLLPKPM : FNJFJGIKAEC, IMessage<PPALMLLPKPM>, IMessage, IEquatable<PPALMLLPKPM>, IDeepCloneable<PPALMLLPKPM>
{
	private static readonly MessageParser<PPALMLLPKPM> MMNJJHHIGGP = new MessageParser<PPALMLLPKPM>(() => new PPALMLLPKPM());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int LCCGDIABJLK = 2;

	private string ECADOAKDLEJ = "";

	public const int JJPCGMOCPEN = 3;

	private string HHBILMIFPBH = "";

	[DebuggerNonUserCode]
	public static MessageParser<PPALMLLPKPM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapRoomV2Reflection.Descriptor.MessageTypes.get_Item(0);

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
	public string HJOOGFPJGEP
	{
		get
		{
			return ECADOAKDLEJ;
		}
		set
		{
			ECADOAKDLEJ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string PPGDKONNEKJ
	{
		get
		{
			return HHBILMIFPBH;
		}
		set
		{
			HHBILMIFPBH = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KILFPECINGN => HJOOGFPJGEP;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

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
				HJOOGFPJGEP = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (HJOOGFPJGEP.Length != 0)
		{
			num ^= HJOOGFPJGEP.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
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
		if (HJOOGFPJGEP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(HJOOGFPJGEP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
	}

	[DebuggerNonUserCode]
	public PPALMLLPKPM(PPALMLLPKPM FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		ECADOAKDLEJ = FAGMGGJEEDO.ECADOAKDLEJ;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PPALMLLPKPM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.HJOOGFPJGEP.Length != 0)
			{
				HJOOGFPJGEP = FAGMGGJEEDO.HJOOGFPJGEP;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPALMLLPKPM);
	}

	[DebuggerNonUserCode]
	public PPALMLLPKPM()
	{
	}

	[DebuggerNonUserCode]
	public PPALMLLPKPM Clone()
	{
		return new PPALMLLPKPM(this);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (HJOOGFPJGEP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(HJOOGFPJGEP);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(PPALMLLPKPM FAGMGGJEEDO)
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
		if (HJOOGFPJGEP != FAGMGGJEEDO.HJOOGFPJGEP)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		return true;
	}
}
