namespace Slate
{
	[Description("All tracks of an Actor Group affect a specific actor GameObject or one of it's Components. Specifying a name manually comes in handy if you want to set the target actor of this group via scripting. The ReferenceMode along with InitialCoordinates are essential when you are working with prefab actors.")]
	public class ActorGroup : CutsceneGroup
	{
		[SerializeField]
		private string _name;

		[SerializeField]
		private GameObject _actor;

		[SerializeField]
		private string _tag;

		[SerializeField]
		private ActorReferenceMode _referenceMode;

		[SerializeField]
		[FormerlySerializedAs("_initialTransformation")]
		private ActorInitialTransformation _initialCoordinates;

		[SerializeField]
		[ShowIf("_initialCoordinates", 1, false)]
		private Vector3 _initialLocalPosition;

		[SerializeField]
		[ShowIf("_initialCoordinates", 1, false)]
		private Vector3 _initialLocalRotation;

		[SerializeField]
		[ShowIf("_initialCoordinates", 1, false)]
		private bool _keepDisplayVirtualMeshGizmo = (byte)(1) != 0;

		public bool AutoActiveOnAcquire = (byte)(1) != 0;

		public bool AutoInactiveOnRelease = (byte)(1) != 0;

		public bool HasOverrideBodyType;

		public EBodyType OverrideBodyType;

		public override string name
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						if ((UnityEngine.Object)(((CutsceneGroup)(this)).actor) != (UnityEngine.Object)(null))
						{
							num = 1;
							break;
						}
						return null;
					case 3:
						return _name;
					default:
						num = ((!string.IsNullOrEmpty(_name)) ? 3 : 2);
						break;
					case 1:
						return ((UnityEngine.Object)(((CutsceneGroup)(this)).actor)).name;
					}
				}
			}
			set
			{
				_name = value;
			}
		}

		public override GameObject actor
		{
			get
			{
				return ((CutsceneGroup)(this)).ResolveActor((GameObject)(_actor));
			}
			set
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_actor = value;
						return;
					}
					if ((UnityEngine.Object)(_actor) != (UnityEngine.Object)(value))
					{
						num = 1;
						continue;
					}
					return;
				}
			}
		}

		public override string Tag
		{
			get
			{
				return _tag;
			}
			set
			{
				_tag = value;
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return _referenceMode;
			}
			set
			{
				_referenceMode = value;
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return _initialCoordinates;
			}
			set
			{
				_initialCoordinates = value;
			}
		}

		public override Vector3 initialLocalPosition
		{
			get
			{
				return _initialLocalPosition;
			}
			set
			{
				_initialLocalPosition = value;
			}
		}

		public override Vector3 initialLocalRotation
		{
			get
			{
				return _initialLocalRotation;
			}
			set
			{
				_initialLocalRotation = value;
			}
		}

		public override bool displayVirtualMeshGizmo
		{
			get
			{
				return _keepDisplayVirtualMeshGizmo;
			}
			set
			{
				_keepDisplayVirtualMeshGizmo = value;
			}
		}
	}
}
