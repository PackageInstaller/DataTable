using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class PGLMMMKOEPN : global::LINLNMOMNGG<FDNAAIBDMFK>, IMessage<PGLMMMKOEPN>, IMessage, IEquatable<PGLMMMKOEPN>, IDeepCloneable<PGLMMMKOEPN>
{
	private static readonly MessageParser<PGLMMMKOEPN> MMNJJHHIGGP = new MessageParser<PGLMMMKOEPN>(() => new PGLMMMKOEPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FDNAAIBDMFK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FDNAAIBDMFK.IDHIIDONIOL);

	private readonly RepeatedField<FDNAAIBDMFK> LOMMLHFDEBO = new RepeatedField<FDNAAIBDMFK>();

	[DebuggerNonUserCode]
	public static MessageParser<PGLMMMKOEPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StspDropReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FDNAAIBDMFK> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PGLMMMKOEPN);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public PGLMMMKOEPN(PGLMMMKOEPN FAGMGGJEEDO)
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
	public bool Equals(PGLMMMKOEPN FAGMGGJEEDO)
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
	public PGLMMMKOEPN()
	{
	}

	[DebuggerNonUserCode]
	public PGLMMMKOEPN Clone()
	{
		return new PGLMMMKOEPN(this);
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
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(PGLMMMKOEPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	public override RepeatedField<FDNAAIBDMFK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
