using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class GBKFKFLDIBK : global::LINLNMOMNGG<BPGMDFDINKE>, IMessage<GBKFKFLDIBK>, IMessage, IEquatable<GBKFKFLDIBK>, IDeepCloneable<GBKFKFLDIBK>
{
	private static readonly MessageParser<GBKFKFLDIBK> MMNJJHHIGGP = new MessageParser<GBKFKFLDIBK>(() => new GBKFKFLDIBK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<BPGMDFDINKE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, BPGMDFDINKE.IDHIIDONIOL);

	private readonly RepeatedField<BPGMDFDINKE> LOMMLHFDEBO = new RepeatedField<BPGMDFDINKE>();

	[DebuggerNonUserCode]
	public static MessageParser<GBKFKFLDIBK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GeopoliticalCardIndexReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<BPGMDFDINKE> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public GBKFKFLDIBK Clone()
	{
		return new GBKFKFLDIBK(this);
	}

	[DebuggerNonUserCode]
	public GBKFKFLDIBK(GBKFKFLDIBK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(GBKFKFLDIBK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<BPGMDFDINKE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public bool Equals(GBKFKFLDIBK FAGMGGJEEDO)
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
	public GBKFKFLDIBK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GBKFKFLDIBK);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}
}
