using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOOHAGPOFKK : global::LINLNMOMNGG<CKIPKDBGHPH>, IMessage<JOOHAGPOFKK>, IMessage, IEquatable<JOOHAGPOFKK>, IDeepCloneable<JOOHAGPOFKK>
{
	private static readonly MessageParser<JOOHAGPOFKK> MMNJJHHIGGP = new MessageParser<JOOHAGPOFKK>(() => new JOOHAGPOFKK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<CKIPKDBGHPH> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, CKIPKDBGHPH.IDHIIDONIOL);

	private readonly RepeatedField<CKIPKDBGHPH> LOMMLHFDEBO = new RepeatedField<CKIPKDBGHPH>();

	[DebuggerNonUserCode]
	public static MessageParser<JOOHAGPOFKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimWeeklyAReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<CKIPKDBGHPH> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public void MergeFrom(JOOHAGPOFKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public JOOHAGPOFKK()
	{
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOOHAGPOFKK);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public JOOHAGPOFKK Clone()
	{
		return new JOOHAGPOFKK(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(JOOHAGPOFKK FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public JOOHAGPOFKK(JOOHAGPOFKK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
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

	public override RepeatedField<CKIPKDBGHPH> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
