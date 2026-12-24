namespace VGame.ModelView
{
	[Game.Base.UniScript.CanvasCore.Design.Name("加载场景", 0)]
	[Game.Base.UniScript.CanvasCore.Design.Category("Functions/VGame")]
	[Color("001F54", "eed9a7")]
	[MemoryPackable(GenerateType.Object)]
	[ViewScript]
	public class LoadSceneNode : CutsceneNodeBase, ILoadSceneNode, IStoryAwakePreload, IMemoryPackable<LoadSceneNode>, IMemoryPackFormatterRegister
	{
		public enum SceneType
		{
			StoryScene,
			SystemScene
		}

		[MemoryPack.Internal.Preserve]
		private sealed class LoadSceneNodeFormatter : MemoryPackFormatter<LoadSceneNode>
		{
			[MemoryPack.Internal.Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LoadSceneNode value)
			{
				LoadSceneNode.Serialize(ref writer, ref value);
			}

			[MemoryPack.Internal.Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref LoadSceneNode value)
			{
				LoadSceneNode.Deserialize(ref reader, ref value);
			}
		}

		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <StoryAwakePreLoad>d__21 : IAsyncStateMachine
		{
			public int <>1__state;

			public ETAsyncTaskMethodBuilder <>t__builder;

			public LoadSceneNode <>4__this;

			private object <>u__1;

			private unsafe void MoveNext()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				LoadSceneNode loadSceneNode = <>4__this;
				try
				{
					int num2 = ((num != 0) ? 2 : 0);
					ETTask eTTask = default;
					while (true)
					{
						switch (num2)
						{
						case 3:
							num = (<>1__state = 0);
							<>u__1 = eTTask;
							((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->AwaitUnsafeOnCompleted(ref *(ETTask*)((UIntPtr)(&eTTask)), ref this);
							return;
						case 0:
							eTTask = (ETTask)<>u__1;
							<>u__1 = null;
							num = (<>1__state = -1);
							goto IL_0062;
						default:
							eTTask = ((ETTask)(DialogueUtil.PrewarmScene((((LoadSceneNode)(loadSceneNode)).LoadSceneID)))).GetAwaiter();
							if (!((ETTask)(eTTask)).IsCompleted)
							{
								num2 = 3;
								continue;
							}
							goto IL_0062;
						case 1:
							{
								((ETTask)(eTTask)).GetResult();
								break;
							}
							IL_0062:
							num2 = 1;
							continue;
						}
						break;
					}
				}
				catch (Exception ex)
				{
					switch (0)
					{
					}
					Exception ex2 = ex;
					<>1__state = ExprUtility.Multiply((-996003215), (1729716958));
					((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetException((Exception)(ex2));
					return;
				}
				switch (0)
				{
				}
				<>1__state = -2;
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetResult();
			}

			void IAsyncStateMachine.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				this.MoveNext();
			}

			[DebuggerHidden]
			private unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				((ETAsyncTaskMethodBuilder*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref <>t__builder)))->SetStateMachine((IAsyncStateMachine)(stateMachine));
			}

			void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
			{
				//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
				this.SetStateMachine(stateMachine);
			}
		}

		[fsSerializeAs("sceneType")]
		[MemoryPackOrder(0)]
		[Game.Base.UniScript.CanvasCore.Design.Name("场景类型", 0)]
		public SceneType sceneType;

		[fsSerializeAs("sceneID")]
		[MemoryPackOrder(1)]
		[HideInInspector]
		public int sceneID;

		[fsSerializeAs("sceneGroupId")]
		[MemoryPackOrder(2)]
		[HideInInspector]
		public int sceneGroupId;

		[NonSerialized]
		public ValueInput<string> blackBarName;

		[NonSerialized]
		public ValueInput<int> inputSceneID;

		[NonSerialized]
		public ValueInput<int> inputSceneStateID;

		[NonSerialized]
		public ValueInput<int> inputWeatherID;

		[NonSerialized]
		public ValueOutput<GameObject> sceneObjOutput;

		public int WeatherID => ((ValueInput<int>)(inputWeatherID)).value;

		public int LoadSceneID
		{
			get
			{
				int num = 2;
				int result = default;
				Variable<int> variable = default;
				while (true)
				{
					switch (num)
					{
					default:
						result = sceneID;
						if (!string.IsNullOrEmpty(((ValueInput<string>)(blackBarName)).value))
						{
							num = 4;
							continue;
						}
						goto IL_00a2;
					case 3:
						if (((ValueInput<int>)(inputSceneID)).value != 0)
						{
							num = 1;
							continue;
						}
						break;
					case 4:
						variable = ((IBlackboard)(((Node)(this)).graphBlackboard)).GetVariable<int>((string)(((ValueInput<string>)(blackBarName)).value));
						if (variable != null)
						{
							num = 0;
							continue;
						}
						goto IL_00a2;
					case 0:
						result = ((Variable<int>)(variable)).value;
						break;
					case 1:
						{
							result = ((ValueInput<int>)(inputSceneID)).GetValue();
							break;
						}
						IL_00a2:
						num = 3;
						continue;
					}
					break;
				}
				return result;
			}
		}

		public string LoadSceneReason { get; set; }

		public override string name
		{
			get
			{
				TraceRt.ViewEnter((58174885));
				string text = ((Node)(this)).name;
				TraceRt.ViewExit();
				return ZString.Format((string)("{0}{1}"), (string)(text), (string)(((ValueInput<string>)(blackBarName)).value));
			}
		}

		public bool NeedStoryAwakePreLoad => ((LoadSceneNode)(this)).LoadSceneID > 0;

		[AsyncStateMachine(typeof(<StoryAwakePreLoad>d__21))]
		public unsafe ETTask StoryAwakePreLoad()
		{
			<StoryAwakePreLoad>d__21 obj = default;
			obj.<>t__builder = ETAsyncTaskMethodBuilder.Create();
			obj.<>4__this = this;
			obj.<>1__state = -1;
			((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Start(ref *(LoadSceneNode.<StoryAwakePreLoad>d__21*)((UIntPtr)(&obj)));
			return ((ETAsyncTaskMethodBuilder*)((nint)(&obj.<>t__builder)))->Task;
		}

		static LoadSceneNode()
		{
			LoadSceneNode.RegisterFormatter();
		}

		[MemoryPack.Internal.Preserve]
		public static void RegisterFormatter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 6:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<List<string>>)(new ListFormatter<string>()));
					return;
				case 4:
					if (!MemoryPackFormatterProvider.IsRegistered<List<string>>())
					{
						num = 6;
						continue;
					}
					return;
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LoadSceneNode[]>)(new ArrayFormatter<LoadSceneNode>()));
					goto IL_00e9;
				case 3:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, object>>)(new DictionaryFormatter<string, object>()));
					goto IL_00ff;
				case 9:
					if (!MemoryPackFormatterProvider.IsRegistered<LoadSceneNode[]>())
					{
						num = 5;
						continue;
					}
					goto IL_00e9;
				case 0:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LoadSceneNode>)(new LoadSceneNodeFormatter()));
					goto IL_00a3;
				case 8:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<LoadSceneNode.SceneType>)(new UnmanagedFormatter<SceneType>()));
					break;
				case 7:
					if (!MemoryPackFormatterProvider.IsRegistered<LoadSceneNode.SceneType>())
					{
						num = 8;
						continue;
					}
					break;
				case 2:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, object>>())
					{
						num = 3;
						continue;
					}
					goto IL_00ff;
				default:
					{
						if (!MemoryPackFormatterProvider.IsRegistered<LoadSceneNode>())
						{
							num = 0;
							continue;
						}
						goto IL_00a3;
					}
					IL_00e9:
					num = 2;
					continue;
					IL_00a3:
					num = 9;
					continue;
					IL_00ff:
					num = 7;
					continue;
				}
				num = 4;
			}
		}

		[MemoryPack.Internal.Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref LoadSceneNode? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? ExprUtility.Add((1343776737), (-1343776723)) : (14));
			writer.WriteObjectHeader(memberCount);
			writer.WriteString(value._UID);
			writer.WriteString(value._name);
			writer.WriteString(value._grouptag);
			writer.WriteString(value._tag);
			writer.WriteUnmanaged(in value._ID);
			writer.WriteValue(in value._inputPortValues);
			writer.WriteString(value.res);
			writer.WriteUnmanaged(in value.sceneType, in value.sceneID, in value.sceneGroupId, in value.nodeIndex, in value.GraphIndex);
			writer.WriteValue(in value.HideGoList);
			writer.WriteValue(in value.ShowGoList);
		}

		[MemoryPack.Internal.Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref LoadSceneNode? value)
		{
			int num = 37;
			byte b = default;
			int num5 = default;
			int num4 = default;
			byte b2 = default;
			List<string> hideGoList = default;
			int graphIndex = default;
			int iD = default;
			Dictionary<string, object> inputPortValues = default;
			SceneType sceneType = default;
			int num3 = default;
			List<string> showGoList = default;
			int num6 = default;
			string uID = default;
			string text = default;
			string grouptag = default;
			string text2 = default;
			string text3 = default;
			while (true)
			{
				int num2;
				switch (num)
				{
				case 47:
					if (6 <= b)
					{
						num = 87;
						break;
					}
					goto IL_0c9f;
				case 18:
					if ((1) <= b)
					{
						num = 34;
						break;
					}
					goto IL_0587;
				case 17:
					if (5 <= b)
					{
						num = 83;
						break;
					}
					goto IL_0624;
				case 91:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 1;
						break;
					}
					goto IL_09af;
				case 6:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != ExprUtility.Multiply((-1698596379), (-1555418321)))
					{
						num = 55;
						break;
					}
					goto IL_09af;
				case 81:
					if (10 <= b)
					{
						num = 41;
						break;
					}
					goto IL_115c;
				case 40:
					if (value != null)
					{
						goto IL_02d7;
					}
					goto IL_080c;
				case 96:
					value._UID = uID;
					goto IL_0c48;
				case 0:
					value.sceneGroupId = num4;
					goto IL_05c7;
				case 30:
					num = ((b > b2) ? 67 : 43);
					break;
				case 26:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 66;
						break;
					}
					goto IL_09af;
				case 9:
					value.HideGoList = hideGoList;
					goto IL_0a42;
				case 55:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != ExprUtility.Xor((-2121671537), (-2121671549)))
					{
						num = 93;
						break;
					}
					goto IL_09af;
				case 34:
					value._UID = uID;
					goto IL_0587;
				case 39:
					if (2 <= b)
					{
						num = 68;
						break;
					}
					goto IL_0cb7;
				case 32:
					if (5 <= b)
					{
						num = 72;
						break;
					}
					goto IL_0379;
				case 36:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					inputPortValues = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, object>>();
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LoadSceneNode.SceneType, int, int, int, int>(out *(LoadSceneNode.SceneType*)((UIntPtr)(&sceneType)), out *(int*)((UIntPtr)(&num3)), out *(int*)((UIntPtr)(&num4)), out *(int*)((UIntPtr)(&num5)), out *(int*)((UIntPtr)(&graphIndex)));
					hideGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					showGoList = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue<List<string>>();
					goto IL_080c;
				case 2:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					ExprUtility.Add((1343776737), (-1343776723));
					goto IL_09af;
				case 89:
					if (9 <= b)
					{
						num = 70;
						break;
					}
					goto IL_065a;
				case 33:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 44;
						break;
					}
					goto IL_09af;
				case 13:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 15;
						break;
					}
					goto IL_09af;
				case 3:
					if (11 <= b)
					{
						num = 97;
						break;
					}
					goto IL_0391;
				case 25:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					if (b != 11)
					{
						num = 27;
						break;
					}
					goto IL_09af;
				case 84:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 13)
					{
						num = 82;
						break;
					}
					goto IL_09af;
				case 57:
					if (13 <= b)
					{
						num = 28;
						break;
					}
					goto IL_04d4;
				case 75:
					value.ShowGoList = showGoList;
					return;
				case 74:
					value.res = text3;
					goto IL_05e9;
				case 49:
					num2 = 14;
					goto IL_1168;
				case 72:
					value._ID = iD;
					goto IL_0379;
				case 70:
					value.sceneID = num3;
					goto IL_065a;
				case 10:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					if (b != 9)
					{
						num = 58;
						break;
					}
					goto IL_09af;
				case 5:
					value.sceneType = sceneType;
					goto IL_0ccf;
				case 65:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					sceneType = value.sceneType;
					num3 = value.sceneID;
					num4 = value.sceneGroupId;
					num5 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					goto IL_0a82;
				case 77:
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 7)
					{
						num = 94;
						break;
					}
					goto IL_09af;
				case 11:
					if (7 <= b)
					{
						num = 74;
						break;
					}
					goto IL_05e9;
				case 64:
					if (14 <= b)
					{
						num = 38;
						break;
					}
					return;
				case 85:
					if (8 <= b)
					{
						num = 5;
						break;
					}
					goto IL_0ccf;
				case 63:
					if (9 <= b)
					{
						num = 90;
						break;
					}
					goto IL_08cd;
				case 20:
					if (13 <= b)
					{
						num = 9;
						break;
					}
					goto IL_0a42;
				case 82:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					if (b != ExprUtility.Add((1343776737), (-1343776723)))
					{
					}
					goto IL_09af;
				case 35:
					if (14 <= b)
					{
						num = 75;
						break;
					}
					return;
				case 94:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LoadSceneNode.SceneType>(out *(LoadSceneNode.SceneType*)((UIntPtr)(&sceneType)));
					if (b != 8)
					{
						num = 33;
						break;
					}
					goto IL_09af;
				case 23:
					if (3 <= b)
					{
						num = 8;
						break;
					}
					goto IL_03d2;
				case 76:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b)
					{
						num = 96;
						break;
					}
					goto IL_0c48;
				case 87:
					value._inputPortValues = inputPortValues;
					goto IL_0c9f;
				case 56:
					if (8 <= b)
					{
						num = 50;
						break;
					}
					goto IL_05bb;
				case 71:
					value.nodeIndex = num5;
					goto IL_0263;
				case 44:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 10)
					{
						num = 6;
						break;
					}
					goto IL_09af;
				case 24:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 12;
						break;
					}
					goto IL_09af;
				case 27:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					if (b != (12))
					{
						num = 84;
						break;
					}
					goto IL_09af;
				case 95:
					value.res = text3;
					goto IL_0797;
				case 98:
					value._inputPortValues = inputPortValues;
					goto IL_0ad5;
				case 41:
					value.sceneGroupId = num4;
					goto IL_115c;
				case 83:
					value._ID = iD;
					goto IL_0624;
				case 61:
					uID = null;
					text = null;
					grouptag = null;
					text2 = null;
					iD = ExprUtility.Multiply((-1691519837), (0));
					inputPortValues = null;
					text3 = null;
					sceneType = (SceneType)(0);
					num3 = 0;
					num4 = 0;
					num5 = 0;
					graphIndex = 0;
					hideGoList = null;
					showGoList = null;
					goto IL_0a82;
				case 22:
					if (3 <= b)
					{
						num = 79;
						break;
					}
					goto IL_0f08;
				case 31:
					if (2 <= b)
					{
						num = 42;
						break;
					}
					goto IL_02be;
				case 51:
					if (ExprUtility.Xor((-2121671537), (-2121671549)) <= b)
					{
						num = 53;
						break;
					}
					goto IL_07bb;
				case 14:
					value._tag = text2;
					goto IL_0d7b;
				case 88:
					num = ((value != null) ? 86 : 36);
					break;
				case 92:
					b2 = (byte)num6;
					num = ((b == b2) ? 88 : 30);
					break;
				case 69:
					value = new LoadSceneNode();
					num = (MemoryPackSerializer.release ? 18 : 76);
					break;
				case 79:
					value._grouptag = grouptag;
					goto IL_0f08;
				case 29:
					value.GraphIndex = graphIndex;
					goto IL_0666;
				case 60:
					if (11 <= b)
					{
						num = 71;
						break;
					}
					goto IL_0263;
				case 19:
					value._UID = uID;
					value._name = text;
					value._grouptag = grouptag;
					value._tag = text2;
					value._ID = iD;
					value._inputPortValues = inputPortValues;
					value.res = text3;
					value.sceneType = sceneType;
					value.sceneID = num3;
					value.sceneGroupId = num4;
					value.nodeIndex = num5;
					value.GraphIndex = graphIndex;
					value.HideGoList = hideGoList;
					value.ShowGoList = showGoList;
					return;
				case 97:
					value.nodeIndex = num5;
					goto IL_0391;
				case 38:
					value.ShowGoList = showGoList;
					return;
				case 12:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 62;
						break;
					}
					goto IL_09af;
				case 48:
					if (6 <= b)
					{
						num = 98;
						break;
					}
					goto IL_0ad5;
				case 62:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 99;
						break;
					}
					goto IL_09af;
				case 93:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					if (b != 13)
					{
						num = 2;
						break;
					}
					goto IL_09af;
				case 45:
					value._tag = text2;
					goto IL_0ef0;
				case 78:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 45;
						break;
					}
					goto IL_0ef0;
				case 43:
					num = ((value != null) ? 65 : 61);
					break;
				case 66:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LoadSceneNode.SceneType>(out *(LoadSceneNode.SceneType*)((UIntPtr)(&sceneType)));
					if (b != 8)
					{
						num = 10;
						break;
					}
					goto IL_09af;
				case 53:
					value.GraphIndex = graphIndex;
					goto IL_07bb;
				case 68:
					value._name = text;
					goto IL_0cb7;
				case 1:
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 2)
					{
						num = 24;
						break;
					}
					goto IL_09af;
				case 59:
					value = null;
					return;
				case 21:
					if (7 <= b)
					{
						num = 95;
						break;
					}
					goto IL_0797;
				case 8:
					value._grouptag = grouptag;
					goto IL_03d2;
				case 99:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 77;
						break;
					}
					goto IL_09af;
				case 28:
					value.HideGoList = hideGoList;
					goto IL_04d4;
				default:
					if (((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b))))
					{
						num = (MemoryPackSerializer.release ? 80 : 49);
					}
					else
					{
						num = 59;
					}
					break;
				case 15:
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 3)
					{
						num = 4;
						break;
					}
					goto IL_09af;
				case 50:
					value.sceneType = sceneType;
					goto IL_05bb;
				case 4:
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != 4)
					{
						num = 46;
						break;
					}
					goto IL_09af;
				case 58:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					if (b != 10)
					{
						num = 25;
						break;
					}
					goto IL_09af;
				case 90:
					value.sceneID = num3;
					goto IL_08cd;
				case 7:
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					if (b != (1))
					{
						num = 13;
						break;
					}
					goto IL_09af;
				case 16:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					if (b != 6)
					{
						num = 26;
						break;
					}
					goto IL_09af;
				case 42:
					value._name = text;
					goto IL_02be;
				case 52:
					if ((12) <= b)
					{
						num = 29;
						break;
					}
					goto IL_0666;
				case 46:
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					if (b != 5)
					{
						num = 16;
						break;
					}
					goto IL_09af;
				case 67:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((System.Type)(typeof(LoadSceneNode)), ((b2)), ((b)));
					return;
				case 86:
					uID = value._UID;
					text = value._name;
					grouptag = value._grouptag;
					text2 = value._tag;
					iD = value._ID;
					inputPortValues = value._inputPortValues;
					text3 = value.res;
					sceneType = value.sceneType;
					num3 = value.sceneID;
					num4 = value.sceneGroupId;
					num5 = value.nodeIndex;
					graphIndex = value.GraphIndex;
					hideGoList = value.HideGoList;
					showGoList = value.ShowGoList;
					uID = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					grouptag = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					text2 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&iD)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, object>?*)((UIntPtr)(&inputPortValues)));
					text3 = ((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadString();
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<LoadSceneNode.SceneType>(out *(LoadSceneNode.SceneType*)((UIntPtr)(&sceneType)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num3)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num4)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&num5)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadUnmanaged<int>(out *(int*)((UIntPtr)(&graphIndex)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&hideGoList)));
					((MemoryPackReader*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref reader)))->ReadValue(ref *(List<string>?*)((UIntPtr)(&showGoList)));
					goto IL_02d7;
				case 80:
					num2 = 14;
					goto IL_1168;
				case 73:
					if (ExprUtility.Add((2018297415), (-2018297411)) <= b)
					{
						num = 14;
						break;
					}
					goto IL_0d7b;
				case 54:
					{
						if (10 <= b)
						{
							num = 0;
							break;
						}
						goto IL_05c7;
					}
					IL_0c48:
					num = 31;
					break;
					IL_0ccf:
					num = 63;
					break;
					IL_1168:
					num6 = num2;
					num = 92;
					break;
					IL_05e9:
					num = 56;
					break;
					IL_02d7:
					num = 19;
					break;
					IL_04d4:
					num = 35;
					break;
					IL_080c:
					num = 69;
					break;
					IL_0ef0:
					num = 17;
					break;
					IL_0391:
					num = 51;
					break;
					IL_115c:
					num = 3;
					break;
					IL_0666:
					num = 20;
					break;
					IL_0c9f:
					num = 11;
					break;
					IL_065a:
					num = 81;
					break;
					IL_0d7b:
					num = 32;
					break;
					IL_07bb:
					num = 57;
					break;
					IL_02be:
					num = 22;
					break;
					IL_0379:
					num = 47;
					break;
					IL_0f08:
					num = 73;
					break;
					IL_0ad5:
					num = 21;
					break;
					IL_0797:
					num = 85;
					break;
					IL_0587:
					num = 39;
					break;
					IL_0cb7:
					num = 23;
					break;
					IL_0263:
					num = 52;
					break;
					IL_05bb:
					num = 89;
					break;
					IL_09af:
					num = 40;
					break;
					IL_03d2:
					num = 78;
					break;
					IL_0a42:
					num = 64;
					break;
					IL_08cd:
					num = 54;
					break;
					IL_0624:
					num = 48;
					break;
					IL_0a82:
					if (b != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 7 : 91);
						break;
					}
					goto IL_09af;
					IL_05c7:
					num = 60;
					break;
				}
			}
		}
	}
}
