using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OAEIEBFEGDD : global::LINLNMOMNGG<PJICBOBHMCJ>, IMessage<OAEIEBFEGDD>, IMessage, IEquatable<OAEIEBFEGDD>, IDeepCloneable<OAEIEBFEGDD>
{
	private static readonly MessageParser<OAEIEBFEGDD> MMNJJHHIGGP = new MessageParser<OAEIEBFEGDD>(() => new OAEIEBFEGDD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PJICBOBHMCJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PJICBOBHMCJ.IDHIIDONIOL);

	private readonly RepeatedField<PJICBOBHMCJ> LOMMLHFDEBO = new RepeatedField<PJICBOBHMCJ>();

	[DebuggerNonUserCode]
	public static MessageParser<OAEIEBFEGDD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspMonsterskillReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PJICBOBHMCJ> MDOEPDEILIN => LOMMLHFDEBO;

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
	public OAEIEBFEGDD Clone()
	{
		return new OAEIEBFEGDD(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PJICBOBHMCJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OAEIEBFEGDD);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OAEIEBFEGDD FAGMGGJEEDO)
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
	public OAEIEBFEGDD(OAEIEBFEGDD FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OAEIEBFEGDD()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OAEIEBFEGDD FAGMGGJEEDO)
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
}
