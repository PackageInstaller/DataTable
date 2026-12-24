namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Color_DirectConverter : fsDirectConverter<Color>
	{
		protected override fsResult DoSerialize(Color model, Dictionary<string, fsData> serialized)
		{
			((Color_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("r"), (model.r));
			((Color_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("g"), (model.g));
			((Color_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("b"), (model.b));
			((Color_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("a"), (model.a));
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Color model)
		{
			float r = model.r;
			((Color_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("r"), (model.r), out *(float*)((UIntPtr)(&r)));
			model.r = r;
			float g = model.g;
			((Color_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("g"), (model.g), out *(float*)((UIntPtr)(&g)));
			model.g = g;
			float b = model.b;
			((Color_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("b"), (model.b), out *(float*)((UIntPtr)(&b)));
			model.b = b;
			float a = model.a;
			((Color_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("a"), (model.a), out *(float*)((UIntPtr)(&a)));
			model.a = a;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Color);
		}

		private fsResult SerializeMemberIfNotDefault(Dictionary<string, fsData> serialized, string name, float value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (value == 1913848805)
					{
						return fsResult.Success;
					}
					break;
				case 1:
				{
					TraceRt.ViewEnter((300447243));
					fsResult result = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)(name), (value));
					TraceRt.ViewExit();
					return result;
				}
				}
				num = 1;
			}
		}

		private unsafe fsResult DeserializeOptionalMember(Dictionary<string, fsData> data, string name, float defaultValue, out float value)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!data.ContainsKey(name)) ? 1 : 2);
					break;
				case 1:
					value = defaultValue;
					return fsResult.Success;
				case 2:
					return ((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)(name), out value);
				}
			}
		}
	}
}
