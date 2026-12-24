namespace VGame.Mono
{
	[DisallowMultipleComponent]
	public class EntityMono : MonoBehaviour
	{
		public int entityType;

		public int configId;

		private Entity _entity;

		public GameObjectInfo[] Infos;

		public bool AutoInitEntity = (byte)(1) != 0;

		public Action OnTransformChange;

		[NonSerialized]
		public List<EntityMono> Colliders = new List<EntityMono>();

		private BoxCollider _SelfCollider;

		[NonSerialized]
		public Animator Animator;

		[Unity.Collections.ReadOnly]
		public long ID;

		private bool _blockRotate;

		private bool _blockHorizontalMove = (byte)(1) != 0;

		public Entity Entity
		{
			get
			{
				return _entity;
			}
			set
			{
				_entity = value;
			}
		}

		public BoxCollider SelfCollider
		{
			get
			{
								goto __obf_state_65_default;
				__obf_state_65_2:
					_SelfCollider = ((UnityEngine.Component)(this)).GetComponentInChildren<BoxCollider>();
					goto IL_0035;
				__obf_state_65_default:
					if ((UnityEngine.Object)(_SelfCollider) == (UnityEngine.Object)(null))
					{
						goto __obf_state_65_2;
					}
					goto IL_0035;
				__obf_state_65_0:
					{
						return _SelfCollider;
					}
				IL_0035:
					goto __obf_state_65_0;


			}
		}

		public bool BlockRotate
		{
			get
			{
				return _blockRotate;
			}
			set
			{
				_blockRotate = value;
			}
		}

		public bool BlockHorizontalMove
		{
			get
			{
				return _blockHorizontalMove;
			}
			set
			{
				_blockHorizontalMove = value;
			}
		}

		public bool TryGetInfo(string key, out GameObject gameObject)
		{
			int num = 4;
			int num2 = default;
			GameObjectInfo[] array = default;
			int num4 = default;
			int num8 = default;
			int? num10 = default;
			while (true)
			{
				int num5;
				int? num6;
				switch (num)
				{
				case 8:
					gameObject = Infos[num2].GameObject;
					return (byte)(1) != 0;
				default:
					gameObject = null;
					num2 = 0;
					goto IL_007c;
				case 6:
				{
					int num3 = num2;
					GameObjectInfo[] infos = Infos;
					if (infos == null)
					{
						array = infos;
						num4 = num3;
						num = 1;
					}
					else
					{
						array = infos;
						num4 = num3;
						num = 3;
					}
					break;
				}
				case 3:
					num5 = num4;
					num6 = array.Length;
					goto IL_0142;
				case 5:
				{
					int num7 = num8;
					int? num9 = num10;
					num = ((ExprUtility.And(((num7 < num9.GetValueOrDefault()) ? 1 : 0), (num9.HasValue ? 1 : 0)) != 0) ? 7 : 2);
					break;
				}
				case 1:
					num5 = num4;
					num6 = null;
					goto IL_0142;
				case 7:
					num = ((!(Infos[num2].Key == key)) ? 0 : 8);
					break;
				case 0:
					num2 += 1;
					goto IL_007c;
				case 2:
					{
						return (byte)(0) != 0;
					}
					IL_007c:
					num = 6;
					break;
					IL_0142:
					num10 = num6;
					num8 = num5;
					num = 5;
					break;
				}
			}
		}

		protected virtual bool GetAutoControl()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private void Update()
		{
			int num2 = default;
						goto __obf_state_66_default;
			__obf_state_66_3:
				num2 -= 1;
				goto IL_0077;
			__obf_state_66_default:
				num2 = Colliders.Count - (1);
				goto IL_0077;
			__obf_state_66_1:
				if ((UnityEngine.Object)(Colliders[num2]) == (UnityEngine.Object)(null))
				{
					goto __obf_state_66_2;
				}
				goto IL_0032;
			__obf_state_66_4:
				if (num2 < 0)
				{
					return;
				}
				goto __obf_state_66_1;
			__obf_state_66_2:
				{
					Colliders.RemoveAt(num2);
					goto IL_0032;
				}
			IL_0077:
				goto __obf_state_66_4;
			IL_0032:
				goto __obf_state_66_3;


		}

		private void LateUpdate()
		{
		}

		protected virtual void OnDestroy()
		{
			_SelfCollider = null;
			Animator = null;
			Colliders.Clear();
			_entity = null;
		}

		public virtual void OnCreate(Entity entity)
		{
			_entity = entity;
			Animator = ((UnityEngine.Component)(this)).GetComponent<Animator>();
		}

		public void OnRemoveEntity()
		{
			Colliders.Clear();
			_entity = null;
		}

		private EntityMono OnGetEntityMono()
		{
			return this;
		}

		public virtual int GetEntityType()
		{
			return entityType;
		}

		public virtual int GetConfigId()
		{
			return configId;
		}

		private unsafe void OnTriggerEnter(Collider other)
		{
			EntityMono entityMono = default;
						goto __obf_state_67_default;
			__obf_state_67_4:
				{
					Bounds bounds = ((Collider)(other)).bounds;
					if (((Bounds*)((nint)(&bounds)))->size.y <= 755033775)
					{
						return;
					}
					goto __obf_state_67_2;
				}
			__obf_state_67_3:
				if (!Colliders.Contains(entityMono))
				{
					goto __obf_state_67_1;
				}
				return;
			__obf_state_67_default:
				if (!((Collider)(other)).isTrigger)
				{
					return;
				}
				goto __obf_state_67_4;
			__obf_state_67_1:
				Colliders.Add(entityMono);
				return;
			__obf_state_67_2:
				entityMono = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponentInParent<EntityMono>();
				if ((UnityEngine.Object)(entityMono) != (UnityEngine.Object)(null))
				{
					goto __obf_state_67_3;
				}
				return;


		}

		private unsafe void OnTriggerExit(Collider other)
		{
			EntityMono entityMono = default;
						goto __obf_state_68_default;
			__obf_state_68_0:
				Colliders.Remove(entityMono);
				return;
			__obf_state_68_3:
				if (Colliders.Contains(entityMono))
				{
					goto __obf_state_68_0;
				}
				return;
			__obf_state_68_default:
				{
					Bounds bounds = ((Collider)(other)).bounds;
					if (!(((Bounds*)((nint)(&bounds)))->size.y <= 1913848805))
					{
						goto __obf_state_68_1;
					}
					return;
				}
			__obf_state_68_1:
				entityMono = ((GameObject)(((UnityEngine.Component)(other)).gameObject)).GetComponentInParent<EntityMono>();
				if ((UnityEngine.Object)(entityMono) != (UnityEngine.Object)(null))
				{
					goto __obf_state_68_3;
				}
				return;


		}
	}
}
