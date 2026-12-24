namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer
{
	public class fsMetaProperty
	{
		private readonly string jsonName;

		private readonly string lubanJsonName;

		public FieldInfo Field { get; private set; }

		public string JsonName => ((!fsGlobalConfig.LubanMode) ? 1 : 0) switch
		{
			0 => lubanJsonName, 
			_ => jsonName, 
		};

		public Type StorageType => ((fsMetaProperty)(this)).Field.FieldType;

		public string MemberName => ((fsMetaProperty)(this)).Field.Name;

		public bool ReadOnly { get; private set; }

		public bool WriteOnly { get; private set; }

		public bool IgnoreInbuild { get; private set; }

		public bool AutoInstance { get; private set; }

		public bool AsReference { get; private set; }

		public bool HasDefaultValue { get; private set; }

		public object DefaultValue { get; private set; }

		internal fsMetaProperty(FieldInfo field)
		{
			int num = 6;
			fsMetaProperty fsMetaProperty6 = default;
			fsAutoInstance fsAutoInstance2 = default;
			fsMetaProperty fsMetaProperty14 = default;
			fsMetaProperty fsMetaProperty11 = default;
			fsSerializeAsAttribute fsSerializeAsAttribute2 = default;
			fsDefaultValueAttribute fsDefaultValueAttribute2 = default;
			LubanNameAttribute lubanNameAttribute = default;
			fsMetaProperty fsMetaProperty16 = default;
			object obj4 = default;
			fsMetaProperty fsMetaProperty4 = default;
			fsMetaProperty fsMetaProperty10 = default;
			int num3 = default;
			fsMetaProperty fsMetaProperty7 = default;
			object obj2 = default;
			fsMetaProperty fsMetaProperty2 = default;
			object obj = default;
			while (true)
			{
				fsMetaProperty fsMetaProperty8;
				fsMetaProperty fsMetaProperty13;
				string name2;
				fsMetaProperty fsMetaProperty5;
				int num2;
				fsMetaProperty fsMetaProperty9;
				object obj3;
				fsMetaProperty fsMetaProperty15;
				fsMetaProperty fsMetaProperty12;
				fsMetaProperty fsMetaProperty3;
				string name;
				switch (num)
				{
				case 2:
					fsMetaProperty8 = fsMetaProperty6;
					if (fsAutoInstance2.makeInstance)
					{
						fsMetaProperty6 = fsMetaProperty8;
						num = 15;
						break;
					}
					goto IL_0377;
				case 14:
					fsMetaProperty13 = fsMetaProperty14;
					name2 = ((fsMetaProperty)(this)).Field.Name;
					goto IL_0311;
				case 15:
					fsMetaProperty5 = fsMetaProperty6;
					num2 = (((((fsMetaProperty)(this)).StorageType.IsAbstract ? 1 : 0) == 0) ? 1 : 0);
					goto IL_0385;
				case 13:
					fsMetaProperty9 = fsMetaProperty11;
					obj3 = null;
					goto IL_03b1;
				case 0:
					fsMetaProperty13 = fsMetaProperty14;
					name2 = fsSerializeAsAttribute2.Name;
					goto IL_0311;
				case 11:
					fsMetaProperty9 = fsMetaProperty11;
					obj3 = fsDefaultValueAttribute2.Value;
					goto IL_03b1;
				default:
					base..ctor();
					((fsMetaProperty)(this)).Field = (FieldInfo)(field);
					fsSerializeAsAttribute2 = ((MemberInfo)(((fsMetaProperty)(this)).Field)).RTGetAttribute<fsSerializeAsAttribute>((((byte)(1))) != 0);
					lubanNameAttribute = ((MemberInfo)(((fsMetaProperty)(this)).Field)).RTGetAttribute<LubanNameAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					fsMetaProperty15 = this;
					if (fsSerializeAsAttribute2 != null)
					{
						fsMetaProperty14 = fsMetaProperty15;
						num = 5;
						break;
					}
					goto IL_02f5;
				case 1:
					fsMetaProperty16.jsonName = (string)obj4;
					fsMetaProperty12 = this;
					if (lubanNameAttribute != null)
					{
						fsMetaProperty4 = fsMetaProperty12;
						num = 12;
						break;
					}
					goto IL_032f;
				case 7:
					fsMetaProperty3 = fsMetaProperty4;
					name = lubanNameAttribute.Name;
					goto IL_034b;
				case 5:
					fsMetaProperty15 = fsMetaProperty14;
					if (string.IsNullOrEmpty(fsSerializeAsAttribute2.Name))
					{
						goto IL_02f5;
					}
					fsMetaProperty14 = fsMetaProperty15;
					num = 0;
					break;
				case 12:
					fsMetaProperty12 = fsMetaProperty4;
					if (string.IsNullOrEmpty(lubanNameAttribute.Name))
					{
						goto IL_032f;
					}
					fsMetaProperty4 = fsMetaProperty12;
					num = 7;
					break;
				case 10:
					((fsMetaProperty)(fsMetaProperty10)).AutoInstance = (((byte)num3)) != 0;
					((fsMetaProperty)(this)).AsReference = ((((MemberInfo)(((fsMetaProperty)(this)).Field)).RTIsDefined<fsSerializeAsReference>((((byte)(1))) != 0) ? ((byte)1) : ((byte)0))) != 0;
					fsDefaultValueAttribute2 = ((MemberInfo)(((fsMetaProperty)(this)).Field)).RTGetAttribute<fsDefaultValueAttribute>((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					((fsMetaProperty)(this)).HasDefaultValue = (((fsDefaultValueAttribute2 != null) ? ((byte)1) : ((byte)0))) != 0;
					if (fsDefaultValueAttribute2 == null)
					{
						fsMetaProperty11 = this;
						num = 13;
					}
					else
					{
						fsMetaProperty11 = this;
						num = 11;
					}
					break;
				case 9:
					fsMetaProperty7.lubanJsonName = (string)obj2;
					((fsMetaProperty)(this)).ReadOnly = ((((MemberInfo)(((fsMetaProperty)(this)).Field)).RTIsDefined<fsReadOnlyAttribute>((((byte)(1))) != 0) ? ((byte)1) : ((byte)0))) != 0;
					((fsMetaProperty)(this)).WriteOnly = ((((MemberInfo)(((fsMetaProperty)(this)).Field)).RTIsDefined<fsWriteOnlyAttribute>((((byte)(1))) != 0) ? ((byte)1) : ((byte)0))) != 0;
					((fsMetaProperty)(this)).IgnoreInbuild = ((((MemberInfo)(((fsMetaProperty)(this)).Field)).RTIsDefined<DevOnlyAttribute>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0) ? ((byte)1) : ((byte)0))) != 0;
					fsAutoInstance2 = ((Type)(((fsMetaProperty)(this)).StorageType)).RTGetAttribute<fsAutoInstance>((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					fsMetaProperty8 = this;
					if (fsAutoInstance2 != null)
					{
						fsMetaProperty6 = fsMetaProperty8;
						num = 2;
						break;
					}
					goto IL_0377;
				case 3:
					fsMetaProperty5 = fsMetaProperty6;
					num2 = 0;
					goto IL_0385;
				case 4:
					fsMetaProperty3 = fsMetaProperty4;
					name = jsonName;
					goto IL_034b;
				case 8:
					{
						((fsMetaProperty)(fsMetaProperty2)).DefaultValue = (obj);
						return;
					}
					IL_03b1:
					obj = obj3;
					fsMetaProperty2 = fsMetaProperty9;
					num = 8;
					break;
					IL_0385:
					num3 = num2;
					fsMetaProperty10 = fsMetaProperty5;
					num = 10;
					break;
					IL_0311:
					obj4 = name2;
					fsMetaProperty16 = fsMetaProperty13;
					num = 1;
					break;
					IL_034b:
					obj2 = name;
					fsMetaProperty7 = fsMetaProperty3;
					num = 9;
					break;
					IL_032f:
					fsMetaProperty4 = fsMetaProperty12;
					num = 4;
					break;
					IL_0377:
					fsMetaProperty6 = fsMetaProperty8;
					num = 3;
					break;
					IL_02f5:
					fsMetaProperty14 = fsMetaProperty15;
					num = 14;
					break;
				}
			}
		}

		public string GetJsonName(bool useLubanName)
		{
			return ((!useLubanName) ? 0 : 1) switch
			{
				1 => lubanJsonName, 
				_ => jsonName, 
			};
		}

		public object Read(object context)
		{
			return ((fsMetaProperty)(this)).Field.GetValue(context);
		}

		public void Write(object context, object value)
		{
			((fsMetaProperty)(this)).Field.SetValue(context, value);
		}
	}
}
