using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ONDAIALMBMG : global::LINLNMOMNGG<AFLDDPJFLJD>, IMessage<ONDAIALMBMG>, IMessage, IEquatable<ONDAIALMBMG>, IDeepCloneable<ONDAIALMBMG>
{
	private static readonly MessageParser<ONDAIALMBMG> MMNJJHHIGGP = new MessageParser<ONDAIALMBMG>(() => new ONDAIALMBMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AFLDDPJFLJD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AFLDDPJFLJD.IDHIIDONIOL);

	private readonly RepeatedField<AFLDDPJFLJD> LOMMLHFDEBO = new RepeatedField<AFLDDPJFLJD>();

	[DebuggerNonUserCode]
	public static MessageParser<ONDAIALMBMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyCommanderClothesReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AFLDDPJFLJD> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<AFLDDPJFLJD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public ONDAIALMBMG()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(ONDAIALMBMG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as ONDAIALMBMG);
	}

	[DebuggerNonUserCode]
	public ONDAIALMBMG Clone()
	{
		return new ONDAIALMBMG(this);
	}

	[DebuggerNonUserCode]
	public ONDAIALMBMG(ONDAIALMBMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ONDAIALMBMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
