using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DOIBIIPOPDH : global::LINLNMOMNGG<LKMLGMOPCEL>, IMessage<DOIBIIPOPDH>, IMessage, IEquatable<DOIBIIPOPDH>, IDeepCloneable<DOIBIIPOPDH>
{
	private static readonly MessageParser<DOIBIIPOPDH> MMNJJHHIGGP = new MessageParser<DOIBIIPOPDH>(() => new DOIBIIPOPDH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LKMLGMOPCEL> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LKMLGMOPCEL.IDHIIDONIOL);

	private readonly RepeatedField<LKMLGMOPCEL> LOMMLHFDEBO = new RepeatedField<LKMLGMOPCEL>();

	[DebuggerNonUserCode]
	public static MessageParser<DOIBIIPOPDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => Rouge2EventPoolReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LKMLGMOPCEL> MDOEPDEILIN => LOMMLHFDEBO;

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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DOIBIIPOPDH);
	}

	[DebuggerNonUserCode]
	public bool Equals(DOIBIIPOPDH FAGMGGJEEDO)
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
	public DOIBIIPOPDH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DOIBIIPOPDH(DOIBIIPOPDH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LKMLGMOPCEL> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public DOIBIIPOPDH Clone()
	{
		return new DOIBIIPOPDH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DOIBIIPOPDH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
