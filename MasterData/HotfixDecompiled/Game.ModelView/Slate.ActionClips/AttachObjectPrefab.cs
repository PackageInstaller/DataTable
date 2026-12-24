namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Instantiate and attach a prefab object to a child transform of the actor (or the actor itself) either permantentely or temporary if length is greater than zero.")]
	public class AttachObjectPrefab : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Required]
		public Transform targetPrefab;

		public string childTransformName;

		public Vector3 localPosition;

		public Vector3 localRotation;

		public Vector3 localScale = Vector3.one;

		private Transform instance;

		private TransformSnapshot snapshot;

		private bool temporary;

		public override bool isValid => (UnityEngine.Object)(targetPrefab) != (UnityEngine.Object)(null);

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

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((AttachObjectPrefab)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AttachObjectPrefab)(this)).Do();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((AttachObjectPrefab)(this)).UnDo();
					return;
				}
				if (temporary)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		protected override void OnReverse()
		{
			((AttachObjectPrefab)(this)).UnDo();
		}

		private void Do()
		{
			int num = 2;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError(($"Child Transform with name '{childTransformName}', can't be found on actor '{((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}' hierarchy"), (UnityEngine.Object)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject));
					return;
				default:
					instance = UnityEngine.Object.Instantiate((Transform)(targetPrefab));
					transform = Slate.UnityObjectUtility.FindInChildren((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (string)(childTransformName), (((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 1 : 0);
					break;
				case 1:
					((Transform)(instance)).SetParent((Transform)(transform));
					((Transform)(instance)).localPosition = (localPosition);
					((Transform)(instance)).localEulerAngles = (localRotation);
					((Transform)(instance)).localScale = (localScale);
					return;
				}
			}
		}

		private void UnDo()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(instance) != (UnityEngine.Object)(null))
					{
						break;
					}
					return;
				case 0:
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(((UnityEngine.Component)(instance)).gameObject));
					instance = null;
					return;
				}
				num = 0;
			}
		}
	}
}
