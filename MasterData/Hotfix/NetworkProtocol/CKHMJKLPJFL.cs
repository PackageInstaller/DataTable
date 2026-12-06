using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class CKHMJKLPJFL : IMessage<CKHMJKLPJFL>, IMessage, IEquatable<CKHMJKLPJFL>, IDeepCloneable<CKHMJKLPJFL>, IBufferMessage
{
	private static readonly MessageParser<CKHMJKLPJFL> MMNJJHHIGGP = new MessageParser<CKHMJKLPJFL>(() => new CKHMJKLPJFL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KHOMBNFEOOB = 1;

	private static readonly FieldCodec<uint> NBJJBFJPGBG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FIEIJFELHND = new RepeatedField<uint>();

	public const int HNEKAADFMDF = 2;

	private static readonly FieldCodec<uint> BOBPEMPJKHJ = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NDHDGGPJJPG = new RepeatedField<uint>();

	public const int GAKMJOPOGIO = 3;

	private static readonly FieldCodec<uint> JKPHEMEIGEF = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> OHOMKFMDKJB = new RepeatedField<uint>();

	public const int IMEGCNAHMCF = 4;

	private static readonly FieldCodec<uint> EIKNGBLKNCE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> MIBHGMCCACI = new RepeatedField<uint>();

	public const int CNNCFIHIBJM = 5;

	private static readonly FieldCodec<uint> EGJPJKGMFHO = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> KJOEJEPMLFC = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CKHMJKLPJFL> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> BBDDKIGKAKB => FIEIJFELHND;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> GLJHGKLBNMF => NDHDGGPJJPG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> DADFMINKNIG => OHOMKFMDKJB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PIBBOEAPDMB => MIBHGMCCACI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HLMFFBHOCDM => KJOEJEPMLFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FIEIJFELHND.GetHashCode();
		num ^= NDHDGGPJJPG.GetHashCode();
		num ^= OHOMKFMDKJB.GetHashCode();
		num ^= MIBHGMCCACI.GetHashCode();
		num ^= KJOEJEPMLFC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
			case 10u:
				FIEIJFELHND.AddEntriesFrom(ref NJLELAOLJLP, NBJJBFJPGBG);
				break;
			case 16u:
			case 18u:
				NDHDGGPJJPG.AddEntriesFrom(ref NJLELAOLJLP, BOBPEMPJKHJ);
				break;
			case 24u:
			case 26u:
				OHOMKFMDKJB.AddEntriesFrom(ref NJLELAOLJLP, JKPHEMEIGEF);
				break;
			case 32u:
			case 34u:
				MIBHGMCCACI.AddEntriesFrom(ref NJLELAOLJLP, EIKNGBLKNCE);
				break;
			case 40u:
			case 42u:
				KJOEJEPMLFC.AddEntriesFrom(ref NJLELAOLJLP, EGJPJKGMFHO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CKHMJKLPJFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FIEIJFELHND.Add(FAGMGGJEEDO.FIEIJFELHND);
			NDHDGGPJJPG.Add(FAGMGGJEEDO.NDHDGGPJJPG);
			OHOMKFMDKJB.Add(FAGMGGJEEDO.OHOMKFMDKJB);
			MIBHGMCCACI.Add(FAGMGGJEEDO.MIBHGMCCACI);
			KJOEJEPMLFC.Add(FAGMGGJEEDO.KJOEJEPMLFC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FIEIJFELHND.WriteTo(ref PIDKCNDGKEF, NBJJBFJPGBG);
		NDHDGGPJJPG.WriteTo(ref PIDKCNDGKEF, BOBPEMPJKHJ);
		OHOMKFMDKJB.WriteTo(ref PIDKCNDGKEF, JKPHEMEIGEF);
		MIBHGMCCACI.WriteTo(ref PIDKCNDGKEF, EIKNGBLKNCE);
		KJOEJEPMLFC.WriteTo(ref PIDKCNDGKEF, EGJPJKGMFHO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FIEIJFELHND.CalculateSize(NBJJBFJPGBG);
		num += NDHDGGPJJPG.CalculateSize(BOBPEMPJKHJ);
		num += OHOMKFMDKJB.CalculateSize(JKPHEMEIGEF);
		num += MIBHGMCCACI.CalculateSize(EIKNGBLKNCE);
		num += KJOEJEPMLFC.CalculateSize(EGJPJKGMFHO);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKHMJKLPJFL(CKHMJKLPJFL FAGMGGJEEDO)
		: this()
	{
		FIEIJFELHND = FAGMGGJEEDO.FIEIJFELHND.Clone();
		NDHDGGPJJPG = FAGMGGJEEDO.NDHDGGPJJPG.Clone();
		OHOMKFMDKJB = FAGMGGJEEDO.OHOMKFMDKJB.Clone();
		MIBHGMCCACI = FAGMGGJEEDO.MIBHGMCCACI.Clone();
		KJOEJEPMLFC = FAGMGGJEEDO.KJOEJEPMLFC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKHMJKLPJFL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(CKHMJKLPJFL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FIEIJFELHND.Equals(FAGMGGJEEDO.FIEIJFELHND))
		{
			return false;
		}
		if (!NDHDGGPJJPG.Equals(FAGMGGJEEDO.NDHDGGPJJPG))
		{
			return false;
		}
		if (!OHOMKFMDKJB.Equals(FAGMGGJEEDO.OHOMKFMDKJB))
		{
			return false;
		}
		if (!MIBHGMCCACI.Equals(FAGMGGJEEDO.MIBHGMCCACI))
		{
			return false;
		}
		if (!KJOEJEPMLFC.Equals(FAGMGGJEEDO.KJOEJEPMLFC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CKHMJKLPJFL Clone()
	{
		return new CKHMJKLPJFL(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CKHMJKLPJFL);
	}
}
