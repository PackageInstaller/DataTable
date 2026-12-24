namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsForwardConverter : fsConverter
	{
		private string _memberName;

		public fsForwardConverter(fsForwardAttribute attribute)
		{
			_memberName = attribute.MemberName;
		}

		public override bool CanProcess(Type type)
		{
			throw new NotSupportedException("Please use the [fsForward(...)] attribute.");
		}

		private fsResult GetProperty(object instance, out fsMetaProperty property)
		{
			int num = 0;
			fsMetaProperty[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					property = array[num2];
					return fsResult.Success;
				default:
					array = ((fsMetaType)(fsMetaType.Get((Type)(instance.GetType())))).Properties;
					num2 = 0;
					goto IL_0026;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0026;
				case 1:
					num = ((!(((fsMetaProperty)(array[num2])).MemberName == _memberName)) ? 5 : 4);
					break;
				case 2:
					num = ((num2 >= array.Length) ? 3 : 1);
					break;
				case 3:
					{
						property = null;
						return fsResult.Fail((string)(ZString.Concat((string)("No property named \""), (string)(_memberName), (string)("\" on "), (string)(((Type)(instance.GetType())).FriendlyName((((byte)(0))) != 0)))));
					}
					IL_0026:
					num = 2;
					break;
				}
			}
		}

		public unsafe override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			int num = 1;
			fsMetaProperty fsMetaProperty2 = default;
			while (true)
			{
				switch (num)
				{
				default:
				{
					serialized = fsData.Null;
					fsResult success = fsResult.Success;
					fsResult fsResult2 = (success = (success) + (((fsForwardConverter)(this)).GetProperty((instance), out *(fsMetaProperty*)((UIntPtr)(&fsMetaProperty2)))));
					if (((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						return success;
					}
					break;
				}
				case 0:
				{
					object obj = ((fsMetaProperty)(fsMetaProperty2)).Read((instance));
					return ((fsSerializer)(Serializer)).TrySerialize((Type)(((fsMetaProperty)(fsMetaProperty2)).StorageType), (obj), out *(fsData*)((UIntPtr)Unsafe.AsPointer(ref serialized)));
				}
				}
				num = 0;
			}
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			int num = 0;
			fsResult fsResult2 = default;
			fsMetaProperty fsMetaProperty2 = default;
			object obj = default;
			while (true)
			{
				fsResult fsResult3;
				switch (num)
				{
				default:
					fsResult2 = fsResult.Success;
					fsResult3 = (fsResult2 = (fsResult2) + (((fsForwardConverter)(this)).GetProperty((instance), out *(fsMetaProperty*)((UIntPtr)(&fsMetaProperty2)))));
					if (((fsResult*)((nint)(&fsResult3)))->Failed)
					{
						return fsResult2;
					}
					num = 1;
					break;
				case 1:
					obj = null;
					fsResult3 = (fsResult2 = (fsResult2) + (((fsSerializer)(Serializer)).TryDeserialize((fsData)(data), (Type)(((fsMetaProperty)(fsMetaProperty2)).StorageType), ref *(object*)((UIntPtr)(&obj)))));
					if (((fsResult*)((nint)(&fsResult3)))->Failed)
					{
						return fsResult2;
					}
					num = 2;
					break;
				case 2:
					((fsMetaProperty)(fsMetaProperty2)).Write((instance), (obj));
					return fsResult2;
				}
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}
	}
}
