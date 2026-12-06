using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class EECHBPBNDMF : global::LINLNMOMNGG<HEGFJPLFOLM>, IMessage<EECHBPBNDMF>, IMessage, IEquatable<EECHBPBNDMF>, IDeepCloneable<EECHBPBNDMF>
{
	private static readonly MessageParser<EECHBPBNDMF> MMNJJHHIGGP = new MessageParser<EECHBPBNDMF>(() => new EECHBPBNDMF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HEGFJPLFOLM> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HEGFJPLFOLM.IDHIIDONIOL);

	private readonly RepeatedField<HEGFJPLFOLM> LOMMLHFDEBO = new RepeatedField<HEGFJPLFOLM>();

	[DebuggerNonUserCode]
	public static MessageParser<EECHBPBNDMF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityMainTaskReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HEGFJPLFOLM> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(EECHBPBNDMF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public EECHBPBNDMF()
	{
	}

	[DebuggerNonUserCode]
	public EECHBPBNDMF(EECHBPBNDMF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public EECHBPBNDMF Clone()
	{
		return new EECHBPBNDMF(this);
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

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EECHBPBNDMF);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(EECHBPBNDMF FAGMGGJEEDO)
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

	public override RepeatedField<HEGFJPLFOLM> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
