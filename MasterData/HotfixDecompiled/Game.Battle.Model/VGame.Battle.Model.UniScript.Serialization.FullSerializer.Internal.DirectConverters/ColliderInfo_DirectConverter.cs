namespace VGame.Battle.Model.UniScript.Serialization.FullSerializer.Internal.DirectConverters
{
	public sealed class ColliderInfo_DirectConverter : fsDirectConverter<ColliderInfo>, IfsSchemaGuardedDirectConverter
	{
		private static readonly HashSet<string> CoveredJsonFields;

		private fsMetaType validatedMetaType;

		private bool schemaCompatible;

		private string schemaMismatchReason;

		public unsafe bool IsSchemaCompatible(System.Type storageType, out string reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 8;
				goto IL_000b;
			}
			goto IL_00dc;
			IL_00dc:
			num = 0;
			goto IL_000b;
			IL_000b:
			ColliderInfo_DirectConverter colliderInfo_DirectConverter = default;
			fsMetaType fsMetaType2 = default;
			ColliderInfo_DirectConverter colliderInfo_DirectConverter4 = default;
			int num3 = default;
			fsMetaType fsMetaType3 = default;
			while (true)
			{
				ColliderInfo_DirectConverter colliderInfo_DirectConverter2;
				fsMetaType fsMetaType4;
				ColliderInfo_DirectConverter colliderInfo_DirectConverter3;
				int num2;
				switch (num)
				{
				case 0:
					num = ((!(storageType != typeof(ColliderInfo))) ? 9 : 1);
					continue;
				case 4:
					colliderInfo_DirectConverter2 = colliderInfo_DirectConverter;
					fsMetaType4 = fsMetaType2;
					TraceRt.WO((fsMetaType4), (239767971));
					goto IL_017f;
				case 5:
					colliderInfo_DirectConverter4.schemaCompatible = (byte)num3 != 0;
					colliderInfo_DirectConverter2 = this;
					fsMetaType4 = fsMetaType3;
					if (TraceRt.On)
					{
						fsMetaType2 = fsMetaType4;
						colliderInfo_DirectConverter = colliderInfo_DirectConverter2;
						num = 4;
						continue;
					}
					goto IL_017f;
				case 2:
					colliderInfo_DirectConverter3 = this;
					num2 = (ColliderInfo_DirectConverter.ValidateSchema((System.Type)(storageType), (fsMetaType)(fsMetaType3), out schemaMismatchReason) ? 1 : 0);
					if (TraceRt.On)
					{
						num3 = num2;
						colliderInfo_DirectConverter4 = colliderInfo_DirectConverter3;
						num = 3;
						continue;
					}
					goto IL_0163;
				case 3:
					colliderInfo_DirectConverter3 = colliderInfo_DirectConverter4;
					num2 = TraceRt.WI((num3), (290323296));
					goto IL_0163;
				case 9:
					fsMetaType3 = fsMetaType.Get((System.Type)(storageType));
					if (validatedMetaType != fsMetaType3)
					{
						num = 2;
						continue;
					}
					goto IL_00f2;
				case 7:
					colliderInfo_DirectConverter.validatedMetaType = fsMetaType2;
					goto IL_00f2;
				case 1:
					reason = $"存储类型不匹配：{storageType}。";
					return (byte)(0) != 0;
				case 6:
					{
						reason = schemaMismatchReason;
						return schemaCompatible;
					}
					IL_00f2:
					num = 6;
					continue;
					IL_017f:
					fsMetaType2 = fsMetaType4;
					colliderInfo_DirectConverter = colliderInfo_DirectConverter2;
					num = 7;
					continue;
					IL_0163:
					num3 = num2;
					colliderInfo_DirectConverter4 = colliderInfo_DirectConverter3;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((428286523));
			goto IL_00dc;
		}

		private unsafe static bool ValidateSchema(System.Type storageType, fsMetaType metaType, out string reason)
		{
			int num;
			if (TraceRt.On)
			{
				num = 27;
				goto IL_000c;
			}
			goto IL_03d6;
			IL_03d6:
			num = 21;
			goto IL_000c;
			IL_000c:
			HashSet<string> hashSet = default;
			int num2 = default;
			fsMetaProperty fsMetaProperty2 = default;
			string text3 = default;
			fsObjectAttribute fsObjectAttribute2 = default;
			object obj8 = default;
			object obj6 = default;
			HashSet<string> hashSet3 = default;
			List<string> list = default;
			string text = default;
			List<string> list2 = default;
			object obj = default;
			List<string> list4 = default;
			List<string> list6 = default;
			object obj4 = default;
			string text2 = default;
			while (true)
			{
				object obj7;
				HashSet<string> hashSet2;
				object obj5;
				switch (num)
				{
				case 7:
					if (!System.Attribute.IsDefined(storageType, typeof(fsMigrateToAttribute), (byte)(1) != 0))
					{
						num = 15;
						continue;
					}
					goto IL_0508;
				case 20:
					hashSet = new HashSet<string>(StringComparer.Ordinal);
					num2 = 0;
					goto IL_024c;
				case 13:
					if (!((fsMetaProperty)(fsMetaProperty2)).AutoInstance)
					{
						num = 31;
						continue;
					}
					goto IL_015b;
				case 19:
					if (typeof(IMigratable).IsAssignableFrom(storageType))
					{
						goto IL_0508;
					}
					num = 20;
					continue;
				case 10:
					reason = "JSON 字段别名重复：" + text3 + "。";
					return (byte)(0) != 0;
				case 1:
					if (!((HashSet<string>)(hashSet)).SetEquals((IEnumerable<string>)(CoveredJsonFields)))
					{
						num = 18;
						continue;
					}
					num = 1;
					goto IL_079c;
				case 26:
					num = (typeof(IfsSerializationCallbackReceiver).IsAssignableFrom(storageType) ? 3 : 14);
					continue;
				case 8:
					if (!((fsMetaProperty)(fsMetaProperty2)).IgnoreInbuild)
					{
						num = 9;
						continue;
					}
					goto IL_015b;
				case 30:
					obj7 = fsObjectAttribute2.Processor;
					goto IL_054c;
				case 9:
					if (!((fsMetaProperty)(fsMetaProperty2)).HasDefaultValue)
					{
						num = 0;
						continue;
					}
					goto IL_015b;
				case 5:
					if (!((fsMetaProperty)(fsMetaProperty2)).WriteOnly)
					{
						num = 13;
						continue;
					}
					goto IL_015b;
				case 25:
					reason = "CacheFieldInfo 已启用，直达路径无法保留字段反射信息。";
					return (byte)(0) != 0;
				case 0:
					text3 = ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					num = (string.Equals(text3, ((fsMetaProperty)(fsMetaProperty2)).GetJsonName((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0), (StringComparison)(4)) ? 2 : 24);
					continue;
				case 15:
					if (!System.Attribute.IsDefined(storageType, typeof(fsMigrateVersionsAttribute), (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0))
					{
						num = 19;
						continue;
					}
					goto IL_0508;
				case 12:
					num2 += 1;
					goto IL_024c;
				case 22:
					reason = "类型包含迁移逻辑。";
					return (byte)(0) != 0;
				case 16:
					num = ((num2 >= ((fsMetaType)(metaType)).Properties.Length) ? 1 : 11);
					continue;
				case 28:
					reason = "类型配置了序列化处理器。";
					return (byte)(0) != 0;
				case 29:
					num = (((System.Type)obj8 != null) ? 28 : 7);
					continue;
				case 4:
					obj7 = null;
					goto IL_054c;
				case 2:
					hashSet2 = hashSet;
					obj5 = text3;
					if (TraceRt.On)
					{
						obj6 = obj5;
						hashSet3 = hashSet2;
						num = 6;
						continue;
					}
					goto IL_056a;
				case 23:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 包含直达路径未覆盖的序列化语义。";
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					reason = "类型实现了序列化回调。";
					return (byte)(0) != 0;
				case 14:
				{
					fsObjectAttribute fsObjectAttribute3 = (fsObjectAttribute)System.Attribute.GetCustomAttribute(storageType, typeof(fsObjectAttribute), (byte)(1) != 0);
					if (fsObjectAttribute3 == null)
					{
						fsObjectAttribute2 = fsObjectAttribute3;
						num = 4;
					}
					else
					{
						fsObjectAttribute2 = fsObjectAttribute3;
						num = 30;
					}
					continue;
				}
				case 17:
					num = ((!((HashSet<string>)(hashSet3)).Add((string)(obj6))) ? 10 : 12);
					continue;
				case 11:
					fsMetaProperty2 = ((fsMetaType)(metaType)).Properties[num2];
					if (!((fsMetaProperty)(fsMetaProperty2)).ReadOnly)
					{
						num = 5;
						continue;
					}
					goto IL_015b;
				case 31:
					if (!((fsMetaProperty)(fsMetaProperty2)).AsReference)
					{
						num = 8;
						continue;
					}
					goto IL_015b;
				case 24:
					reason = "字段 " + ((fsMetaProperty)(fsMetaProperty2)).MemberName + " 的 JSON 与 Luban 别名不一致。";
					return (byte)(0) != 0;
				case 6:
					hashSet2 = hashSet3;
					obj5 = obj6;
					TraceRt.WS((230524806));
					goto IL_056a;
				case 21:
					num = (fsGlobalConfig.CacheFieldInfo ? 25 : 26);
					continue;
				case 18:
					{
						list = new List<string>();
						HashSet<string>.Enumerator enumerator = hashSet.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0606:
								num = 2;
								while (true)
								{
									List<string> list3;
									object obj2;
									switch (num)
									{
									default:
										text = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(CoveredJsonFields)).Contains((string)(text)))
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										list2.Add((string)obj);
										break;
									case 4:
										list3 = list2;
										obj2 = obj;
										TraceRt.WS((474448140));
										goto IL_063c;
									case 1:
										list3 = list;
										obj2 = text;
										if (TraceRt.On)
										{
											obj = obj2;
											list2 = list3;
											num = 4;
											continue;
										}
										goto IL_063c;
									case 2:
										{
											if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
											{
												num = 3;
												continue;
											}
											goto end_IL_0592;
										}
										IL_063c:
										obj = obj2;
										list2 = list3;
										num = 0;
										continue;
									}
									goto IL_0606;
									continue;
									end_IL_0592:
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
								IL_06f5:
								num = 3;
								while (true)
								{
									List<string> list5;
									object obj3;
									switch (num)
									{
									case 2:
										list6.Add((string)obj4);
										break;
									case 3:
										if (((HashSet<string>.Enumerator*)((nint)(&enumerator)))->MoveNext())
										{
											num = 4;
											continue;
										}
										goto end_IL_06b2;
									case 0:
										list5 = list4;
										obj3 = text2;
										if (TraceRt.On)
										{
											obj4 = obj3;
											list6 = list5;
											num = 1;
											continue;
										}
										goto IL_0758;
									default:
										text2 = ((HashSet<string>.Enumerator*)((nint)(&enumerator)))->Current;
										if (!((HashSet<string>)(hashSet)).Contains((string)(text2)))
										{
											num = 0;
											continue;
										}
										break;
									case 1:
										{
											list5 = list6;
											obj3 = obj4;
											TraceRt.WS((436716715));
											goto IL_0758;
										}
										IL_0758:
										obj4 = obj3;
										list6 = list5;
										num = 2;
										continue;
									}
									goto IL_06f5;
									continue;
									end_IL_06b2:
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
						goto IL_079c;
					}
					IL_079c:
					switch (num)
					{
					default:
						reason = ZString.Format((string)("字段集合不一致；未覆盖：{0}；多余覆盖：{1}。"), (string)(ZString.Join((string)(","), (List<string>)(list))), (string)(ZString.Join((string)(","), (List<string>)(list4))));
						return (byte)(0) != 0;
					case 1:
						reason = null;
						return (byte)(1) != 0;
					}
					IL_054c:
					obj8 = obj7;
					num = 29;
					continue;
					IL_056a:
					obj6 = obj5;
					hashSet3 = hashSet2;
					num = 17;
					continue;
					IL_0508:
					num = 22;
					continue;
					IL_015b:
					num = 23;
					continue;
					IL_024c:
					num = 16;
					continue;
				}
				break;
			}
			TraceRt.E0((0x7EEBB8CC ^ 1789401727));
			goto IL_03d6;
		}

		protected unsafe override fsResult DoSerialize(ColliderInfo model, Dictionary<string, fsData> serialized)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				fsResult success = fsResult.Success;
				ColliderInfo colliderInfo = new ColliderInfo();
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<EColliderType>((Dictionary<string, fsData>)(serialized), (string)("colliderType"), (string)("colliderType"), (EColliderType)((int)model.colliderType), (EColliderType)((int)colliderInfo.colliderType))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<TSVector>((Dictionary<string, fsData>)(serialized), (string)("center"), (string)("center"), (model.center), (colliderInfo.center))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<TSQuaternion>((Dictionary<string, fsData>)(serialized), (string)("rotation"), (string)("rotation"), (model.rotation), (colliderInfo.rotation))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<TSVector>((Dictionary<string, fsData>)(serialized), (string)("size"), (string)("size"), (model.size), (colliderInfo.size))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("radius"), (string)("radius"), (model.radius), (colliderInfo.radius))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<FP>((Dictionary<string, fsData>)(serialized), (string)("height"), (string)("height"), (model.height), (colliderInfo.height))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<TSVector>((Dictionary<string, fsData>)(serialized), (string)("ap"), (string)("attackPoint"), (model.attackPoint), (colliderInfo.attackPoint))));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("ad"), (string)("acceptDodge"), ((model.acceptDodge ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.acceptDodge ? ((byte)1) : ((byte)0))) != 0)));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("aa"), (string)("acceptAttack"), ((model.acceptAttack ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.acceptAttack ? ((byte)1) : ((byte)0))) != 0)));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("apa"), (string)("acceptParry"), ((model.acceptParry ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.acceptParry ? ((byte)1) : ((byte)0))) != 0)));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("ape"), (string)("acceptPerform"), ((model.acceptPerform ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.acceptPerform ? ((byte)1) : ((byte)0))) != 0)));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("afa"), (string)("acceptFakeAttack"), ((model.acceptFakeAttack ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.acceptFakeAttack ? ((byte)1) : ((byte)0))) != 0)));
				((fsResult*)((nint)(&success)))->AddMessages((((ColliderInfo_DirectConverter)(this)).SerializeIfNotDefault<bool>((Dictionary<string, fsData>)(serialized), (string)("fheb"), (string)("forceHurtEffectBox"), ((model.forceHurtEffectBox ? ((byte)1) : ((byte)0))) != 0, ((colliderInfo.forceHurtEffectBox ? ((byte)1) : ((byte)0))) != 0)));
				return success;
			}
			}
			TraceRt.E0((478280172));
			goto IL_0029;
		}

		protected unsafe override fsResult DoDeserialize(Dictionary<string, fsData> data, ref ColliderInfo model)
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
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<EColliderType>((Dictionary<string, fsData>)(data), (string)("colliderType"), ref model.colliderType, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<TSVector>((Dictionary<string, fsData>)(data), (string)("center"), ref model.center, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<TSQuaternion>((Dictionary<string, fsData>)(data), (string)("rotation"), ref model.rotation, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<TSVector>((Dictionary<string, fsData>)(data), (string)("size"), ref model.size, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<FP>((Dictionary<string, fsData>)(data), (string)("radius"), ref model.radius, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<FP>((Dictionary<string, fsData>)(data), (string)("height"), ref model.height, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<TSVector>((Dictionary<string, fsData>)(data), (string)("ap"), ref model.attackPoint, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("ad"), ref model.acceptDodge, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("aa"), ref model.acceptAttack, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("apa"), ref model.acceptParry, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("ape"), ref model.acceptPerform, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("afa"), ref model.acceptFakeAttack, ref success);
				((ColliderInfo_DirectConverter)(this)).TryDeserializeMember<bool>((Dictionary<string, fsData>)(data), (string)("fheb"), ref model.forceHurtEffectBox, ref success);
				return success;
			}
			}
			TraceRt.E0((115228037));
			goto IL_0029;
		}

		public override object CreateInstance(fsData data, System.Type storageType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return new ColliderInfo();
			}
			TraceRt.E0((231882167));
			goto IL_0038;
		}

		private fsResult SerializeIfNotDefault<T>(Dictionary<string, fsData> data, string jsonName, string fieldName, T value, T defaultValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((324568411));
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
				TraceRt.E0((0x3BE8ADA0 ^ 1031031495));
			}
			if (data.TryGetValue(name, out var value))
			{
				object obj = null;
				fsResult fsResult2 = ((fsSerializer)(Serializer)).TryDeserialize((fsData)(value), (System.Type)(typeof(T)), ref obj, (System.Type)(null));
				((fsResult*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref result)))->AddMessages((fsResult2));
				if (((fsResult*)((nint)(&fsResult2)))->Succeeded)
				{
					target = (T)obj;
				}
			}
		}

		static ColliderInfo_DirectConverter()
		{
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			((HashSet<string>)(hashSet)).Add((string)("colliderType"));
			((HashSet<string>)(hashSet)).Add((string)("center"));
			((HashSet<string>)(hashSet)).Add((string)("rotation"));
			((HashSet<string>)(hashSet)).Add((string)("size"));
			((HashSet<string>)(hashSet)).Add((string)("radius"));
			((HashSet<string>)(hashSet)).Add((string)("height"));
			((HashSet<string>)(hashSet)).Add((string)("ap"));
			((HashSet<string>)(hashSet)).Add((string)("ojt"));
			((HashSet<string>)(hashSet)).Add((string)("jtt"));
			((HashSet<string>)(hashSet)).Add((string)("jtd"));
			((HashSet<string>)(hashSet)).Add((string)("jts"));
			((HashSet<string>)(hashSet)).Add((string)("followTargetDuration"));
			((HashSet<string>)(hashSet)).Add((string)("ad"));
			((HashSet<string>)(hashSet)).Add((string)("aa"));
			((HashSet<string>)(hashSet)).Add((string)("apa"));
			((HashSet<string>)(hashSet)).Add((string)("ape"));
			((HashSet<string>)(hashSet)).Add((string)("afa"));
			((HashSet<string>)(hashSet)).Add((string)("fheb"));
			CoveredJsonFields = hashSet;
		}
	}
}
