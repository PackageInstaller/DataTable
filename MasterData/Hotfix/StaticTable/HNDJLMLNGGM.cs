using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class HNDJLMLNGGM : FNJFJGIKAEC, IMessage<HNDJLMLNGGM>, IMessage, IEquatable<HNDJLMLNGGM>, IDeepCloneable<HNDJLMLNGGM>
{
	private static readonly MessageParser<HNDJLMLNGGM> MMNJJHHIGGP = new MessageParser<HNDJLMLNGGM>(() => new HNDJLMLNGGM());

	public const int CJHHJHPEPHH = 1;

	private int FLFKPGGMLOK;

	public const int JJPCGMOCPEN = 2;

	private string HHBILMIFPBH = "";

	public const int HMODDIKKIOI = 3;

	private string HJPAPFMPLGL = "";

	public const int CGGNGHOAGGA = 4;

	private bool AKMPFKAJCKJ;

	[DebuggerNonUserCode]
	public static MessageParser<HNDJLMLNGGM> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSceneMatchReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public int EJOEJOKBFHH
	{
		get
		{
			return FLFKPGGMLOK;
		}
		set
		{
			FLFKPGGMLOK = value;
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

	[DebuggerNonUserCode]
	public string AEJGELHKGGJ
	{
		get
		{
			return HJPAPFMPLGL;
		}
		set
		{
			HJPAPFMPLGL = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public bool LOIFNMCOIPE
	{
		get
		{
			return AKMPFKAJCKJ;
		}
		set
		{
			AKMPFKAJCKJ = value;
		}
	}

	public int FDKMFJFIDEI => EJOEJOKBFHH;

	public string NKLOIHCAJOG => PPGDKONNEKJ;

	public string PLMDIPDFNAD => AEJGELHKGGJ;

	public bool JPHEEOPELBB => LOIFNMCOIPE;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EJOEJOKBFHH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EJOEJOKBFHH);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PPGDKONNEKJ);
		}
		if (AEJGELHKGGJ.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(AEJGELHKGGJ);
		}
		if (LOIFNMCOIPE)
		{
			num += 2;
		}
		return num;
	}

	[DebuggerNonUserCode]
	public bool Equals(HNDJLMLNGGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EJOEJOKBFHH != FAGMGGJEEDO.EJOEJOKBFHH)
		{
			return false;
		}
		if (PPGDKONNEKJ != FAGMGGJEEDO.PPGDKONNEKJ)
		{
			return false;
		}
		if (AEJGELHKGGJ != FAGMGGJEEDO.AEJGELHKGGJ)
		{
			return false;
		}
		if (LOIFNMCOIPE != FAGMGGJEEDO.LOIFNMCOIPE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HNDJLMLNGGM);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override long GetID()
	{
		return EJOEJOKBFHH;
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
				EJOEJOKBFHH = NJLELAOLJLP.ReadInt32();
				break;
			case 18u:
				PPGDKONNEKJ = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				AEJGELHKGGJ = NJLELAOLJLP.ReadString();
				break;
			case 32u:
				LOIFNMCOIPE = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HNDJLMLNGGM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.EJOEJOKBFHH != 0)
			{
				EJOEJOKBFHH = FAGMGGJEEDO.EJOEJOKBFHH;
			}
			if (FAGMGGJEEDO.PPGDKONNEKJ.Length != 0)
			{
				PPGDKONNEKJ = FAGMGGJEEDO.PPGDKONNEKJ;
			}
			if (FAGMGGJEEDO.AEJGELHKGGJ.Length != 0)
			{
				AEJGELHKGGJ = FAGMGGJEEDO.AEJGELHKGGJ;
			}
			if (FAGMGGJEEDO.LOIFNMCOIPE)
			{
				LOIFNMCOIPE = FAGMGGJEEDO.LOIFNMCOIPE;
			}
		}
	}

	[DebuggerNonUserCode]
	public HNDJLMLNGGM()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EJOEJOKBFHH != 0)
		{
			num ^= EJOEJOKBFHH.GetHashCode();
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			num ^= PPGDKONNEKJ.GetHashCode();
		}
		if (AEJGELHKGGJ.Length != 0)
		{
			num ^= AEJGELHKGGJ.GetHashCode();
		}
		if (LOIFNMCOIPE)
		{
			num ^= LOIFNMCOIPE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public HNDJLMLNGGM(HNDJLMLNGGM FAGMGGJEEDO)
		: this()
	{
		FLFKPGGMLOK = FAGMGGJEEDO.FLFKPGGMLOK;
		HHBILMIFPBH = FAGMGGJEEDO.HHBILMIFPBH;
		HJPAPFMPLGL = FAGMGGJEEDO.HJPAPFMPLGL;
		AKMPFKAJCKJ = FAGMGGJEEDO.AKMPFKAJCKJ;
	}

	[DebuggerNonUserCode]
	public HNDJLMLNGGM Clone()
	{
		return new HNDJLMLNGGM(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (EJOEJOKBFHH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt32(EJOEJOKBFHH);
		}
		if (PPGDKONNEKJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(PPGDKONNEKJ);
		}
		if (AEJGELHKGGJ.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(AEJGELHKGGJ);
		}
		if (LOIFNMCOIPE)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(LOIFNMCOIPE);
		}
	}
}
