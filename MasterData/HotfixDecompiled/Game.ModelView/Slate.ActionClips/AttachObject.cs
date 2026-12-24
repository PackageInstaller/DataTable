namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Attach an object to a child transform of the actor (or the actor itself) either permantentely or temporary if length is greater than zero.")]
	public class AttachObject : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		[Required]
		public Transform targetObject;

		public string childTransformName;

		public Vector3 localPosition;

		public Vector3 localRotation;

		public Vector3 localScale = Vector3.one;

		private TransformSnapshot snapshot;

		private bool temporary;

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

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((AttachObject)(this)).Do();
		}

		protected override void OnReverseEnter()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 1:
					((AttachObject)(this)).Do();
					return;
				}
				num = 1;
			}
		}

		protected override void OnExit()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (temporary)
					{
						break;
					}
					return;
				case 1:
					((AttachObject)(this)).UnDo();
					return;
				}
				num = 1;
			}
		}

		protected override void OnReverse()
		{
			((AttachObject)(this)).UnDo();
		}

		private void Do()
		{
			int num = 1;
			Transform transform = default;
			while (true)
			{
				switch (num)
				{
				default:
					snapshot = new TransformSnapshot(((UnityEngine.Component)(targetObject)).gameObject, (TransformSnapshot.StoreMode)(1));
					transform = Slate.UnityObjectUtility.FindInChildren((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (string)(childTransformName), (((byte)(1))) != 0);
					num = ((!(UnityEngine.Object)(transform) == (UnityEngine.Object)(null)) ? 2 : 0);
					break;
				case 0:
					UnityEngine.Debug.LogError(($"Child Transform with name '{childTransformName}', can't be found on actor '{((UnityEngine.Object)(((Slate.ActionClip)(this)).actor)).name}' hierarchy"), (UnityEngine.Object)(((GameObject)(((Slate.ActionClip)(this)).actor)).gameObject));
					return;
				case 2:
					((Transform)(targetObject)).SetParent((Transform)(transform));
					((Transform)(targetObject)).localPosition = (localPosition);
					((Transform)(targetObject)).localEulerAngles = (localRotation);
					((Transform)(targetObject)).localScale = (localScale);
					return;
				}
			}
		}

		private void UnDo()
		{
			((TransformSnapshot)(snapshot)).Restore();
		}
	}
}
