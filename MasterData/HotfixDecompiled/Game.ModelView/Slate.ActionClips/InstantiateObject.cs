namespace Slate.ActionClips
{
	[Category("Control")]
	[Description("Instantiates an object with optional popup animation if BlendIn is higher than zero. You can optionaly 'popdown' and destroy the object after a period of time, if you also set a BlendOut value higher than zero.")]
	public class InstantiateObject : DirectorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn;

		[SerializeField]
		[HideInInspector]
		private float _blendOut;

		[PlaybackProtected]
		public GameObject targetObject;

		public Transform optionalParent;

		public Vector3 targetPosition;

		public Vector3 targetRotation;

		public MiniTransformSpace space;

		public EaseType popupInterpolation = (EaseType)(24);

		private GameObject instance;

		private Vector3 wasScale;

		public override bool isValid => (UnityEngine.Object)(targetObject) != (UnityEngine.Object)(null);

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

		public override float blendIn
		{
			get
			{
				return _blendIn;
			}
			set
			{
				_blendIn = value;
			}
		}

		public override float blendOut
		{
			get
			{
				return _blendOut;
			}
			set
			{
				_blendOut = value;
			}
		}

		public override string info
		{
			get
			{
				int num = 1;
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
						text = ((UnityEngine.Object)(targetObject)).name;
						goto IL_006d;
					case 3:
						obj = obj2;
						text = "NULL";
						goto IL_006d;
					case 2:
						{
							return string.Format((string)format, arg);
						}
						IL_006d:
						arg = text;
						format = obj;
						num = 2;
						continue;
					}
					if (!(UnityEngine.Object)(targetObject) != (UnityEngine.Object)(null))
					{
						obj2 = "Instantiate\n{0}";
						num = 3;
					}
					else
					{
						obj2 = "Instantiate\n{0}";
						num = 0;
					}
				}
			}
		}

		private new GameObject actor => instance;

		protected override void OnEnter()
		{
			int num = 4;
			GameObject gameObject3 = default;
			UnityEngine.SceneManagement.Scene scene2 = default;
			Transform transform4 = default;
			Transform transform8 = default;
			GameObject gameObject2 = default;
			Transform transform5 = default;
			Vector3 vector = default;
			Transform transform3 = default;
			Transform transform = default;
			Quaternion quaternion = default;
			while (true)
			{
				Transform transform7;
				Vector3 vector2;
				GameObject gameObject;
				UnityEngine.SceneManagement.Scene scene;
				Transform transform2;
				Quaternion quaternion2;
				switch (num)
				{
				case 0:
				{
					SceneManager.MoveGameObjectToScene((GameObject)(gameObject3), (scene2));
					((Transform)(((GameObject)(instance)).transform)).parent = (Transform)(optionalParent);
					transform4 = ((Slate.ActionClip)(this)).GetSpaceTransform((Slate.TransformSpace)((int)space), (GameObject)(instance));
					Transform transform9 = ((GameObject)(instance)).transform;
					if (!(UnityEngine.Object)(transform4) != (UnityEngine.Object)(null))
					{
						transform8 = transform9;
						num = 1;
					}
					else
					{
						transform8 = transform9;
						num = 3;
					}
					break;
				}
				case 3:
					transform7 = transform8;
					vector2 = ((Transform)(transform4)).TransformPoint((targetPosition));
					goto IL_0221;
				case 1:
					transform7 = transform8;
					vector2 = targetPosition;
					goto IL_0221;
				default:
				{
					wasScale = ((Transform)(((GameObject)(targetObject)).transform)).localScale;
					instance = UnityEngine.Object.Instantiate((GameObject)(targetObject));
					GameObject gameObject4 = instance;
					if (!(UnityEngine.Object)(optionalParent) != (UnityEngine.Object)(null))
					{
						gameObject2 = gameObject4;
						num = 8;
					}
					else
					{
						gameObject2 = gameObject4;
						num = 7;
					}
					break;
				}
				case 7:
					gameObject = gameObject2;
					scene = ((GameObject)(((UnityEngine.Component)(optionalParent)).gameObject)).scene;
					goto IL_01f9;
				case 2:
				{
					((Transform)(transform5)).position = (vector);
					Transform transform6 = ((GameObject)(instance)).transform;
					if (!(UnityEngine.Object)(transform4) != (UnityEngine.Object)(null))
					{
						transform3 = transform6;
						num = 6;
					}
					else
					{
						transform3 = transform6;
						num = 5;
					}
					break;
				}
				case 5:
					transform2 = transform3;
					quaternion2 = (((Transform)(transform4)).rotation) * (Quaternion.Euler((targetRotation)));
					goto IL_024a;
				case 8:
					gameObject = gameObject2;
					scene = ((GameObject)(((Slate.IDirector)(((Slate.ActionClip)(this)).root)).context)).scene;
					goto IL_01f9;
				case 6:
					transform2 = transform3;
					quaternion2 = Quaternion.Euler((targetRotation));
					goto IL_024a;
				case 9:
					{
						((Transform)(transform)).rotation = (quaternion);
						return;
					}
					IL_024a:
					quaternion = quaternion2;
					transform = transform2;
					num = 9;
					break;
					IL_01f9:
					scene2 = scene;
					gameObject3 = gameObject;
					num = 0;
					break;
					IL_0221:
					vector = vector2;
					transform5 = transform7;
					num = 2;
					break;
				}
			}
		}

		protected override void OnUpdate(float time)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					((Transform)(((GameObject)(instance)).transform)).localScale = (Slate.Easing.Ease((Slate.EaseType)((int)popupInterpolation), (Vector3.zero), (wasScale), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					return;
				}
				if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.ActionClip)(this)).blendOut > 1913848805)
					{
						break;
					}
					return;
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(instance), (((byte)(0))) != 0);
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((Slate.ActionClip)(this)).blendOut > 1913848805)
					{
						break;
					}
					return;
				case 0:
					((Slate.ActionClip)(this)).OnEnter();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(instance), (((byte)(0))) != 0);
		}
	}
}
