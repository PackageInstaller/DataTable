using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BFBPJNBIDBO : global::LINLNMOMNGG<DOGNJHDGKKA>, IMessage<BFBPJNBIDBO>, IMessage, IEquatable<BFBPJNBIDBO>, IDeepCloneable<BFBPJNBIDBO>
{
	private static readonly MessageParser<BFBPJNBIDBO> MMNJJHHIGGP = new MessageParser<BFBPJNBIDBO>(() => new BFBPJNBIDBO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<DOGNJHDGKKA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, DOGNJHDGKKA.IDHIIDONIOL);

	private readonly RepeatedField<DOGNJHDGKKA> LOMMLHFDEBO = new RepeatedField<DOGNJHDGKKA>();

	[DebuggerNonUserCode]
	public static MessageParser<BFBPJNBIDBO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EntryPropertLevelReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<DOGNJHDGKKA> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BFBPJNBIDBO);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BFBPJNBIDBO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<DOGNJHDGKKA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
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
	public BFBPJNBIDBO Clone()
	{
		return new BFBPJNBIDBO(this);
	}

	[DebuggerNonUserCode]
	public BFBPJNBIDBO()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BFBPJNBIDBO FAGMGGJEEDO)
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
	public BFBPJNBIDBO(BFBPJNBIDBO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
