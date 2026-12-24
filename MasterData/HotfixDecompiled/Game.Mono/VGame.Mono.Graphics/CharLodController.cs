namespace VGame.Mono.Graphics
{
	public class CharLodController : MonoBehaviour
	{
		public static readonly string[] DefaultManagedMeshNames;

		[SerializeField]
		private CharLodPart facePart = new CharLodPart();

		private static bool _useManualLodModel;

		[CompilerGenerated]
		private static Action m_OnUseManualLodModelChanged;

		private int _currentLod;

		private bool _hasModifyLod;

		public static bool UseManualLodModel => _useManualLodModel;

		public int CurrentManualLod => _currentLod;

		public bool CanUseLod
		{
			get
			{
				int num;
				if (_useManualLodModel)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_002d;
				IL_002d:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((CharLodPart)(facePart)).HasLod1Renderers();
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					if (facePart == null)
					{
						break;
					}
					num = 1;
				}
				goto IL_002d;
			}
		}

		public static event Action OnUseManualLodModelChanged
		{
			[CompilerGenerated]
			add
			{
				Action action = CharLodController.m_OnUseManualLodModelChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref CharLodController.m_OnUseManualLodModelChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action action = CharLodController.m_OnUseManualLodModelChanged;
				while (true)
				{
					switch (0)
					{
					}
					Action action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref CharLodController.m_OnUseManualLodModelChanged, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public static void SetUseManualLodModel(bool use)
		{
			int num = 0;
			Action action = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					_useManualLodModel = use;
					Action onUseManualLodModelChanged = CharLodController.m_OnUseManualLodModelChanged;
					if (onUseManualLodModelChanged == null)
					{
						action = onUseManualLodModelChanged;
						num = 2;
					}
					else
					{
						action = onUseManualLodModelChanged;
						num = 3;
					}
					break;
				}
				case 2:
					return;
				default:
					if (_useManualLodModel != use)
					{
						num = 1;
						break;
					}
					return;
				case 3:
					action();
					return;
				}
			}
		}

		private void OnEnable()
		{
			CharLodController.OnUseManualLodModelChanged += (Action)(new Action(OnUseLodModelChanged));
			((CharLodController)(this)).Initialize();
		}

		private void OnDisable()
		{
			CharLodController.OnUseManualLodModelChanged -= (Action)(new Action(OnUseLodModelChanged));
		}

		private void OnUseLodModelChanged()
		{
			((CharLodController)(this)).ApplyDefaultLod();
		}

		public void Initialize()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (_hasModifyLod)
					{
						return;
					}
					break;
				case 1:
					((CharLodController)(this)).ApplyDefaultLod();
					return;
				}
				num = 1;
			}
		}

		public bool SwitchManualLod(int lod)
		{
						goto __obf_state_245_default;
			__obf_state_245_2:
				return (byte)(0) != 0;
			__obf_state_245_4:
				if (lod != ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_245_0;
				}
				goto IL_006f;
			__obf_state_245_0:
				return (byte)(0) != 0;
			__obf_state_245_default:
				if (((CharLodController)(this)).CanUseLod)
				{
					if (lod != 0)
					{
						goto __obf_state_245_4;
					}
					goto IL_006f;
				}
				goto __obf_state_245_2;
			__obf_state_245_3:
				{
					((CharLodController)(this)).ApplyLodVisibility((lod));
					_hasModifyLod = (byte)(1) != 0;
					return (byte)(1) != 0;
				}
			IL_006f:
				goto __obf_state_245_3;


		}

		public Renderer[] GetCurrentRenderers()
		{
			int num = 4;
			object obj = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 0:
					return CharLodController.CopyNonNull((((CharLodPart)(facePart)).GetLod1Renderers()));
				case 2:
					obj2 = ((CharLodPart)(facePart)).GetLod0Renderers();
					goto IL_00b5;
				case 1:
					if (_currentLod == (1))
					{
						num = 0;
						break;
					}
					goto IL_009f;
				case 5:
					if (facePart != null)
					{
						num = 2;
						break;
					}
					obj2 = null;
					goto IL_00b5;
				default:
					if (((CharLodController)(this)).CanUseLod)
					{
						num = 1;
						break;
					}
					goto IL_009f;
				case 3:
					{
						return CharLodController.CopyNonNull(((Renderer[])obj));
					}
					IL_009f:
					num = 5;
					break;
					IL_00b5:
					obj = obj2;
					num = 3;
					break;
				}
			}
		}

		public Renderer[] GetLodRenderers(int lod)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (!((CharLodController)(this)).CanUseLod)
					{
						if (lod != 0)
						{
							return Array.Empty<Renderer>();
						}
						num = 2;
					}
					else
					{
						num = 0;
					}
					break;
				case 0:
					num = ((lod == (1)) ? 3 : 5);
					break;
				case 5:
					return CharLodController.CopyNonNull((((CharLodPart)(facePart)).GetLod0Renderers()));
				case 2:
					return CharLodController.CopyNonNull((((CharLodPart)(facePart)).GetLod0Renderers()));
				default:
					if (facePart != null)
					{
						num = 1;
						break;
					}
					return Array.Empty<Renderer>();
				case 3:
					return CharLodController.CopyNonNull((((CharLodPart)(facePart)).GetLod1Renderers()));
				}
			}
		}

		public Renderer[] GetAllRenderers()
		{
			int num = 4;
			List<Renderer> list = default;
			List<Renderer> list3 = default;
			List<Renderer> list4 = default;
			object obj2 = default;
			while (true)
			{
				List<Renderer> list2;
				object obj;
				switch (num)
				{
				case 1:
					CharLodController.AddRangeNonNull((List<Renderer>)(list), (((CharLodPart)(facePart)).GetLod1Renderers()));
					goto IL_008b;
				case 0:
					list2 = list3;
					obj = ((CharLodPart)(facePart)).GetLod0Renderers();
					goto IL_00bd;
				case 3:
					CharLodController.AddRangeNonNull((List<Renderer>)(list4), ((Renderer[])obj2));
					if (((CharLodController)(this)).CanUseLod)
					{
						num = 1;
						continue;
					}
					goto IL_008b;
				case 2:
					list2 = list3;
					obj = null;
					goto IL_00bd;
				case 5:
					{
						return list.ToArray();
					}
					IL_00bd:
					obj2 = obj;
					list4 = list2;
					num = 3;
					continue;
					IL_008b:
					num = 5;
					continue;
				}
				list = new List<Renderer>();
				List<Renderer> list5 = list;
				if (facePart == null)
				{
					list3 = list5;
					num = 2;
				}
				else
				{
					list3 = list5;
					num = 0;
				}
			}
		}

		public Renderer[] GetAllBoundRenderers()
		{
			List<Renderer> list = default;
						goto __obf_state_246_default;
			__obf_state_246_2:
				CharLodController.AddRangeNonNull((List<Renderer>)(list), (((CharLodPart)(facePart)).GetLod0Renderers()));
				CharLodController.AddRangeNonNull((List<Renderer>)(list), (((CharLodPart)(facePart)).GetLod1Renderers()));
				goto IL_006a;
			__obf_state_246_default:
				list = new List<Renderer>();
				if (facePart != null)
				{
					goto __obf_state_246_2;
				}
				goto IL_006a;
			__obf_state_246_1:
				{
					return list.ToArray();
				}
			IL_006a:
				goto __obf_state_246_1;


		}

		private void ApplyDefaultLod()
		{
			int num = 1;
			CharLodController charLodController3 = default;
			CharLodController charLodController = default;
			int num2 = default;
			while (true)
			{
				CharLodController charLodController2;
				int num3;
				switch (num)
				{
				case 3:
					charLodController2 = charLodController3;
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_006d;
				case 2:
					charLodController2 = charLodController3;
					num3 = 1;
					goto IL_006d;
				case 0:
					{
						((CharLodController)(charLodController)).ApplyLodVisibility((num2));
						return;
					}
					IL_006d:
					num2 = num3;
					charLodController = charLodController2;
					num = 0;
					continue;
				}
				if (!((CharLodController)(this)).CanUseLod)
				{
					charLodController3 = this;
					num = 3;
				}
				else
				{
					charLodController3 = this;
					num = 2;
				}
			}
		}

		private void ApplyLodVisibility(int lod)
		{
			Renderer[] array2 = default;
			Renderer[] array = default;
						goto __obf_state_247_default;
			__obf_state_247_default:
				if (facePart == null)
				{
					return;
				}
				goto __obf_state_247_2;
			__obf_state_247_4:
				if (array2.Length == 0)
				{
					goto IL_0042;
				}
				goto __obf_state_247_3;
			__obf_state_247_2:
				array = ((CharLodPart)(facePart)).GetLod0Renderers();
				array2 = ((CharLodPart)(facePart)).GetLod1Renderers();
				if (array2 != null)
				{
					goto __obf_state_247_4;
				}
				goto IL_0042;
			__obf_state_247_0:
				CharLodController.SetRenderersActive((array), (((byte)(1))) != 0);
				_currentLod = 0;
				return;
			__obf_state_247_3:
				{
					_currentLod = lod;
					CharLodController.SetRenderersActive((array), (((lod == 0) ? ((byte)1) : ((byte)0))) != 0);
					CharLodController.SetRenderersActive((array2), (((lod == (1)) ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
			IL_0042:
				goto __obf_state_247_0;


		}

		private static void SetRenderersActive(Renderer[] renderers, bool active)
		{
			if (renderers == null)
			{
				return;
			}
			int num2 = default;
						goto __obf_state_248_default;
			__obf_state_248_1:
				CharLodController.SetRendererActive((Renderer)(renderers[num2]), ((active ? ((byte)1) : ((byte)0))) != 0);
				num2 = ExprUtility.Add((num2), (1));
				goto IL_004b;
			__obf_state_248_2:
				if (num2 < renderers.Length)
				{
					goto __obf_state_248_1;
				}
				return;
			__obf_state_248_default:
				{
					num2 = 0;
					goto IL_004b;
				}
			IL_004b:
				goto __obf_state_248_2;


		}

		private static void SetRendererActive(Renderer renderer, bool active)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 1:
					((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).SetActive(((active ? ((byte)1) : ((byte)0))) != 0);
					return;
				}
				num = 1;
			}
		}

		private static Renderer[] CopyNonNull(Renderer[] source)
		{
			if (source != null)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						List<Renderer> list = new List<Renderer>(source.Length);
						CharLodController.AddRangeNonNull((List<Renderer>)(list), (source));
						return list.ToArray();
					}
					}
					if (source.Length != 0)
					{
						num = 1;
						continue;
					}
					break;
				}
			}
			return Array.Empty<Renderer>();
		}

		private static void AddRangeNonNull(List<Renderer> list, Renderer[] source)
		{
			if (source == null)
			{
				return;
			}
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 >= source.Length)
					{
						return;
					}
					num = 1;
					continue;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					break;
				case 1:
					if ((UnityEngine.Object)(source[num2]) != (UnityEngine.Object)(null))
					{
						num = 2;
						continue;
					}
					goto IL_0027;
				case 2:
					list.Add(source[num2]);
					goto IL_0027;
				default:
					{
						num2 = 0;
						break;
					}
					IL_0027:
					num = 4;
					continue;
				}
				num = 3;
			}
		}

		static CharLodController()
		{
			string[] array = new string[6];
			array[0] = "Mesh_Face";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = "Mesh_Eyeball";
			array[2] = "Mesh_Eyebrow";
			array[3] = "Mesh_Eyebrow2";
			array[4] = "Mesh_Oral";
			array[5] = "Mesh_teeth";
			DefaultManagedMeshNames = array;
			_useManualLodModel = (byte)(1) != 0;
		}
	}
}
