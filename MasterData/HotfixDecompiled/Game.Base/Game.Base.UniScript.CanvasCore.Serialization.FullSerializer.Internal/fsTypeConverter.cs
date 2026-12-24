namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsTypeConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
			return typeof(Type).IsAssignableFrom(type);
		}

		public override bool RequestCycleSupport(Type type)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public override bool RequestInheritanceSupport(Type type)
		{
			return (byte)(0) != 0;
		}

		public override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			Type type = (Type)instance;
			serialized = new fsData(type.FullName);
			return fsResult.Success;
		}

		public override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return fsResult.Fail((string)("Type converter requires a string"));
				case 2:
					return fsResult.Fail((string)(ZString.Concat((string)("Unable to find type "), (string)(((fsData)(data)).AsString))));
				case 3:
					instance = ReflectionTools.GetType((string)(((fsData)(data)).AsString), (((byte)(1))) != 0, (Type)(null));
					if (instance == null)
					{
						num = 2;
						break;
					}
					return fsResult.Success;
				default:
					num = (((fsData)(data)).IsString ? 3 : 0);
					break;
				}
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return storageType;
		}
	}
}
