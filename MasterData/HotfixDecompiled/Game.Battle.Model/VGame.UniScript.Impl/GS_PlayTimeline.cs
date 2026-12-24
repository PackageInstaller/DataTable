namespace VGame.UniScript.Impl
{
	[Name("播放时间轴", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("VGame/脚本")]
	[Game.Base.UniScript.CanvasCore.Design.Description("播放一个时间轴，时间轴不能并行，此节点根据时间轴上的group和eventClip自动填充事件输出和actor输入，并且可以预览时间轴，但是修改要双击打开时间轴编辑器进行修改。时间轴内嵌保存在节点上。", "")]
	[MemoryPackable(GenerateType.Object)]
	public class GS_PlayTimeline : AsyncNode, IUpdatable, IGraphElement, IResourceMapping, IMemoryPackable<GS_PlayTimeline>, IMemoryPackFormatterRegister
	{
		[Serializable]
		public enum EAssetType
		{
			Bound,
			Persistent
		}

		[Preserve]
		private sealed class GS_PlayTimelineFormatter : MemoryPackFormatter<GS_PlayTimeline>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PlayTimeline value)
			{
				GS_PlayTimeline.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref GS_PlayTimeline value)
			{
				GS_PlayTimeline.Deserialize(ref reader, ref value);
			}
		}

		[fsSerializeAs("AssetType")]
		[MemoryPackOrder(0)]
		[fsHideInInspector]
		public EAssetType AssetType;

		[fsSerializeAs("SubSkillIndex")]
		[MemoryPackOrder(1)]
		public int SubSkillIndex;

		[fsSerializeAs("_persistentId")]
		[MemoryPackOrder(2)]
		[fsHideInInspector]
		public int _persistentId;

		[fsSerializeAs("eejo")]
		[MemoryPackOrder(3)]
		[Name("启用特效Json覆盖", 0)]
		public bool enableEffectJsonOverride;

		[fsSerializeAs("ej")]
		[MemoryPackOrder(4)]
		[Name("特效Json", 0)]
		[Game.Base.UniScript.CanvasCore.Design.ShowIf("enableEffectJsonOverride", 1)]
		[ResourceMapping(EResourceMappingType.Json, 2)]
		public string effectJson;

		[fsHideInInspector]
		[fsSerializeAs("tl")]
		[MemoryPackOrder(5)]
		public Timeline MTimeline;

		[NonSerialized]
		private KeyValuePair<(int group, int track, int clip), string> _cacheOutputID;

		[NonSerialized]
		private KeyValuePair<(string name, FP startTime), string> _cacheOutputName;

		public override string name
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_000c;
				}
				goto IL_026c;
				IL_026c:
				num = 12;
				goto IL_000c;
				IL_000c:
				object obj11 = default;
				object obj10 = default;
				CCommonSkill cCommonSkill = default;
				object obj = default;
				string text3 = default;
				object obj3 = default;
				object obj2 = default;
				object obj8 = default;
				object obj6 = default;
				object obj5 = default;
				while (true)
				{
					object obj9;
					object obj7;
					string text2;
					object obj4;
					string text;
					switch (num)
					{
					case 7:
						obj9 = obj11;
						obj7 = obj10;
						text2 = "";
						goto IL_02c4;
					case 6:
					{
						CSubSkill cSubSkill = ((CCommonSkill)(cCommonSkill)).SubskillList[SubSkillIndex];
						string text4 = ZString.Format((string)("(技能{0})"), (SubSkillIndex));
						string text5 = ((CSubSkill)(cSubSkill)).Name;
						if (MTimeline == null)
						{
							obj10 = text5;
							obj11 = text4;
							num = 7;
						}
						else
						{
							obj10 = text5;
							obj11 = text4;
							num = 3;
						}
						continue;
					}
					case 10:
						if (SubSkillIndex >= 0)
						{
							num = 0;
							continue;
						}
						goto IL_01d1;
					case 1:
						obj4 = obj;
						text = ZString.Format((string)("({0})"), (((Timeline)(MTimeline)).length));
						goto IL_0294;
					case 5:
						text3 = ((string)(text3)).FormatError();
						goto IL_02d6;
					case 4:
					{
						text3 = ZString.Concat((string)(obj3), (string)(obj2));
						int num2 = ((Graph)(((Node)(this)).graph)).graphId;
						cCommonSkill = ((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).GetOrDefault((num2));
						if (cCommonSkill != null)
						{
							num = 10;
							continue;
						}
						goto IL_01d1;
					}
					case 3:
						obj9 = obj11;
						obj7 = obj10;
						text2 = $"({((Timeline)(MTimeline)).length:F})";
						goto IL_02c4;
					case 13:
						text3 = ZString.Concat((string)(obj8), (string)(obj6), (string)(obj5));
						goto IL_01d1;
					case 11:
						obj4 = obj;
						text = "";
						goto IL_0294;
					case 0:
						if (SubSkillIndex < ((CCommonSkill)(cCommonSkill)).SubskillList.Count)
						{
							num = 6;
							continue;
						}
						goto IL_01d1;
					case 9:
						text3 = ZString.Format((string)("[{0}]{1}"), (((Node)(this)).ID), (string)(text3));
						if (MTimeline != null)
						{
							num = 8;
							continue;
						}
						goto IL_02d6;
					case 8:
						if (((Timeline)(MTimeline)).HasInvalidClip())
						{
							num = 5;
							continue;
						}
						goto IL_02d6;
					case 12:
						{
							if (MTimeline == null)
							{
								obj = "播放时间轴";
								num = 11;
							}
							else
							{
								obj = "播放时间轴";
								num = 1;
							}
							continue;
						}
						IL_0294:
						obj2 = text;
						obj3 = obj4;
						num = 4;
						continue;
						IL_02c4:
						obj5 = text2;
						obj6 = obj7;
						obj8 = obj9;
						num = 13;
						continue;
						IL_01d1:
						num = 9;
						continue;
						IL_02d6:
						return text3;
					}
					break;
				}
				TraceRt.E0((515324985));
				goto IL_026c;
			}
		}

		public void Update()
		{
		}

		[MemoryPackOnDeserialized]
		public void OnAfterDeserialize()
		{
		}

		public override void OnValidate(Graph flowGraph)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_002c;
			IL_002c:
			num = 0;
			goto IL_0008;
			IL_0008:
			Timeline timeline = default;
			Timeline timeline3 = default;
			int num3 = default;
			while (true)
			{
				Timeline timeline2;
				int num2;
				switch (num)
				{
				case 3:
					timeline2 = timeline;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00f8;
				case 0:
					if (MTimeline != null)
					{
						num = 1;
						continue;
					}
					goto IL_0034;
				case 6:
					timeline2 = timeline;
					num2 = ((flowGraph is SkillGraph) ? 1 : 0);
					goto IL_00f8;
				case 5:
					((Timeline)(timeline3)).SetDeferViewClips((((byte)num3)) != 0);
					((Timeline)(MTimeline)).Validate();
					goto IL_0034;
				case 1:
				{
					((Timeline)(MTimeline)).Parent = (this);
					Timeline mTimeline = MTimeline;
					if (Threader.applicationIsPlaying)
					{
						timeline = mTimeline;
						num = 6;
					}
					else
					{
						timeline = mTimeline;
						num = 3;
					}
					continue;
				}
				case 2:
					{
						((FlowNode)(this)).OnValidate((Graph)(flowGraph));
						return;
					}
					IL_0034:
					num = 2;
					continue;
					IL_00f8:
					num3 = num2;
					timeline3 = timeline2;
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((474576152));
			goto IL_002c;
		}

		public void Refresh()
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
				((FlowNode)(this)).GatherPorts();
				return;
			}
			TraceRt.E0((164634019));
			goto IL_0020;
		}

		public string GetTriggerFlowOutputName(IActionClip eventClip, out string id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 20;
				goto IL_000c;
			}
			goto IL_0190;
			IL_0190:
			num = 10;
			goto IL_000c;
			IL_000c:
			GS_PlayTimeline gS_PlayTimeline2 = default;
			KeyValuePair<(string, FP), string> keyValuePair2 = default;
			TimelineTrack timelineTrack4 = default;
			ActorGroup actorGroup = default;
			TimelineTrack timelineTrack6 = default;
			TimelineTrack timelineTrack = default;
			(string, FP) key2 = default;
			FP fP = default;
			TimelineTrack timelineTrack10 = default;
			TimelineTrack timelineTrack9 = default;
			int num5 = default;
			int num10 = default;
			(int, int, int) key = default;
			int num7 = default;
			int num6 = default;
			GS_PlayTimeline gS_PlayTimeline3 = default;
			KeyValuePair<(int, int, int), string> keyValuePair3 = default;
			int num2 = default;
			TimelineTrack timelineTrack3 = default;
			object obj2 = default;
			int num3 = default;
			while (true)
			{
				GS_PlayTimeline gS_PlayTimeline;
				KeyValuePair<(string, FP), string> keyValuePair;
				TimelineTrack timelineTrack7;
				int num9;
				TimelineTrack timelineTrack5;
				object obj3;
				int num8;
				GS_PlayTimeline gS_PlayTimeline4;
				KeyValuePair<(int, int, int), string> keyValuePair4;
				switch (num)
				{
				case 18:
					gS_PlayTimeline = gS_PlayTimeline2;
					keyValuePair = keyValuePair2;
					TraceRt.WS((ExprUtility.Multiply((1959234995), (2060510291))));
					goto IL_0412;
				case 1:
					gS_PlayTimeline2._cacheOutputName = keyValuePair2;
					goto IL_00d6;
				case 5:
					timelineTrack7 = timelineTrack4;
					num9 = actorGroup.Id;
					goto IL_03a8;
				case 14:
					timelineTrack5 = timelineTrack6;
					obj3 = null;
					goto IL_0378;
				case 16:
					num8 = ((TimelineTrack)(timelineTrack)).ID;
					goto IL_03d4;
				case 15:
				{
					key2 = _cacheOutputName.Key;
					string text = ((IDirectable)(eventClip)).name;
					fP = ((IActionClip)(eventClip)).startTime;
					if (!(key2.Item1 != text))
					{
						num = 4;
						continue;
					}
					goto IL_034c;
				}
				case 10:
				{
					TimelineTrack obj4 = ((IActionClip)(eventClip)).parent as TimelineTrack;
					if (obj4 == null)
					{
						timelineTrack10 = obj4;
						timelineTrack6 = obj4;
						num = 14;
					}
					else
					{
						timelineTrack10 = obj4;
						timelineTrack6 = obj4;
						num = 12;
					}
					continue;
				}
				case 12:
					timelineTrack5 = timelineTrack6;
					obj3 = ((TimelineTrack)(timelineTrack10)).parent;
					goto IL_0378;
				case 4:
					if (!(key2.Item2) != (fP))
					{
						goto IL_00d6;
					}
					goto IL_034c;
				case 17:
				{
					TimelineTrack timelineTrack8 = timelineTrack9;
					num5 = num10;
					if (timelineTrack8 == null)
					{
						timelineTrack = timelineTrack8;
						num = 0;
					}
					else
					{
						timelineTrack = timelineTrack8;
						num = 16;
					}
					continue;
				}
				case 0:
					num8 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_03d4;
				case 3:
					if (key.Item3 == num7)
					{
						goto IL_00b1;
					}
					goto IL_0292;
				case 13:
					if (key.Item2 == num6)
					{
						num = 3;
						continue;
					}
					goto IL_0292;
				case 11:
					gS_PlayTimeline4 = gS_PlayTimeline3;
					keyValuePair4 = keyValuePair3;
					TraceRt.WS((203807747));
					goto IL_03f2;
				case 19:
					timelineTrack7 = timelineTrack4;
					num9 = 0;
					goto IL_03a8;
				case 9:
					gS_PlayTimeline4 = this;
					keyValuePair4 = new KeyValuePair<(int, int, int), string>((num5, num2, ((IDirectable)(eventClip)).ID), ZString.Format((string)("{0}_{1}_{2}_trigger"), (num5), (num2), (((IDirectable)(eventClip)).ID)));
					if (TraceRt.On)
					{
						keyValuePair3 = keyValuePair4;
						gS_PlayTimeline3 = gS_PlayTimeline4;
						num = 11;
						continue;
					}
					goto IL_03f2;
				case 2:
					gS_PlayTimeline3._cacheOutputID = keyValuePair3;
					goto IL_00b1;
				case 21:
				{
					TimelineTrack timelineTrack2 = timelineTrack3;
					ActorGroup obj = (obj2 as TimelineGroup) as ActorGroup;
					if (obj == null)
					{
						actorGroup = obj;
						timelineTrack4 = timelineTrack2;
						num = 19;
					}
					else
					{
						actorGroup = obj;
						timelineTrack4 = timelineTrack2;
						num = 5;
					}
					continue;
				}
				case 7:
					gS_PlayTimeline = this;
					keyValuePair = new KeyValuePair<(string, FP), string>((((IDirectable)(eventClip)).name, ((IActionClip)(eventClip)).startTime), $"{((IDirectable)(eventClip)).name}_trigger:{((IActionClip)(eventClip)).startTime:F2}");
					if (TraceRt.On)
					{
						keyValuePair2 = keyValuePair;
						gS_PlayTimeline2 = gS_PlayTimeline;
						num = 18;
						continue;
					}
					goto IL_0412;
				case 8:
				{
					num2 = num3;
					key = _cacheOutputID.Key;
					int num4 = num5;
					num6 = num2;
					num7 = ((IDirectable)(eventClip)).ID;
					if (key.Item1 == num4)
					{
						num = 13;
						continue;
					}
					goto IL_0292;
				}
				case 6:
					{
						id = _cacheOutputID.Value;
						return _cacheOutputName.Value;
					}
					IL_034c:
					num = 7;
					continue;
					IL_03d4:
					num3 = num8;
					num = 8;
					continue;
					IL_0378:
					obj2 = obj3;
					timelineTrack3 = timelineTrack5;
					num = 21;
					continue;
					IL_03f2:
					keyValuePair3 = keyValuePair4;
					gS_PlayTimeline3 = gS_PlayTimeline4;
					num = 2;
					continue;
					IL_0292:
					num = 9;
					continue;
					IL_00b1:
					num = 15;
					continue;
					IL_03a8:
					num10 = num9;
					timelineTrack9 = timelineTrack7;
					num = 17;
					continue;
					IL_00d6:
					num = 6;
					continue;
					IL_0412:
					keyValuePair2 = keyValuePair;
					gS_PlayTimeline2 = gS_PlayTimeline;
					num = 1;
					continue;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Add((-426656299), (849947117))));
			goto IL_0190;
		}

		public string GetSubSkillName()
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_000b;
			}
			goto IL_008b;
			IL_008b:
			num = 1;
			goto IL_000b;
			IL_000b:
			CCommonSkill cCommonSkill = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (SubSkillIndex < ((CCommonSkill)(cCommonSkill)).SubskillList.Count)
					{
						num = 2;
						continue;
					}
					goto IL_0113;
				case 2:
					return ((CSubSkill)(((CCommonSkill)(cCommonSkill)).SubskillList[SubSkillIndex])).Name;
				case 3:
					if (SubSkillIndex >= 0)
					{
						num = 0;
						continue;
					}
					goto IL_0113;
				case 1:
					{
						int num2 = ((Graph)(((Node)(this)).graph)).graphId;
						cCommonSkill = ((TbCommonSkill)(((Tables)(CfgManager.tables)).TbCommonSkill)).GetOrDefault((num2));
						if (cCommonSkill != null)
						{
							num = 3;
							continue;
						}
						goto IL_0113;
					}
					IL_0113:
					return string.Empty;
				}
				break;
			}
			TraceRt.E0((531982435));
			goto IL_008b;
		}

		static GS_PlayTimeline()
		{
			GS_PlayTimeline.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_2134_default;
			__obf_state_2134_3:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PlayTimeline.EAssetType>)(new UnmanagedFormatter<EAssetType>()));
				return;
			__obf_state_2134_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PlayTimeline[]>)(new ArrayFormatter<GS_PlayTimeline>()));
				goto IL_0055;
			__obf_state_2134_1:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<GS_PlayTimeline>)(new GS_PlayTimelineFormatter()));
				goto IL_00d8;
			__obf_state_2134_6:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_2134_2;
				}
				goto IL_00a0;
			__obf_state_2134_5:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PlayTimeline.EAssetType>())
				{
					goto __obf_state_2134_3;
				}
				return;
			__obf_state_2134_4:
				if (!MemoryPackFormatterProvider.IsRegistered<GS_PlayTimeline[]>())
				{
					goto __obf_state_2134_7;
				}
				goto IL_0055;
			__obf_state_2134_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_00a0;
			__obf_state_2134_default:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<GS_PlayTimeline>())
					{
						goto __obf_state_2134_1;
					}
					goto IL_00d8;
				}
			IL_00d8:
				goto __obf_state_2134_4;
			IL_0055:
				goto __obf_state_2134_6;
			IL_00a0:
				goto __obf_state_2134_5;


		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref GS_PlayTimeline? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? 13 : 13);
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.AssetType, in value.SubSkillIndex, in value._persistentId, in value.enableEffectJsonOverride);
			writer.WriteString(value.effectJson);
			writer.WritePackable(in value.MTimeline);
			writer.WriteUnmanaged(in value.nodeIndex);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref GS_PlayTimeline? value)
		{
			int num = 33;
			byte b = default;
			int iD = default;
			Timeline mTimeline = default;
			int subSkillIndex = default;
			Dictionary<string, object> inputPortValues = default;
			EAssetType assetType = default;
			int persistentId = default;
			bool flag = default;
			int num2 = default;
			int num3 = default;
			byte b2 = default;
			string uID = default;
			string text2 = default;
			string grouptag = default;
			string text = default;
			string text3 = default;
			GS_PlayTimeline gS_PlayTimeline = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 25;
						break;
					}
					goto IL_0aa2;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 49;
						break;
					}
					goto IL_0aa2;
				case 14:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 0;
						break;
					}
					goto IL_0aa2;
				case 13:
					return;
				case 17:
					value.MTimeline = mTimeline;
					goto IL_0663;
				case 4:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out subSkillIndex);
					if (b != 8)
					{
						num = 18;
						break;
					}
					goto IL_0aa2;
				case 2:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 48;
						break;
					}
					goto IL_0aa2;
				case 32:
					value._UID = uID;
					value._name = text2;
					value._grouptag = grouptag;
					value._tag = text;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.AssetType = assetType;
					value.SubSkillIndex = subSkillIndex;
					value._persistentId = persistentId;
					value.enableEffectJsonOverride = flag;
					value.effectJson = text3;
					value.MTimeline = mTimeline;
					value.nodeIndex = num2;
					goto IL_059d;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 8;
						break;
					}
					goto IL_0aa2;
				case 87:
					value.AssetType = assetType;
					goto IL_09aa;
				case 9:
					if (5 <= b)
					{
						num = 71;
						break;
					}
					goto IL_067b;
				case 15:
					num = ((value != null) ? 86 : 70);
					break;
				case 63:
					value._inputPortValues = inputPortValues;
					goto IL_0fa5;
				case 47:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					if (b != 13)
					{
					}
					goto IL_0aa2;
				case 79:
					value.SubSkillIndex = subSkillIndex;
					goto IL_052e;
				case 92:
					if (11 <= b)
					{
						num = 75;
						break;
					}
					goto IL_0a5c;
				case 94:
					value = null;
					goto IL_059d;
				case 64:
					if (6 <= b)
					{
						num = 10;
						break;
					}
					goto IL_0251;
				case 22:
					value._persistentId = persistentId;
					goto IL_0747;
				case 58:
					if (value == null)
					{
						goto IL_063d;
					}
					goto IL_0ae7;
				case 76:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_PlayTimeline.EAssetType>(out assetType);
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0aa2;
				case 74:
					if (6 <= b)
					{
						num = 63;
						break;
					}
					goto IL_0fa5;
				default:
					if (!((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out b))
					{
						num = 94;
						break;
					}
					num3 = ((!MemoryPackSerializer.release) ? 13 : 13);
					num = 83;
					break;
				case 88:
					if (2 <= b)
					{
						num = 23;
						break;
					}
					goto IL_1002;
				case 29:
					num = ((b > b2) ? 67 : 3);
					break;
				case 69:
					value._UID = uID;
					goto IL_0f59;
				case 90:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0aa2;
				case 78:
					value.nodeIndex = num2;
					goto IL_059d;
				case 67:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(GS_PlayTimeline)), ((b2)), ((b)));
					goto IL_059d;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != ExprUtility.Add((-201418147), (201418157)))
					{
						num = 28;
						break;
					}
					goto IL_0aa2;
				case 26:
					value._grouptag = grouptag;
					goto IL_04bb;
				case 45:
					value.enableEffectJsonOverride = flag;
					goto IL_02d5;
				case 62:
					if (2 <= b)
					{
						num = 51;
						break;
					}
					goto IL_0a44;
				case 39:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					_ = 13;
					goto IL_0aa2;
				case 54:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out persistentId);
					if (b != 9)
					{
						num = 27;
						break;
					}
					goto IL_0aa2;
				case 66:
					value.effectJson = text3;
					goto IL_0d5f;
				case 28:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 24;
						break;
					}
					goto IL_0aa2;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out subSkillIndex);
					if (b != 8)
					{
						num = 54;
						break;
					}
					goto IL_0aa2;
				case 80:
					value._grouptag = grouptag;
					goto IL_0c23;
				case 24:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref mTimeline);
					if (b != (12))
					{
						num = 39;
						break;
					}
					goto IL_0aa2;
				case 77:
					value._persistentId = persistentId;
					goto IL_0a50;
				case 59:
					value._ID = iD;
					goto IL_0550;
				case 5:
					value.MTimeline = mTimeline;
					goto IL_0e92;
				case 12:
					value = new GS_PlayTimeline();
					num = (MemoryPackSerializer.release ? 43 : 11);
					break;
				case 70:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_PlayTimeline.EAssetType, int, int, bool>(out assetType, out subSkillIndex, out persistentId, out flag);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					mTimeline = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable<Timeline>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_063d;
				case 72:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 14;
						break;
					}
					goto IL_0aa2;
				case 86:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					assetType = value.AssetType;
					subSkillIndex = value.SubSkillIndex;
					persistentId = value._persistentId;
					flag = value.enableEffectJsonOverride;
					text3 = value.effectJson;
					mTimeline = value.MTimeline;
					num2 = value.nodeIndex;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out iD);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_PlayTimeline.EAssetType>(out assetType);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out subSkillIndex);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out persistentId);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref mTimeline);
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out num2);
					goto IL_0ae7;
				case 3:
					num = ((value != null) ? 46 : 82);
					break;
				case 7:
					if (3 <= b)
					{
						num = 80;
						break;
					}
					goto IL_0c23;
				case 53:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 90;
						break;
					}
					goto IL_0aa2;
				case 51:
					value._name = text2;
					goto IL_0a44;
				case 91:
					value.SubSkillIndex = subSkillIndex;
					goto IL_09e5;
				case 71:
					value._ID = iD;
					goto IL_067b;
				case 31:
					if (10 <= b)
					{
						num = 45;
						break;
					}
					goto IL_02d5;
				case 6:
					value.enableEffectJsonOverride = flag;
					goto IL_0c4c;
				case 43:
					if ((1) <= b)
					{
						num = 93;
						break;
					}
					goto IL_03aa;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadPackable(ref mTimeline);
					if (b != (12))
					{
						num = 47;
						break;
					}
					goto IL_0aa2;
				case 38:
					if (5 <= b)
					{
						num = 59;
						break;
					}
					goto IL_0550;
				case 52:
					value._tag = text;
					goto IL_0c98;
				case 85:
					if (11 <= b)
					{
						num = 66;
						break;
					}
					goto IL_0d5f;
				case 18:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out persistentId);
					if (b != 9)
					{
						num = 30;
						break;
					}
					goto IL_0aa2;
				case 41:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 11)
					{
						num = 84;
						break;
					}
					goto IL_0aa2;
				case 73:
					if (8 <= b)
					{
						num = 79;
						break;
					}
					goto IL_052e;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 76;
						break;
					}
					goto IL_0aa2;
				case 56:
					if (9 <= b)
					{
						num = 77;
						break;
					}
					goto IL_0a50;
				case 30:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<bool>(out flag);
					if (b != 10)
					{
						num = 41;
						break;
					}
					goto IL_0aa2;
				case 65:
					if (7 <= b)
					{
						num = 87;
						break;
					}
					goto IL_09aa;
				case 49:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref inputPortValues);
					if (b != 6)
					{
						num = 16;
						break;
					}
					goto IL_0aa2;
				case 20:
					if (8 <= b)
					{
						num = 91;
						break;
					}
					goto IL_09e5;
				case 34:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 17;
						break;
					}
					goto IL_0663;
				case 35:
					if (13 <= b)
					{
						num = 78;
						break;
					}
					goto IL_059d;
				case 82:
					uID = null;
					text2 = null;
					grouptag = null;
					text = null;
					iD = 0;
					inputPortValues = null;
					assetType = (EAssetType)(0);
					subSkillIndex = ExprUtility.Multiply((-1691519837), (0));
					persistentId = 0;
					flag = (byte)(0) != 0;
					text3 = null;
					mTimeline = null;
					num2 = 0;
					goto IL_0eba;
				case 83:
					b2 = (byte)num3;
					num = ((b == b2) ? 15 : 29);
					break;
				case 10:
					value._inputPortValues = inputPortValues;
					goto IL_0251;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<GS_PlayTimeline.EAssetType>(out assetType);
					if (b != 7)
					{
						num = 4;
						break;
					}
					goto IL_0aa2;
				case 55:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 6;
						break;
					}
					goto IL_0c4c;
				case 93:
					value._UID = uID;
					goto IL_03aa;
				case 50:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 52;
						break;
					}
					goto IL_0c98;
				case 46:
					uID = value._UID;
					text2 = value._name;
					grouptag = value._grouptag;
					text = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					assetType = value.AssetType;
					subSkillIndex = value.SubSkillIndex;
					persistentId = value._persistentId;
					flag = value.enableEffectJsonOverride;
					text3 = value.effectJson;
					mTimeline = value.MTimeline;
					num2 = value.nodeIndex;
					goto IL_0eba;
				case 42:
					if (3 <= b)
					{
						num = 26;
						break;
					}
					goto IL_04bb;
				case 0:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 53;
						break;
					}
					goto IL_0aa2;
				case 61:
					if (9 <= b)
					{
						num = 22;
						break;
					}
					goto IL_0747;
				case 89:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 5;
						break;
					}
					goto IL_0e92;
				case 37:
					if (7 <= b)
					{
						num = 40;
						break;
					}
					goto IL_066f;
				case 40:
					value.AssetType = assetType;
					goto IL_066f;
				case 19:
					if (13 <= b)
					{
						num = 68;
						break;
					}
					goto IL_059d;
				case 8:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 2;
						break;
					}
					goto IL_0aa2;
				case 75:
					value.effectJson = text3;
					goto IL_0a5c;
				case 11:
					if ((1) <= b)
					{
						num = 69;
						break;
					}
					goto IL_0f59;
				case 23:
					value._name = text2;
					goto IL_1002;
				case 68:
					value.nodeIndex = num2;
					goto IL_059d;
				case 21:
				{
					GS_PlayTimeline? obj = value;
					if (obj == null)
					{
						gS_PlayTimeline = obj;
						num = 13;
					}
					else
					{
						gS_PlayTimeline = obj;
						num = 81;
					}
					break;
				}
				case 44:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 57;
						break;
					}
					goto IL_041b;
				case 57:
					value._tag = text;
					goto IL_041b;
				case 81:
					{
						((GS_PlayTimeline)(gS_PlayTimeline)).OnAfterDeserialize();
						return;
					}
					IL_041b:
					num = 9;
					break;
					IL_02d5:
					num = 85;
					break;
					IL_04bb:
					num = 50;
					break;
					IL_0663:
					num = 19;
					break;
					IL_066f:
					num = 20;
					break;
					IL_0f59:
					num = 62;
					break;
					IL_067b:
					num = 64;
					break;
					IL_0eba:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 72 : 36);
						break;
					}
					goto IL_0aa2;
					IL_1002:
					num = 7;
					break;
					IL_09aa:
					num = 73;
					break;
					IL_059d:
					num = 21;
					break;
					IL_0ae7:
					num = 32;
					break;
					IL_063d:
					num = 12;
					break;
					IL_0c98:
					num = 38;
					break;
					IL_0747:
					num = 31;
					break;
					IL_03aa:
					num = 88;
					break;
					IL_0c4c:
					num = 92;
					break;
					IL_09e5:
					num = 61;
					break;
					IL_0251:
					num = 37;
					break;
					IL_0aa2:
					num = 58;
					break;
					IL_0a5c:
					num = 89;
					break;
					IL_052e:
					num = 56;
					break;
					IL_0e92:
					num = 35;
					break;
					IL_0550:
					num = 74;
					break;
					IL_0a50:
					num = 55;
					break;
					IL_0c23:
					num = 44;
					break;
					IL_0fa5:
					num = 65;
					break;
					IL_0d5f:
					num = 34;
					break;
					IL_0a44:
					num = 42;
					break;
				}
			}
		}
	}
}
