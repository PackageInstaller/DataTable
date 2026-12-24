namespace Slate.SubObjectClips
{
	[Category("SubObject")]
	[Description("把 SubObjectPathTrack 指向的子物体上指定材质槽替换为给定材质球（整颗 Material）。length=0 永久替换，length>0 区间内临时替换，离开 Clip 还原为原材质。")]
	[Attachable(new System.Type[] { typeof(SubObjectPathTrack) })]
	public class SubObjectSetMaterial : ActionClip
	{
		private sealed class SlotState
		{
			public Material Original;

			public SubObjectSetMaterial Owner;
		}

		[SerializeField]
		[HideInInspector]
		private float _length;

		[Tooltip("要替换成的材质球（整颗 Material）")]
		public Material material;

		[Tooltip("目标 Renderer 上的材质槽下标，0 起")]
		[Min(0f)]
		public int materialIndex;

		private Renderer _renderer;

		private Material _originalMaterial;

		private bool _temporary;

		private bool _applied;

		private static readonly Dictionary<(Renderer, int), SlotState> s_slots = new Dictionary<(Renderer, int), SlotState>();

		public override string info
		{
			get
			{
				int num = 2;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 0:
						obj = obj2;
						text = "null";
						goto IL_006d;
					case 1:
						obj = obj2;
						text = ((UnityEngine.Object)(material)).name;
						goto IL_006d;
					case 3:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 3;
						continue;
					}
					if (!(UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						obj2 = "Set Material\n{0}";
						num = 0;
					}
					else
					{
						obj2 = "Set Material\n{0}";
						num = 1;
					}
				}
			}
		}

		public override float length
		{
			get
			{
				return _length;
			}
			set
			{
				_length = value;
			}
		}

		public override bool isValid
		{
			get
			{
				int num = 0;
				Renderer renderer = default;
				Material[] array = default;
				while (true)
				{
					switch (num)
					{
					default:
						renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
						num = ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) ? 3 : 4);
						break;
					case 2:
						if (materialIndex >= 0)
						{
							num = 1;
							break;
						}
						goto IL_004a;
					case 4:
						array = ((Renderer)(renderer)).sharedMaterials;
						if (array != null)
						{
							num = 2;
							break;
						}
						goto IL_004a;
					case 3:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 1:
						return materialIndex < array.Length;
					case 5:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_004a:
						num = 5;
						break;
					}
				}
			}
		}

		protected override void OnEnter()
		{
			_temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SubObjectSetMaterial)(this)).Apply();
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_temporary)
					{
						break;
					}
					return;
				case 0:
					((SubObjectSetMaterial)(this)).Apply();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((SubObjectSetMaterial)(this)).Restore();
		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (_temporary)
					{
						break;
					}
					return;
				case 0:
					((SubObjectSetMaterial)(this)).Restore();
					return;
				}
				num = 0;
			}
		}

		protected override void OnRootDestroyed()
		{
			((SubObjectSetMaterial)(this)).Restore();
		}

		private void Apply()
		{
			int num = 3;
			Material[] array = default;
			(Renderer, int) key = default;
			SlotState value = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					if (materialIndex < ExprUtility.Multiply((-1691519837), (0)))
					{
						return;
					}
					num = 5;
					break;
				case 2:
					array = ((Renderer)(_renderer)).sharedMaterials;
					if (array == null)
					{
						return;
					}
					num = 7;
					break;
				case 5:
					if (materialIndex >= array.Length)
					{
						return;
					}
					num = 4;
					break;
				case 4:
					key = (_renderer, materialIndex);
					num = ((!s_slots.TryGetValue(key, out value)) ? 0 : 6);
					break;
				default:
					_renderer = SubObjectClipUtil.GetTargetRenderer((Slate.IDirectable)(this));
					if ((UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				case 6:
					_originalMaterial = value.Original;
					value.Owner = this;
					goto IL_0069;
				case 0:
					_originalMaterial = array[materialIndex];
					s_slots[key] = new SlotState
					{
						Original = _originalMaterial,
						Owner = this
					};
					goto IL_0069;
				case 1:
					{
						array[materialIndex] = material;
						((Renderer)(_renderer)).sharedMaterials = (array);
						_applied = (byte)(1) != 0;
						return;
					}
					IL_0069:
					num = 1;
					break;
				}
			}
		}

		private void Restore()
		{
			Material[] array = default;
			SlotState value = default;
			(Renderer, int) key = default;
						goto __obf_state_427_default;
			__obf_state_427_7:
				array[materialIndex] = value.Original;
				((Renderer)(_renderer)).sharedMaterials = (array);
				goto IL_003d;
			__obf_state_427_10:
				key = (_renderer, materialIndex);
				if (s_slots.TryGetValue(key, out value))
				{
					goto __obf_state_427_0;
				}
				goto IL_0179;
			__obf_state_427_9:
				if (materialIndex >= 0)
				{
					goto __obf_state_427_8;
				}
				goto IL_003d;
			__obf_state_427_0:
				if ((UnityEngine.Object)(value.Owner) == (UnityEngine.Object)(this))
				{
					goto __obf_state_427_5;
				}
				goto IL_0179;
			__obf_state_427_6:
				s_slots.Remove(key);
				goto IL_0179;
			__obf_state_427_8:
				if (materialIndex < array.Length)
				{
					goto __obf_state_427_7;
				}
				goto IL_003d;
			__obf_state_427_2:
				if (!(UnityEngine.Object)(_renderer) == (UnityEngine.Object)(null))
				{
					goto __obf_state_427_10;
				}
				goto IL_0107;
			__obf_state_427_default:
				if (_applied)
				{
					goto __obf_state_427_2;
				}
				goto IL_0107;
			__obf_state_427_5:
				array = ((Renderer)(_renderer)).sharedMaterials;
				if (array != null)
				{
					goto __obf_state_427_9;
				}
				goto IL_003d;
			__obf_state_427_3:
				_applied = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				return;
			__obf_state_427_4:
				{
					_originalMaterial = null;
					_renderer = null;
					_applied = (byte)(0) != 0;
					return;
				}
			IL_0107:
				goto __obf_state_427_3;
			IL_003d:
				goto __obf_state_427_6;
			IL_0179:
				goto __obf_state_427_4;


		}
	}
}
