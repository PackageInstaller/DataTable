using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Google.Protobuf.WellKnownTypes;

public sealed class FieldMask : Object, IMessage<FieldMask>, IMessage, IEquatable<FieldMask>, IDeepCloneable<FieldMask>, IBufferMessage, ICustomDiagnosticMessage
{
	public sealed class MergeOptions : Object
	{
		public bool ReplaceMessageFields { get; set; }

		public bool ReplaceRepeatedFields { get; set; }

		public bool ReplacePrimitiveFields { get; set; }

		public MergeOptions()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	private static readonly MessageParser<FieldMask> _parser = new MessageParser<FieldMask>(() => new FieldMask());

	private UnknownFieldSet _unknownFields;

	public const int PathsFieldNumber = 1;

	private static readonly FieldCodec<string> _repeated_paths_codec = FieldCodec.ForString(10u);

	private readonly RepeatedField<string> paths_ = new RepeatedField<string>();

	private const char FIELD_PATH_SEPARATOR = ',';

	private const char FIELD_SEPARATOR_REGEX = '.';

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FieldMask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => FieldMaskReflection.Descriptor.MessageTypes[0];

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> Paths => paths_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldMask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldMask(FieldMask other)
		: this()
	{
		paths_ = other.paths_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FieldMask Clone()
	{
		return new FieldMask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FieldMask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FieldMask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!paths_.Equals(other.paths_))
		{
			return false;
		}
		return Object.Equals((object)_unknownFields, (object)other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= ((Object)paths_).GetHashCode();
		if (_unknownFields != null)
		{
			num ^= ((Object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return String.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		paths_.WriteTo(ref output, _repeated_paths_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += paths_.CalculateSize(_repeated_paths_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FieldMask other)
	{
		if (other != null)
		{
			paths_.Add(other.paths_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				paths_.AddEntriesFrom(ref input, _repeated_paths_codec);
			}
		}
	}

	internal static string ToJson(IList<string> paths, bool diagnosticOnly)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		string text = Enumerable.FirstOrDefault<string>((IEnumerable<string>)(object)paths, (Func<string, bool>)((string p) => !IsPathValid(p)));
		if (text == null)
		{
			StringWriter val = new StringWriter();
			JsonFormatter.WriteString((TextWriter)val, String.Join(",", Enumerable.Select<string, string>((IEnumerable<string>)(object)paths, (Func<string, string>)JsonFormatter.ToJsonName)));
			return ((Object)val).ToString();
		}
		if (diagnosticOnly)
		{
			StringWriter val2 = new StringWriter();
			((TextWriter)val2).Write("{ \"@warning\": \"Invalid FieldMask\", \"paths\": ");
			JsonFormatter.Default.WriteList((TextWriter)(object)val2, (IList)paths);
			((TextWriter)val2).Write(" }");
			return ((Object)val2).ToString();
		}
		throw new InvalidOperationException(String.Concat("Invalid field mask to be converted to JSON: ", text));
	}

	public string ToDiagnosticString()
	{
		return ToJson(Paths, diagnosticOnly: true);
	}

	public static FieldMask FromString(string value)
	{
		return FromStringEnumerable<Empty>((IEnumerable<string>)(object)new List<string>((IEnumerable<string>)(object)value.Split((char[])(object)new Char[1] { (Char)44 })));
	}

	public static FieldMask FromString<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(string value) where T : IMessage
	{
		return FromStringEnumerable<T>((IEnumerable<string>)(object)new List<string>((IEnumerable<string>)(object)value.Split((char[])(object)new Char[1] { (Char)44 })));
	}

	public static FieldMask FromStringEnumerable<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(IEnumerable<string> paths) where T : IMessage
	{
		FieldMask fieldMask = new FieldMask();
		IEnumerator<string> enumerator = paths.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				string current = enumerator.Current;
				if (current.Length != 0)
				{
					if (typeof(T) != typeof(Empty) && !IsValid<T>(current))
					{
						Type typeFromHandle = typeof(T);
						throw new InvalidProtocolBufferException(String.Concat(current, " is not a valid path for ", (typeFromHandle != null) ? ((Object)typeFromHandle).ToString() : null));
					}
					fieldMask.Paths.Add(current);
				}
			}
			return fieldMask;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	public static FieldMask FromFieldNumbers<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(params int[] fieldNumbers) where T : IMessage
	{
		return FromFieldNumbers<T>((IEnumerable<int>)(object)fieldNumbers);
	}

	public static FieldMask FromFieldNumbers<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(IEnumerable<int> fieldNumbers) where T : IMessage
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		MessageDescriptor descriptor = Activator.CreateInstance<T>().Descriptor;
		FieldMask fieldMask = new FieldMask();
		IEnumerator<int> enumerator = fieldNumbers.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				int current = enumerator.Current;
				FieldDescriptor fieldDescriptor = descriptor.FindFieldByNumber(current);
				if (fieldDescriptor == null)
				{
					throw new ArgumentNullException(String.Format("{0} is not a valid field number for {1}", (object)current, (object)descriptor.Name));
				}
				fieldMask.Paths.Add(fieldDescriptor.Name);
			}
			return fieldMask;
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private static bool IsPathValid(string input)
	{
		for (int i = 0; i < input.Length; i++)
		{
			char c = input[i];
			if (c >= 'A' && c <= 'Z')
			{
				return false;
			}
			if (c == '_' && i < input.Length - 1)
			{
				char c2 = input[i + 1];
				if (c2 < 'a' || c2 > 'z')
				{
					return false;
				}
			}
		}
		return true;
	}

	public static bool IsValid<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(FieldMask fieldMask) where T : IMessage
	{
		return IsValid(Activator.CreateInstance<T>().Descriptor, fieldMask);
	}

	public static bool IsValid(MessageDescriptor descriptor, FieldMask fieldMask)
	{
		IEnumerator<string> enumerator = fieldMask.Paths.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				string current = enumerator.Current;
				if (!IsValid(descriptor, current))
				{
					return false;
				}
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return true;
	}

	public static bool IsValid<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)] T>(string path) where T : IMessage
	{
		return IsValid(Activator.CreateInstance<T>().Descriptor, path);
	}

	public static bool IsValid(MessageDescriptor descriptor, string path)
	{
		string[] array = path.Split((char[])(object)new Char[1] { (Char)46 });
		if (array.Length == 0)
		{
			return false;
		}
		string[] array2 = array;
		foreach (string name in array2)
		{
			FieldDescriptor fieldDescriptor = descriptor?.FindFieldByName(name);
			if (fieldDescriptor == null)
			{
				return false;
			}
			descriptor = ((fieldDescriptor.IsRepeated || fieldDescriptor.FieldType != FieldType.Message) ? null : fieldDescriptor.MessageType);
		}
		return true;
	}

	public FieldMask Normalize()
	{
		return new FieldMaskTree(this).ToFieldMask();
	}

	public FieldMask Union(params FieldMask[] otherMasks)
	{
		FieldMaskTree fieldMaskTree = new FieldMaskTree(this);
		foreach (FieldMask mask in otherMasks)
		{
			fieldMaskTree.MergeFromFieldMask(mask);
		}
		return fieldMaskTree.ToFieldMask();
	}

	public FieldMask Intersection(FieldMask additionalMask)
	{
		FieldMaskTree fieldMaskTree = new FieldMaskTree(this);
		FieldMaskTree fieldMaskTree2 = new FieldMaskTree();
		IEnumerator<string> enumerator = additionalMask.Paths.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				string current = enumerator.Current;
				fieldMaskTree.IntersectFieldPath(current, fieldMaskTree2);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		return fieldMaskTree2.ToFieldMask();
	}

	public void Merge(IMessage source, IMessage destination, MergeOptions options)
	{
		new FieldMaskTree(this).Merge(source, destination, options);
	}

	public void Merge(IMessage source, IMessage destination)
	{
		Merge(source, destination, new MergeOptions());
	}
}
