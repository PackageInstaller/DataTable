using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class DJOLHHMOOHK : global::LINLNMOMNGG<AIGPGMOFHLN>, IMessage<DJOLHHMOOHK>, IMessage, IEquatable<DJOLHHMOOHK>, IDeepCloneable<DJOLHHMOOHK>
{
	private static readonly MessageParser<DJOLHHMOOHK> MMNJJHHIGGP = new MessageParser<DJOLHHMOOHK>(() => new DJOLHHMOOHK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AIGPGMOFHLN> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AIGPGMOFHLN.IDHIIDONIOL);

	private readonly RepeatedField<AIGPGMOFHLN> LOMMLHFDEBO = new RepeatedField<AIGPGMOFHLN>();

	[DebuggerNonUserCode]
	public static MessageParser<DJOLHHMOOHK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyHandmadeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AIGPGMOFHLN> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(DJOLHHMOOHK FAGMGGJEEDO)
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
	public DJOLHHMOOHK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DJOLHHMOOHK);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(DJOLHHMOOHK FAGMGGJEEDO)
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
	public DJOLHHMOOHK(DJOLHHMOOHK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<AIGPGMOFHLN> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public DJOLHHMOOHK Clone()
	{
		return new DJOLHHMOOHK(this);
	}
}
