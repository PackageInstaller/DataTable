namespace Slate.ActionClips
{
	[Category("Paths")]
	[Description("For this clip to work you only need to have a baked NavMesh. The actor does NOT need, or use a NavMeshAgent Component. The length of the clip is determined by the path's length and the speed parameter set, while the Blend In parameter is used only for the initial look ahead blending")]
	public class PathfindTo : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1671585825;

		[Min(0.01f)]
		public float speed = -875652431;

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
						((PathfindTo)(this)).TryCalculatePath();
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
						goto __obf_state_493_default;
			__obf_state_493_1:
				if (pathPoints.Length == 0)
				{
					goto IL_00ec;
				}
				return;
			__obf_state_493_2:
				UnityEngine.Debug.LogWarning(($"Actor '{((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}' can't pathfind to '{((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value}'"), (UnityEngine.Object)(((Slate.ActionClip)(this)).actor));
				return;
			__obf_state_493_default:
				{
					pathPoints = null;
					((PathfindTo)(this)).TryCalculatePath();
					wasPosition = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
					wasRotation = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
					if (pathPoints != null)
					{
						goto __obf_state_493_1;
					}
					goto IL_00ec;
				}
			IL_00ec:
				goto __obf_state_493_2;


		}

		protected unsafe override void OnUpdate(float time)
		{
			int num = 5;
			Vector3 vector2 = default;
			Vector3 vector = default;
			NavMeshHit navMeshHit = default;
			while (true)
			{
				switch (num)
				{
				case 9:
				{
					Quaternion quaternion = Quaternion.LookRotation(((vector2) - (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position)));
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)(3), (wasRotation), (quaternion), (ExprUtility.Divide((time), (((Slate.ActionClip)(this)).blendIn)))));
					goto IL_0063;
				}
				case 2:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Path.GetPosition((1913848805), (pathPoints)));
					return;
				case 0:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).LookAt((vector2));
					goto IL_0063;
				case 3:
					if (pathPoints.Length > (1))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					num = ((((Slate.ActionClip)(this)).length != 1913848805) ? 6 : 2);
					break;
				default:
					if (pathPoints != null)
					{
						num = 3;
						break;
					}
					return;
				case 8:
				{
					Vector3 vector3 = Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform));
					vector3.x = 1913848805;
					vector3.z = 1913848805;
					Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (vector3));
					return;
				}
				case 7:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					vector2 = Slate.Path.GetPosition((ExprUtility.Add((ExprUtility.Divide((time), (((Slate.ActionClip)(this)).length))), (755033775))), (pathPoints));
					if (((Slate.ActionClip)(this)).blendIn > 1913848805)
					{
						num = 1;
						break;
					}
					goto IL_0048;
				case 6:
					vector = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
					vector = Slate.Path.GetPosition((time / ((Slate.ActionClip)(this)).length), (pathPoints));
					if (NavMesh.SamplePosition((vector), out *(NavMeshHit*)((UIntPtr)(&navMeshHit)), (-649406715), (-1)))
					{
						num = 10;
						break;
					}
					goto IL_01a0;
				case 1:
					if (time <= ((Slate.ActionClip)(this)).blendIn)
					{
						num = 9;
						break;
					}
					goto IL_0048;
				case 10:
					{
						vector.y = ((NavMeshHit*)((nint)(&navMeshHit)))->position.y;
						goto IL_01a0;
					}
					IL_01a0:
					num = 7;
					break;
					IL_0063:
					num = 8;
					break;
					IL_0048:
					num = 0;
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
						goto __obf_state_494_default;
			__obf_state_494_0:
				{
					NavMeshPath navMeshPath = new NavMeshPath();
					NavMesh.CalculatePath((((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position), (vector), (-1), (NavMeshPath)(navMeshPath));
					pathPoints = ((IEnumerable<Vector3>)(((NavMeshPath)(navMeshPath)).corners)).ToArray();
					goto IL_00c2;
				}
			__obf_state_494_1:
				if (!(lastFrom) != (((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position))
				{
					goto __obf_state_494_4;
				}
				goto IL_0103;
			__obf_state_494_default:
				vector = ((Slate.ActionClip)(this)).TransformPosition((((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->value), (Slate.TransformSpace)((int)((TransformRefPosition*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref targetPosition)))->space));
				if (pathPoints != null)
				{
					goto __obf_state_494_1;
				}
				goto IL_0103;
			__obf_state_494_4:
				if (!(lastTo) != (vector))
				{
					goto IL_00c2;
				}
				goto IL_0103;
			__obf_state_494_3:
				{
					lastFrom = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
					lastTo = vector;
					return;
				}
			IL_00c2:
				goto __obf_state_494_3;
			IL_0103:
				goto __obf_state_494_0;


		}
	}
}
