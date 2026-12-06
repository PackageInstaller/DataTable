using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class JKCEEGNPDOH : FNJFJGIKAEC, IMessage<JKCEEGNPDOH>, IMessage, IEquatable<JKCEEGNPDOH>, IDeepCloneable<JKCEEGNPDOH>
{
	private static readonly MessageParser<JKCEEGNPDOH> MMNJJHHIGGP = new MessageParser<JKCEEGNPDOH>(() => new JKCEEGNPDOH());

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int BCIIGGLCDGB = 2;

	private bool MEOONNGKBFD;

	public const int IPLPFOMJNNM = 3;

	private bool FFPMLAHPLIP;

	public const int FINJGOPONGC = 4;

	private JPKBLHJDOAI BBAFHCBCHAJ;

	public const int BDCHKBEELKJ = 5;

	private bool BANADICKAFH;

	[DebuggerNonUserCode]
	public static MessageParser<JKCEEGNPDOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LoveGunReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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
	public bool ADEPOEKAOPA
	{
		get
		{
			return MEOONNGKBFD;
		}
		set
		{
			MEOONNGKBFD = value;
		}
	}

	[DebuggerNonUserCode]
	public bool ECKPOGNFDEA
	{
		get
		{
			return FFPMLAHPLIP;
		}
		set
		{
			FFPMLAHPLIP = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI KKAHMFDILKN
	{
		get
		{
			return BBAFHCBCHAJ;
		}
		set
		{
			BBAFHCBCHAJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool NKFLBLPGBGH
	{
		get
		{
			return BANADICKAFH;
		}
		set
		{
			BANADICKAFH = value;
		}
	}

	public uint KOPEKKOAHAD => OMPKIALFHKL;

	public bool ALIAGALJODG => ADEPOEKAOPA;

	public bool GFNPNMCMJDJ => ECKPOGNFDEA;

	public JPKBLHJDOAI OKCBAHEEEKE => KKAHMFDILKN;

	public bool ANPPCAEEICO => NKFLBLPGBGH;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (ADEPOEKAOPA)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(ADEPOEKAOPA);
		}
		if (ECKPOGNFDEA)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(ECKPOGNFDEA);
		}
		if (BBAFHCBCHAJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(KKAHMFDILKN);
		}
		if (NKFLBLPGBGH)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(NKFLBLPGBGH);
		}
	}

	[DebuggerNonUserCode]
	public JKCEEGNPDOH Clone()
	{
		return new JKCEEGNPDOH(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JKCEEGNPDOH);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				ADEPOEKAOPA = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				ECKPOGNFDEA = NJLELAOLJLP.ReadBool();
				break;
			case 34u:
				if (BBAFHCBCHAJ == null)
				{
					BBAFHCBCHAJ = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BBAFHCBCHAJ);
				break;
			case 40u:
				NKFLBLPGBGH = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (ADEPOEKAOPA)
		{
			num += 2;
		}
		if (ECKPOGNFDEA)
		{
			num += 2;
		}
		if (BBAFHCBCHAJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KKAHMFDILKN);
		}
		if (NKFLBLPGBGH)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public JKCEEGNPDOH(JKCEEGNPDOH FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		MEOONNGKBFD = FAGMGGJEEDO.MEOONNGKBFD;
		FFPMLAHPLIP = FAGMGGJEEDO.FFPMLAHPLIP;
		KKAHMFDILKN = ((FAGMGGJEEDO.BBAFHCBCHAJ != null) ? FAGMGGJEEDO.KKAHMFDILKN.Clone() : null);
		BANADICKAFH = FAGMGGJEEDO.BANADICKAFH;
	}

	[DebuggerNonUserCode]
	public JKCEEGNPDOH()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JKCEEGNPDOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OMPKIALFHKL != 0)
		{
			OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
		}
		if (FAGMGGJEEDO.ADEPOEKAOPA)
		{
			ADEPOEKAOPA = FAGMGGJEEDO.ADEPOEKAOPA;
		}
		if (FAGMGGJEEDO.ECKPOGNFDEA)
		{
			ECKPOGNFDEA = FAGMGGJEEDO.ECKPOGNFDEA;
		}
		if (FAGMGGJEEDO.BBAFHCBCHAJ != null)
		{
			if (BBAFHCBCHAJ == null)
			{
				BBAFHCBCHAJ = new JPKBLHJDOAI();
			}
			KKAHMFDILKN.MergeFrom(FAGMGGJEEDO.KKAHMFDILKN);
		}
		if (FAGMGGJEEDO.NKFLBLPGBGH)
		{
			NKFLBLPGBGH = FAGMGGJEEDO.NKFLBLPGBGH;
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(JKCEEGNPDOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (ADEPOEKAOPA != FAGMGGJEEDO.ADEPOEKAOPA)
		{
			return false;
		}
		if (ECKPOGNFDEA != FAGMGGJEEDO.ECKPOGNFDEA)
		{
			return false;
		}
		if (!object.Equals(KKAHMFDILKN, FAGMGGJEEDO.KKAHMFDILKN))
		{
			return false;
		}
		if (NKFLBLPGBGH != FAGMGGJEEDO.NKFLBLPGBGH)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (ADEPOEKAOPA)
		{
			num ^= ADEPOEKAOPA.GetHashCode();
		}
		if (ECKPOGNFDEA)
		{
			num ^= ECKPOGNFDEA.GetHashCode();
		}
		if (BBAFHCBCHAJ != null)
		{
			num ^= KKAHMFDILKN.GetHashCode();
		}
		if (NKFLBLPGBGH)
		{
			num ^= NKFLBLPGBGH.GetHashCode();
		}
		return num;
	}

	public override long GetID()
	{
		return OMPKIALFHKL;
	}
}
