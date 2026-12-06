using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JHCFGJPMEPJ : IMessage<JHCFGJPMEPJ>, IMessage, IEquatable<JHCFGJPMEPJ>, IDeepCloneable<JHCFGJPMEPJ>
{
	private static readonly MessageParser<JHCFGJPMEPJ> MMNJJHHIGGP = new MessageParser<JHCFGJPMEPJ>(() => new JHCFGJPMEPJ());

	public const int BNJDLEMEKGN = 1;

	private static readonly FieldCodec<uint> CDNGFJIIBMG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> PABGFDKHKJL = new RepeatedField<uint>();

	public const int OCGHPKAEPFL = 2;

	private static readonly FieldCodec<uint> JJKLBOGEAAA = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> AADOIBGMNHK = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<JHCFGJPMEPJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KvSortUintReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMLJOLDNBOE => PABGFDKHKJL;

	[DebuggerNonUserCode]
	public RepeatedField<uint> DNKINNAGKKE => AADOIBGMNHK;

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ(JHCFGJPMEPJ FAGMGGJEEDO)
		: this()
	{
		PABGFDKHKJL = FAGMGGJEEDO.PABGFDKHKJL.Clone();
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + PABGFDKHKJL.CalculateSize(CDNGFJIIBMG) + AADOIBGMNHK.CalculateSize(JJKLBOGEAAA);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(JHCFGJPMEPJ FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ PABGFDKHKJL.GetHashCode() ^ AADOIBGMNHK.GetHashCode();
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ Clone()
	{
		return new JHCFGJPMEPJ(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JHCFGJPMEPJ);
	}

	[DebuggerNonUserCode]
	public JHCFGJPMEPJ()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PABGFDKHKJL.WriteTo(PIDKCNDGKEF, CDNGFJIIBMG);
		AADOIBGMNHK.WriteTo(PIDKCNDGKEF, JJKLBOGEAAA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JHCFGJPMEPJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			PABGFDKHKJL.Add(FAGMGGJEEDO.PABGFDKHKJL);
			AADOIBGMNHK.Add(FAGMGGJEEDO.AADOIBGMNHK);
		}
	}
}
