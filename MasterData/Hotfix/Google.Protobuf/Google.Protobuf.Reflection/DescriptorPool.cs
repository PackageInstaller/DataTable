using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Google.Protobuf.Reflection;

internal sealed class DescriptorPool : Object
{
	private readonly IDictionary<string, IDescriptor> descriptorsByName = (IDictionary<string, IDescriptor>)(object)new Dictionary<string, IDescriptor>();

	private readonly IDictionary<ObjectIntPair<IDescriptor>, FieldDescriptor> fieldsByNumber = (IDictionary<ObjectIntPair<IDescriptor>, FieldDescriptor>)(object)new Dictionary<ObjectIntPair<IDescriptor>, FieldDescriptor>();

	private readonly IDictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor> enumValuesByNumber = (IDictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor>)(object)new Dictionary<ObjectIntPair<IDescriptor>, EnumValueDescriptor>();

	private readonly HashSet<FileDescriptor> dependencies;

	private static readonly Regex ValidationRegex = new Regex("^[_A-Za-z][_A-Za-z0-9]*$", FrameworkPortability.CompiledRegexWhereAvailable);

	internal DescriptorPool(IEnumerable<FileDescriptor> dependencyFiles)
	{
		dependencies = new HashSet<FileDescriptor>();
		IEnumerator<FileDescriptor> enumerator = dependencyFiles.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FileDescriptor current = enumerator.Current;
				dependencies.Add(current);
				ImportPublicDependencies(current);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
		enumerator = dependencyFiles.GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FileDescriptor current2 = enumerator.Current;
				AddPackage(current2.Package, current2);
			}
		}
		finally
		{
			if (enumerator != null)
			{
				((IDisposable)enumerator).Dispose();
			}
		}
	}

	private void ImportPublicDependencies(FileDescriptor file)
	{
		IEnumerator<FileDescriptor> enumerator = ((IEnumerable<FileDescriptor>)(object)file.PublicDependencies).GetEnumerator();
		try
		{
			while (((IEnumerator)enumerator).MoveNext())
			{
				FileDescriptor current = enumerator.Current;
				if (dependencies.Add(current))
				{
					ImportPublicDependencies(current);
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
	}

	internal T FindSymbol<T>(string fullName) where T : class
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		IDescriptor descriptor = default;
		descriptorsByName.TryGetValue(fullName, ref descriptor);
		if (descriptor is T result)
		{
			return result;
		}
		Enumerator<FileDescriptor> enumerator = dependencies.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				enumerator.Current.DescriptorPool.descriptorsByName.TryGetValue(fullName, ref descriptor);
				if (descriptor is T result2)
				{
					return result2;
				}
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
		return null;
	}

	internal void AddPackage(string fullName, FileDescriptor file)
	{
		int num = fullName.LastIndexOf('.');
		string text;
		if (num != -1)
		{
			AddPackage(fullName.Substring(0, num), file);
			text = fullName.Substring(num + 1);
		}
		else
		{
			text = fullName;
		}
		IDescriptor descriptor = default;
		if (descriptorsByName.TryGetValue(fullName, ref descriptor) && !(descriptor is PackageDescriptor))
		{
			throw new DescriptorValidationException(file, String.Concat((string[])(object)new String[5]
			{
				"\"",
				text,
				"\" is already defined (as something other than a package) in file \"",
				descriptor.File.Name,
				"\"."
			}));
		}
		descriptorsByName[fullName] = new PackageDescriptor(text, fullName, file);
	}

	internal void AddSymbol(IDescriptor descriptor)
	{
		ValidateSymbolName(descriptor);
		string fullName = descriptor.FullName;
		IDescriptor descriptor2 = default;
		if (descriptorsByName.TryGetValue(fullName, ref descriptor2))
		{
			int num = fullName.LastIndexOf('.');
			string description;
			if (descriptor.File != descriptor2.File)
			{
				description = String.Concat((string[])(object)new String[5]
				{
					"\"",
					fullName,
					"\" is already defined in file \"",
					descriptor2.File.Name,
					"\"."
				});
			}
			else
			{
				description = ((num != -1) ? String.Concat((string[])(object)new String[5]
				{
					"\"",
					fullName.Substring(num + 1),
					"\" is already defined in \"",
					fullName.Substring(0, num),
					"\"."
				}) : String.Concat("\"", fullName, "\" is already defined."));
			}
			throw new DescriptorValidationException(descriptor, description);
		}
		descriptorsByName[fullName] = descriptor;
	}

	private static void ValidateSymbolName(IDescriptor descriptor)
	{
		if (descriptor.Name == "")
		{
			throw new DescriptorValidationException(descriptor, "Missing name.");
		}
		if (!ValidationRegex.IsMatch(descriptor.Name))
		{
			throw new DescriptorValidationException(descriptor, String.Concat("\"", descriptor.Name, "\" is not a valid identifier."));
		}
	}

	internal FieldDescriptor FindFieldByNumber(MessageDescriptor messageDescriptor, int number)
	{
		FieldDescriptor result = default;
		fieldsByNumber.TryGetValue(new ObjectIntPair<IDescriptor>(messageDescriptor, number), ref result);
		return result;
	}

	internal EnumValueDescriptor FindEnumValueByNumber(EnumDescriptor enumDescriptor, int number)
	{
		EnumValueDescriptor result = default;
		enumValuesByNumber.TryGetValue(new ObjectIntPair<IDescriptor>(enumDescriptor, number), ref result);
		return result;
	}

	internal unsafe void AddFieldByNumber(FieldDescriptor field)
	{
		ObjectIntPair<IDescriptor> objectIntPair = new ObjectIntPair<IDescriptor>(field.Proto.HasExtendee ? field.ExtendeeType : field.ContainingType, field.FieldNumber);
		FieldDescriptor fieldDescriptor = default;
		if (fieldsByNumber.TryGetValue(objectIntPair, ref fieldDescriptor))
		{
			String[] array = new String[7]
			{
				"Field number ",
				default,
				default,
				default,
				default,
				default,
				default
			};
			int fieldNumber = field.FieldNumber;
			array[1] = ((Int32*)(&fieldNumber))->ToString();
			array[2] = "has already been used in \"";
			array[3] = field.ContainingType.FullName;
			array[4] = "\" by field \"";
			array[5] = fieldDescriptor.Name;
			array[6] = "\".";
			throw new DescriptorValidationException(field, String.Concat((string[])(object)array));
		}
		fieldsByNumber[objectIntPair] = field;
	}

	internal void AddEnumValueByNumber(EnumValueDescriptor enumValue)
	{
		ObjectIntPair<IDescriptor> objectIntPair = new ObjectIntPair<IDescriptor>(enumValue.EnumDescriptor, enumValue.Number);
		if (!enumValuesByNumber.ContainsKey(objectIntPair))
		{
			enumValuesByNumber[objectIntPair] = enumValue;
		}
	}

	internal IDescriptor LookupSymbol(string name, IDescriptor relativeTo)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		IDescriptor descriptor;
		if (name.StartsWith("."))
		{
			descriptor = FindSymbol<IDescriptor>(name.Substring(1));
		}
		else
		{
			int num = name.IndexOf('.');
			string text = ((num == -1) ? name : name.Substring(0, num));
			StringBuilder val = new StringBuilder(relativeTo.FullName);
			while (true)
			{
				int num2 = ((Object)val).ToString().LastIndexOf(".");
				if (num2 == -1)
				{
					descriptor = FindSymbol<IDescriptor>(name);
					break;
				}
				val.Length = num2 + 1;
				val.Append(text);
				descriptor = FindSymbol<IDescriptor>(((Object)val).ToString());
				if (descriptor != null)
				{
					if (num != -1)
					{
						val.Length = num2 + 1;
						val.Append(name);
						descriptor = FindSymbol<IDescriptor>(((Object)val).ToString());
					}
					break;
				}
				val.Length = num2;
			}
		}
		if (descriptor == null)
		{
			throw new DescriptorValidationException(relativeTo, String.Concat("\"", name, "\" is not defined."));
		}
		return descriptor;
	}

	static DescriptorPool()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Expected Obj, but got Unknown
	}
}
