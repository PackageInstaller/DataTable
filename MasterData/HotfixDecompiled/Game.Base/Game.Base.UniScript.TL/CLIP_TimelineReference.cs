namespace Game.Base.UniScript.TL
{
	[Attachable(new Type[] { typeof(NestedTimelineTrack) })]
	[MemoryPackable(GenerateType.Object)]
	[Name("Timeline 引用", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Description("引用一个公共时间轴资产", "")]
	[Game.Base.UniScript.CanvasCore.Design.Category("时间轴引用")]
	[ExecuteInEdit]
	public class CLIP_TimelineReference : ActionClip, IMemoryPackable<CLIP_TimelineReference>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class CLIP_TimelineReferenceFormatter : MemoryPackFormatter<CLIP_TimelineReference>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TimelineReference value)
			{
				CLIP_TimelineReference.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref CLIP_TimelineReference value)
			{
				CLIP_TimelineReference.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(CLIP_TimelineReference?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<string, ValueDropdownItem> <>9__20_0;

			internal ValueDropdownItem <TimelineConfig>b__20_0(string x)
			{
				return new ValueDropdownItem(Path.GetFileNameWithoutExtension(x), x);
			}
		}

		[fsSerializeAs("tlPath")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		private string _timelinePath;

		[fsSerializeAs("oInfo")]
		[MemoryPackOrder(1)]
		[MemoryPackInclude]
		[fsHideInInspector]
		private TimelineReferenceOverrideInfo _overrideInfo;

		private readonly HashSet<string> _refPathList = new HashSet<string>();

		private Timeline _refTimeline;

		public bool IsNestedCollapsed
		{
			get
			{
				int num = 0;
				NestedTimelineTrack nestedTimelineTrack = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((NestedTimelineTrack)(nestedTimelineTrack)).IsNestedCollapsed;
					case 2:
						return (byte)(1) != 0;
					}
					nestedTimelineTrack = ((ActionClip)(this)).parent as NestedTimelineTrack;
					num = ((nestedTimelineTrack != null) ? 1 : 2);
				}
			}
		}

		public string TimelinePath => _timelinePath;

		public Timeline RefTimeline
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((_refTimeline == null) ? 1 : 2);
						break;
					case 2:
						return _refTimeline;
					case 1:
						((CLIP_TimelineReference)(this)).LoadReference((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(0))) != 0);
						return _refTimeline;
					}
				}
			}
		}

		public Timeline LoadedRefTimeline => _refTimeline;

		public bool HasOverride => _overrideInfo != null;

		public override bool isValid
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CLIP_TimelineReference)(this)).RefTimeline != null;
					case 0:
						return (byte)(0) != 0;
					}
					num = (string.IsNullOrEmpty(_timelinePath) ? 0 : 1);
				}
			}
		}

		public override FP length
		{
			get
			{
				int num = 2;
				Timeline timeline = default;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (FP)(0);
					case 1:
						return ((Timeline)(timeline)).length;
					}
					Timeline refTimeline = _refTimeline;
					if (refTimeline == null)
					{
						timeline = refTimeline;
						num = 0;
					}
					else
					{
						timeline = refTimeline;
						num = 1;
					}
				}
			}
		}

		public void ReloadReference()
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
				((CLIP_TimelineReference)(this)).ResetLoadedReference();
				((CLIP_TimelineReference)(this)).LoadReference((((byte)(0))) != 0, (((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((ExprUtility.Xor((-250163517), (-161512477))));
			goto IL_0038;
		}

		public bool SyncSettingsFromRootTimeline(Timeline timeline)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005d;
			IL_005d:
			num = 2;
			goto IL_0008;
			IL_0008:
			TimelineGroup current = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					((Timeline)(timeline)).SetContext((IActor)(((IDirector)(((ActionClip)(this)).root)).context), (((byte)(1))) != 0);
					((Timeline)(timeline)).SetGraph((Graph)(((IDirector)(((ActionClip)(this)).root)).graph));
					num = ((((ActionClip)(this)).Group != null) ? 3 : 5);
					continue;
				case 2:
					num = ((timeline == null) ? 1 : 4);
					continue;
				case 3:
				{
					List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0134:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (current is ActorGroup)
									{
										num = 3;
										continue;
									}
									break;
								case 1:
									if (!enumerator.MoveNext())
									{
										goto end_IL_010a;
									}
									num = 2;
									continue;
								case 3:
									((TimelineGroup)(current)).actor = (IActor)(((TimelineGroup)(((ActionClip)(this)).Group)).actor);
									break;
								default:
									current = enumerator.Current;
									if (((TimelineGroup)(current)).referenceMode == TimelineGroup.ActorReferenceMode.UseOriginal)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_0134;
								continue;
								end_IL_010a:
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
					return 0 switch
					{
						_ => (byte)(1) != 0, 
					};
				}
				}
				break;
			}
			TraceRt.E0((407331264));
			goto IL_005d;
		}

		private IEnumerable TimelineConfig()
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 1;
			goto IL_000b;
			IL_000b:
			Func<string, ValueDropdownItem> func = default;
			HashSet<string> hashSet = default;
			while (true)
			{
				HashSet<string> hashSet2;
				Func<string, ValueDropdownItem> func2;
				switch (num)
				{
				case 5:
					hashSet2 = _refPathList;
					func2 = <>c.<>9__20_0;
					if (func2 == null)
					{
						func = func2;
						hashSet = hashSet2;
						num = 2;
						continue;
					}
					goto IL_00ce;
				case 4:
					((CLIP_TimelineReference)(this)).GetReferencePathList();
					goto IL_00aa;
				case 2:
					hashSet2 = hashSet;
					func2 = (<>c.<>9__20_0 = (string x) => new ValueDropdownItem(Path.GetFileNameWithoutExtension(x), x));
					goto IL_00ce;
				case 1:
					if (((HashSet<string>)(_refPathList)).Count == 0)
					{
						num = 4;
						continue;
					}
					goto IL_00aa;
				case 0:
					{
						return ((IEnumerable<ValueDropdownItem>)(((IEnumerable<string>)(hashSet)).Select((Func<string, ValueDropdownItem>)(func)))).ToList();
					}
					IL_00ce:
					func = func2;
					hashSet = hashSet2;
					num = 0;
					continue;
					IL_00aa:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((274671281));
			goto IL_002b;
		}

		private void GetReferencePathList()
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			HashSet<string> hashSet = default;
			while (true)
			{
				HashSet<string> hashSet2;
				switch (num)
				{
				case 2:
					hashSet2 = _refPathList;
					if (TraceRt.On)
					{
						hashSet = hashSet2;
						num = 3;
						continue;
					}
					goto IL_0099;
				case 3:
					hashSet2 = hashSet;
					TraceRt.WS((ExprUtility.Multiply((152054553), (-1639065514))));
					goto IL_0099;
				case 0:
					{
						((HashSet<string>)(hashSet)).Clear();
						return;
					}
					IL_0099:
					hashSet = hashSet2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-1687088823), (1847159942))));
			goto IL_0020;
		}

		private void OnTimelineChange()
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
				((CLIP_TimelineReference)(this)).LoadReference((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0, (((byte)(1))) != 0);
				return;
			}
			TraceRt.E0((0x3B82B171 ^ 777454991));
			goto IL_0038;
		}

		private void LoadReference(bool pathChanged = false, bool readFromDisk = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0119;
			IL_0119:
			num = 6;
			goto IL_0008;
			IL_0008:
			CLIP_TimelineReference cLIP_TimelineReference3 = default;
			Timeline timeline3 = default;
			CLIP_TimelineReference cLIP_TimelineReference = default;
			Timeline timeline = default;
			while (true)
			{
				CLIP_TimelineReference cLIP_TimelineReference4;
				Timeline timeline4;
				CLIP_TimelineReference cLIP_TimelineReference2;
				Timeline timeline2;
				switch (num)
				{
				case 1:
					cLIP_TimelineReference3._refTimeline = timeline3;
					num = ((_refTimeline != null) ? 7 : 3);
					continue;
				case 4:
					cLIP_TimelineReference4 = cLIP_TimelineReference3;
					timeline4 = timeline3;
					TraceRt.WO((timeline4), (0x47B1AC89 ^ 1267429119));
					goto IL_0131;
				case 3:
					((CLIP_TimelineReference)(this)).ResetLoadedReference();
					return;
				case 6:
					cLIP_TimelineReference4 = this;
					timeline4 = ((CLIP_TimelineReference)(this)).LoadSourceTimeline(((readFromDisk ? ((byte)1) : ((byte)0))) != 0);
					if (TraceRt.On)
					{
						timeline3 = timeline4;
						cLIP_TimelineReference3 = cLIP_TimelineReference4;
						num = 4;
						continue;
					}
					goto IL_0131;
				case 2:
					cLIP_TimelineReference2 = cLIP_TimelineReference;
					timeline2 = timeline;
					TraceRt.WO((timeline2), (492534643));
					goto IL_014c;
				case 7:
					((Timeline)(_refTimeline)).Parent = (this);
					cLIP_TimelineReference2 = this;
					timeline2 = CLIP_TimelineReference.ApplyOverrideInfo((Timeline)(_refTimeline), (TimelineReferenceOverrideInfo)(_overrideInfo));
					if (TraceRt.On)
					{
						timeline = timeline2;
						cLIP_TimelineReference = cLIP_TimelineReference2;
						num = 2;
						continue;
					}
					goto IL_014c;
				case 0:
					{
						cLIP_TimelineReference._refTimeline = timeline;
						return;
					}
					IL_0131:
					timeline3 = timeline4;
					cLIP_TimelineReference3 = cLIP_TimelineReference4;
					num = 1;
					continue;
					IL_014c:
					timeline = timeline2;
					cLIP_TimelineReference = cLIP_TimelineReference2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E2((421768325), (pathChanged ? 1 : 0), (readFromDisk ? 1 : 0));
			goto IL_0119;
		}

		private void ResetLoadedReference()
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 2;
			goto IL_0008;
			IL_0008:
			object obj = default;
			CLIP_TimelineReference cLIP_TimelineReference = default;
			while (true)
			{
				CLIP_TimelineReference cLIP_TimelineReference2;
				object obj2;
				switch (num)
				{
				case 2:
					cLIP_TimelineReference2 = this;
					obj2 = null;
					if (TraceRt.On)
					{
						obj = obj2;
						cLIP_TimelineReference = cLIP_TimelineReference2;
						num = 1;
						continue;
					}
					goto IL_007a;
				case 1:
					cLIP_TimelineReference2 = cLIP_TimelineReference;
					obj2 = obj;
					TraceRt.WO((obj2), (439063916));
					goto IL_007a;
				case 3:
					{
						cLIP_TimelineReference._refTimeline = (Timeline)obj;
						return;
					}
					IL_007a:
					obj = obj2;
					cLIP_TimelineReference = cLIP_TimelineReference2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((108668311));
			goto IL_0020;
		}

		private Timeline LoadSourceTimeline(bool readFromDisk)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (!string.IsNullOrEmpty(_timelinePath))
					{
						goto IL_0037;
					}
					return null;
				case 0:
				{
					string text = UniScriptPath.GetTimelineReferencePath((string)(_timelinePath), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					try
					{
						return 0 switch
						{
							_ => SerializeHelper.Deserialize<Timeline>((string)(text), (((byte)(1))) != 0), 
						};
					}
					catch
					{
						switch (0)
						{
						default:
							Log.Error((string)(ZString.Format((string)("时间轴引用反序列化失败，路径：{0}"), (string)(text))));
							return null;
						}
					}
				}
				}
				break;
				IL_0037:
				num = 0;
			}
			TraceRt.E1((115846169), (readFromDisk ? 1 : 0));
			goto IL_0057;
		}

		private static Timeline ApplyOverrideInfo(Timeline timeline, TimelineReferenceOverrideInfo overrideInfo)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_0024;
			IL_0024:
			num = 0;
			goto IL_0009;
			IL_0009:
			TimelineTrack current = default;
			TimelineReferenceTrackOverrideInfo value = default;
			ActionClip current2 = default;
			TimelineReferenceClipOverrideInfo value2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (timeline != null)
					{
						if (overrideInfo != null)
						{
							goto IL_0047;
						}
						return timeline;
					}
					return null;
				case 2:
				{
					List<TimelineGroup>.Enumerator enumerator = timeline.groups.GetEnumerator();
					try
					{
						while (true)
						{
							switch (0)
							{
							}
							if (enumerator.MoveNext())
							{
								switch (0)
								{
								}
								List<TimelineTrack>.Enumerator enumerator2 = ((TimelineGroup)(enumerator.Current)).tracks.GetEnumerator();
								try
								{
									while (true)
									{
										switch (0)
										{
										default:
										{
											if (!enumerator2.MoveNext())
											{
												break;
											}
											num = 0;
											while (true)
											{
												switch (num)
												{
												default:
													current = enumerator2.Current;
													if (overrideInfo.TrackInfos.TryGetValue(((TimelineTrack)(current)).UID, out value))
													{
														num = 1;
														continue;
													}
													goto IL_00c7;
												case 1:
													((TimelineTrack)(current)).isActive = ((value.Active ? ((byte)1) : ((byte)0))) != 0;
													goto IL_00c7;
												case 2:
													break;
													IL_00c7:
													num = 2;
													continue;
												}
												break;
											}
											List<ActionClip>.Enumerator enumerator3 = current._serializeActionClips.GetEnumerator();
											try
											{
												while (true)
												{
													IL_0156:
													num = 0;
													while (true)
													{
														switch (num)
														{
														case 0:
															if (!enumerator3.MoveNext())
															{
																goto end_IL_0134;
															}
															num = 2;
															continue;
														case 1:
															((ActionClip)(current2)).isActive = ((value2.Active ? ((byte)1) : ((byte)0))) != 0;
															break;
														case 3:
															if (overrideInfo.ClipInfos.TryGetValue(current2._uid, out value2))
															{
																num = 1;
																continue;
															}
															break;
														default:
															current2 = enumerator3.Current;
															if (current2 != null)
															{
																num = 3;
																continue;
															}
															break;
														}
														goto IL_0156;
														continue;
														end_IL_0134:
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
													((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
													break;
												}
											}
											continue;
										}
										}
										break;
									}
								}
								finally
								{
									switch (0)
									{
									default:
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
										break;
									}
								}
								continue;
							}
							return timeline;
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
				}
				}
				break;
				IL_0047:
				num = 2;
			}
			TraceRt.E0((445694419));
			goto IL_0024;
		}

		static CLIP_TimelineReference()
		{
			CLIP_TimelineReference.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_7_default;
			__obf_state_7_1:
				if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TimelineReference[]>())
				{
					goto __obf_state_7_3;
				}
				return;
			__obf_state_7_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TimelineReference[]>)(new ArrayFormatter<CLIP_TimelineReference>()));
				return;
			__obf_state_7_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<CLIP_TimelineReference>)(new CLIP_TimelineReferenceFormatter()));
				goto IL_0045;
			__obf_state_7_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<CLIP_TimelineReference>())
					{
						goto __obf_state_7_2;
					}
					goto IL_0045;
				}
			IL_0045:
				goto __obf_state_7_1;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref CLIP_TimelineReference? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte propertyCount = (byte)(MemoryPackSerializer.release ? 6 : 6);
			writer.WriteUnmanagedWithObjectHeader(propertyCount, in value._id, in value._startTime, in value._enable, in value._uid);
			writer.WriteString(value._timelinePath);
			writer.WritePackable(in value._overrideInfo);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref CLIP_TimelineReference? value)
		{
			int num = 31;
			FP fP = default;
			byte b = default;
			int id = default;
			bool enable = default;
			int uid = default;
			TimelineReferenceOverrideInfo overrideInfo = default;
			string timelinePath = default;
			byte b2 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					value._startTime = fP;
					goto IL_0717;
				case 7:
					timelinePath = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 44;
						break;
					}
					goto IL_05e7;
				case 6:
					if (5 <= b)
					{
						num = 34;
						break;
					}
					goto IL_0217;
				case 25:
					if (3 <= b)
					{
						num = 33;
						break;
					}
					goto IL_0223;
				case 29:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int, FP, bool, int>(out *(int*)((UIntPtr)(&id)), out *(FP*)((UIntPtr)(&fP)), out *(bool*)((UIntPtr)(&enable)), out *(int*)((UIntPtr)(&uid)));
					timelinePath = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					overrideInfo = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable<TimelineReferenceOverrideInfo>();
					goto IL_02d3;
				case 39:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					timelinePath = value._timelinePath;
					overrideInfo = value._overrideInfo;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					timelinePath = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(TimelineReferenceOverrideInfo?*)((UIntPtr)(&overrideInfo)));
					goto IL_05a3;
				case 19:
					b2 = (byte)num2;
					num = ((b != b2) ? 47 : 38);
					break;
				case 47:
					num = ((b <= b2) ? 9 : 8);
					break;
				case 4:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 21;
						break;
					}
					goto IL_05e7;
				case 0:
					value._overrideInfo = overrideInfo;
					return;
				case 21:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 46;
						break;
					}
					goto IL_05e7;
				case 37:
					if ((1) <= b)
					{
						num = 23;
						break;
					}
					goto IL_0100;
				case 11:
					value._enable = enable;
					goto IL_035e;
				case 43:
					if (2 <= b)
					{
						num = 17;
						break;
					}
					goto IL_0717;
				case 33:
					value._enable = enable;
					goto IL_0223;
				case 45:
					value._id = id;
					value._startTime = fP;
					value._enable = enable;
					value._uid = uid;
					value._timelinePath = timelinePath;
					value._overrideInfo = overrideInfo;
					return;
				case 30:
					value._uid = uid;
					goto IL_0425;
				case 41:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 14;
						break;
					}
					goto IL_05e7;
				case 44:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(TimelineReferenceOverrideInfo?*)((UIntPtr)(&overrideInfo)));
					if (b != 6)
					{
					}
					goto IL_05e7;
				case 5:
					if (6 <= b)
					{
						num = 0;
						break;
					}
					return;
				case 10:
					if (value == null)
					{
						goto IL_02d3;
					}
					goto IL_05a3;
				case 38:
					num = ((value != null) ? 39 : 29);
					break;
				case 8:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(CLIP_TimelineReference)), ((b2)), ((b)));
					return;
				case 26:
					value = new CLIP_TimelineReference();
					num = (MemoryPackSerializer.release ? 37 : 1);
					break;
				case 14:
					timelinePath = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 5)
					{
						num = 12;
						break;
					}
					goto IL_05e7;
				case 23:
					value._id = id;
					goto IL_0100;
				case 13:
					value._overrideInfo = overrideInfo;
					return;
				case 46:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 41;
						break;
					}
					goto IL_05e7;
				case 1:
					if ((1) <= b)
					{
						num = 36;
						break;
					}
					goto IL_0694;
				case 16:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_0352;
				case 3:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<FP>(out *(FP*)((UIntPtr)(&fP)));
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_05e7;
				case 42:
					value._startTime = fP;
					goto IL_0352;
				case 22:
					if (6 <= b)
					{
						num = 13;
						break;
					}
					return;
				case 20:
					value = null;
					return;
				case 24:
					id = 0;
					fP = default;
					enable = (byte)(0) != 0;
					uid = 0;
					timelinePath = null;
					overrideInfo = null;
					goto IL_04d0;
				case 34:
					value._timelinePath = timelinePath;
					goto IL_0217;
				case 12:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadPackable(ref *(TimelineReferenceOverrideInfo?*)((UIntPtr)(&overrideInfo)));
					_ = 6;
					goto IL_05e7;
				case 27:
					value._uid = uid;
					goto IL_0466;
				case 49:
					if (3 <= b)
					{
						num = 11;
						break;
					}
					goto IL_035e;
				case 32:
					value._timelinePath = timelinePath;
					goto IL_0811;
				case 15:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&uid)));
					if (b != 4)
					{
						num = 7;
						break;
					}
					goto IL_05e7;
				case 18:
					id = value._id;
					fP = value._startTime;
					enable = value._enable;
					uid = value._uid;
					timelinePath = value._timelinePath;
					overrideInfo = value._overrideInfo;
					goto IL_04d0;
				case 40:
					if (5 <= b)
					{
						num = 32;
						break;
					}
					goto IL_0811;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out *(bool*)((UIntPtr)(&enable)));
					if (b != 3)
					{
						num = 15;
						break;
					}
					goto IL_05e7;
				case 28:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 27;
						break;
					}
					goto IL_0466;
				case 36:
					value._id = id;
					goto IL_0694;
				default:
					if (!((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = 20;
						break;
					}
					num2 = ((!MemoryPackSerializer.release) ? 6 : 6);
					num = 19;
					break;
				case 9:
					num = ((value == null) ? 24 : 18);
					break;
				case 35:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&id)));
					if (b != (1))
					{
						num = 3;
						break;
					}
					goto IL_05e7;
				case 48:
					{
						if (4 <= b)
						{
							num = 30;
							break;
						}
						goto IL_0425;
					}
					IL_02d3:
					num = 26;
					break;
					IL_0425:
					num = 6;
					break;
					IL_035e:
					num = 48;
					break;
					IL_05e7:
					num = 10;
					break;
					IL_0811:
					num = 5;
					break;
					IL_0100:
					num = 16;
					break;
					IL_0466:
					num = 40;
					break;
					IL_04d0:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 35 : 4);
						break;
					}
					goto IL_05e7;
					IL_0223:
					num = 28;
					break;
					IL_0352:
					num = 25;
					break;
					IL_0694:
					num = 43;
					break;
					IL_0217:
					num = 22;
					break;
					IL_0717:
					num = 49;
					break;
					IL_05a3:
					num = 45;
					break;
				}
			}
		}
	}
}
