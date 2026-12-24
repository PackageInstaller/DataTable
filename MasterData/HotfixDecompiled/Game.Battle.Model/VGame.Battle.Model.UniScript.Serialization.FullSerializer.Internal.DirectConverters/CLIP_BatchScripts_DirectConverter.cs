namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class CLIP_BatchScripts_DirectConverter : fsDirectConverter<CLIP_BatchScripts>, IfsSchemaGuardedDirectConverter
	{
		private static readonly HashSet<string> CoveredJsonFields;

		private static readonly CLIP_BatchScripts DefaultModel;

		private fsMetaType validatedMetaType;

		private bool schemaCompatible;

		private string schemaMismatchReason;

		public unsafe bool IsSchemaCompatible(System.Type storageType, out string reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0043;
			IL_0043:
			num = 4;
			goto IL_000b;
			IL_000b:
			CLIP_BatchScripts_DirectConverter cLIP_BatchScripts_DirectConverter2 = default;
			int num3 = default;
			fsMetaType fsMetaType4 = default;
			fsMetaType fsMetaType2 = default;
			CLIP_BatchScripts_DirectConverter cLIP_BatchScripts_DirectConverter3 = default;
			while (true)
			{
				CLIP_BatchScripts_DirectConverter cLIP_BatchScripts_DirectConverter4;
				fsMetaType fsMetaType3;
				CLIP_BatchScripts_DirectConverter cLIP_BatchScripts_DirectConverter;
				int num2;
				switch (num)
				{
				case 5:
					cLIP_BatchScripts_DirectConverter2.schemaCompatible = (byte)num3 != 0;
					cLIP_BatchScripts_DirectConverter4 = this;
					fsMetaType3 = fsMetaType4;
					if (TraceRt.On)
					{
						fsMetaType2 = fsMetaType3;
						cLIP_BatchScripts_DirectConverter3 = cLIP_BatchScripts_DirectConverter4;
						num = 7;
						continue;
					}
					goto IL_0182;
				case 2:
					reason = $"存储类型不匹配：{storageType}。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((storageType != typeof(CLIP_BatchScripts)) ? 2 : 0);
					continue;
				case 0:
					fsMetaType4 = fsMetaType.Get((System.Type)(storageType));
					if (validatedMetaType != fsMetaType4)
					{
						num = 9;
						continue;
					}
					goto IL_00e9;
				case 9:
					cLIP_BatchScripts_DirectConverter = this;
					num2 = (CLIP_BatchScripts_DirectConverter.ValidateSchema((System.Type)(storageType), (fsMetaType)(fsMetaType4), out schemaMismatchReason) ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						cLIP_BatchScripts_DirectConverter2 = cLIP_BatchScripts_DirectConverter;
						num = 1;
						continue;
					}
					goto IL_0166;
				case 7:
					cLIP_BatchScripts_DirectConverter4 = cLIP_BatchScripts_DirectConverter3;
					fsMetaType3 = fsMetaType2;
					TraceRt.WO((fsMetaType3), (81914956));
					goto IL_0182;
				case 6:
					cLIP_BatchScripts_DirectConverter3.validatedMetaType = fsMetaType2;
					goto IL_00e9;
				case 1:
					cLIP_BatchScripts_DirectConverter = cLIP_BatchScripts_DirectConverter2;
					num2 = TraceRt.WI((num3), (0x6ABEFA2 ^ 33883963));
					goto IL_0166;
				case 8:
					{
						reason = schemaMismatchReason;
						return schemaCompatible;
					}
					IL_0182:
					fsMetaType2 = fsMetaType3;
					cLIP_BatchScripts_DirectConverter3 = cLIP_BatchScripts_DirectConverter4;
					num = 6;
					continue;
					IL_0166:
					num3 = num2;
					cLIP_BatchScripts_DirectConverter2 = cLIP_BatchScripts_DirectConverter;
					num = 5;
					continue;
					IL_00e9:
					num = 8;
					continue;
				}
				break;
			}
			TraceRt.E0((84052236));
			goto IL_0043;
		}

		private unsafe static bool ValidateSchema(System.Type storageType, fsMetaType metaType, out string reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 22;
				goto IL_000c;
			}
			goto IL_0512;
			IL_0512:
			num = 29;
			goto IL_000c;
			IL_000c:
			fsObjectAttribute fsObjectAttribute3 = default;
			HashSet<string> hashSet3 = default;
			object obj8 = default;
			fsMetaProperty fsMetaProperty2 = default;
			int num2 = default;
			string text3 = default;
			HashSet<string> hashSet = default;
			object obj5 = default;
			List<string> list = default;
			List<string> list2 = default;
			object obj = default;
			string text = default;
			List<string> list4 = default;
			string text2 = default;
			List<string> list6 = default;
			object obj4 = default;
			while (true)
			{
				object obj6;
				HashSet<string> hashSet2;
				object obj7;
				switch (num)
				{
				case 20:
					obj6 = fsObjectAttribute3.Processor;
					goto IL_0552;
				case 9:
					obj6 = null;
					goto IL_0552;
				case 21:
					if (typeof(IMigratable).IsAssignableFrom(storageType))
					{
						goto IL_039b;
					}
					num = 15;
					continue;
				case 18:
					num = (((HashSet<string>)(hashSet3)).Add((string)(obj8)) ? 1 : 12);
					continue;
				case 8:
					fsMetaProperty2 = ((fsMetaType)(metaType)).Properties[num2];
					if (!((fsMetaProperty)(fsMetaProperty2)).ReadOnly)
					{
						num = 17;
						continue;
					}
					goto IL_00df;
				case 1:
					num2 = ExprUtility.Add((num2), (1));
					goto IL_0323;
				case 12:
					reason = "JSON 字段别名重复：" + text3 + "。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 25:
					reason = "类型包含迁移逻辑。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					hashSet = new HashSet<string>(StringComparer.Ordinal);
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0323;
				case 30:
					if (!((fsMetaProperty)(fsMetaProperty2)).AutoInstance)
					{
						num = 6;
						continue;
					}
					goto IL_00df;
				case 29:
					num = (fsGlobalConfig.CacheFieldInfo ? 5 : 3);
					continue;
				case 17:
					if (!((fsMetaProperty)(fsMetaProperty2)).WriteOnly)
					{
						num = 30;
						continue;
					}
					goto IL_00df;
				case 27:
				{
					fsObjectAttribute fsObjectAttribute2 = (fsObjectAttribute)System.Attribute.GetCustomAttribute(storageType, typeof(fsObjectAttribute), (byte)(1) != 0);
					if (fsObjectAttribute2 == null)
					{
						fsObjectAttribute3 = fsObjectAttribute2;
						num = 9;
					}
					else
					{
						fsObjectAttribute3 = fsObjectAttribute2;
						num = 20;
					}
					continue;
				}
				case 11:
					if (!System.Attribute.IsDefined(storageType, typeof(fsMigrateToAttribute), (byte)(1) != 0))
					{
						num = 10;
						continue;
					}
					goto IL_039b;
				case 13:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 包含直达路径未覆盖的序列化语义。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					if (!((HashSet<string>)(hashSet)).SetEquals((IEnumerable<string>)(CoveredJsonFields)))
					{
						num = 28;
						continue;
					}
					num = 0;
					goto IL_07b1;
				case 16:
					text3 = ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)(0))) != 0);
					num = ((!string.Equals(text3, ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)(1))) != 0), (StringComparison)(4))) ? 31 : 4);
					continue;
				case 4:
					hashSet2 = hashSet;
					obj7 = text3;
					if (TraceRt.On)
					{
						obj8 = obj7;
						hashSet3 = hashSet2;
						num = 7;
						continue;
					}
					goto IL_0570;
				case 10:
					if (!System.Attribute.IsDefined(storageType, typeof(fsMigrateVersionsAttribute), (byte)(1) != 0))
					{
						num = 21;
						continue;
					}
					goto IL_039b;
				case 23:
					num = ((!((System.Type)obj5 != null)) ? 11 : 19);
					continue;
				case 31:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 的 JSON 与 Luban 别名不一致。";
					return (byte)(0) != 0;
				case 2:
					if (!((fsMetaProperty)(fsMetaProperty2)).HasDefaultValue)
					{
						num = 16;
						continue;
					}
					goto IL_00df;
				case 5:
					reason = "CacheFieldInfo 已启用，直达路径无法保留字段反射信息。";
					return (byte)(0) != 0;
				case 14:
					if (!((fsMetaProperty)(fsMetaProperty2)).IgnoreInbuild)
					{
						num = 2;
						continue;
					}
					goto IL_00df;
				case 0:
					reason = "类型实现了序列化回调。";
					return (byte)(0) != 0;
				case 3:
					num = (typeof(IfsSerializationCallbackReceiver).IsAssignableFrom(storageType) ? 0 : 27);
					continue;
				case 19:
					reason = "类型配置了序列化处理器。";
					return (byte)(0) != 0;
				case 26:
					num = ((num2 < ((fsMetaType)(metaType)).Properties.Length) ? 8 : 24);
					continue;
				case 7:
					hashSet2 = hashSet3;
					obj7 = obj8;
					TraceRt.WS((235333440));
					goto IL_0570;
				case 6:
					if (!((fsMetaProperty)(fsMetaProperty2)).AsReference)
					{
						num = 14;
						continue;
					}
					goto IL_00df;
				case 28:
					{
						list = new List<string>();
						HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_05ed:
								num = 2;
								while (true)
								{
									List<string> list3;
									object obj2;
									switch (num)
									{
									case 0:
										list2.Add((string)obj);
										break;
									case 3:
										list3 = list;
										obj2 = text;
										if (TraceRt.On)
										{
											obj = obj2;
											list2 = list3;
											num = 1;
											continue;
										}
										goto IL_0645;
									case 1:
										list3 = list2;
										obj2 = obj;
										TraceRt.WS((341916148));
										goto IL_0645;
									default:
										text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(CoveredJsonFields)).Contains((string)(text)))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										{
											if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 4;
												continue;
											}
											goto end_IL_0598;
										}
										IL_0645:
										obj = obj2;
										list2 = list3;
										num = 0;
										continue;
									}
									goto IL_05ed;
									continue;
									end_IL_0598:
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
						list4 = new List<string>();
						enumerator = CoveredJsonFields.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0745:
								num = 2;
								while (true)
								{
									List<string> list5;
									object obj3;
									switch (num)
									{
									default:
										text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(hashSet)).Contains((string)(text2)))
										{
											num = 3;
											continue;
										}
										break;
									case 2:
										if (!((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											goto end_IL_06bb;
										}
										num = 0;
										continue;
									case 4:
										list6.Add((string)obj4);
										break;
									case 1:
										list5 = list6;
										obj3 = obj4;
										TraceRt.WS((245784086));
										goto IL_076d;
									case 3:
										{
											list5 = list4;
											obj3 = text2;
											if (TraceRt.On)
											{
												obj4 = obj3;
												list6 = list5;
												num = 1;
												continue;
											}
											goto IL_076d;
										}
										IL_076d:
										obj4 = obj3;
										list6 = list5;
										num = 4;
										continue;
									}
									goto IL_0745;
									continue;
									end_IL_06bb:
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
						num = 1;
						goto IL_07b1;
					}
					IL_0552:
					obj5 = obj6;
					num = 23;
					continue;
					IL_00df:
					num = 13;
					continue;
					IL_039b:
					num = 25;
					continue;
					IL_0570:
					obj8 = obj7;
					hashSet3 = hashSet2;
					num = 18;
					continue;
					IL_0323:
					num = 26;
					continue;
					IL_07b1:
					switch (num)
					{
					default:
						reason = ZString.Format((string)("字段集合不一致；未覆盖：{0}；多余覆盖：{1}。"), (string)(ZString.Join((string)(","), (List<string>)(list))), (string)(ZString.Join((string)(","), (List<string>)(list4))));
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 0:
						reason = null;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-135464783), (503945869))));
			goto IL_0512;
		}

		protected unsafe override fsResult DoSerialize(CLIP_BatchScripts model, Dictionary<string, fsData> serialized)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				fsResult success = fsResult.Success;
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<List<SimpleTask>>((Dictionary<string, fsData>)(serialized), (string)("actionList"), (string)("actionList"), (List<SimpleTask>)(model.actionList), (List<SimpleTask>)(DefaultModel.actionList))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<List<ConditionTask>>((Dictionary<string, fsData>)(serialized), (string)("c"), (string)("conditions"), (List<ConditionTask>)(model.conditions), (List<ConditionTask>)(DefaultModel.conditions))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<ConditionList.ConditionsCheckMode>((Dictionary<string, fsData>)(serialized), (string)("checkMode"), (string)("checkMode"), (ConditionList.ConditionsCheckMode)((int)model.checkMode), (ConditionList.ConditionsCheckMode)((int)DefaultModel.checkMode))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<int>((Dictionary<string, fsData>)(serialized), (string)("_uid"), (string)("_uid"), (model._uid), (DefaultModel._uid))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<int>((Dictionary<string, fsData>)(serialized), (string)("_id"), (string)("_id"), (model._id), (DefaultModel._id))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("_startTime"), (string)("_startTime"), (model._startTime), (DefaultModel._startTime))));
				((fsResult*)((nint)(&success)))->AddMessages((((CLIP_BatchScripts_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("enable"), (string)("_enable"), ((model._enable ? ((byte)1) : ((byte)0))) != 0, ((DefaultModel._enable ? ((byte)1) : ((byte)0))) != 0)));
				return success;
			}
			}
			TraceRt.E0((37468706));
			goto IL_0029;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref CLIP_BatchScripts model)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
			{
				fsResult success = fsResult.Success;
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<List<SimpleTask>>((Dictionary<string, fsData>)(data), (string)("actionList"), ref model.actionList, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<List<ConditionTask>>((Dictionary<string, fsData>)(data), (string)("c"), ref model.conditions, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<ConditionList.ConditionsCheckMode>((Dictionary<string, fsData>)(data), (string)("checkMode"), ref model.checkMode, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<int>((Dictionary<string, fsData>)(data), (string)("_uid"), ref model._uid, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<int>((Dictionary<string, fsData>)(data), (string)("_id"), ref model._id, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<FP>((Dictionary<string, fsData>)(data), (string)("_startTime"), ref model._startTime, ref success);
				((CLIP_BatchScripts_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("enable"), ref model._enable, ref success);
				return success;
			}
			}
			TraceRt.E0((242169933));
			goto IL_0029;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return new CLIP_BatchScripts();
			}
			TraceRt.E0((114951846));
			goto IL_0020;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string jsonName, string fieldName, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((36509338));
			}
			if (!fsGlobalConfig.SerializeDefaultValues && object.Equals(value, defaultValue))
			{
				return fsResult.Success;
			}
			return SerializeMember(data, null, jsonName, fieldName, value);
		}

		private unsafe void TryDeserializeMember<T>(Dictionary<string, fsData> data, string name, ref T target, ref fsResult result)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((226345180));
			}
			fsData fsData2 = default;
			if (CLIP_BatchScripts_DirectConverter.TryGetSerializedMember((Dictionary<string, fsData>)(data), (string)(name), out fsData2))
			{
				object obj = null;
				fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(fsData2), (System.Type)(typeof(T)), ref obj, (System.Type)(null));
				((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
				if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
				{
					target = (T)obj;
				}
			}
		}

		private static bool TryGetSerializedMember(Dictionary<string, fsData> data, string name, out fsData source)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 2;
			goto IL_0008;
			IL_0008:
			KeyValuePair<string, fsData> current = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (fsData)(source) != (fsData)(null);
				case 2:
					num = ((!data.TryGetValue(name, out source) && !fsGlobalConfig.IsCaseSensitive) ? 1 : 3);
					continue;
				case 1:
				{
					Dictionary<string, fsData>.Enumerator enumerator = data.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00bf:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									source = current.Value;
									return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_008d;
									}
									num = 2;
									continue;
								}
								current = enumerator.Current;
								if (string.Equals(current.Key, name, (StringComparison)5))
								{
									num = 0;
									continue;
								}
								goto IL_00bf;
								continue;
								end_IL_008d:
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
				break;
			}
			TraceRt.E0((210933440));
			goto IL_0028;
		}

		static CLIP_BatchScripts_DirectConverter()
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			((HashSet<string>)(hashSet)).Add((string)("_uid"));
			((HashSet<string>)(hashSet)).Add((string)("_id"));
			((HashSet<string>)(hashSet)).Add((string)("_startTime"));
			((HashSet<string>)(hashSet)).Add((string)("enable"));
			((HashSet<string>)(hashSet)).Add((string)("actionList"));
			((HashSet<string>)(hashSet)).Add((string)("c"));
			((HashSet<string>)(hashSet)).Add((string)("checkMode"));
			CoveredJsonFields = hashSet;
			DefaultModel = (CLIP_BatchScripts)((fsMetaType)(fsMetaType.Get((System.Type)(typeof(CLIP_BatchScripts))))).GetDefaultInstance();
		}
	}
}
