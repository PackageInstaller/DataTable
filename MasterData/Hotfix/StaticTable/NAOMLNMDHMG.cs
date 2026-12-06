using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NAOMLNMDHMG : global::LINLNMOMNGG<ACPGIPAFMEK>, IMessage<NAOMLNMDHMG>, IMessage, IEquatable<NAOMLNMDHMG>, IDeepCloneable<NAOMLNMDHMG>
{
	private static readonly MessageParser<NAOMLNMDHMG> MMNJJHHIGGP = new MessageParser<NAOMLNMDHMG>(() => new NAOMLNMDHMG());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<ACPGIPAFMEK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, ACPGIPAFMEK.IDHIIDONIOL);

	private readonly RepeatedField<ACPGIPAFMEK> LOMMLHFDEBO = new RepeatedField<ACPGIPAFMEK>();

	[DebuggerNonUserCode]
	public static MessageParser<NAOMLNMDHMG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyOutfitThemeGrpReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<ACPGIPAFMEK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<ACPGIPAFMEK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(NAOMLNMDHMG FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public NAOMLNMDHMG Clone()
	{
		return new NAOMLNMDHMG(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NAOMLNMDHMG);
	}

	[DebuggerNonUserCode]
	public NAOMLNMDHMG()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(NAOMLNMDHMG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
	public NAOMLNMDHMG(NAOMLNMDHMG FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
