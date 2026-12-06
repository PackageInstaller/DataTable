using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class IJPAHJFJAAA : global::LINLNMOMNGG<LLFBLBLFAAI>, IMessage<IJPAHJFJAAA>, IMessage, IEquatable<IJPAHJFJAAA>, IDeepCloneable<IJPAHJFJAAA>
{
	private static readonly MessageParser<IJPAHJFJAAA> MMNJJHHIGGP = new MessageParser<IJPAHJFJAAA>(() => new IJPAHJFJAAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<LLFBLBLFAAI> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, LLFBLBLFAAI.IDHIIDONIOL);

	private readonly RepeatedField<LLFBLBLFAAI> LOMMLHFDEBO = new RepeatedField<LLFBLBLFAAI>();

	[DebuggerNonUserCode]
	public static MessageParser<IJPAHJFJAAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => AvgContentReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<LLFBLBLFAAI> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(IJPAHJFJAAA FAGMGGJEEDO)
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
	public IJPAHJFJAAA()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJPAHJFJAAA);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(IJPAHJFJAAA FAGMGGJEEDO)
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
	public IJPAHJFJAAA Clone()
	{
		return new IJPAHJFJAAA(this);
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public IJPAHJFJAAA(IJPAHJFJAAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<LLFBLBLFAAI> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
