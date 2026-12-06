using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PEJPNGDJLBH : global::LINLNMOMNGG<KGHLEDCLKFP>, IMessage<PEJPNGDJLBH>, IMessage, IEquatable<PEJPNGDJLBH>, IDeepCloneable<PEJPNGDJLBH>
{
	private static readonly MessageParser<PEJPNGDJLBH> MMNJJHHIGGP = new MessageParser<PEJPNGDJLBH>(() => new PEJPNGDJLBH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<KGHLEDCLKFP> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, KGHLEDCLKFP.IDHIIDONIOL);

	private readonly RepeatedField<KGHLEDCLKFP> LOMMLHFDEBO = new RepeatedField<KGHLEDCLKFP>();

	[DebuggerNonUserCode]
	public static MessageParser<PEJPNGDJLBH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => InfrastructureLevelReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<KGHLEDCLKFP> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public PEJPNGDJLBH Clone()
	{
		return new PEJPNGDJLBH(this);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PEJPNGDJLBH FAGMGGJEEDO)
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

	public override RepeatedField<KGHLEDCLKFP> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public PEJPNGDJLBH()
	{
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
	public bool Equals(PEJPNGDJLBH FAGMGGJEEDO)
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
	public PEJPNGDJLBH(PEJPNGDJLBH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PEJPNGDJLBH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
