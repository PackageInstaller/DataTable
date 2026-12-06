using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CPKLFLAPDMN : global::LINLNMOMNGG<OPCAABCDHCA>, IMessage<CPKLFLAPDMN>, IMessage, IEquatable<CPKLFLAPDMN>, IDeepCloneable<CPKLFLAPDMN>
{
	private static readonly MessageParser<CPKLFLAPDMN> MMNJJHHIGGP = new MessageParser<CPKLFLAPDMN>(() => new CPKLFLAPDMN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OPCAABCDHCA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OPCAABCDHCA.IDHIIDONIOL);

	private readonly RepeatedField<OPCAABCDHCA> LOMMLHFDEBO = new RepeatedField<OPCAABCDHCA>();

	[DebuggerNonUserCode]
	public static MessageParser<CPKLFLAPDMN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TutorialGunReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OPCAABCDHCA> MDOEPDEILIN => LOMMLHFDEBO;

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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CPKLFLAPDMN);
	}

	[DebuggerNonUserCode]
	public CPKLFLAPDMN(CPKLFLAPDMN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(CPKLFLAPDMN FAGMGGJEEDO)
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
	public CPKLFLAPDMN Clone()
	{
		return new CPKLFLAPDMN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CPKLFLAPDMN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public CPKLFLAPDMN()
	{
	}

	public override RepeatedField<OPCAABCDHCA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
