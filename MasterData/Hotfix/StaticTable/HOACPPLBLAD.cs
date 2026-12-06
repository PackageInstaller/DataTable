using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HOACPPLBLAD : global::LINLNMOMNGG<KKBPNEAAEAI>, IMessage<HOACPPLBLAD>, IMessage, IEquatable<HOACPPLBLAD>, IDeepCloneable<HOACPPLBLAD>
{
	private static readonly MessageParser<HOACPPLBLAD> MMNJJHHIGGP = new MessageParser<HOACPPLBLAD>(() => new HOACPPLBLAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KKBPNEAAEAI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KKBPNEAAEAI.IDHIIDONIOL);

	private readonly RepeatedField<KKBPNEAAEAI> LOMMLHFDEBO = new RepeatedField<KKBPNEAAEAI>();

	[DebuggerNonUserCode]
	public static MessageParser<HOACPPLBLAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EsRefreshPriceReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KKBPNEAAEAI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HOACPPLBLAD(HOACPPLBLAD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HOACPPLBLAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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

	public override RepeatedField<KKBPNEAAEAI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public HOACPPLBLAD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(HOACPPLBLAD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HOACPPLBLAD);
	}

	[DebuggerNonUserCode]
	public HOACPPLBLAD Clone()
	{
		return new HOACPPLBLAD(this);
	}
}
