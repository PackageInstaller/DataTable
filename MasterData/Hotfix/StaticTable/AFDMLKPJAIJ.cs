using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class AFDMLKPJAIJ : global::LINLNMOMNGG<AEDMJPKBIEE>, IMessage<AFDMLKPJAIJ>, IMessage, IEquatable<AFDMLKPJAIJ>, IDeepCloneable<AFDMLKPJAIJ>
{
	private static readonly MessageParser<AFDMLKPJAIJ> MMNJJHHIGGP = new MessageParser<AFDMLKPJAIJ>(() => new AFDMLKPJAIJ());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AEDMJPKBIEE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AEDMJPKBIEE.IDHIIDONIOL);

	private readonly RepeatedField<AEDMJPKBIEE> LOMMLHFDEBO = new RepeatedField<AEDMJPKBIEE>();

	[DebuggerNonUserCode]
	public static MessageParser<AFDMLKPJAIJ> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarAreaTemplateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AEDMJPKBIEE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public AFDMLKPJAIJ(AFDMLKPJAIJ FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(AFDMLKPJAIJ FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AFDMLKPJAIJ);
	}

	public override RepeatedField<AEDMJPKBIEE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(AFDMLKPJAIJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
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
	public AFDMLKPJAIJ Clone()
	{
		return new AFDMLKPJAIJ(this);
	}

	[DebuggerNonUserCode]
	public AFDMLKPJAIJ()
	{
	}
}
