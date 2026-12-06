using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ANBOEHADODB : FNJFJGIKAEC, IMessage<ANBOEHADODB>, IMessage, IEquatable<ANBOEHADODB>, IDeepCloneable<ANBOEHADODB>
{
	private static readonly MessageParser<ANBOEHADODB> MMNJJHHIGGP = new MessageParser<ANBOEHADODB>(() => new ANBOEHADODB());

	public const int MDEBBNPGAJJ = 1;

	private uint KLOAJHMENFF;

	public const int MBKDANLEPDK = 2;

	private uint GCMIOPOCHGH;

	public const int DLIDOPPJGDH = 3;

	private string HCBJODBMHIK = "";

	public const int OOKFLDGBEJH = 4;

	private string BPBEJINANDP = "";

	public const int NJJKKGFHHHB = 5;

	private JPKBLHJDOAI IGLOPHALBEO;

	[DebuggerNonUserCode]
	public static MessageParser<ANBOEHADODB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventUnlockReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint MIGCHIKPBIL
	{
		get
		{
			return KLOAJHMENFF;
		}
		set
		{
			KLOAJHMENFF = value;
		}
	}

	[DebuggerNonUserCode]
	public uint NLCEOGLCJCH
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
	public string DDFILLABJKL
	{
		get
		{
			return HCBJODBMHIK;
		}
		set
		{
			HCBJODBMHIK = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string MOMDNMIEKKE
	{
		get
		{
			return BPBEJINANDP;
		}
		set
		{
			BPBEJINANDP = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI CBJDALBBPGD
	{
		get
		{
			return IGLOPHALBEO;
		}
		set
		{
			IGLOPHALBEO = value;
		}
	}

	public uint IDFIBFNELBG => MIGCHIKPBIL;

	public uint PAPJDGEPNMB => NLCEOGLCJCH;

	public string BLBAOLKJKLI => DDFILLABJKL;

	public string MLFAICGELIL => MOMDNMIEKKE;

	public JPKBLHJDOAI GIJJAKIBKHF => CBJDALBBPGD;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (MIGCHIKPBIL != 0)
		{
			num ^= MIGCHIKPBIL.GetHashCode();
		}
		if (NLCEOGLCJCH != 0)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (DDFILLABJKL.Length != 0)
		{
			num ^= DDFILLABJKL.GetHashCode();
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num ^= MOMDNMIEKKE.GetHashCode();
		}
		if (IGLOPHALBEO != null)
		{
			num ^= CBJDALBBPGD.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public ANBOEHADODB Clone()
	{
		return new ANBOEHADODB(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANBOEHADODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.MIGCHIKPBIL != 0)
		{
			MIGCHIKPBIL = FAGMGGJEEDO.MIGCHIKPBIL;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != 0)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.DDFILLABJKL.Length != 0)
		{
			DDFILLABJKL = FAGMGGJEEDO.DDFILLABJKL;
		}
		if (FAGMGGJEEDO.MOMDNMIEKKE.Length != 0)
		{
			MOMDNMIEKKE = FAGMGGJEEDO.MOMDNMIEKKE;
		}
		if (FAGMGGJEEDO.IGLOPHALBEO != null)
		{
			if (IGLOPHALBEO == null)
			{
				IGLOPHALBEO = new JPKBLHJDOAI();
			}
			CBJDALBBPGD.MergeFrom(FAGMGGJEEDO.CBJDALBBPGD);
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
				MIGCHIKPBIL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NLCEOGLCJCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				DDFILLABJKL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				MOMDNMIEKKE = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				if (IGLOPHALBEO == null)
				{
					IGLOPHALBEO = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(IGLOPHALBEO);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ANBOEHADODB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MIGCHIKPBIL != FAGMGGJEEDO.MIGCHIKPBIL)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (DDFILLABJKL != FAGMGGJEEDO.DDFILLABJKL)
		{
			return false;
		}
		if (MOMDNMIEKKE != FAGMGGJEEDO.MOMDNMIEKKE)
		{
			return false;
		}
		if (!object.Equals(CBJDALBBPGD, FAGMGGJEEDO.CBJDALBBPGD))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public ANBOEHADODB(ANBOEHADODB FAGMGGJEEDO)
		: this()
	{
		KLOAJHMENFF = FAGMGGJEEDO.KLOAJHMENFF;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		HCBJODBMHIK = FAGMGGJEEDO.HCBJODBMHIK;
		BPBEJINANDP = FAGMGGJEEDO.BPBEJINANDP;
		CBJDALBBPGD = ((FAGMGGJEEDO.IGLOPHALBEO != null) ? FAGMGGJEEDO.CBJDALBBPGD.Clone() : null);
	}

	public override long GetID()
	{
		return MIGCHIKPBIL;
	}

	[DebuggerNonUserCode]
	public ANBOEHADODB()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (MIGCHIKPBIL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MIGCHIKPBIL);
		}
		if (NLCEOGLCJCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NLCEOGLCJCH);
		}
		if (DDFILLABJKL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(DDFILLABJKL);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(MOMDNMIEKKE);
		}
		if (IGLOPHALBEO != null)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(CBJDALBBPGD);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANBOEHADODB);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (MIGCHIKPBIL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MIGCHIKPBIL);
		}
		if (NLCEOGLCJCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NLCEOGLCJCH);
		}
		if (DDFILLABJKL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DDFILLABJKL);
		}
		if (MOMDNMIEKKE.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOMDNMIEKKE);
		}
		if (IGLOPHALBEO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CBJDALBBPGD);
		}
		return num;
	}
}
