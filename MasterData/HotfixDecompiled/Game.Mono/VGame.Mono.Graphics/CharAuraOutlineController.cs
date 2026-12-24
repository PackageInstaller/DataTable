namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	public class CharAuraOutlineController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <GetMaskRGBChannels>d__41 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaskRGBChannels>d__41(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 3:
						return (byte)(0) != 0;
					case 6:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("2 - B", 2);
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 5:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("3 - A", 3);
						<>1__state = 4;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 1:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("0 - R", ExprUtility.Multiply((-1691519837), (0)));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 4:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("1 - G", 1);
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
						num = <>1__state switch
						{
							0 => 1, 
							4 => 0, 
							1 => 4, 
							2 => 6, 
							3 => 5, 
							_ => 3, 
						};
						break;
					case 0:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
								goto __obf_state_238_default;
				__obf_state_238_2:
					<>1__state = 0;
					return this;
				__obf_state_238_1:
					return new <GetMaskRGBChannels>d__41(0);
				__obf_state_238_default:
					if (<>1__state == -2)
					{
						goto __obf_state_238_0;
					}
					goto IL_0033;
				__obf_state_238_0:
					{
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							goto __obf_state_238_2;
						}
						goto IL_0033;
					}
				IL_0033:
					goto __obf_state_238_1;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetMaskUvChannels>d__39 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaskUvChannels>d__39(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("uv2", 2);
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 0:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("uv1", 1);
						<>1__state = 2;
						return (byte)(1) != 0;
					case 6:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("uv0", 0);
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 4:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("uv3", 3);
						<>1__state = 4;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					default:
						num = <>1__state switch
						{
							4 => 5, 
							2 => 1, 
							1 => 0, 
							3 => 4, 
							0 => 6, 
							_ => 2, 
						};
						break;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 5:
						<>1__state = -1;
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
						{
							num = 1;
							continue;
						}
						break;
					case 3:
						return new <GetMaskUvChannels>d__39(0);
					case 0:
						<>1__state = 0;
						return this;
					case 1:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 0;
							continue;
						}
						break;
					}
					num = 3;
				}
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetMaskUvModes>d__38 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaskUvModes>d__38(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						return (byte)(0) != 0;
					case 1:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("0 - 模型UV(Object)", 0);
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("1 - 世界坐标(World)", 1);
						<>1__state = 2;
						return (byte)(1) != 0;
					default:
						num = <>1__state switch
						{
							2 => 0, 
							1 => 3, 
							3 => 5, 
							0 => 1, 
							_ => 2, 
						};
						break;
					case 0:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("2 - 屏幕UV(Screen)", 2);
						<>1__state = 3;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 5:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
								goto __obf_state_239_default;
				__obf_state_239_3:
					<>1__state = 0;
					return this;
				__obf_state_239_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_239_3;
					}
					goto IL_005a;
				__obf_state_239_2:
					return new <GetMaskUvModes>d__38(0);
				__obf_state_239_default:
					{
						if (<>1__state == -2)
						{
							goto __obf_state_239_0;
						}
						goto IL_005a;
					}
				IL_005a:
					goto __obf_state_239_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetMaskWorldAxes>d__40 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaskWorldAxes>d__40(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("YZ", ExprUtility.Xor((-2097817526), (-2097817525)));
						<>1__state = 2;
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("XY", 0);
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 5:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("ZX", 2);
						<>1__state = 3;
						return (byte)(1) != 0;
					default:
						num = <>1__state switch
						{
							3 => 2, 
							0 => 3, 
							2 => 5, 
							1 => 0, 
							_ => 4, 
						};
						break;
					case 2:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
								goto __obf_state_240_default;
				__obf_state_240_1:
					<>1__state = 0;
					return this;
				__obf_state_240_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_240_1;
					}
					goto IL_003b;
				__obf_state_240_3:
					return new <GetMaskWorldAxes>d__40(0);
				__obf_state_240_default:
					{
						if (<>1__state == -2)
						{
							goto __obf_state_240_2;
						}
						goto IL_003b;
					}
				IL_003b:
					goto __obf_state_240_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetMaskWrapModes>d__42 : IEnumerable<ValueDropdownItem<int>>, IEnumerable, IEnumerator<ValueDropdownItem<int>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<int> <>2__current;

			private int <>l__initialThreadId;

			ValueDropdownItem<int> IEnumerator<ValueDropdownItem<int>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaskWrapModes>d__42(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 5:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("1 - RepeatU", 1);
						<>1__state = 2;
						return (byte)(1) != 0;
					case 3:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("2 - RepeatV", 2);
						<>1__state = 3;
						return (byte)(1) != 0;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 4:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("3 - RepeatUV", 3);
						<>1__state = 4;
						return (byte)(1) != 0;
					case 6:
						<>1__state = -1;
						<>2__current = new ValueDropdownItem<int>("0 - Clamp", ExprUtility.Multiply((-1691519837), (0)));
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					default:
						num = <>1__state switch
						{
							0 => 6, 
							1 => 5, 
							4 => 2, 
							2 => 3, 
							3 => 4, 
							_ => 0, 
						};
						break;
					case 2:
						<>1__state = -1;
						return (byte)(0) != 0;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<int>> IEnumerable<ValueDropdownItem<int>>.GetEnumerator()
			{
								goto __obf_state_241_default;
				__obf_state_241_default:
					if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
					{
						goto __obf_state_241_0;
					}
					goto IL_0076;
				__obf_state_241_0:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_241_3;
					}
					goto IL_0076;
				__obf_state_241_2:
					return new <GetMaskWrapModes>d__42(0);
				__obf_state_241_3:
					{
						<>1__state = 0;
						return this;
					}
				IL_0076:
					goto __obf_state_241_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<int>>)(this)).GetEnumerator();
			}
		}

		public List<Transform> outlineRoots = new List<Transform>();

		private readonly List<Renderer> renderers = new List<Renderer>();

		public static string SHADER_POERPERTY_AURACOLOR = "_AuraColor";

		public static string SHADER_POERPERTY_OUTLINEWIDTH = "_AuraOutlineWidth";

		public static string SHADER_POERPERTY_NOISETEX = "_AuraMaskTex";

		public static string SHADER_POERPERTY_MASK_ST = "_AuraMaskTex_ST";

		public static string SHADER_POERPERTY_MASK_TRANSFORM = "_AuraMaskTransform";

		public static string SHADER_POERPERTY_MASK_UV = "_AuraMaskUV";

		public static string SHADER_POERPERTY_MASK_UVMODE = "_AuraMaskUvMode";

		public static string SHADER_POERPERTY_MASK_WORLD = "_AuraMaskWorld";

		public static string SHADER_POERPERTY_MASK_CHANNEL = "_AuraMaskRGBChannel";

		public static string SHADER_POERPERTY_MASK_WRAPMODE = "_AuraMaskWrapMode";

		public static string SHADER_POERPERTY_MASK_INVERT = "_AuraMaskInvert";

		[ColorUsage(true, true)]
		public Color auraColor = new Color(1913848805, 1913848805, 1908845755, 1908845755);

		public float outlineWidth;

		public Texture2D noiseTexture;

		public Vector2 maskTiling = Vector2.one;

		public Vector2 maskOffset = Vector2.zero;

		public Vector2 maskFlowSpeed = Vector2.zero;

		[Range(0f, 360f)]
		public float maskRotation;

		public int maskUV;

		public int maskWrapMode = 3;

		public int maskRGBChannel;

		public int maskUvMode;

		public int maskWorld;

		public bool maskInvert;

		private const string AURA_OUTLINE_PASS_NAME = "AuraOutline";

		private static readonly List<Renderer> _tempRendererBuffer = new List<Renderer>();

		public void ForceUpdateProperty()
		{
			((CharAuraOutlineController)(this)).RefreshDefaultSetting();
			((CharAuraOutlineController)(this)).CollectRenderers();
			((CharAuraOutlineController)(this)).SetOutlinePassEnabled((((byte)(1))) != 0);
		}

		private void OnEnable()
		{
			((CharAuraOutlineController)(this)).RefreshDefaultSetting();
			((CharAuraOutlineController)(this)).CollectRenderers();
			((CharAuraOutlineController)(this)).SetOutlinePassEnabled((((byte)(1))) != 0);
		}

		private void OnDisable()
		{
			((CharAuraOutlineController)(this)).CollectRenderers();
			((CharAuraOutlineController)(this)).SetOutlinePassEnabled((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
		}

		private void Update()
		{
			bool flag = default;
						goto __obf_state_242_default;
			__obf_state_242_2:
				flag &= ((CharAuraOutlineController)(this)).CollectRenderers();
				if (flag)
				{
					goto __obf_state_242_1;
				}
				return;
			__obf_state_242_1:
				((CharAuraOutlineController)(this)).SetOutlinePassEnabled((((byte)(1))) != 0);
				return;
			__obf_state_242_default:
				flag = ExprUtility.And((Time.frameCount), (31)) == 0;
				if (flag)
				{
					goto __obf_state_242_2;
				}
				return;


		}

		private void SetOutlinePassEnabled(bool passEnabled)
		{
			Material material = default;
			int num2 = default;
			Renderer renderer = default;
			int num3 = default;
			Material[] array = default;
						goto __obf_state_243_default;
			__obf_state_243_10:
				((Material)(material)).SetShaderPassEnabled((string)("AuraOutline"), ((passEnabled ? ((byte)1) : ((byte)0))) != 0);
				goto IL_003f;
			__obf_state_243_1:
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0146;
			__obf_state_243_9:
				renderer = renderers[num3];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_243_2;
				}
				goto IL_0120;
			__obf_state_243_0:
				material = array[num2];
				if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
				{
					goto __obf_state_243_5;
				}
				goto IL_003f;
			__obf_state_243_5:
				if (((Material)(material)).GetShaderPassEnabled((string)("AuraOutline")) != passEnabled)
				{
					goto __obf_state_243_10;
				}
				goto IL_003f;
			__obf_state_243_8:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0146;
			__obf_state_243_default:
				num3 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00ae;
			__obf_state_243_2:
				array = ((Renderer)(renderer)).sharedMaterials;
				if (array != null)
				{
					goto __obf_state_243_1;
				}
				goto IL_0120;
			__obf_state_243_4:
				num3 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_00ae;
			__obf_state_243_6:
				if (num3 < renderers.Count)
				{
					goto __obf_state_243_9;
				}
				return;
			__obf_state_243_7:
				{
					if (num2 < array.Length)
					{
						goto __obf_state_243_0;
					}
					goto IL_0120;
				}
			IL_003f:
				goto __obf_state_243_8;
			IL_0120:
				goto __obf_state_243_4;
			IL_00ae:
				goto __obf_state_243_6;
			IL_0146:
				goto __obf_state_243_7;


		}

		public void RefreshOutlinePass()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					break;
				case 1:
					((CharAuraOutlineController)(this)).SetOutlinePassEnabled((((byte)(1))) != 0);
					return;
				}
				num = 1;
			}
		}

		private void RefreshDefaultSetting()
		{
		}

		private bool CollectRenderers()
		{
			int num = 2;
			int num2 = default;
			int num3 = default;
			bool flag = default;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					_tempRendererBuffer.Clear();
					if (outlineRoots != null)
					{
						num = 13;
						continue;
					}
					goto IL_0289;
				case 12:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0212;
				case 11:
					num = ((UnityEngine.Object)(_tempRendererBuffer[num3]) != (UnityEngine.Object)(renderers[num3]) ? 7 : 1);
					continue;
				case 13:
					if (outlineRoots.Count == 0)
					{
						goto IL_0289;
					}
					num = 12;
					continue;
				case 3:
					((CharAuraOutlineController)(this)).CollectParentLodGroupRenderers((List<Renderer>)(_tempRendererBuffer));
					goto IL_023b;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_0212;
				case 5:
					flag = ((_tempRendererBuffer.Count == renderers.Count) ? 1 : 0) == 0;
					if (!flag)
					{
						num = 0;
						continue;
					}
					goto IL_01bd;
				case 1:
					num3 += 1;
					goto IL_0199;
				case 7:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_01bd;
				case 8:
					if (num3 >= _tempRendererBuffer.Count)
					{
						goto IL_01bd;
					}
					num = 11;
					continue;
				case 10:
					CharAuraOutlineController.AppendRendererFrom((Transform)(transform), (List<Renderer>)(_tempRendererBuffer));
					goto IL_00b7;
				case 6:
					renderers.Clear();
					renderers.AddRange(_tempRendererBuffer);
					break;
				case 0:
					num3 = 0;
					goto IL_0199;
				case 9:
					transform = outlineRoots[num2];
					if (!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null))
					{
						num = 10;
						continue;
					}
					goto IL_00b7;
				case 14:
					{
						if (num2 < outlineRoots.Count)
						{
							num = 9;
							continue;
						}
						goto IL_023b;
					}
					IL_0212:
					num = 14;
					continue;
					IL_00b7:
					num = 4;
					continue;
					IL_0199:
					num = 8;
					continue;
					IL_0289:
					num = 3;
					continue;
					IL_01bd:
					if (flag)
					{
						num = 6;
						continue;
					}
					break;
					IL_023b:
					num = 5;
					continue;
				}
				break;
			}
			return flag;
		}

		private void CollectParentLodGroupRenderers(List<Renderer> target)
		{
			int num = 14;
			int num5 = default;
			int num3 = default;
			Renderer renderer = default;
			Renderer[] array2 = default;
			int num2 = default;
			LOD[] array = default;
			LODGroup lODGroup = default;
			int num4 = default;
			Transform transform = default;
			while (true)
			{
				int num6;
				Transform transform2;
				switch (num)
				{
				case 5:
					if (num5 >= num3)
					{
						return;
					}
					num = 13;
					continue;
				case 9:
					num5 = ExprUtility.Add((num5), (1));
					goto IL_024f;
				case 3:
					if (!target.Contains(renderer))
					{
						num = 6;
						continue;
					}
					goto IL_0267;
				case 11:
					renderer = array2[num2];
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						num = 3;
						continue;
					}
					goto IL_0267;
				case 6:
					target.Add(renderer);
					goto IL_0267;
				case 13:
					array2 = array[num5].renderers;
					if (array2 != null)
					{
						num = 15;
						continue;
					}
					goto IL_00ed;
				case 0:
					num6 = array.Length;
					break;
				case 4:
					if (num2 < array2.Length)
					{
						num = 11;
						continue;
					}
					goto IL_00ed;
				case 8:
					transform2 = ((UnityEngine.Component)(this)).transform;
					goto IL_0273;
				default:
					num = ((!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null)) ? 8 : 1);
					continue;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00d5;
				case 7:
					array = ((LODGroup)(lODGroup)).GetLODs();
					if (array.Length >= 2)
					{
						num6 = 2;
						break;
					}
					num = 0;
					continue;
				case 2:
					num3 = num4;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_024f;
				case 1:
					transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					goto IL_0273;
				case 15:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d5;
				case 12:
					{
						lODGroup = ((UnityEngine.Component)(transform)).GetComponent<LODGroup>();
						if ((UnityEngine.Object)(lODGroup) == (UnityEngine.Object)(null))
						{
							return;
						}
						num = 7;
						continue;
					}
					IL_024f:
					num = 5;
					continue;
					IL_00d5:
					num = 4;
					continue;
					IL_0273:
					transform = transform2;
					num = 12;
					continue;
					IL_0267:
					num = 10;
					continue;
					IL_00ed:
					num = 9;
					continue;
				}
				num4 = num6;
				num = 2;
			}
		}

		private static void AppendRendererFrom(Transform root, List<Renderer> target)
		{
			Renderer renderer = default;
			int num2 = default;
						goto __obf_state_244_default;
			__obf_state_244_3:
				target.Add(renderer);
				goto IL_00c4;
			__obf_state_244_4:
				if (!target.Contains(renderer))
				{
					goto __obf_state_244_3;
				}
				goto IL_00c4;
			__obf_state_244_0:
				renderer = _tempRendererBuffer[num2];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_244_4;
				}
				goto IL_00c4;
			__obf_state_244_default:
				if ((UnityEngine.Object)(root) == (UnityEngine.Object)(null))
				{
					return;
				}
				goto __obf_state_244_2;
			__obf_state_244_2:
				_tempRendererBuffer.Clear();
				((UnityEngine.Component)(root)).GetComponentsInChildren((((byte)(1))) != 0, (List<Renderer>)(_tempRendererBuffer));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_00e9;
			__obf_state_244_1:
				num2 = ExprUtility.Add((num2), (1));
				goto IL_00e9;
			__obf_state_244_5:
				{
					if (num2 < _tempRendererBuffer.Count)
					{
						goto __obf_state_244_0;
					}
					return;
				}
			IL_00e9:
				goto __obf_state_244_5;
			IL_00c4:
				goto __obf_state_244_1;


		}

		[IteratorStateMachine(typeof(<GetMaskUvModes>d__38))]
		private static IEnumerable<ValueDropdownItem<int>> GetMaskUvModes()
		{
			return new <GetMaskUvModes>d__38(ExprUtility.Multiply((-996003215), (1729716958)));
		}

		[IteratorStateMachine(typeof(<GetMaskUvChannels>d__39))]
		private static IEnumerable<ValueDropdownItem<int>> GetMaskUvChannels()
		{
			return new <GetMaskUvChannels>d__39(-2);
		}

		[IteratorStateMachine(typeof(<GetMaskWorldAxes>d__40))]
		private static IEnumerable<ValueDropdownItem<int>> GetMaskWorldAxes()
		{
			return new <GetMaskWorldAxes>d__40(ExprUtility.Multiply((-996003215), (1729716958)));
		}

		[IteratorStateMachine(typeof(<GetMaskRGBChannels>d__41))]
		private static IEnumerable<ValueDropdownItem<int>> GetMaskRGBChannels()
		{
			return new <GetMaskRGBChannels>d__41(-2);
		}

		[IteratorStateMachine(typeof(<GetMaskWrapModes>d__42))]
		private static IEnumerable<ValueDropdownItem<int>> GetMaskWrapModes()
		{
			return new <GetMaskWrapModes>d__42(-2);
		}

		private void OnValidate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!((Behaviour)(this)).isActiveAndEnabled)
					{
						return;
					}
					break;
				case 0:
					((CharAuraOutlineController)(this)).CollectRenderers();
					return;
				}
				num = 0;
			}
		}
	}
}
