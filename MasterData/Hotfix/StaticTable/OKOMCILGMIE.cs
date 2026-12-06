using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class OKOMCILGMIE : global::LINLNMOMNGG<PPLMNAMHELO>, IMessage<OKOMCILGMIE>, IMessage, IEquatable<OKOMCILGMIE>, IDeepCloneable<OKOMCILGMIE>
{
	private static readonly MessageParser<OKOMCILGMIE> MMNJJHHIGGP = new MessageParser<OKOMCILGMIE>(() => new OKOMCILGMIE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PPLMNAMHELO> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PPLMNAMHELO.IDHIIDONIOL);

	private readonly RepeatedField<PPLMNAMHELO> LOMMLHFDEBO = new RepeatedField<PPLMNAMHELO>();

	[DebuggerNonUserCode]
	public static MessageParser<OKOMCILGMIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneWishCreateCharacterReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PPLMNAMHELO> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as OKOMCILGMIE);
	}

	[DebuggerNonUserCode]
	public OKOMCILGMIE Clone()
	{
		return new OKOMCILGMIE(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(OKOMCILGMIE FAGMGGJEEDO)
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
	public OKOMCILGMIE(OKOMCILGMIE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public OKOMCILGMIE()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(OKOMCILGMIE FAGMGGJEEDO)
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

	public override RepeatedField<PPLMNAMHELO> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
