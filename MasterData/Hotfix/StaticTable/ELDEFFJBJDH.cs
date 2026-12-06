using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ELDEFFJBJDH : global::LINLNMOMNGG<PKHDEFPBLHN>, IMessage<ELDEFFJBJDH>, IMessage, IEquatable<ELDEFFJBJDH>, IDeepCloneable<ELDEFFJBJDH>
{
	private static readonly MessageParser<ELDEFFJBJDH> MMNJJHHIGGP = new MessageParser<ELDEFFJBJDH>(() => new ELDEFFJBJDH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PKHDEFPBLHN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PKHDEFPBLHN.IDHIIDONIOL);

	private readonly RepeatedField<PKHDEFPBLHN> LOMMLHFDEBO = new RepeatedField<PKHDEFPBLHN>();

	[DebuggerNonUserCode]
	public static MessageParser<ELDEFFJBJDH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ModPowerReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PKHDEFPBLHN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<PKHDEFPBLHN> GHMPEKMPECH()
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
	public ELDEFFJBJDH Clone()
	{
		return new ELDEFFJBJDH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(ELDEFFJBJDH FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ELDEFFJBJDH);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ELDEFFJBJDH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public ELDEFFJBJDH()
	{
	}

	[DebuggerNonUserCode]
	public ELDEFFJBJDH(ELDEFFJBJDH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}
}
