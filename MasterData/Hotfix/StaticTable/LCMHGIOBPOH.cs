using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LCMHGIOBPOH : global::LINLNMOMNGG<FENHIAIDINA>, IMessage<LCMHGIOBPOH>, IMessage, IEquatable<LCMHGIOBPOH>, IDeepCloneable<LCMHGIOBPOH>
{
	private static readonly MessageParser<LCMHGIOBPOH> MMNJJHHIGGP = new MessageParser<LCMHGIOBPOH>(() => new LCMHGIOBPOH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FENHIAIDINA> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FENHIAIDINA.IDHIIDONIOL);

	private readonly RepeatedField<FENHIAIDINA> LOMMLHFDEBO = new RepeatedField<FENHIAIDINA>();

	[DebuggerNonUserCode]
	public static MessageParser<LCMHGIOBPOH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageSpecialCameraReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FENHIAIDINA> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FENHIAIDINA> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LCMHGIOBPOH(LCMHGIOBPOH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public LCMHGIOBPOH()
	{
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LCMHGIOBPOH);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LCMHGIOBPOH Clone()
	{
		return new LCMHGIOBPOH(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LCMHGIOBPOH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public bool Equals(LCMHGIOBPOH FAGMGGJEEDO)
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
}
