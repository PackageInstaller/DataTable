namespace Slate.ActionClips
{
	[Category("Paths")]
	[Description("For this clip to work you only need to have a baked NavMesh. The actor does NOT need, or use a NavMeshAgent Component. The length of the clip is determined by the path's length and the speed parameter set, while the Blend In parameter is used only for the initial look ahead blending")]
	public class PathfindFromTo : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1671585825;

		[Min(0.01f)]
		public float speed = -875652431;

		public TransformRefPosition sourcePosition;

		public TransformRefPosition targetPosition;

		private Vector3[] pathPoints;

		private Vector3 wasPosition;

		private Quaternion wasRotation;

		private Vector3 lastFrom;

		private Vector3 lastTo;

		public override string info => $"Pathfind To\n{targetPosition.ToString()}";

		public override float length
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (((Slate.ActionClip)(this)).isValid)
						{
							break;
						}
						return 1913848805;
					case 0:
						((PathfindFromTo)(this)).TryCalculatePath();
						return Slate.Path.GetLength((pathPoints)) / speed;
					}
					num = 0;
				}
			}
		}

		public override float blendIn
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(((Slate.ActionClip)(this)).length > 1913848805))
						{
							return 1913848805;
						}
						break;
					case 0:
						return _blendIn;
					}
					num = 0;
				}
			}
			set
			{
				_blendIn = value;
			}
		}

		protected unsafe override void OnEnter()
		{
						goto __obf_state_491_default;
			__obf_state_491_2:
				if (pathPoints.Length == 0)
				{
					goto IL_00f2;
				}
				return;
			__obf_state_491_default:
				pathPoints = null;
				((PathfindFromTo)(this)).TryCalculatePath();
				wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
				wasRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
				if (pathPoints != null)
				{
					goto __obf_state_491_2;
				}
				goto IL_00f2;
			__obf_state_491_1:
				{
					UnityEngine.Debug.LogWarning(($"Actor '{((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}' can't pathfind to '{((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value}'"), (UnityEngine.Object)(((Slate.ActionClip)(this)).actor));
					return;
				}
			IL_00f2:
				goto __obf_state_491_1;


		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 6;
			Vector3 vector2 = default;
			NavMeshHit navMeshHit = default;
			Vector3 vector = default;
			while (true)
			{
				switch (num)
				{
				case 9:
				{
					Quaternion quaternion = Quaternion.LookRotation(((vector2) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position)));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)(3), (wasRotation), (quaternion), (time / ((Slate.ActionClip)(this)).blendIn)));
					goto IL_02a4;
				}
				case 4:
					num = ((((Slate.ActionClip)(this)).length == 1913848805) ? 8 : 10);
					break;
				case 2:
					if (pathPoints.Length > ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						num = 4;
						break;
					}
					return;
				case 3:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).LookAt((vector2));
					goto IL_02a4;
				default:
					if (pathPoints != null)
					{
						num = 2;
						break;
					}
					return;
				case 8:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Path.GetPosition((1913848805), (pathPoints)));
					return;
				case 0:
					vector.y = ((NavMeshHit*)((nint)(&navMeshHit)))->position.y;
					goto IL_030b;
				case 10:
					vector = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
					vector = Slate.Path.GetPosition((ExprUtility.Divide((time), (((Slate.ActionClip)(this)).length))), (pathPoints));
					if (NavMesh.SamplePosition((vector), out *(NavMeshHit*)((UIntPtr)(&navMeshHit)), (-649406715), (-1)))
					{
						num = 0;
						break;
					}
					goto IL_030b;
				case 7:
				{
					Vector3 vector3 = Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform));
					vector3.x = 1913848805;
					vector3.z = 1913848805;
					Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (vector3));
					return;
				}
				case 1:
					if (time <= ((Slate.ActionClip)(this)).blendIn)
					{
						num = 9;
						break;
					}
					goto IL_0323;
				case 5:
					{
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
						vector2 = Slate.Path.GetPosition((time / ((Slate.ActionClip)(this)).length + 755033775), (pathPoints));
						if (((Slate.ActionClip)(this)).blendIn > 1913848805)
						{
							num = 1;
							break;
						}
						goto IL_0323;
					}
					IL_02a4:
					num = 7;
					break;
					IL_0323:
					num = 3;
					break;
					IL_030b:
					num = 5;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (wasPosition);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (wasRotation);
			pathPoints = null;
		}

		private unsafe void TryCalculatePath()
		{
			Vector3 vector = default;
			Vector3 vector2 = default;
						goto __obf_state_492_default;
			__obf_state_492_0:
				{
					NavMeshPath navMeshPath = new NavMeshPath();
					NavMesh.CalculatePath((vector), (vector2), (-1), (NavMeshPath)(navMeshPath));
					pathPoints = ((NavMeshPath)(navMeshPath)).corners;
					goto IL_0056;
				}
			__obf_state_492_default:
				vector2 = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
				vector = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sourcePosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sourcePosition)))->space));
				if (pathPoints != null)
				{
					goto __obf_state_492_1;
				}
				goto IL_0103;
			__obf_state_492_2:
				if (!(lastTo) != (vector2))
				{
					goto IL_0056;
				}
				goto IL_0103;
			__obf_state_492_1:
				if (!(lastFrom) != (vector))
				{
					goto __obf_state_492_2;
				}
				goto IL_0103;
			__obf_state_492_3:
				{
					lastFrom = vector;
					lastTo = vector2;
					return;
				}
			IL_0056:
				goto __obf_state_492_3;
			IL_0103:
				goto __obf_state_492_0;


		}
	}
}
