using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ANHJECNCNCP : global::LINLNMOMNGG<JFCNNMHJLMP>, IMessage<ANHJECNCNCP>, IMessage, IEquatable<ANHJECNCNCP>, IDeepCloneable<ANHJECNCNCP>
{
	private static readonly MessageParser<ANHJECNCNCP> MMNJJHHIGGP = new MessageParser<ANHJECNCNCP>(() => new ANHJECNCNCP());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JFCNNMHJLMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JFCNNMHJLMP.IDHIIDONIOL);

	private readonly RepeatedField<JFCNNMHJLMP> LOMMLHFDEBO = new RepeatedField<JFCNNMHJLMP>();

	[DebuggerNonUserCode]
	public static MessageParser<ANHJECNCNCP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => FestivalCareGunReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JFCNNMHJLMP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public ANHJECNCNCP Clone()
	{
		return new ANHJECNCNCP(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ANHJECNCNCP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(ANHJECNCNCP FAGMGGJEEDO)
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
	public ANHJECNCNCP(ANHJECNCNCP FAGMGGJEEDO)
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
	public ANHJECNCNCP()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANHJECNCNCP);
	}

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

	public override RepeatedField<JFCNNMHJLMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
