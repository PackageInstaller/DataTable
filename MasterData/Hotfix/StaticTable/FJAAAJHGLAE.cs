using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class FJAAAJHGLAE : global::LINLNMOMNGG<HLOANPBNJBE>, IMessage<FJAAAJHGLAE>, IMessage, IEquatable<FJAAAJHGLAE>, IDeepCloneable<FJAAAJHGLAE>
{
	private static readonly MessageParser<FJAAAJHGLAE> MMNJJHHIGGP = new MessageParser<FJAAAJHGLAE>(() => new FJAAAJHGLAE());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<HLOANPBNJBE> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, HLOANPBNJBE.IDHIIDONIOL);

	private readonly RepeatedField<HLOANPBNJBE> LOMMLHFDEBO = new RepeatedField<HLOANPBNJBE>();

	[DebuggerNonUserCode]
	public static MessageParser<FJAAAJHGLAE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RichmanEventLandReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<HLOANPBNJBE> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<HLOANPBNJBE> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public FJAAAJHGLAE(FJAAAJHGLAE FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public FJAAAJHGLAE Clone()
	{
		return new FJAAAJHGLAE(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJAAAJHGLAE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(FJAAAJHGLAE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(FJAAAJHGLAE FAGMGGJEEDO)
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
	public FJAAAJHGLAE()
	{
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
