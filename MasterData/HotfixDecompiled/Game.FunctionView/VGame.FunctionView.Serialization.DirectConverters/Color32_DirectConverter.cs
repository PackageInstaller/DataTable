namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Color32_DirectConverter : fsDirectConverter<Color32>
	{
		protected override fsResult DoSerialize(Color32 model, Dictionary<string, fsData> serialized)
		{
			((Color32_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("r"), ((model.r)));
			((Color32_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("g"), ((model.g)));
			((Color32_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("b"), ((model.b)));
			((Color32_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("a"), ((model.a)));
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Color32 model)
		{
			byte r = model.r;
			((Color32_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("r"), ((model.r)), out *(byte*)((UIntPtr)(&r)));
			model.r = r;
			byte g = model.g;
			((Color32_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("g"), ((model.g)), out *(byte*)((UIntPtr)(&g)));
			model.g = g;
			byte b = model.b;
			((Color32_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("b"), ((model.b)), out *(byte*)((UIntPtr)(&b)));
			model.b = b;
			byte a = model.a;
			((Color32_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("a"), ((model.a)), out *(byte*)((UIntPtr)(&a)));
			model.a = a;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Color32);
		}

		private fsResult SerializeMemberIfNotDefault(Dictionary<string, fsData> serialized, string name, byte value)
		{
			if (value != 0)
			{
				switch (0)
				{
				default:
				{
					byte b = value;
					TraceRt.ViewEnter((266499636));
					fsResult result = ((fsBaseConverter)(this)).SerializeMember<byte>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)(name), ((b)));
					TraceRt.ViewExit();
					return result;
				}
				}
			}
			return fsResult.Success;
		}

		private unsafe fsResult DeserializeOptionalMember(Dictionary<string, fsData> data, string name, byte defaultValue, out byte value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					value = defaultValue;
					return fsResult.Success;
				default:
					num = ((!data.ContainsKey(name)) ? 2 : 0);
					break;
				case 0:
					return ((fsBaseConverter)(this)).DeserializeMember<byte>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)(name), out value);
				}
			}
		}
	}
}
