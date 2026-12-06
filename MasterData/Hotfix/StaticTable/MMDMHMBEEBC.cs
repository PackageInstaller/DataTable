using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MMDMHMBEEBC : global::LINLNMOMNGG<CMHGNNOBABP>, IMessage<MMDMHMBEEBC>, IMessage, IEquatable<MMDMHMBEEBC>, IDeepCloneable<MMDMHMBEEBC>
{
	private static readonly MessageParser<MMDMHMBEEBC> MMNJJHHIGGP = new MessageParser<MMDMHMBEEBC>(() => new MMDMHMBEEBC());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CMHGNNOBABP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CMHGNNOBABP.IDHIIDONIOL);

	private readonly RepeatedField<CMHGNNOBABP> LOMMLHFDEBO = new RepeatedField<CMHGNNOBABP>();

	[DebuggerNonUserCode]
	public static MessageParser<MMDMHMBEEBC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PartsResourceReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CMHGNNOBABP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public MMDMHMBEEBC()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MMDMHMBEEBC Clone()
	{
		return new MMDMHMBEEBC(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MMDMHMBEEBC);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public MMDMHMBEEBC(MMDMHMBEEBC FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<CMHGNNOBABP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(MMDMHMBEEBC FAGMGGJEEDO)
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
	public void MergeFrom(MMDMHMBEEBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
