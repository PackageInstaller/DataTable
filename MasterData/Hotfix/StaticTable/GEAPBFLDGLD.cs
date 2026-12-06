using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GEAPBFLDGLD : global::LINLNMOMNGG<IILLHGNGCNC>, IMessage<GEAPBFLDGLD>, IMessage, IEquatable<GEAPBFLDGLD>, IDeepCloneable<GEAPBFLDGLD>
{
	private static readonly MessageParser<GEAPBFLDGLD> MMNJJHHIGGP = new MessageParser<GEAPBFLDGLD>(() => new GEAPBFLDGLD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IILLHGNGCNC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IILLHGNGCNC.IDHIIDONIOL);

	private readonly RepeatedField<IILLHGNGCNC> LOMMLHFDEBO = new RepeatedField<IILLHGNGCNC>();

	[DebuggerNonUserCode]
	public static MessageParser<GEAPBFLDGLD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MessageGroupReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IILLHGNGCNC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GEAPBFLDGLD Clone()
	{
		return new GEAPBFLDGLD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public GEAPBFLDGLD()
	{
	}

	[DebuggerNonUserCode]
	public GEAPBFLDGLD(GEAPBFLDGLD FAGMGGJEEDO)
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GEAPBFLDGLD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GEAPBFLDGLD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(GEAPBFLDGLD FAGMGGJEEDO)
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

	public override RepeatedField<IILLHGNGCNC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
