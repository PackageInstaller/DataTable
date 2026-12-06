using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class IAOHMINEFJH : FNJFJGIKAEC, IMessage<IAOHMINEFJH>, IMessage, IEquatable<IAOHMINEFJH>, IDeepCloneable<IAOHMINEFJH>
{
	private static readonly MessageParser<IAOHMINEFJH> MMNJJHHIGGP = new MessageParser<IAOHMINEFJH>(() => new IAOHMINEFJH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int IOPLLHJACFK = 2;

	private string GLLKABCHMPB = "";

	public const int PIANBIIPGCL = 3;

	private string AIACEAGILDG = "";

	public const int GCPOLNNEIEA = 4;

	private string BDJGFPEPHGM = "";

	public const int HLGAIPEBPIM = 5;

	private string OLJLIKIMJNC = "";

	[DebuggerNonUserCode]
	public static MessageParser<IAOHMINEFJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Avg3DVoiceTidReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ILOAPLDIDNI
	{
		get
		{
			return GLLKABCHMPB;
		}
		set
		{
			GLLKABCHMPB = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string KFPILMLNGCL
	{
		get
		{
			return AIACEAGILDG;
		}
		set
		{
			AIACEAGILDG = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OJPIKFJHAPN
	{
		get
		{
			return BDJGFPEPHGM;
		}
		set
		{
			BDJGFPEPHGM = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string OADPAGFMHNP
	{
		get
		{
			return OLJLIKIMJNC;
		}
		set
		{
			OLJLIKIMJNC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string KCEFBLBEAKO => ILOAPLDIDNI;

	public string BNPACCIMEKP => KFPILMLNGCL;

	public string FLCCHJJEPPI => OJPIKFJHAPN;

	public string LDFCHJBLILA => OADPAGFMHNP;

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (ILOAPLDIDNI.Length != 0)
		{
			num ^= ILOAPLDIDNI.GetHashCode();
		}
		if (KFPILMLNGCL.Length != 0)
		{
			num ^= KFPILMLNGCL.GetHashCode();
		}
		if (OJPIKFJHAPN.Length != 0)
		{
			num ^= OJPIKFJHAPN.GetHashCode();
		}
		if (OADPAGFMHNP.Length != 0)
		{
			num ^= OADPAGFMHNP.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public IAOHMINEFJH()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IAOHMINEFJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.ILOAPLDIDNI.Length != 0)
			{
				ILOAPLDIDNI = FAGMGGJEEDO.ILOAPLDIDNI;
			}
			if (FAGMGGJEEDO.KFPILMLNGCL.Length != 0)
			{
				KFPILMLNGCL = FAGMGGJEEDO.KFPILMLNGCL;
			}
			if (FAGMGGJEEDO.OJPIKFJHAPN.Length != 0)
			{
				OJPIKFJHAPN = FAGMGGJEEDO.OJPIKFJHAPN;
			}
			if (FAGMGGJEEDO.OADPAGFMHNP.Length != 0)
			{
				OADPAGFMHNP = FAGMGGJEEDO.OADPAGFMHNP;
			}
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IAOHMINEFJH(IAOHMINEFJH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLLKABCHMPB = FAGMGGJEEDO.GLLKABCHMPB;
		AIACEAGILDG = FAGMGGJEEDO.AIACEAGILDG;
		BDJGFPEPHGM = FAGMGGJEEDO.BDJGFPEPHGM;
		OLJLIKIMJNC = FAGMGGJEEDO.OLJLIKIMJNC;
	}

	[DebuggerNonUserCode]
	public IAOHMINEFJH Clone()
	{
		return new IAOHMINEFJH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(IAOHMINEFJH FAGMGGJEEDO)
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
		if (ILOAPLDIDNI != FAGMGGJEEDO.ILOAPLDIDNI)
		{
			return false;
		}
		if (KFPILMLNGCL != FAGMGGJEEDO.KFPILMLNGCL)
		{
			return false;
		}
		if (OJPIKFJHAPN != FAGMGGJEEDO.OJPIKFJHAPN)
		{
			return false;
		}
		if (OADPAGFMHNP != FAGMGGJEEDO.OADPAGFMHNP)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ILOAPLDIDNI.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ILOAPLDIDNI);
		}
		if (KFPILMLNGCL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(KFPILMLNGCL);
		}
		if (OJPIKFJHAPN.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OJPIKFJHAPN);
		}
		if (OADPAGFMHNP.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OADPAGFMHNP);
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
		if (ILOAPLDIDNI.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ILOAPLDIDNI);
		}
		if (KFPILMLNGCL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(KFPILMLNGCL);
		}
		if (OJPIKFJHAPN.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteString(OJPIKFJHAPN);
		}
		if (OADPAGFMHNP.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteString(OADPAGFMHNP);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAOHMINEFJH);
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
				ILOAPLDIDNI = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				KFPILMLNGCL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				OJPIKFJHAPN = NJLELAOLJLP.ReadString();
				break;
			case 42u:
				OADPAGFMHNP = NJLELAOLJLP.ReadString();
				break;
			}
		}
	}
}
