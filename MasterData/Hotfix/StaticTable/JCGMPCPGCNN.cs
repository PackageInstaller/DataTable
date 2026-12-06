using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JCGMPCPGCNN : global::LINLNMOMNGG<HBMALMHFNOH>, IMessage<JCGMPCPGCNN>, IMessage, IEquatable<JCGMPCPGCNN>, IDeepCloneable<JCGMPCPGCNN>
{
	private static readonly MessageParser<JCGMPCPGCNN> MMNJJHHIGGP = new MessageParser<JCGMPCPGCNN>(() => new JCGMPCPGCNN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HBMALMHFNOH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HBMALMHFNOH.IDHIIDONIOL);

	private readonly RepeatedField<HBMALMHFNOH> LOMMLHFDEBO = new RepeatedField<HBMALMHFNOH>();

	[DebuggerNonUserCode]
	public static MessageParser<JCGMPCPGCNN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActionTimelineReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HBMALMHFNOH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JCGMPCPGCNN(JCGMPCPGCNN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(JCGMPCPGCNN FAGMGGJEEDO)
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
	public JCGMPCPGCNN Clone()
	{
		return new JCGMPCPGCNN(this);
	}

	[DebuggerNonUserCode]
	public JCGMPCPGCNN()
	{
	}

	public override RepeatedField<HBMALMHFNOH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JCGMPCPGCNN);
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
	public void MergeFrom(JCGMPCPGCNN FAGMGGJEEDO)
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
}
