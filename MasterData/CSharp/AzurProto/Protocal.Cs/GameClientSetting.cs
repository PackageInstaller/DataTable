using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GameClientSetting : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class SettingEntry : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private string __pbn__key;

		private string __pbn__val;

		[ProtoMember(1, Name = "key")]
		[DefaultValue("")]
		public string key
		{
			get
			{
				return __pbn__key ?? "";
			}
			set
			{
				__pbn__key = value;
			}
		}

		[ProtoMember(2, Name = "val")]
		[DefaultValue("")]
		public string val
		{
			get
			{
				return __pbn__val ?? "";
			}
			set
			{
				__pbn__val = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetKey(string key)
		{
			if (!ProtoPoolBase.CheckDefault(key))
			{
				this.key = key;
			}
		}

		public bool ShouldSerializeKey()
		{
			return __pbn__key != null;
		}

		public void ResetKey()
		{
			__pbn__key = null;
		}

		public void SetVal(string val)
		{
			if (!ProtoPoolBase.CheckDefault(val))
			{
				this.val = val;
			}
		}

		public bool ShouldSerializeVal()
		{
			return __pbn__val != null;
		}

		public void ResetVal()
		{
			__pbn__val = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			ResetKey();
			ResetVal();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "entries")]
	public List<SettingEntry> entries { get; } = new List<SettingEntry>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (SettingEntry entry in entries)
		{
			if (entry != null)
			{
				ProtoFactory.Recycle(entry);
			}
		}
		entries.Clear();
	}
}
