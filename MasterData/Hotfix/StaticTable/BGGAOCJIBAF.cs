using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BGGAOCJIBAF : global::LINLNMOMNGG<CAJBBCCDLMP>, IMessage<BGGAOCJIBAF>, IMessage, IEquatable<BGGAOCJIBAF>, IDeepCloneable<BGGAOCJIBAF>
{
	private static readonly MessageParser<BGGAOCJIBAF> MMNJJHHIGGP = new MessageParser<BGGAOCJIBAF>(() => new BGGAOCJIBAF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CAJBBCCDLMP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CAJBBCCDLMP.IDHIIDONIOL);

	private readonly RepeatedField<CAJBBCCDLMP> LOMMLHFDEBO = new RepeatedField<CAJBBCCDLMP>();

	[DebuggerNonUserCode]
	public static MessageParser<BGGAOCJIBAF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DaynightWeatherReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CAJBBCCDLMP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public BGGAOCJIBAF()
	{
	}

	[DebuggerNonUserCode]
	public BGGAOCJIBAF Clone()
	{
		return new BGGAOCJIBAF(this);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	public override RepeatedField<CAJBBCCDLMP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGGAOCJIBAF);
	}

	[DebuggerNonUserCode]
	public bool Equals(BGGAOCJIBAF FAGMGGJEEDO)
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
	public BGGAOCJIBAF(BGGAOCJIBAF FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BGGAOCJIBAF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}
}
