namespace VGame.FunctionView.Serialization.DirectConverters
{
	public class Quaternion_DirectConverter : fsDirectConverter<Quaternion>
	{
		protected override fsResult DoSerialize(Quaternion model, Dictionary<string, fsData> serialized)
		{
			((Quaternion_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("x"), (model.x));
			((Quaternion_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("y"), (model.y));
			((Quaternion_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("z"), (model.z));
			((Quaternion_DirectConverter)(this)).SerializeMemberIfNotDefault((Dictionary<string, fsData>)(serialized), (string)("w"), (model.w));
			return fsResult.Success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref Quaternion model)
		{
			float x = model.x;
			((Quaternion_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("x"), (model.x), out *(float*)((UIntPtr)(&x)));
			model.x = x;
			float y = model.y;
			((Quaternion_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("y"), (model.y), out *(float*)((UIntPtr)(&y)));
			model.y = y;
			float z = model.z;
			((Quaternion_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("z"), (model.z), out *(float*)((UIntPtr)(&z)));
			model.z = z;
			float w = model.w;
			((Quaternion_DirectConverter)(this)).DeserializeOptionalMember((Dictionary<string, fsData>)(data), (string)("w"), (model.w), out *(float*)((UIntPtr)(&w)));
			model.w = w;
			return fsResult.Success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return default(Quaternion);
		}

		private fsResult SerializeMemberIfNotDefault(Dictionary<string, fsData> serialized, string name, float value)
		{
			int num = 1;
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
				case 0:
				{
					TraceRt.ViewEnter((ExprUtility.Xor((1405251097), (1083697535))));
					fsResult result = ((fsBaseConverter)(this)).SerializeMember<float>((Dictionary<string, fsData>)(serialized), (System.Type)(null), (string)(name), (value));
					TraceRt.ViewExit();
					return result;
				}
				}
				num = 0;
			}
		}

		private unsafe fsResult DeserializeOptionalMember(Dictionary<string, fsData> data, string name, float defaultValue, out float value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = (data.ContainsKey(name) ? 2 : 0);
					break;
				case 0:
					value = defaultValue;
					return fsResult.Success;
				case 2:
					return ((fsBaseConverter)(this)).DeserializeMember<float>((Dictionary<string, fsData>)(data), (System.Type)(null), (string)(name), out value);
				}
			}
		}
	}
}
