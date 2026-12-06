using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PKPIDFDDJNF : global::LINLNMOMNGG<LEJOHEONDAO>, IMessage<PKPIDFDDJNF>, IMessage, IEquatable<PKPIDFDDJNF>, IDeepCloneable<PKPIDFDDJNF>
{
	private static readonly MessageParser<PKPIDFDDJNF> MMNJJHHIGGP = new MessageParser<PKPIDFDDJNF>(() => new PKPIDFDDJNF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LEJOHEONDAO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LEJOHEONDAO.IDHIIDONIOL);

	private readonly RepeatedField<LEJOHEONDAO> LOMMLHFDEBO = new RepeatedField<LEJOHEONDAO>();

	[DebuggerNonUserCode]
	public static MessageParser<PKPIDFDDJNF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneSeriesQuestTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LEJOHEONDAO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	public override RepeatedField<LEJOHEONDAO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PKPIDFDDJNF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKPIDFDDJNF);
	}

	[DebuggerNonUserCode]
	public PKPIDFDDJNF()
	{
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
	public PKPIDFDDJNF(PKPIDFDDJNF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public PKPIDFDDJNF Clone()
	{
		return new PKPIDFDDJNF(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(PKPIDFDDJNF FAGMGGJEEDO)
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
