using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OOFJELJBBDF : global::LINLNMOMNGG<IPNHDJKEPCC>, IMessage<OOFJELJBBDF>, IMessage, IEquatable<OOFJELJBBDF>, IDeepCloneable<OOFJELJBBDF>
{
	private static readonly MessageParser<OOFJELJBBDF> MMNJJHHIGGP = new MessageParser<OOFJELJBBDF>(() => new OOFJELJBBDF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IPNHDJKEPCC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IPNHDJKEPCC.IDHIIDONIOL);

	private readonly RepeatedField<IPNHDJKEPCC> LOMMLHFDEBO = new RepeatedField<IPNHDJKEPCC>();

	[DebuggerNonUserCode]
	public static MessageParser<OOFJELJBBDF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyFurnitureOutfitReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IPNHDJKEPCC> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<IPNHDJKEPCC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OOFJELJBBDF);
	}

	[DebuggerNonUserCode]
	public OOFJELJBBDF()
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

	[DebuggerNonUserCode]
	public OOFJELJBBDF Clone()
	{
		return new OOFJELJBBDF(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OOFJELJBBDF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public OOFJELJBBDF(OOFJELJBBDF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(OOFJELJBBDF FAGMGGJEEDO)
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
