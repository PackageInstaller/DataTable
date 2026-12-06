using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BehaviorDesigner.Runtime;

public sealed class TaskSerializationData : IMessage<TaskSerializationData>, IMessage, IEquatable<TaskSerializationData>, IDeepCloneable<TaskSerializationData>
{
	private static readonly MessageParser<TaskSerializationData> _parser = new MessageParser<TaskSerializationData>(() => new TaskSerializationData());

	private UnknownFieldSet _unknownFields;

	public const int Types_FieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_types_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> types_ = new RepeatedField<string>();

	public const int ParentIndexFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_parentIndex_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> parentIndex_ = new RepeatedField<int>();

	public const int StartIndexFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_startIndex_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> startIndex_ = new RepeatedField<int>();

	public const int VariableStartIndexFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_variableStartIndex_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> variableStartIndex_ = new RepeatedField<int>();

	public const int FieldSerializationDataFieldNumber = 5;

	private FieldSerializationData fieldSerializationData_;

	public const int JSONSerializationFieldNumber = 6;

	private string jSONSerialization_ = "";

	public const int VersionFieldNumber = 7;

	private string version_ = "";

	public const int BehaviorNameFieldNumber = 8;

	private string behaviorName_ = "";

	[DebuggerNonUserCode]
	public static MessageParser<TaskSerializationData> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => TaskSerializationDataReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public RepeatedField<string> Types_ => types_;

	[DebuggerNonUserCode]
	public RepeatedField<int> ParentIndex => parentIndex_;

	[DebuggerNonUserCode]
	public RepeatedField<int> StartIndex => startIndex_;

	[DebuggerNonUserCode]
	public RepeatedField<int> VariableStartIndex => variableStartIndex_;

	[DebuggerNonUserCode]
	public FieldSerializationData FieldSerializationData
	{
		get
		{
			return fieldSerializationData_;
		}
		set
		{
			fieldSerializationData_ = value;
		}
	}

	[DebuggerNonUserCode]
	public string JSONSerialization
	{
		get
		{
			return jSONSerialization_;
		}
		set
		{
			jSONSerialization_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string Version
	{
		get
		{
			return version_;
		}
		set
		{
			version_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public string BehaviorName
	{
		get
		{
			return behaviorName_;
		}
		set
		{
			behaviorName_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public TaskSerializationData()
	{
	}

	[DebuggerNonUserCode]
	public TaskSerializationData(TaskSerializationData other)
		: this()
	{
		types_ = other.types_.Clone();
		parentIndex_ = other.parentIndex_.Clone();
		startIndex_ = other.startIndex_.Clone();
		variableStartIndex_ = other.variableStartIndex_.Clone();
		fieldSerializationData_ = ((other.fieldSerializationData_ != null) ? other.fieldSerializationData_.Clone() : null);
		jSONSerialization_ = other.jSONSerialization_;
		version_ = other.version_;
		behaviorName_ = other.behaviorName_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	public TaskSerializationData Clone()
	{
		return new TaskSerializationData(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as TaskSerializationData);
	}

	[DebuggerNonUserCode]
	public bool Equals(TaskSerializationData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!types_.Equals(other.types_))
		{
			return false;
		}
		if (!parentIndex_.Equals(other.parentIndex_))
		{
			return false;
		}
		if (!startIndex_.Equals(other.startIndex_))
		{
			return false;
		}
		if (!variableStartIndex_.Equals(other.variableStartIndex_))
		{
			return false;
		}
		if (!object.Equals(FieldSerializationData, other.FieldSerializationData))
		{
			return false;
		}
		if (JSONSerialization != other.JSONSerialization)
		{
			return false;
		}
		if (Version != other.Version)
		{
			return false;
		}
		if (BehaviorName != other.BehaviorName)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= types_.GetHashCode();
		num ^= parentIndex_.GetHashCode();
		num ^= startIndex_.GetHashCode();
		num ^= variableStartIndex_.GetHashCode();
		if (fieldSerializationData_ != null)
		{
			num ^= FieldSerializationData.GetHashCode();
		}
		if (JSONSerialization.Length != 0)
		{
			num ^= JSONSerialization.GetHashCode();
		}
		if (Version.Length != 0)
		{
			num ^= Version.GetHashCode();
		}
		if (BehaviorName.Length != 0)
		{
			num ^= BehaviorName.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream output)
	{
		types_.WriteTo(output, _repeated_types_codec);
		parentIndex_.WriteTo(output, _repeated_parentIndex_codec);
		startIndex_.WriteTo(output, _repeated_startIndex_codec);
		variableStartIndex_.WriteTo(output, _repeated_variableStartIndex_codec);
		if (fieldSerializationData_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(FieldSerializationData);
		}
		if (JSONSerialization.Length != 0)
		{
			output.WriteRawTag(50);
			output.WriteString(JSONSerialization);
		}
		if (Version.Length != 0)
		{
			output.WriteRawTag(58);
			output.WriteString(Version);
		}
		if (BehaviorName.Length != 0)
		{
			output.WriteRawTag(66);
			output.WriteString(BehaviorName);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(output);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += types_.CalculateSize(_repeated_types_codec);
		num += parentIndex_.CalculateSize(_repeated_parentIndex_codec);
		num += startIndex_.CalculateSize(_repeated_startIndex_codec);
		num += variableStartIndex_.CalculateSize(_repeated_variableStartIndex_codec);
		if (fieldSerializationData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FieldSerializationData);
		}
		if (JSONSerialization.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(JSONSerialization);
		}
		if (Version.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Version);
		}
		if (BehaviorName.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(BehaviorName);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(TaskSerializationData other)
	{
		if (other == null)
		{
			return;
		}
		types_.Add(other.types_);
		parentIndex_.Add(other.parentIndex_);
		startIndex_.Add(other.startIndex_);
		variableStartIndex_.Add(other.variableStartIndex_);
		if (other.fieldSerializationData_ != null)
		{
			if (fieldSerializationData_ == null)
			{
				FieldSerializationData = new FieldSerializationData();
			}
			FieldSerializationData.MergeFrom(other.FieldSerializationData);
		}
		if (other.JSONSerialization.Length != 0)
		{
			JSONSerialization = other.JSONSerialization;
		}
		if (other.Version.Length != 0)
		{
			Version = other.Version;
		}
		if (other.BehaviorName.Length != 0)
		{
			BehaviorName = other.BehaviorName;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, input);
				break;
			case 10u:
				types_.AddEntriesFrom(input, _repeated_types_codec);
				break;
			case 16u:
			case 18u:
				parentIndex_.AddEntriesFrom(input, _repeated_parentIndex_codec);
				break;
			case 24u:
			case 26u:
				startIndex_.AddEntriesFrom(input, _repeated_startIndex_codec);
				break;
			case 32u:
			case 34u:
				variableStartIndex_.AddEntriesFrom(input, _repeated_variableStartIndex_codec);
				break;
			case 42u:
				if (fieldSerializationData_ == null)
				{
					FieldSerializationData = new FieldSerializationData();
				}
				input.ReadMessage(FieldSerializationData);
				break;
			case 50u:
				JSONSerialization = input.ReadString();
				break;
			case 58u:
				Version = input.ReadString();
				break;
			case 66u:
				BehaviorName = input.ReadString();
				break;
			}
		}
	}
}
