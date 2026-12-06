using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJKGCEPGBAD : global::LINLNMOMNGG<IBGJMHOLCHI>, IMessage<FJKGCEPGBAD>, IMessage, IEquatable<FJKGCEPGBAD>, IDeepCloneable<FJKGCEPGBAD>
{
	private static readonly MessageParser<FJKGCEPGBAD> MMNJJHHIGGP = new MessageParser<FJKGCEPGBAD>(() => new FJKGCEPGBAD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IBGJMHOLCHI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IBGJMHOLCHI.IDHIIDONIOL);

	private readonly RepeatedField<IBGJMHOLCHI> LOMMLHFDEBO = new RepeatedField<IBGJMHOLCHI>();

	[DebuggerNonUserCode]
	public static MessageParser<FJKGCEPGBAD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RubyMainReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IBGJMHOLCHI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public FJKGCEPGBAD(FJKGCEPGBAD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FJKGCEPGBAD Clone()
	{
		return new FJKGCEPGBAD(this);
	}

	[DebuggerNonUserCode]
	public FJKGCEPGBAD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(FJKGCEPGBAD FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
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
		return Equals(FAGMGGJEEDO as FJKGCEPGBAD);
	}

	public override RepeatedField<IBGJMHOLCHI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJKGCEPGBAD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
