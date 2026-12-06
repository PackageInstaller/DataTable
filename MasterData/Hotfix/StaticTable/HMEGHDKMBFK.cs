using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HMEGHDKMBFK : global::LINLNMOMNGG<FHGMICDNFKD>, IMessage<HMEGHDKMBFK>, IMessage, IEquatable<HMEGHDKMBFK>, IDeepCloneable<HMEGHDKMBFK>
{
	private static readonly MessageParser<HMEGHDKMBFK> MMNJJHHIGGP = new MessageParser<HMEGHDKMBFK>(() => new HMEGHDKMBFK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FHGMICDNFKD> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FHGMICDNFKD.IDHIIDONIOL);

	private readonly RepeatedField<FHGMICDNFKD> LOMMLHFDEBO = new RepeatedField<FHGMICDNFKD>();

	[DebuggerNonUserCode]
	public static MessageParser<HMEGHDKMBFK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => KittycafePlayerReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FHGMICDNFKD> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(HMEGHDKMBFK FAGMGGJEEDO)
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
	public HMEGHDKMBFK Clone()
	{
		return new HMEGHDKMBFK(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMEGHDKMBFK);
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
	public HMEGHDKMBFK(HMEGHDKMBFK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HMEGHDKMBFK FAGMGGJEEDO)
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
	public HMEGHDKMBFK()
	{
	}

	public override RepeatedField<FHGMICDNFKD> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
