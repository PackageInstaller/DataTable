using System;
using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class FileOptions : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public enum OptimizeMode
	{
		[ProtoEnum(Name = "SPEED")]
		Speed = 1,
		[ProtoEnum(Name = "CODE_SIZE")]
		CodeSize,
		[ProtoEnum(Name = "LITE_RUNTIME")]
		LiteRuntime
	}

	private IExtension __pbn__extensionData;

	private string __pbn__javaPackage;

	private string __pbn__javaOuterClassname;

	private bool? __pbn__javaMultipleFiles;

	private bool? __pbn__javaGenerateEqualsAndHash;

	private bool? __pbn__javaStringCheckUtf8;

	private OptimizeMode? __pbn__optimizeFor;

	private string __pbn__goPackage;

	private bool? __pbn__ccGenericServices;

	private bool? __pbn__javaGenericServices;

	private bool? __pbn__pyGenericServices;

	private bool? __pbn__phpGenericServices;

	private bool? __pbn__deprecated;

	private bool? __pbn__ccEnableArenas;

	private string __pbn__objcClassPrefix;

	private string __pbn__csharpNamespace;

	private string __pbn__swiftPrefix;

	private string __pbn__phpClassPrefix;

	private string __pbn__phpNamespace;

	private string __pbn__phpMetadataNamespace;

	private string __pbn__rubyPackage;

	[ProtoMember(1, Name = "java_package")]
	[DefaultValue("")]
	public string javaPackage
	{
		get
		{
			return __pbn__javaPackage ?? "";
		}
		set
		{
			__pbn__javaPackage = value;
		}
	}

	[ProtoMember(8, Name = "java_outer_classname")]
	[DefaultValue("")]
	public string javaOuterClassname
	{
		get
		{
			return __pbn__javaOuterClassname ?? "";
		}
		set
		{
			__pbn__javaOuterClassname = value;
		}
	}

	[ProtoMember(10, Name = "java_multiple_files")]
	[DefaultValue(false)]
	public bool javaMultipleFiles
	{
		get
		{
			return __pbn__javaMultipleFiles == true;
		}
		set
		{
			__pbn__javaMultipleFiles = value;
		}
	}

	[ProtoMember(20, Name = "java_generate_equals_and_hash")]
	[Obsolete]
	public bool javaGenerateEqualsAndHash
	{
		get
		{
			return __pbn__javaGenerateEqualsAndHash == true;
		}
		set
		{
			__pbn__javaGenerateEqualsAndHash = value;
		}
	}

	[ProtoMember(27, Name = "java_string_check_utf8")]
	[DefaultValue(false)]
	public bool javaStringCheckUtf8
	{
		get
		{
			return __pbn__javaStringCheckUtf8 == true;
		}
		set
		{
			__pbn__javaStringCheckUtf8 = value;
		}
	}

	[ProtoMember(9, Name = "optimize_for")]
	[DefaultValue(OptimizeMode.Speed)]
	public OptimizeMode optimizeFor
	{
		get
		{
			return __pbn__optimizeFor ?? OptimizeMode.Speed;
		}
		set
		{
			__pbn__optimizeFor = value;
		}
	}

	[ProtoMember(11, Name = "go_package")]
	[DefaultValue("")]
	public string goPackage
	{
		get
		{
			return __pbn__goPackage ?? "";
		}
		set
		{
			__pbn__goPackage = value;
		}
	}

	[ProtoMember(16, Name = "cc_generic_services")]
	[DefaultValue(false)]
	public bool ccGenericServices
	{
		get
		{
			return __pbn__ccGenericServices == true;
		}
		set
		{
			__pbn__ccGenericServices = value;
		}
	}

	[ProtoMember(17, Name = "java_generic_services")]
	[DefaultValue(false)]
	public bool javaGenericServices
	{
		get
		{
			return __pbn__javaGenericServices == true;
		}
		set
		{
			__pbn__javaGenericServices = value;
		}
	}

	[ProtoMember(18, Name = "py_generic_services")]
	[DefaultValue(false)]
	public bool pyGenericServices
	{
		get
		{
			return __pbn__pyGenericServices == true;
		}
		set
		{
			__pbn__pyGenericServices = value;
		}
	}

	[ProtoMember(42, Name = "php_generic_services")]
	[DefaultValue(false)]
	public bool phpGenericServices
	{
		get
		{
			return __pbn__phpGenericServices == true;
		}
		set
		{
			__pbn__phpGenericServices = value;
		}
	}

	[ProtoMember(23, Name = "deprecated")]
	[DefaultValue(false)]
	public bool deprecated
	{
		get
		{
			return __pbn__deprecated == true;
		}
		set
		{
			__pbn__deprecated = value;
		}
	}

	[ProtoMember(31, Name = "cc_enable_arenas")]
	[DefaultValue(false)]
	public bool ccEnableArenas
	{
		get
		{
			return __pbn__ccEnableArenas == true;
		}
		set
		{
			__pbn__ccEnableArenas = value;
		}
	}

	[ProtoMember(36, Name = "objc_class_prefix")]
	[DefaultValue("")]
	public string objcClassPrefix
	{
		get
		{
			return __pbn__objcClassPrefix ?? "";
		}
		set
		{
			__pbn__objcClassPrefix = value;
		}
	}

	[ProtoMember(37, Name = "csharp_namespace")]
	[DefaultValue("")]
	public string csharpNamespace
	{
		get
		{
			return __pbn__csharpNamespace ?? "";
		}
		set
		{
			__pbn__csharpNamespace = value;
		}
	}

	[ProtoMember(39, Name = "swift_prefix")]
	[DefaultValue("")]
	public string swiftPrefix
	{
		get
		{
			return __pbn__swiftPrefix ?? "";
		}
		set
		{
			__pbn__swiftPrefix = value;
		}
	}

	[ProtoMember(40, Name = "php_class_prefix")]
	[DefaultValue("")]
	public string phpClassPrefix
	{
		get
		{
			return __pbn__phpClassPrefix ?? "";
		}
		set
		{
			__pbn__phpClassPrefix = value;
		}
	}

	[ProtoMember(41, Name = "php_namespace")]
	[DefaultValue("")]
	public string phpNamespace
	{
		get
		{
			return __pbn__phpNamespace ?? "";
		}
		set
		{
			__pbn__phpNamespace = value;
		}
	}

	[ProtoMember(44, Name = "php_metadata_namespace")]
	[DefaultValue("")]
	public string phpMetadataNamespace
	{
		get
		{
			return __pbn__phpMetadataNamespace ?? "";
		}
		set
		{
			__pbn__phpMetadataNamespace = value;
		}
	}

	[ProtoMember(45, Name = "ruby_package")]
	[DefaultValue("")]
	public string rubyPackage
	{
		get
		{
			return __pbn__rubyPackage ?? "";
		}
		set
		{
			__pbn__rubyPackage = value;
		}
	}

	[ProtoMember(999, Name = "uninterpreted_option")]
	public List<UninterpretedOption> uninterpretedOptions { get; } = new List<UninterpretedOption>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetJavaPackage(string javaPackage)
	{
		if (!ProtoPoolBase.CheckDefault(javaPackage))
		{
			this.javaPackage = javaPackage;
		}
	}

	public bool ShouldSerializeJavaPackage()
	{
		return __pbn__javaPackage != null;
	}

	public void ResetJavaPackage()
	{
		__pbn__javaPackage = null;
	}

	public void SetJavaOuterClassname(string javaOuterClassname)
	{
		if (!ProtoPoolBase.CheckDefault(javaOuterClassname))
		{
			this.javaOuterClassname = javaOuterClassname;
		}
	}

	public bool ShouldSerializeJavaOuterClassname()
	{
		return __pbn__javaOuterClassname != null;
	}

	public void ResetJavaOuterClassname()
	{
		__pbn__javaOuterClassname = null;
	}

	public void SetJavaMultipleFiles(bool javaMultipleFiles)
	{
		if (!ProtoPoolBase.CheckDefault(javaMultipleFiles))
		{
			this.javaMultipleFiles = javaMultipleFiles;
		}
	}

	public bool ShouldSerializeJavaMultipleFiles()
	{
		return __pbn__javaMultipleFiles.HasValue;
	}

	public void ResetJavaMultipleFiles()
	{
		__pbn__javaMultipleFiles = null;
	}

	public void SetJavaGenerateEqualsAndHash(bool javaGenerateEqualsAndHash)
	{
		if (!ProtoPoolBase.CheckDefault(javaGenerateEqualsAndHash))
		{
			this.javaGenerateEqualsAndHash = javaGenerateEqualsAndHash;
		}
	}

	public bool ShouldSerializeJavaGenerateEqualsAndHash()
	{
		return __pbn__javaGenerateEqualsAndHash.HasValue;
	}

	public void ResetJavaGenerateEqualsAndHash()
	{
		__pbn__javaGenerateEqualsAndHash = null;
	}

	public void SetJavaStringCheckUtf8(bool javaStringCheckUtf8)
	{
		if (!ProtoPoolBase.CheckDefault(javaStringCheckUtf8))
		{
			this.javaStringCheckUtf8 = javaStringCheckUtf8;
		}
	}

	public bool ShouldSerializeJavaStringCheckUtf8()
	{
		return __pbn__javaStringCheckUtf8.HasValue;
	}

	public void ResetJavaStringCheckUtf8()
	{
		__pbn__javaStringCheckUtf8 = null;
	}

	public void SetOptimizeFor(OptimizeMode optimizeFor)
	{
		if (!ProtoPoolBase.CheckDefault(in optimizeFor))
		{
			this.optimizeFor = optimizeFor;
		}
	}

	public bool ShouldSerializeOptimizeFor()
	{
		return __pbn__optimizeFor.HasValue;
	}

	public void ResetOptimizeFor()
	{
		__pbn__optimizeFor = null;
	}

	public void SetGoPackage(string goPackage)
	{
		if (!ProtoPoolBase.CheckDefault(goPackage))
		{
			this.goPackage = goPackage;
		}
	}

	public bool ShouldSerializeGoPackage()
	{
		return __pbn__goPackage != null;
	}

	public void ResetGoPackage()
	{
		__pbn__goPackage = null;
	}

	public void SetCcGenericServices(bool ccGenericServices)
	{
		if (!ProtoPoolBase.CheckDefault(ccGenericServices))
		{
			this.ccGenericServices = ccGenericServices;
		}
	}

	public bool ShouldSerializeCcGenericServices()
	{
		return __pbn__ccGenericServices.HasValue;
	}

	public void ResetCcGenericServices()
	{
		__pbn__ccGenericServices = null;
	}

	public void SetJavaGenericServices(bool javaGenericServices)
	{
		if (!ProtoPoolBase.CheckDefault(javaGenericServices))
		{
			this.javaGenericServices = javaGenericServices;
		}
	}

	public bool ShouldSerializeJavaGenericServices()
	{
		return __pbn__javaGenericServices.HasValue;
	}

	public void ResetJavaGenericServices()
	{
		__pbn__javaGenericServices = null;
	}

	public void SetPyGenericServices(bool pyGenericServices)
	{
		if (!ProtoPoolBase.CheckDefault(pyGenericServices))
		{
			this.pyGenericServices = pyGenericServices;
		}
	}

	public bool ShouldSerializePyGenericServices()
	{
		return __pbn__pyGenericServices.HasValue;
	}

	public void ResetPyGenericServices()
	{
		__pbn__pyGenericServices = null;
	}

	public void SetPhpGenericServices(bool phpGenericServices)
	{
		if (!ProtoPoolBase.CheckDefault(phpGenericServices))
		{
			this.phpGenericServices = phpGenericServices;
		}
	}

	public bool ShouldSerializePhpGenericServices()
	{
		return __pbn__phpGenericServices.HasValue;
	}

	public void ResetPhpGenericServices()
	{
		__pbn__phpGenericServices = null;
	}

	public void SetDeprecated(bool deprecated)
	{
		if (!ProtoPoolBase.CheckDefault(deprecated))
		{
			this.deprecated = deprecated;
		}
	}

	public bool ShouldSerializeDeprecated()
	{
		return __pbn__deprecated.HasValue;
	}

	public void ResetDeprecated()
	{
		__pbn__deprecated = null;
	}

	public void SetCcEnableArenas(bool ccEnableArenas)
	{
		if (!ProtoPoolBase.CheckDefault(ccEnableArenas))
		{
			this.ccEnableArenas = ccEnableArenas;
		}
	}

	public bool ShouldSerializeCcEnableArenas()
	{
		return __pbn__ccEnableArenas.HasValue;
	}

	public void ResetCcEnableArenas()
	{
		__pbn__ccEnableArenas = null;
	}

	public void SetObjcClassPrefix(string objcClassPrefix)
	{
		if (!ProtoPoolBase.CheckDefault(objcClassPrefix))
		{
			this.objcClassPrefix = objcClassPrefix;
		}
	}

	public bool ShouldSerializeObjcClassPrefix()
	{
		return __pbn__objcClassPrefix != null;
	}

	public void ResetObjcClassPrefix()
	{
		__pbn__objcClassPrefix = null;
	}

	public void SetCsharpNamespace(string csharpNamespace)
	{
		if (!ProtoPoolBase.CheckDefault(csharpNamespace))
		{
			this.csharpNamespace = csharpNamespace;
		}
	}

	public bool ShouldSerializeCsharpNamespace()
	{
		return __pbn__csharpNamespace != null;
	}

	public void ResetCsharpNamespace()
	{
		__pbn__csharpNamespace = null;
	}

	public void SetSwiftPrefix(string swiftPrefix)
	{
		if (!ProtoPoolBase.CheckDefault(swiftPrefix))
		{
			this.swiftPrefix = swiftPrefix;
		}
	}

	public bool ShouldSerializeSwiftPrefix()
	{
		return __pbn__swiftPrefix != null;
	}

	public void ResetSwiftPrefix()
	{
		__pbn__swiftPrefix = null;
	}

	public void SetPhpClassPrefix(string phpClassPrefix)
	{
		if (!ProtoPoolBase.CheckDefault(phpClassPrefix))
		{
			this.phpClassPrefix = phpClassPrefix;
		}
	}

	public bool ShouldSerializePhpClassPrefix()
	{
		return __pbn__phpClassPrefix != null;
	}

	public void ResetPhpClassPrefix()
	{
		__pbn__phpClassPrefix = null;
	}

	public void SetPhpNamespace(string phpNamespace)
	{
		if (!ProtoPoolBase.CheckDefault(phpNamespace))
		{
			this.phpNamespace = phpNamespace;
		}
	}

	public bool ShouldSerializePhpNamespace()
	{
		return __pbn__phpNamespace != null;
	}

	public void ResetPhpNamespace()
	{
		__pbn__phpNamespace = null;
	}

	public void SetPhpMetadataNamespace(string phpMetadataNamespace)
	{
		if (!ProtoPoolBase.CheckDefault(phpMetadataNamespace))
		{
			this.phpMetadataNamespace = phpMetadataNamespace;
		}
	}

	public bool ShouldSerializePhpMetadataNamespace()
	{
		return __pbn__phpMetadataNamespace != null;
	}

	public void ResetPhpMetadataNamespace()
	{
		__pbn__phpMetadataNamespace = null;
	}

	public void SetRubyPackage(string rubyPackage)
	{
		if (!ProtoPoolBase.CheckDefault(rubyPackage))
		{
			this.rubyPackage = rubyPackage;
		}
	}

	public bool ShouldSerializeRubyPackage()
	{
		return __pbn__rubyPackage != null;
	}

	public void ResetRubyPackage()
	{
		__pbn__rubyPackage = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetJavaPackage();
		ResetJavaOuterClassname();
		ResetJavaMultipleFiles();
		ResetJavaGenerateEqualsAndHash();
		ResetJavaStringCheckUtf8();
		ResetOptimizeFor();
		ResetGoPackage();
		ResetCcGenericServices();
		ResetJavaGenericServices();
		ResetPyGenericServices();
		ResetPhpGenericServices();
		ResetDeprecated();
		ResetCcEnableArenas();
		ResetObjcClassPrefix();
		ResetCsharpNamespace();
		ResetSwiftPrefix();
		ResetPhpClassPrefix();
		ResetPhpNamespace();
		ResetPhpMetadataNamespace();
		ResetRubyPackage();
		foreach (UninterpretedOption uninterpretedOption in uninterpretedOptions)
		{
			if (uninterpretedOption != null)
			{
				ProtoFactory.Recycle(uninterpretedOption);
			}
		}
		uninterpretedOptions.Clear();
	}
}
