namespace VGame.UniScript.Impl
{
	[Game.Base.UniScript.CanvasCore.Design.Name("剧情分支节点", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("B_Animation/剧情分支节点")]
	[ViewScript]
	[MemoryPackable(GenerateType.Object)]
	public class ANI_CheckStoryCfg : FlowNode, IMemoryPackable<ANI_CheckStoryCfg>, IMemoryPackFormatterRegister
	{
		[MemoryPack.Internal.Preserve]
		private sealed class ANI_CheckStoryCfgFormatter : MemoryPackFormatter<ANI_CheckStoryCfg>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ANI_CheckStoryCfg value)
			{
				ANI_CheckStoryCfg.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref ANI_CheckStoryCfg value)
			{
				ANI_CheckStoryCfg.Deserialize(ref reader, ref value);
			}
		}

		[Game.Base.UniScript.CanvasCore.Design.Name("剧情分支ID", 0)]
		[fsSerializeAs("DialogueNodeID")]
		[HideInInspector]
		[MemoryPackOrder(0)]
		public int DialogueNodeID;

		[Game.Base.UniScript.CanvasCore.Design.Name("区间列表", 0)]
		[fsSerializeAs("RangeDatas")]
		[HideInInspector]
		[MemoryPackOrder(1)]
		public List<RangeData> RangeDatas;

		[Game.Base.UniScript.CanvasCore.Design.Name("默认场景", 0)]
		[fsSerializeAs("sceneID")]
		[HideInInspector]
		[MemoryPackOrder(2)]
		public int sceneID;

		[Game.Base.UniScript.CanvasCore.Design.Name("角色指定场景", 0)]
		[fsSerializeAs("characterSceneID")]
		[HideInInspector]
		[MemoryPackOrder(3)]
		public List<CharacterOpenScene> characterSceneID = new List<CharacterOpenScene>();

		[NonSerialized]
		public FlowOutput output;

		[NonSerialized]
		private NodeData _nodeData;

		[NonSerialized]
		private Vector2 _tableScroll;

		[NonSerialized]
		private int _newStart;

		[NonSerialized]
		private int _newEnd = 300;

		[NonSerialized]
		private string _newModuleName = "新模块";

		[NonSerialized]
		private ActorType _newActorType;

		public int LoadSceneID
		{
			get
			{
				int num = 5;
				StoryComponent storyComponent = default;
				int result = default;
				ET.Scene scene = default;
				object obj = default;
				CharacterOpenScene current = default;
				while (true)
				{
					object obj2;
					switch (num)
					{
					case 4:
						if (((StoryComponent)(storyComponent)).CharacterSlots.Count > 0)
						{
							num = 0;
							continue;
						}
						break;
					default:
					{
						result = sceneID;
						ET.Scene clientScene = YIUIComponent.ClientScene;
						if (clientScene == null)
						{
							scene = clientScene;
							num = 1;
						}
						else
						{
							scene = clientScene;
							num = 3;
						}
						continue;
					}
					case 1:
						obj2 = null;
						goto IL_00b4;
					case 3:
						obj2 = ((Entity)(scene)).GetComponent<StoryComponent>();
						goto IL_00b4;
					case 2:
						storyComponent = (StoryComponent)obj;
						if (storyComponent != null)
						{
							num = 4;
							continue;
						}
						break;
					case 0:
						{
							IPCharacterEnum iPCharacterEnum = ((CharacterTeamSlot)(((StoryComponent)(storyComponent)).CharacterSlots[0])).GetCharacterEnum();
							List<CharacterOpenScene>.Enumerator enumerator = characterSceneID.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0125:
									num = 0;
									while (true)
									{
										switch (num)
										{
										case 2:
											result = current.sceneID;
											goto end_IL_00fd;
										case 0:
											if (enumerator.MoveNext())
											{
												num = 1;
												continue;
											}
											goto end_IL_00fd;
										}
										current = enumerator.Current;
										if (current.characterIP == iPCharacterEnum)
										{
											num = 2;
											continue;
										}
										goto IL_0125;
										continue;
										end_IL_00fd:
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
							break;
						}
						IL_00b4:
						obj = obj2;
						num = 2;
						continue;
					}
					break;
				}
				return result;
			}
		}

		public NodeData GetNodeData()
		{
			int num = 5;
			BAnimationGraph bAnimationGraph = default;
			while (true)
			{
				switch (num)
				{
				default:
					bAnimationGraph = ((Node)(this)).graph as BAnimationGraph;
					if (bAnimationGraph != null)
					{
						num = 1;
						break;
					}
					return null;
				case 2:
					RangeDatas = _nodeData.RangeDatas;
					goto IL_0036;
				case 0:
					return _nodeData;
				case 1:
					num = ((_nodeData != null) ? 0 : 3);
					break;
				case 3:
				{
					NodeSystem nodeSystem = NodeSystem.Instance;
					TraceRt.ViewEnter((331165509));
					string text = ((Node)(this)).UID;
					TraceRt.ViewExit();
					_nodeData = ((NodeSystem)(nodeSystem)).GetOrCreate((string)(text), (((Graph)(bAnimationGraph)).graphId), (DialogueNodeID), (List<RangeData>)(RangeDatas));
					if (_nodeData != null)
					{
						num = 2;
						break;
					}
					goto IL_0036;
				}
				case 4:
					{
						return _nodeData;
					}
					IL_0036:
					num = 4;
					break;
				}
			}
		}

		protected override void NodeBeforeSerialize()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((NodeData)(_nodeData)).Flush();
					RangeDatas = _nodeData.RangeDatas;
					DialogueNodeID = _nodeData.DialogueNodeID;
					return;
				}
				((FlowNode)(this)).NodeBeforeSerialize();
				if (_nodeData != null)
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		public override void OnGraphStarted()
		{
			TraceRt.ViewEnter((452293133));
			((Node)(this)).OnGraphStarted();
			TraceRt.ViewExit();
		}

		static ANI_CheckStoryCfg()
		{
			ANI_CheckStoryCfg.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
						goto __obf_state_702_default;
			__obf_state_702_3:
				if (!MemoryPackFormatterProvider.IsRegistered<List<CharacterOpenScene>>())
				{
					goto __obf_state_702_6;
				}
				return;
			__obf_state_702_4:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<RangeData>>)(new ListFormatter<RangeData>()));
				goto IL_00ec;
			__obf_state_702_5:
				if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
				{
					goto __obf_state_702_9;
				}
				goto IL_0124;
			__obf_state_702_8:
				if (!MemoryPackFormatterProvider.IsRegistered<ANI_CheckStoryCfg[]>())
				{
					goto __obf_state_702_7;
				}
				goto IL_012f;
			__obf_state_702_7:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ANI_CheckStoryCfg[]>)(new ArrayFormatter<ANI_CheckStoryCfg>()));
				goto IL_012f;
			__obf_state_702_default:
				if (!MemoryPackFormatterProvider.IsRegistered<ANI_CheckStoryCfg>())
				{
					goto __obf_state_702_2;
				}
				goto IL_00d0;
			__obf_state_702_2:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<ANI_CheckStoryCfg>)(new ANI_CheckStoryCfgFormatter()));
				goto IL_00d0;
			__obf_state_702_6:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<CharacterOpenScene>>)(new ListFormatter<CharacterOpenScene>()));
				return;
			__obf_state_702_9:
				MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
				goto IL_0124;
			__obf_state_702_1:
				{
					if (!MemoryPackFormatterProvider.IsRegistered<List<RangeData>>())
					{
						goto __obf_state_702_4;
					}
					goto IL_00ec;
				}
			IL_0124:
				goto __obf_state_702_1;
			IL_00d0:
				goto __obf_state_702_8;
			IL_00ec:
				goto __obf_state_702_3;
			IL_012f:
				goto __obf_state_702_5;


		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref ANI_CheckStoryCfg? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (10) : (10));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteUnmanaged(in value.DialogueNodeID);
			writer.WriteValue(in value.RangeDatas);
			writer.WriteUnmanaged(in value.sceneID);
			ListFormatter.SerializePackable(ref writer, value.characterSceneID);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref ANI_CheckStoryCfg? value)
		{
			int num = 74;
			int dialogueNodeID = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			List<RangeData> rangeDatas = default;
			int num3 = default;
			List<CharacterOpenScene> list = default;
			byte b = default;
			byte b2 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			int num2 = default;
			while (true)
			{
				int num4;
				switch (num)
				{
				case 5:
					value.DialogueNodeID = dialogueNodeID;
					goto IL_06ff;
				case 55:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dialogueNodeID = value.DialogueNodeID;
					rangeDatas = value.RangeDatas;
					num3 = value.sceneID;
					list = value.characterSceneID;
					goto IL_09e2;
				case 71:
					num = ((value == null) ? 73 : 55);
					break;
				case 4:
					if (7 <= b)
					{
						num = 5;
						break;
					}
					goto IL_06ff;
				case 9:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_04a3;
				case 37:
					if (6 <= b)
					{
						num = 65;
						break;
					}
					goto IL_03f2;
				case 35:
					if (7 <= b)
					{
						num = 15;
						break;
					}
					goto IL_0c48;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = ((!MemoryPackSerializer.release) ? 10 : 0);
					}
					else
					{
						num = 54;
					}
					break;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 63;
						break;
					}
					goto IL_0580;
				case 72:
					value.sceneID = num3;
					goto IL_073f;
				case 42:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 28;
						break;
					}
					goto IL_0580;
				case 52:
					if (8 <= b)
					{
						num = 8;
						break;
					}
					goto IL_01d5;
				case 0:
					num4 = ExprUtility.Add((-201418147), (201418157));
					goto IL_0cd2;
				case 3:
					value._grouptag = grouptag;
					goto IL_06da;
				case 34:
					value._tag = text2;
					goto IL_04d5;
				case 70:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list)));
					_ = 10;
					goto IL_0580;
				case 68:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dialogueNodeID)));
					if (b != 7)
					{
						num = 2;
						break;
					}
					goto IL_0580;
				case 20:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 34;
						break;
					}
					goto IL_04d5;
				case 18:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dialogueNodeID)));
					rangeDatas = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<RangeData>>();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					list = ListFormatter.DeserializePackable<CharacterOpenScene>(ref reader);
					goto IL_04e1;
				case 65:
					value._inputPortValues = inputPortValues;
					goto IL_03f2;
				case 19:
					value._name = text;
					goto IL_058c;
				case 66:
					if (3 <= b)
					{
						num = 12;
						break;
					}
					goto IL_07ae;
				case 58:
					num = ((b > b2) ? 31 : 71);
					break;
				case 26:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 43;
						break;
					}
					goto IL_06f3;
				case 29:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 1;
						break;
					}
					goto IL_0580;
				case 75:
					if (10 <= b)
					{
						num = 61;
						break;
					}
					return;
				case 27:
					value.sceneID = num3;
					goto IL_0bb0;
				case 28:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 11;
						break;
					}
					goto IL_0580;
				case 38:
					if (2 <= b)
					{
						num = 30;
						break;
					}
					goto IL_03aa;
				case 24:
					if ((1) <= b)
					{
						num = 44;
						break;
					}
					goto IL_0727;
				case 45:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 23;
						break;
					}
					goto IL_0580;
				case 53:
					if (value == null)
					{
						goto IL_04e1;
					}
					goto IL_0aa1;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 45;
						break;
					}
					goto IL_0580;
				case 67:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 59;
						break;
					}
					goto IL_0580;
				case 36:
					value.characterSceneID = list;
					return;
				case 47:
					if (3 <= b)
					{
						num = 3;
						break;
					}
					goto IL_06da;
				case 22:
					if (9 <= b)
					{
						num = 72;
						break;
					}
					goto IL_073f;
				case 10:
					num4 = 10;
					goto IL_0cd2;
				case 69:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 70;
						break;
					}
					goto IL_0580;
				case 33:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 40;
						break;
					}
					goto IL_0b16;
				case 60:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<RangeData>?*)((UIntPtr)(&rangeDatas)));
					if (b != 8)
					{
						num = 46;
						break;
					}
					goto IL_0580;
				case 11:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != ExprUtility.Add((2018297415), (-2018297411)))
					{
						num = 25;
						break;
					}
					goto IL_0580;
				case 13:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 42;
						break;
					}
					goto IL_0580;
				case 61:
					value.characterSceneID = list;
					return;
				case 50:
					value.RangeDatas = rangeDatas;
					goto IL_04a3;
				case 31:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(ANI_CheckStoryCfg)), ((b2)), ((b)));
					return;
				case 59:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 56;
						break;
					}
					goto IL_0580;
				case 16:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					dialogueNodeID = value.DialogueNodeID;
					rangeDatas = value.RangeDatas;
					num3 = value.sceneID;
					list = value.characterSceneID;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dialogueNodeID)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<RangeData>?*)((UIntPtr)(&rangeDatas)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list)));
					goto IL_0aa1;
				case 21:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.DialogueNodeID = dialogueNodeID;
					value.RangeDatas = rangeDatas;
					value.sceneID = num3;
					value.characterSceneID = list;
					return;
				case 51:
					if (9 <= b)
					{
						num = 27;
						break;
					}
					goto IL_0bb0;
				case 63:
					ListFormatter.DeserializePackable(ref reader, ref *(List<CharacterOpenScene?>?*)((UIntPtr)(&list)));
					if (b != 10)
					{
					}
					goto IL_0580;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<RangeData>?*)((UIntPtr)(&rangeDatas)));
					if (b != 8)
					{
						num = 69;
						break;
					}
					goto IL_0580;
				case 1:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 68;
						break;
					}
					goto IL_0580;
				case 40:
					value._tag = text2;
					goto IL_0b16;
				case 8:
					value.RangeDatas = rangeDatas;
					goto IL_01d5;
				case 57:
					value._ID = iD;
					goto IL_0768;
				case 14:
					if (ExprUtility.Add((-201418147), (201418157)) <= b)
					{
						num = 36;
						break;
					}
					return;
				case 32:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 29;
						break;
					}
					goto IL_0580;
				case 15:
					value.DialogueNodeID = dialogueNodeID;
					goto IL_0c48;
				case 43:
					value._UID = uID;
					goto IL_06f3;
				case 73:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = 0;
					inputPortValues = null;
					dialogueNodeID = 0;
					rangeDatas = null;
					num3 = 0;
					list = null;
					goto IL_09e2;
				case 64:
					value._ID = iD;
					goto IL_032e;
				case 30:
					value._name = text;
					goto IL_03aa;
				case 12:
					value._grouptag = grouptag;
					goto IL_07ae;
				case 17:
					if (2 <= b)
					{
						num = 19;
						break;
					}
					goto IL_058c;
				case 62:
					num = ((value == null) ? 18 : 16);
					break;
				case 56:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 32;
						break;
					}
					goto IL_0580;
				case 54:
					value = null;
					return;
				case 23:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&dialogueNodeID)));
					if (b != 7)
					{
						num = 60;
						break;
					}
					goto IL_0580;
				case 39:
					value._inputPortValues = inputPortValues;
					goto IL_04bd;
				case 49:
					if (6 <= b)
					{
						num = 39;
						break;
					}
					goto IL_04bd;
				case 7:
					if (5 <= b)
					{
						num = 64;
						break;
					}
					goto IL_032e;
				case 41:
					b2 = (byte)num2;
					num = ((b == b2) ? 62 : 58);
					break;
				case 6:
					if (5 <= b)
					{
						num = 57;
						break;
					}
					goto IL_0768;
				case 48:
					value = new ANI_CheckStoryCfg();
					num = ((!MemoryPackSerializer.release) ? 26 : 24);
					break;
				case 44:
					{
						value._UID = uID;
						goto IL_0727;
					}
					IL_07ae:
					num = 20;
					break;
					IL_058c:
					num = 66;
					break;
					IL_04bd:
					num = 35;
					break;
					IL_04e1:
					num = 48;
					break;
					IL_03f2:
					num = 4;
					break;
					IL_032e:
					num = 37;
					break;
					IL_0768:
					num = 49;
					break;
					IL_04d5:
					num = 6;
					break;
					IL_06da:
					num = 33;
					break;
					IL_0cd2:
					num2 = num4;
					num = 41;
					break;
					IL_01d5:
					num = 22;
					break;
					IL_0b16:
					num = 7;
					break;
					IL_09e2:
					if (b != 0)
					{
						num = (MemoryPackSerializer.release ? 67 : 13);
						break;
					}
					goto IL_0580;
					IL_073f:
					num = 75;
					break;
					IL_0aa1:
					num = 21;
					break;
					IL_04a3:
					num = 51;
					break;
					IL_0727:
					num = 17;
					break;
					IL_03aa:
					num = 47;
					break;
					IL_0580:
					num = 53;
					break;
					IL_0bb0:
					num = 14;
					break;
					IL_06f3:
					num = 38;
					break;
					IL_06ff:
					num = 9;
					break;
					IL_0c48:
					num = 52;
					break;
				}
			}
		}
	}
}
