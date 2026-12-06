using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJIFNFIPIBP : global::LINLNMOMNGG<BLNKNFCEFFF>, IMessage<FJIFNFIPIBP>, IMessage, IEquatable<FJIFNFIPIBP>, IDeepCloneable<FJIFNFIPIBP>
{
	private static readonly MessageParser<FJIFNFIPIBP> MMNJJHHIGGP = new MessageParser<FJIFNFIPIBP>(() => new FJIFNFIPIBP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BLNKNFCEFFF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BLNKNFCEFFF.IDHIIDONIOL);

	private readonly RepeatedField<BLNKNFCEFFF> LOMMLHFDEBO = new RepeatedField<BLNKNFCEFFF>();

	[DebuggerNonUserCode]
	public static MessageParser<FJIFNFIPIBP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FitnessgameTaskReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BLNKNFCEFFF> MDOEPDEILIN => LOMMLHFDEBO;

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
	public bool Equals(FJIFNFIPIBP FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJIFNFIPIBP);
	}

	[DebuggerNonUserCode]
	public FJIFNFIPIBP Clone()
	{
		return new FJIFNFIPIBP(this);
	}

	[DebuggerNonUserCode]
	public FJIFNFIPIBP()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJIFNFIPIBP(FJIFNFIPIBP FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<BLNKNFCEFFF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJIFNFIPIBP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
