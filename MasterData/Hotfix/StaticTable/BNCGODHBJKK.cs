using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BNCGODHBJKK : IMessage<BNCGODHBJKK>, IMessage, IEquatable<BNCGODHBJKK>, IDeepCloneable<BNCGODHBJKK>
{
	private static readonly MessageParser<BNCGODHBJKK> MMNJJHHIGGP = new MessageParser<BNCGODHBJKK>(() => new BNCGODHBJKK());

	public const int BNJDLEMEKGN = 1;

	private static readonly FieldCodec<int> CDNGFJIIBMG = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> PABGFDKHKJL = new RepeatedField<int>();

	public const int OCGHPKAEPFL = 2;

	private static readonly FieldCodec<int> JJKLBOGEAAA = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> AADOIBGMNHK = new RepeatedField<int>();

	[DebuggerNonUserCode]
	public static MessageParser<BNCGODHBJKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KvSortIntReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<int> OMLJOLDNBOE => PABGFDKHKJL;

	[DebuggerNonUserCode]
	public RepeatedField<int> DNKINNAGKKE => AADOIBGMNHK;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ PABGFDKHKJL.GetHashCode() ^ AADOIBGMNHK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BNCGODHBJKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PABGFDKHKJL.Add(FAGMGGJEEDO.PABGFDKHKJL);
			AADOIBGMNHK.Add(FAGMGGJEEDO.AADOIBGMNHK);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BNCGODHBJKK Clone()
	{
		return new BNCGODHBJKK(this);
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
			case 10u:
				PABGFDKHKJL.AddEntriesFrom(NJLELAOLJLP, CDNGFJIIBMG);
				break;
			case 16u:
			case 18u:
				AADOIBGMNHK.AddEntriesFrom(NJLELAOLJLP, JJKLBOGEAAA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + PABGFDKHKJL.CalculateSize(CDNGFJIIBMG) + AADOIBGMNHK.CalculateSize(JJKLBOGEAAA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PABGFDKHKJL.WriteTo(PIDKCNDGKEF, CDNGFJIIBMG);
		AADOIBGMNHK.WriteTo(PIDKCNDGKEF, JJKLBOGEAAA);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BNCGODHBJKK);
	}

	[DebuggerNonUserCode]
	public BNCGODHBJKK()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BNCGODHBJKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PABGFDKHKJL.Equals(FAGMGGJEEDO.PABGFDKHKJL))
		{
			return false;
		}
		if (!AADOIBGMNHK.Equals(FAGMGGJEEDO.AADOIBGMNHK))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public BNCGODHBJKK(BNCGODHBJKK FAGMGGJEEDO)
		: this()
	{
		PABGFDKHKJL = FAGMGGJEEDO.PABGFDKHKJL.Clone();
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK.Clone();
	}
}
