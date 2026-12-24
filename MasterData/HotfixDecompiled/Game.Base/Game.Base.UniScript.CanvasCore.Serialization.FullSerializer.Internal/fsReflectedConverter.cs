namespace Game.Base.UniScript.CanvasCore.Serialization.FullSerializer.Internal
{
	public class fsReflectedConverter : fsConverter
	{
		public override bool CanProcess(Type type)
		{
						goto __obf_state_269_default;
			__obf_state_269_0:
				if (typeof(ICollection).IsAssignableFrom(type))
				{
					goto IL_0060;
				}
				goto __obf_state_269_3;
			__obf_state_269_1:
				return (byte)(0) != 0;
			__obf_state_269_default:
				if (!type.IsArray)
				{
					goto __obf_state_269_0;
				}
				goto IL_0060;
			__obf_state_269_3:
				{
					return (byte)(1) != 0;
				}
			IL_0060:
				goto __obf_state_269_1;


		}

		public unsafe override fsResult TrySerialize(object instance, out fsData serialized, Type storageType)
		{
			int num = 7;
			fsData fsData3 = default;
			fsMetaProperty fsMetaProperty2 = default;
			fsData fsData4 = default;
			fsMetaType fsMetaType2 = default;
			int num2 = default;
			object obj2 = default;
			object obj = default;
			fsResult success = default;
			fsData fsData6 = default;
			Type fieldType = default;
			while (true)
			{
				fsData fsData2;
				Type type;
				switch (num)
				{
				case 19:
					fsData2 = fsData3;
					type = ((fsMetaProperty)(fsMetaProperty2)).Field.FieldType;
					goto IL_03ac;
				case 3:
					((fsData)(serialized)).AsDictionary[((fsMetaProperty)(fsMetaProperty2)).JsonName] = fsData4;
					goto IL_0338;
				case 18:
					fsMetaProperty2 = ((fsMetaType)(fsMetaType2)).Properties[num2];
					if (!((fsMetaProperty)(fsMetaProperty2)).WriteOnly)
					{
						num = 10;
						break;
					}
					goto IL_0338;
				case 17:
					if (object.Equals(obj2, ((fsMetaProperty)(fsMetaProperty2)).Read((obj))))
					{
						goto IL_0338;
					}
					goto IL_0357;
				case 8:
					fsData2 = fsData3;
					type = obj2.GetType();
					goto IL_03ac;
				case 15:
					num2 = 0;
					goto IL_032c;
				default:
					serialized = fsData.CreateDictionary();
					success = fsResult.Success;
					fsMetaType2 = fsMetaType.Get((Type)(instance.GetType()));
					obj = null;
					if (!fsGlobalConfig.SerializeDefaultValues)
					{
						num = 2;
						break;
					}
					goto IL_0378;
				case 4:
				{
					fsResult fsResult2 = ((fsSerializer)(Serializer)).TrySerialize((Type)(((fsMetaProperty)(fsMetaProperty2)).StorageType), (obj2), out *(fsData*)((UIntPtr)(&fsData4)));
					((fsResult*)((nint)(&success)))->AddMessages((fsResult2));
					if (!((fsResult*)((nint)(&fsResult2)))->Failed)
					{
						num = 5;
						break;
					}
					goto IL_0338;
				}
				case 1:
					obj2 = ((fsMetaType)(fsMetaType.Get((Type)(((fsMetaProperty)(fsMetaProperty2)).StorageType)))).CreateInstance();
					((fsMetaProperty)(fsMetaProperty2)).Write((instance), (obj2));
					goto IL_0357;
				case 9:
					if (!((fsSerializer)(Serializer)).IgnoreSerializeCycleReferences)
					{
						goto IL_011b;
					}
					goto IL_0338;
				case 2:
					obj = ((fsMetaType)(fsMetaType2)).GetDefaultInstance();
					goto IL_0378;
				case 14:
					fsData6.FieldType = fieldType;
					if (fsGlobalConfig.CacheFieldInfo)
					{
						num = 12;
						break;
					}
					goto IL_0320;
				case 12:
					fsData4.FieldInfo = ((fsMetaProperty)(fsMetaProperty2)).Field;
					fsData4.FieldInstance = instance;
					goto IL_0320;
				case 0:
					if (((fsMetaProperty)(fsMetaProperty2)).AutoInstance)
					{
						num = 1;
						break;
					}
					goto IL_0257;
				case 13:
					num2 += 1;
					goto IL_032c;
				case 5:
				{
					fsData4.FieldName = ((fsMetaProperty)(fsMetaProperty2)).Field.Name;
					fsData fsData5 = fsData4;
					if (obj2 == null)
					{
						fsData3 = fsData5;
						num = 19;
					}
					else
					{
						fsData3 = fsData5;
						num = 8;
					}
					break;
				}
				case 6:
					obj2 = ((fsMetaProperty)(fsMetaProperty2)).Read((instance));
					if (obj2 == null)
					{
						num = 0;
						break;
					}
					goto IL_0257;
				case 10:
					if (((fsMetaProperty)(fsMetaProperty2)).AsReference)
					{
						num = 9;
						break;
					}
					goto IL_011b;
				case 11:
					if (!((fsMetaProperty)(fsMetaProperty2)).IgnoreInbuild)
					{
						goto IL_0143;
					}
					goto IL_0338;
				case 16:
					{
						if (num2 < ((fsMetaType)(fsMetaType2)).Properties.Length)
						{
							num = 18;
							break;
						}
						return success;
					}
					IL_0378:
					num = 15;
					break;
					IL_032c:
					num = 16;
					break;
					IL_0257:
					if (!fsGlobalConfig.SerializeDefaultValues && obj != null)
					{
						num = 17;
						break;
					}
					goto IL_0357;
					IL_0357:
					num = 4;
					break;
					IL_03ac:
					fieldType = type;
					fsData6 = fsData2;
					num = 14;
					break;
					IL_0320:
					num = 3;
					break;
					IL_011b:
					if (fsGlobalConfig.ReleaseMode)
					{
						num = 11;
						break;
					}
					goto IL_0143;
					IL_0143:
					num = 6;
					break;
					IL_0338:
					num = 13;
					break;
				}
			}
		}

		public unsafe override fsResult TryDeserialize(fsData data, ref object instance, Type storageType)
		{
			int num = 1;
			fsResult fsResult3 = default;
			KeyValuePair<string, fsData> current = default;
			fsMetaProperty fsMetaProperty2 = default;
			object obj = default;
			int num2 = default;
			fsMetaProperty[] array = default;
			int num3 = default;
			fsMetaProperty fsMetaProperty3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((fsData)(data)).AsDictionary.Count != 0)
					{
						num = 0;
						break;
					}
					return fsResult.Success;
				default:
				{
					fsResult3 = fsResult.Success;
					fsResult fsResult4 = (fsResult3 = (fsResult3) + (((fsBaseConverter)(this)).CheckType((fsData)(data), (fsDataType)(1))));
					if (!((fsResult*)((nint)(&fsResult4)))->Failed)
					{
						num = 2;
						break;
					}
					return fsResult3;
				}
				case 0:
				{
					fsMetaType fsMetaType2 = fsMetaType.Get((Type)(storageType));
					Dictionary<string, fsData> dictionary = ((fsData)(data)).AsDictionary;
					Dictionary<string, fsData>.Enumerator enumerator = dictionary.GetEnumerator();
					try
					{
						while (true)
						{
							IL_01ca:
							num = 5;
							while (true)
							{
								switch (num)
								{
								case 9:
								{
									fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(current.Value), (Type)(((fsMetaProperty)(fsMetaProperty2)).StorageType), ref *(object*)((UIntPtr)(&obj)), (Type)(null));
									((fsResult*)((nint)(&fsResult3)))->AddMessages((fsResult2));
									if (!((fsResult*)((nint)(&fsResult2)))->Failed)
									{
										num = 1;
										continue;
									}
									goto IL_0181;
								}
								case 10:
									num2 += 1;
									goto IL_01bc;
								case 6:
									obj = null;
									if (fsGlobalConfig.SerializeDefaultValues)
									{
										num = 3;
										continue;
									}
									goto IL_025a;
								case 7:
									if (typeof(ICollection).IsAssignableFrom(storageType))
									{
										goto IL_013c;
									}
									goto IL_025a;
								case 4:
									fsMetaProperty2 = array[num2];
									if (!((fsMetaProperty)(fsMetaProperty2)).ReadOnly)
									{
										num = 6;
										continue;
									}
									goto IL_0181;
								case 1:
									((fsMetaProperty)(fsMetaProperty2)).Write((instance), (obj));
									goto IL_0181;
								case 11:
									num2 = 0;
									goto IL_01bc;
								case 3:
									if (!((fsMetaType)(fsMetaType2)).DeserializeOverwriteRequest)
									{
										num = 7;
										continue;
									}
									goto IL_013c;
								case 2:
									if (num2 < array.Length)
									{
										num = 4;
										continue;
									}
									break;
								case 5:
									if (enumerator.MoveNext())
									{
										num = 8;
										continue;
									}
									goto end_IL_00ba;
								case 0:
									obj = ((fsMetaProperty)(fsMetaProperty2)).Read((instance));
									goto IL_025a;
								default:
									{
										current = enumerator.Current;
										if (((fsMetaType)(fsMetaType2)).TryGetProperties((string)(current.Key), out *(fsMetaProperty[]*)((UIntPtr)(&array))))
										{
											num = 11;
											continue;
										}
										break;
									}
									IL_0181:
									num = 10;
									continue;
									IL_025a:
									num = 9;
									continue;
									IL_01bc:
									num = 2;
									continue;
									IL_013c:
									num = 0;
									continue;
								}
								goto IL_01ca;
								continue;
								end_IL_00ba:
								break;
							}
							break;
						}
					}
					finally
					{
						switch (0)
						{
						default:
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					num = 4;
					while (true)
					{
						switch (num)
						{
						default:
							num3 = ExprUtility.Multiply((-1691519837), (0));
							goto IL_033a;
						case 3:
							num3 += ExprUtility.Xor((-2097817526), (-2097817525));
							goto IL_033a;
						case 1:
							if (num3 < ((fsMetaType)(fsMetaType2)).DefaultValueProperties.Length)
							{
								num = 2;
								continue;
							}
							return fsResult3;
						case 2:
							fsMetaProperty3 = ((fsMetaType)(fsMetaType2)).DefaultValueProperties[num3];
							if (!dictionary.ContainsKey(((fsMetaProperty)(fsMetaProperty3)).JsonName))
							{
								num = 0;
								continue;
							}
							break;
						case 0:
							{
								((fsMetaProperty)(fsMetaProperty3)).Write((instance), (((fsMetaProperty)(fsMetaProperty3)).DefaultValue));
								break;
							}
							IL_033a:
							num = 1;
							continue;
						}
						num = 3;
					}
				}
				}
			}
		}

		public override object CreateInstance(fsData data, Type storageType)
		{
			return ((fsMetaType)(fsMetaType.Get((Type)(storageType)))).CreateInstance();
		}
	}
}
