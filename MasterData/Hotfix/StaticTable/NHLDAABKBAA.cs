using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NHLDAABKBAA : global::LINLNMOMNGG<HJIKMPOPBPG>, IMessage<NHLDAABKBAA>, IMessage, IEquatable<NHLDAABKBAA>, IDeepCloneable<NHLDAABKBAA>
{
	private static readonly MessageParser<NHLDAABKBAA> MMNJJHHIGGP = new MessageParser<NHLDAABKBAA>(() => new NHLDAABKBAA());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HJIKMPOPBPG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HJIKMPOPBPG.IDHIIDONIOL);

	private readonly RepeatedField<HJIKMPOPBPG> LOMMLHFDEBO = new RepeatedField<HJIKMPOPBPG>();

	[DebuggerNonUserCode]
	public static MessageParser<NHLDAABKBAA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildwarResourceEventReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HJIKMPOPBPG> MDOEPDEILIN => LOMMLHFDEBO;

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

	public override RepeatedField<HJIKMPOPBPG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NHLDAABKBAA FAGMGGJEEDO)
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
	public NHLDAABKBAA(NHLDAABKBAA FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public NHLDAABKBAA()
	{
	}

	[DebuggerNonUserCode]
	public NHLDAABKBAA Clone()
	{
		return new NHLDAABKBAA(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NHLDAABKBAA FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NHLDAABKBAA);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}
}
