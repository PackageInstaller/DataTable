using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OEFBEEOMLFK : global::LINLNMOMNGG<KJFMPCDFPCC>, IMessage<OEFBEEOMLFK>, IMessage, IEquatable<OEFBEEOMLFK>, IDeepCloneable<OEFBEEOMLFK>
{
	private static readonly MessageParser<OEFBEEOMLFK> MMNJJHHIGGP = new MessageParser<OEFBEEOMLFK>(() => new OEFBEEOMLFK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KJFMPCDFPCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KJFMPCDFPCC.IDHIIDONIOL);

	private readonly RepeatedField<KJFMPCDFPCC> LOMMLHFDEBO = new RepeatedField<KJFMPCDFPCC>();

	[DebuggerNonUserCode]
	public static MessageParser<OEFBEEOMLFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsItemCheckReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KJFMPCDFPCC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<KJFMPCDFPCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OEFBEEOMLFK);
	}

	[DebuggerNonUserCode]
	public bool Equals(OEFBEEOMLFK FAGMGGJEEDO)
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
	public void MergeFrom(OEFBEEOMLFK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OEFBEEOMLFK(OEFBEEOMLFK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OEFBEEOMLFK Clone()
	{
		return new OEFBEEOMLFK(this);
	}

	[DebuggerNonUserCode]
	public OEFBEEOMLFK()
	{
	}
}
