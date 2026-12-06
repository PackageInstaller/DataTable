using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ODAMJBBOGIN : global::LINLNMOMNGG<PLAEIHKBBMJ>, IMessage<ODAMJBBOGIN>, IMessage, IEquatable<ODAMJBBOGIN>, IDeepCloneable<ODAMJBBOGIN>
{
	private static readonly MessageParser<ODAMJBBOGIN> MMNJJHHIGGP = new MessageParser<ODAMJBBOGIN>(() => new ODAMJBBOGIN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<PLAEIHKBBMJ> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, PLAEIHKBBMJ.IDHIIDONIOL);

	private readonly RepeatedField<PLAEIHKBBMJ> LOMMLHFDEBO = new RepeatedField<PLAEIHKBBMJ>();

	[DebuggerNonUserCode]
	public static MessageParser<ODAMJBBOGIN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovHeroGradeReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<PLAEIHKBBMJ> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public ODAMJBBOGIN Clone()
	{
		return new ODAMJBBOGIN(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ODAMJBBOGIN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<PLAEIHKBBMJ> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public bool Equals(ODAMJBBOGIN FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODAMJBBOGIN);
	}

	[DebuggerNonUserCode]
	public ODAMJBBOGIN()
	{
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ODAMJBBOGIN(ODAMJBBOGIN FAGMGGJEEDO)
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
}
