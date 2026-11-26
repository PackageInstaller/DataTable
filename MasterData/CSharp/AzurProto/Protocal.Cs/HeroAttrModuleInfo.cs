using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroAttrModuleInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__moduleType;

	[ProtoMember(1, Name = "module_type")]
	public uint moduleType
	{
		get
		{
			return __pbn__moduleType.GetValueOrDefault();
		}
		set
		{
			__pbn__moduleType = value;
		}
	}

	[ProtoMember(2, Name = "sub_modules")]
	public List<HeroAttrSubModuleInfo> subModules { get; } = new List<HeroAttrSubModuleInfo>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetModuleType(uint moduleType)
	{
		if (!ProtoPoolBase.CheckDefault(moduleType))
		{
			this.moduleType = moduleType;
		}
	}

	public bool ShouldSerializeModuleType()
	{
		return __pbn__moduleType.HasValue;
	}

	public void ResetModuleType()
	{
		__pbn__moduleType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetModuleType();
		foreach (HeroAttrSubModuleInfo subModule in subModules)
		{
			if (subModule != null)
			{
				ProtoFactory.Recycle(subModule);
			}
		}
		subModules.Clear();
	}
}
