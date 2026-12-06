using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DFEDKJPHFCG : global::LINLNMOMNGG<PPKBCJONIGO>, IMessage<DFEDKJPHFCG>, IMessage, IEquatable<DFEDKJPHFCG>, IDeepCloneable<DFEDKJPHFCG>
{
	private static readonly MessageParser<DFEDKJPHFCG> MMNJJHHIGGP = new MessageParser<DFEDKJPHFCG>(() => new DFEDKJPHFCG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPKBCJONIGO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPKBCJONIGO.IDHIIDONIOL);

	private readonly RepeatedField<PPKBCJONIGO> LOMMLHFDEBO = new RepeatedField<PPKBCJONIGO>();

	[DebuggerNonUserCode]
	public static MessageParser<DFEDKJPHFCG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarResourceSequenceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPKBCJONIGO> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<PPKBCJONIGO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(DFEDKJPHFCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DFEDKJPHFCG);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DFEDKJPHFCG Clone()
	{
		return new DFEDKJPHFCG(this);
	}

	[DebuggerNonUserCode]
	public DFEDKJPHFCG()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DFEDKJPHFCG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DFEDKJPHFCG(DFEDKJPHFCG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
