using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DMNBOIKNMJN : global::LINLNMOMNGG<EBGLLDNOAOO>, IMessage<DMNBOIKNMJN>, IMessage, IEquatable<DMNBOIKNMJN>, IDeepCloneable<DMNBOIKNMJN>
{
	private static readonly MessageParser<DMNBOIKNMJN> MMNJJHHIGGP = new MessageParser<DMNBOIKNMJN>(() => new DMNBOIKNMJN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<EBGLLDNOAOO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, EBGLLDNOAOO.IDHIIDONIOL);

	private readonly RepeatedField<EBGLLDNOAOO> LOMMLHFDEBO = new RepeatedField<EBGLLDNOAOO>();

	[DebuggerNonUserCode]
	public static MessageParser<DMNBOIKNMJN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ItemGetListReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<EBGLLDNOAOO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DMNBOIKNMJN);
	}

	[DebuggerNonUserCode]
	public DMNBOIKNMJN(DMNBOIKNMJN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public DMNBOIKNMJN()
	{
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
	public void MergeFrom(DMNBOIKNMJN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public DMNBOIKNMJN Clone()
	{
		return new DMNBOIKNMJN(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(DMNBOIKNMJN FAGMGGJEEDO)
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

	public override RepeatedField<EBGLLDNOAOO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
