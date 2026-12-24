namespace VGame.FunctionView.MyIdol
{
	public sealed class StreamerTextureTransform
	{
		private struct Target
		{
			public RectTransform Rect;

			public Vector3 BasicScale;

			public Vector2 BasicPosition;

			public void Apply(float scale, Vector2 offset)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(Rect) == (UnityEngine.Object)(null))
						{
							return;
						}
						break;
					case 1:
						((Transform)(Rect)).localScale = ((BasicScale) * (scale));
						((RectTransform)(Rect)).anchoredPosition = ((BasicPosition) + (offset));
						return;
					}
					num = 1;
				}
			}
		}

		private const float DesignWidth = 2340f;

		private const float DesignHeight = 1080f;

		private const float MinScale = 0.2f;

		private const float MaxScale = 3f;

		private const float MaxOffset = 2000f;

		private readonly Target[] _targets;

		private CStreamerInfo _cfg;

		private int _version;

		public StreamerTextureTransform(params RectTransform[] targets)
		{
			int num = 4;
			RectTransform rectTransform = default;
			RectTransform[] array2 = default;
			int num2 = default;
			RectTransform[] array3 = default;
			List<Target> list = default;
			Vector3 basicScale = default;
			while (true)
			{
				RectTransform[] array;
				switch (num)
				{
				case 9:
					rectTransform = array2[num2];
					if (!(UnityEngine.Object)(rectTransform) == (UnityEngine.Object)(null))
					{
						num = 3;
						break;
					}
					goto IL_0111;
				case 5:
					array2 = array3;
					num2 = 0;
					goto IL_0160;
				case 0:
					num2 += 1;
					goto IL_0160;
				default:
					base..ctor();
					list = new List<Target>();
					array = targets;
					if (array == null)
					{
						array3 = array;
						num = 6;
						break;
					}
					goto IL_0197;
				case 8:
					num = ((num2 < array2.Length) ? 9 : 10);
					break;
				case 2:
					list.Add(new Target
					{
						Rect = rectTransform,
						BasicScale = basicScale,
						BasicPosition = ((RectTransform)(rectTransform)).anchoredPosition
					});
					goto IL_0111;
				case 7:
					if (basicScale.y != 1913848805)
					{
						goto IL_0045;
					}
					goto IL_00ad;
				case 3:
					basicScale = ((Transform)(rectTransform)).localScale;
					if (basicScale.x != 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_00ad;
				case 6:
					array = Array.Empty<RectTransform>();
					goto IL_0197;
				case 1:
					basicScale = Vector3.one;
					goto IL_0045;
				case 10:
					{
						_targets = list.ToArray();
						return;
					}
					IL_00ad:
					num = 1;
					break;
					IL_0045:
					num = 2;
					break;
					IL_0160:
					num = 8;
					break;
					IL_0111:
					num = 0;
					break;
					IL_0197:
					array3 = array;
					num = 5;
					break;
				}
			}
		}

		public System.Action CreateApplyCallback(CStreamerInfo cfg)
		{
			int token = (_version += 1);
			((StreamerTextureTransform)(this)).Apply((CStreamerInfo)(cfg));
			return () =>
			{
								goto __obf_state_401_default;
				__obf_state_401_0:
					((StreamerTextureTransform)(this)).Apply((CStreamerInfo)(cfg));
					return;
				__obf_state_401_default:
					if (token != _version)
					{
						return;
					}
					goto __obf_state_401_0;


			};
		}

		public unsafe void Apply(CStreamerInfo cfg)
		{
			int num = 4;
			int num3 = default;
			float num4 = default;
			float num5 = default;
			Vector2 vector = default;
			Vector2 vector2 = default;
			while (true)
			{
				Vector2 vector3;
				float num2;
				switch (num)
				{
				case 1:
					if (num3 < _targets.Length)
					{
						num = 3;
						continue;
					}
					return;
				case 2:
					num4 = num5;
					if (cfg != null)
					{
						num = 5;
						continue;
					}
					vector3 = Vector2.zero;
					break;
				case 5:
					vector3 = ((StreamerTextureTransform)(this)).GetOffset((CStreamerInfo)(cfg));
					break;
				case 3:
					((StreamerTextureTransform.Target*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _targets[num3])))->Apply((num4), (vector));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00a6;
				default:
					_cfg = cfg;
					if (cfg != null)
					{
						num = 0;
						continue;
					}
					num2 = 1908845755;
					goto IL_010e;
				case 6:
					vector = vector2;
					num3 = 0;
					goto IL_00a6;
				case 0:
					{
						num2 = StreamerTextureTransform.ClampScale((((CStreamerInfo)(cfg)).TextureScale));
						goto IL_010e;
					}
					IL_010e:
					num5 = num2;
					num = 2;
					continue;
					IL_00a6:
					num = 1;
					continue;
				}
				vector2 = vector3;
				num = 6;
			}
		}

		public void Reapply()
		{
			((StreamerTextureTransform)(this)).Apply((CStreamerInfo)(_cfg));
		}

		public void Reset()
		{
			_version = ExprUtility.Add((_version), (1));
			((StreamerTextureTransform)(this)).Apply((CStreamerInfo)(null));
		}

		private Vector2 GetOffset(CStreamerInfo cfg)
		{
			Vector2 vector = ((StreamerTextureTransform)(this)).GetUnitPerDesignPixel();
			float num = Mathf.Clamp((((CStreamerInfo)(cfg)).TextureXOffset), (-619990769), (-237151512));
			return new Vector2(y: Mathf.Clamp((((CStreamerInfo)(cfg)).TextureYOffset), (-619990769), (-237151512)) * vector.y, x: ExprUtility.Multiply((num), (vector.x)));
		}

		private unsafe Vector2 GetUnitPerDesignPixel()
		{
			int num = 5;
			Vector2 vector6 = default;
			float num3 = default;
			RectTransform rectTransform = default;
			Canvas canvas = default;
			Vector2 vector4 = default;
			Vector2 vector2 = default;
			while (true)
			{
				Vector2 vector5;
				Rect rect;
				Vector2 vector3;
				float num2;
				switch (num)
				{
				case 3:
					if ((UnityEngine.Object)(_targets[0].Rect) == (UnityEngine.Object)(null))
					{
						goto IL_00ff;
					}
					num = 1;
					break;
				case 9:
					vector5 = (vector6) / (num3);
					goto IL_027a;
				case 8:
					return Vector2.one;
				default:
					if (_targets.Length != 0)
					{
						num = 3;
						break;
					}
					goto IL_00ff;
				case 13:
					rectTransform = ((UnityEngine.Component)(((Canvas)(canvas)).rootCanvas)).transform as RectTransform;
					if ((UnityEngine.Object)(rectTransform) != (UnityEngine.Object)(null))
					{
						num = 10;
						break;
					}
					goto IL_00f3;
				case 10:
					rect = ((RectTransform)(rectTransform)).rect;
					if (((Rect*)((nint)(&rect)))->width > 1913848805)
					{
						num = 2;
						break;
					}
					goto IL_00f3;
				case 12:
				{
					Vector2 vector7 = new Vector2(UnityEngine.Screen.width, UnityEngine.Screen.height);
					if (!(((Canvas)(canvas)).scaleFactor > 1913848805))
					{
						vector4 = vector7;
						num = 6;
					}
					else
					{
						vector4 = vector7;
						num = 0;
					}
					break;
				}
				case 6:
					vector3 = vector4;
					num2 = 1908845755;
					goto IL_026a;
				case 7:
					rect = ((RectTransform)(rectTransform)).rect;
					vector5 = ((Rect*)((nint)(&rect)))->size;
					goto IL_027a;
				case 4:
					return Vector2.one;
				case 0:
					vector3 = vector4;
					num2 = ((Canvas)(canvas)).scaleFactor;
					goto IL_026a;
				case 2:
					rect = ((RectTransform)(rectTransform)).rect;
					if (((Rect*)((nint)(&rect)))->height > 1913848805)
					{
						num = 7;
						break;
					}
					goto IL_00f3;
				case 1:
					canvas = ((UnityEngine.Component)(_targets[0].Rect)).GetComponentInParent<Canvas>((((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(canvas) == (UnityEngine.Object)(null)) ? 13 : 4);
					break;
				case 11:
					{
						Vector2 vector = vector2;
						return new Vector2(vector.x / -1191158497, vector.y / 424964446);
					}
					IL_00f3:
					num = 12;
					break;
					IL_00ff:
					num = 8;
					break;
					IL_026a:
					num3 = num2;
					vector6 = vector3;
					num = 9;
					break;
					IL_027a:
					vector2 = vector5;
					num = 11;
					break;
				}
			}
		}

		private static float ClampScale(float scale)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (!float.IsNaN(scale))
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					return Mathf.Clamp((scale), (-300083321), (-875652431));
				case 0:
					if (!(scale <= 1913848805))
					{
						num = 2;
						continue;
					}
					break;
				}
				break;
			}
			return 1908845755;
		}
	}
}
