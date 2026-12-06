using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGMBNGGINEL : global::LINLNMOMNGG<JCIKJDBHMPN>, IMessage<BGMBNGGINEL>, IMessage, IEquatable<BGMBNGGINEL>, IDeepCloneable<BGMBNGGINEL>
{
	private static readonly MessageParser<BGMBNGGINEL> MMNJJHHIGGP = new MessageParser<BGMBNGGINEL>(() => new BGMBNGGINEL());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<JCIKJDBHMPN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, JCIKJDBHMPN.IDHIIDONIOL);

	private readonly RepeatedField<JCIKJDBHMPN> LOMMLHFDEBO = new RepeatedField<JCIKJDBHMPN>();

	[DebuggerNonUserCode]
	public static MessageParser<BGMBNGGINEL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardTacticalReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<JCIKJDBHMPN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(BGMBNGGINEL FAGMGGJEEDO)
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	public override RepeatedField<JCIKJDBHMPN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public BGMBNGGINEL()
	{
	}

	[DebuggerNonUserCode]
	public BGMBNGGINEL(BGMBNGGINEL FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public BGMBNGGINEL Clone()
	{
		return new BGMBNGGINEL(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGMBNGGINEL);
	}

	[DebuggerNonUserCode]
	public bool Equals(BGMBNGGINEL FAGMGGJEEDO)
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
}
