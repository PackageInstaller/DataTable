using System.Collections.Generic;
using System.ComponentModel;
using ProtoBuf;

namespace Google.Protobuf.Reflection;

[ProtoContract]
public class GeneratedCodeInfo : ProtoPoolBase, IExtensible
{
	[ProtoContract]
	public class Annotation : ProtoPoolBase, IExtensible
	{
		private IExtension __pbn__extensionData;

		private string __pbn__sourceFile;

		private int? __pbn__begin;

		private int? __pbn__end;

		[ProtoMember(1, Name = "path", IsPacked = true)]
		public int[] paths { get; set; }

		[ProtoMember(2, Name = "source_file")]
		[DefaultValue("")]
		public string sourceFile
		{
			get
			{
				return __pbn__sourceFile ?? "";
			}
			set
			{
				__pbn__sourceFile = value;
			}
		}

		[ProtoMember(3, Name = "begin")]
		public int begin
		{
			get
			{
				return __pbn__begin.GetValueOrDefault();
			}
			set
			{
				__pbn__begin = value;
			}
		}

		[ProtoMember(4, Name = "end")]
		public int end
		{
			get
			{
				return __pbn__end.GetValueOrDefault();
			}
			set
			{
				__pbn__end = value;
			}
		}

		IExtension IExtensible.GetExtensionObject(bool createIfMissing)
		{
			return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
		}

		public void SetSourceFile(string sourceFile)
		{
			if (!ProtoPoolBase.CheckDefault(sourceFile))
			{
				this.sourceFile = sourceFile;
			}
		}

		public bool ShouldSerializeSourceFile()
		{
			return __pbn__sourceFile != null;
		}

		public void ResetSourceFile()
		{
			__pbn__sourceFile = null;
		}

		public void SetBegin(int begin)
		{
			if (!ProtoPoolBase.CheckDefault(begin))
			{
				this.begin = begin;
			}
		}

		public bool ShouldSerializeBegin()
		{
			return __pbn__begin.HasValue;
		}

		public void ResetBegin()
		{
			__pbn__begin = null;
		}

		public void SetEnd(int end)
		{
			if (!ProtoPoolBase.CheckDefault(end))
			{
				this.end = end;
			}
		}

		public bool ShouldSerializeEnd()
		{
			return __pbn__end.HasValue;
		}

		public void ResetEnd()
		{
			__pbn__end = null;
		}

		public override void Reset()
		{
			__pbn__extensionData = null;
			paths = null;
			ResetSourceFile();
			ResetBegin();
			ResetEnd();
		}
	}

	private IExtension __pbn__extensionData;

	[ProtoMember(1, Name = "annotation")]
	public List<Annotation> annotations { get; } = new List<Annotation>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (Annotation annotation in annotations)
		{
			if (annotation != null)
			{
				ProtoFactory.Recycle(annotation);
			}
		}
		annotations.Clear();
	}
}
