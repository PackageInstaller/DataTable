using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JLFBJKKKNJD : global::LINLNMOMNGG<OAINEPKPGBH>, IMessage<JLFBJKKKNJD>, IMessage, IEquatable<JLFBJKKKNJD>, IDeepCloneable<JLFBJKKKNJD>
{
	private static readonly MessageParser<JLFBJKKKNJD> MMNJJHHIGGP = new MessageParser<JLFBJKKKNJD>(() => new JLFBJKKKNJD());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<OAINEPKPGBH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, OAINEPKPGBH.IDHIIDONIOL);

	private readonly RepeatedField<OAINEPKPGBH> LOMMLHFDEBO = new RepeatedField<OAINEPKPGBH>();

	[DebuggerNonUserCode]
	public static MessageParser<JLFBJKKKNJD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<OAINEPKPGBH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public bool Equals(JLFBJKKKNJD FAGMGGJEEDO)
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
	public JLFBJKKKNJD Clone()
	{
		return new JLFBJKKKNJD(this);
	}

	[DebuggerNonUserCode]
	public JLFBJKKKNJD(JLFBJKKKNJD FAGMGGJEEDO)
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

	public override RepeatedField<OAINEPKPGBH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JLFBJKKKNJD);
	}

	[DebuggerNonUserCode]
	public JLFBJKKKNJD()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JLFBJKKKNJD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
