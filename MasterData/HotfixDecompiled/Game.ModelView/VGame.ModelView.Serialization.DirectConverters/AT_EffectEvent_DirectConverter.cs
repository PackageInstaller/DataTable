namespace VGame.ModelView.Serialization.DirectConverters
{
	public sealed class AT_EffectEvent_DirectConverter : fsDirectConverter<AT_EffectEvent>, IfsSchemaGuardedDirectConverter
	{
		private static readonly HashSet<string> CoveredJsonFields;

		private fsMetaType validatedMetaType;

		private bool schemaCompatible;

		private string schemaMismatchReason;

		public unsafe bool IsSchemaCompatible(System.Type storageType, out string reason)
		{
			int num = 0;
			fsMetaType fsMetaType2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((storageType != typeof(AT_EffectEvent)) ? 4 : 3);
					break;
				case 4:
					reason = $"存储类型不匹配：{storageType}。";
					return (byte)(0) != 0;
				case 2:
					schemaCompatible = AT_EffectEvent_DirectConverter.ValidateSchema((System.Type)(storageType), (fsMetaType)(fsMetaType2), out schemaMismatchReason);
					validatedMetaType = fsMetaType2;
					goto IL_005f;
				case 3:
					fsMetaType2 = fsMetaType.Get((System.Type)(storageType));
					if (validatedMetaType != fsMetaType2)
					{
						num = 2;
						break;
					}
					goto IL_005f;
				case 1:
					{
						reason = schemaMismatchReason;
						return schemaCompatible;
					}
					IL_005f:
					num = 1;
					break;
				}
			}
		}

		private unsafe static bool ValidateSchema(System.Type storageType, fsMetaType metaType, out string reason)
		{
			int num = (fsGlobalConfig.CacheFieldInfo ? 13 : 7);
			fsMetaProperty fsMetaProperty2 = default;
			HashSet<string> hashSet = default;
			string text3 = default;
			int num2 = default;
			List<string> list = default;
			string text = default;
			List<string> list2 = default;
			string text2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((fsMetaProperty)(fsMetaProperty2)).HasDefaultValue)
					{
						goto IL_00de;
					}
					num = 18;
					continue;
				case 4:
					num = (((HashSet<string>)(hashSet)).Add((string)(text3)) ? 12 : 9);
					continue;
				case 16:
					reason = "类型实现了序列化回调。";
					return (byte)(0) != 0;
				case 7:
					num = (typeof(IfsSerializationCallbackReceiver).IsAssignableFrom(storageType) ? 16 : 19);
					continue;
				case 6:
					hashSet = new HashSet<string>(StringComparer.Ordinal);
					num2 = 0;
					goto IL_02e2;
				case 22:
					if (!Attribute.IsDefined(storageType, typeof(fsMigrateVersionsAttribute), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0))
					{
						num = 8;
						continue;
					}
					goto IL_0410;
				case 17:
					if (!((fsMetaProperty)(fsMetaProperty2)).AutoInstance)
					{
						num = 0;
						continue;
					}
					goto IL_00de;
				case 0:
					if (!((fsMetaProperty)(fsMetaProperty2)).AsReference)
					{
						num = 14;
						continue;
					}
					goto IL_00de;
				case 5:
					reason = "类型包含迁移逻辑。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					if (!((HashSet<string>)(hashSet)).SetEquals((IEnumerable<string>)(CoveredJsonFields)))
					{
						num = 10;
						continue;
					}
					num = 1;
					break;
				case 11:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 的 JSON 与 Luban 别名不一致。";
					return (byte)(0) != 0;
				case 15:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 包含直达路径未覆盖的序列化语义。";
					return (byte)(0) != 0;
				case 19:
					if (!Attribute.IsDefined(storageType, typeof(fsMigrateToAttribute), (byte)(1) != 0))
					{
						num = 22;
						continue;
					}
					goto IL_0410;
				case 3:
					if (!((fsMetaProperty)(fsMetaProperty2)).WriteOnly)
					{
						num = 17;
						continue;
					}
					goto IL_00de;
				default:
					reason = "CacheFieldInfo 已启用，直达路径无法保留字段反射信息。";
					return (byte)(0) != 0;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e2;
				case 18:
					text3 = ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)(0))) != 0);
					num = (string.Equals(text3, ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0), (StringComparison)(4)) ? 4 : 11);
					continue;
				case 8:
					if (!typeof(IMigratable).IsAssignableFrom(storageType))
					{
						num = 6;
						continue;
					}
					goto IL_0410;
				case 14:
					if (!((fsMetaProperty)(fsMetaProperty2)).IgnoreInbuild)
					{
						num = 1;
						continue;
					}
					goto IL_00de;
				case 21:
					num = ((num2 >= ((fsMetaType)(metaType)).Properties.Length) ? 20 : 2);
					continue;
				case 9:
					reason = "JSON 字段别名重复：" + text3 + "。";
					return (byte)(0) != 0;
				case 2:
					fsMetaProperty2 = ((fsMetaType)(metaType)).Properties[num2];
					if (!((fsMetaProperty)(fsMetaProperty2)).ReadOnly)
					{
						num = 3;
						continue;
					}
					goto IL_00de;
				case 10:
					{
						list = new List<string>();
						HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0452:
								num = 1;
								while (true)
								{
									switch (num)
									{
									default:
										text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(CoveredJsonFields)).Contains((string)(text)))
										{
											num = 0;
											continue;
										}
										break;
									case 0:
										list.Add(text);
										break;
									case 1:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 2;
											continue;
										}
										goto end_IL_0434;
									}
									goto IL_0452;
									continue;
									end_IL_0434:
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
						switch (0)
						{
						}
						list2 = new List<string>();
						enumerator = CoveredJsonFields.GetEnumerator();
						try
						{
							while (true)
							{
								IL_051f:
								num = 2;
								while (true)
								{
									switch (num)
									{
									case 2:
										if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_050a;
										}
										num = 0;
										continue;
									default:
										text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(hashSet)).Contains((string)(text2)))
										{
											num = 1;
											continue;
										}
										break;
									case 1:
										list2.Add(text2);
										break;
									}
									goto IL_051f;
									continue;
									end_IL_050a:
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
						num = 0;
						break;
					}
					IL_00de:
					num = 15;
					continue;
					IL_0410:
					num = 5;
					continue;
					IL_02e2:
					num = 21;
					continue;
				}
				break;
			}
			switch (num)
			{
			default:
				reason = ZString.Format((string)("字段集合不一致；未覆盖：{0}；多余覆盖：{1}。"), (string)(ZString.Join((string)(","), (List<string>)(list))), (string)(ZString.Join((string)(","), (List<string>)(list2))));
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			case 1:
				reason = null;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
		}

		protected unsafe override fsResult DoSerialize(AT_EffectEvent model, Dictionary<string, fsData> serialized)
		{
			fsResult success = fsResult.Success;
			AT_EffectEvent aT_EffectEvent = new AT_EffectEvent();
			((fsResult*)((nint)(&success)))->AddMessages((((AT_EffectEvent_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("_isDisabled"), (string)("_isUserDisabled"), ((model._isUserDisabled ? ((byte)1) : ((byte)0))) != 0, ((aT_EffectEvent._isUserDisabled ? ((byte)1) : ((byte)0))) != 0)));
			((fsResult*)((nint)(&success)))->AddMessages((((AT_EffectEvent_DirectConverter)(this)).SerializeIfNotDefault<string>((Dictionary<string, fsData>)(serialized), (string)("effectKey"), (string)("effectKey"), (string)(model.effectKey), (string)(aT_EffectEvent.effectKey))));
			((fsResult*)((nint)(&success)))->AddMessages((((AT_EffectEvent_DirectConverter)(this)).SerializeIfNotDefault<string>((Dictionary<string, fsData>)(serialized), (string)("eventName"), (string)("eventName"), (string)(model.eventName), (string)(aT_EffectEvent.eventName))));
			((fsResult*)((nint)(&success)))->AddMessages((((AT_EffectEvent_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("del"), (string)("delEffect"), ((model.delEffect ? ((byte)1) : ((byte)0))) != 0, ((aT_EffectEvent.delEffect ? ((byte)1) : ((byte)0))) != 0)));
			return success;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref AT_EffectEvent model)
		{
			fsResult success = fsResult.Success;
			((AT_EffectEvent_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("_isDisabled"), ref model._isUserDisabled, ref *(fsResult*)((UIntPtr)(&success)));
			((AT_EffectEvent_DirectConverter)(this)).TryDeserializeMember<string>((Dictionary<string, fsData>)(data), (string)("effectKey"), ref model.effectKey, ref *(fsResult*)((UIntPtr)(&success)));
			((AT_EffectEvent_DirectConverter)(this)).TryDeserializeMember<string>((Dictionary<string, fsData>)(data), (string)("eventName"), ref model.eventName, ref *(fsResult*)((UIntPtr)(&success)));
			((AT_EffectEvent_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("del"), ref model.delEffect, ref *(fsResult*)((UIntPtr)(&success)));
			return success;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			return new AT_EffectEvent();
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string jsonName, string fieldName, T value, T defaultValue)
		{
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			TraceRt.ViewEnter((442168230));
			fsResult result = SerializeMember(data, null, jsonName, fieldName, value);
			TraceRt.ViewExit();
			return result;
		}

		private unsafe void TryDeserializeMember<T>(Dictionary<string, fsData> data, string name, ref T target, ref fsResult result)
		{
			fsData fsData2 = default;
			if (AT_EffectEvent_DirectConverter.TryGetSerializedMember((Dictionary<string, fsData>)(data), (string)(name), out *(fsData*)((UIntPtr)(&fsData2))))
			{
				object obj = null;
				fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData2), (System.Type)(typeof(T)), ref *(object*)((UIntPtr)(&obj)), (System.Type)(null));
				((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
				if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
				{
					target = (T)obj;
				}
			}
		}

		private static bool TryGetSerializedMember(Dictionary<string, fsData> data, string name, out fsData source)
		{
			int num = 0;
			KeyValuePair<string, fsData> current = default;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!data.TryGetValue(name, out source) && !fsGlobalConfig.IsCaseSensitive) ? 2 : 1);
					break;
				case 1:
					return (fsData)(source) != (fsData)(null);
				case 2:
				{
					Dictionary<string, fsData>.Enumerator enumerator = data.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0085:
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0064;
									}
									num = 0;
									continue;
								case 1:
									source = current.Value;
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								}
								current = enumerator.Current;
								if (string.Equals(current.Key, name, (StringComparison)5))
								{
									num = 1;
									continue;
								}
								goto IL_0085;
								continue;
								end_IL_0064:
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
					switch (0)
					{
					default:
						source = null;
						return (byte)(0) != 0;
					}
				}
				}
			}
		}

		static AT_EffectEvent_DirectConverter()
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			((HashSet<string>)(hashSet)).Add((string)("_isDisabled"));
			((HashSet<string>)(hashSet)).Add((string)("effectKey"));
			((HashSet<string>)(hashSet)).Add((string)("eventName"));
			((HashSet<string>)(hashSet)).Add((string)("del"));
			CoveredJsonFields = hashSet;
		}
	}
}
