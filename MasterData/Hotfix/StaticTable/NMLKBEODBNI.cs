using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NMLKBEODBNI : global::LINLNMOMNGG<CALCBGMAOGP>, IMessage<NMLKBEODBNI>, IMessage, IEquatable<NMLKBEODBNI>, IDeepCloneable<NMLKBEODBNI>
{
	private static readonly MessageParser<NMLKBEODBNI> MMNJJHHIGGP = new MessageParser<NMLKBEODBNI>(() => new NMLKBEODBNI());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CALCBGMAOGP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CALCBGMAOGP.IDHIIDONIOL);

	private readonly RepeatedField<CALCBGMAOGP> LOMMLHFDEBO = new RepeatedField<CALCBGMAOGP>();

	[DebuggerNonUserCode]
	public static MessageParser<NMLKBEODBNI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RoleTemplateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CALCBGMAOGP> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<CALCBGMAOGP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public NMLKBEODBNI Clone()
	{
		return new NMLKBEODBNI(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public NMLKBEODBNI()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(NMLKBEODBNI FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public NMLKBEODBNI(NMLKBEODBNI FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NMLKBEODBNI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NMLKBEODBNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
