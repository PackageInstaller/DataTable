namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Smoothly match the selected transforms of the actor and to the target for a period of time and then back again to their original values. If you don't want to smooth back to the original values, set BlendOut to 0.")]
	public class MatchTransformsToTarget : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = -1492999995;

		[SerializeField]
		[HideInInspector]
		private float _blendIn = 1852678144;

		[SerializeField]
		[HideInInspector]
		private float _blendOut = 1852678144;

		[Required]
		public Transform targetObject;

		public EaseType interpolation = (EaseType)3;

		public bool matchPosition = (byte)(1) != 0;

		public Vector3 positionOffset;

		public bool matchRotation = (byte)(1) != 0;

		public Vector3 rotationOffset;

		public bool matchScale;

		public Vector3 scaleOffset;

		private Vector3 lastPos;

		private Quaternion lastRot;

		private Vector3 lastScale;

		public override string info
		{
			get
			{
				int num = 0;
				object obj4 = default;
				object obj = default;
				object obj2 = default;
				while (true)
				{
					object obj3;
					string text;
					switch (num)
					{
					case 3:
						obj3 = obj4;
						text = ((UnityEngine.Object)(targetObject)).name;
						goto IL_006c;
					case 1:
						obj3 = obj4;
						text = "NONE";
						goto IL_006c;
					case 2:
						{
							return (string)obj + (string)obj2;
						}
						IL_006c:
						obj2 = text;
						obj = obj3;
						num = 2;
						continue;
					}
					if (!(UnityEngine.Object)(targetObject))
					{
						obj4 = "Match Transforms\n";
						num = 1;
					}
					else
					{
						obj4 = "Match Transforms\n";
						num = 3;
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

		public override bool isValid => (UnityEngine.Object)(targetObject) != (UnityEngine.Object)(null);

		protected override void OnEnter()
		{
			lastPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position;
			lastRot = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation;
			lastScale = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
		}

		protected override void OnUpdate(float time)
		{
			int num = 5;
			Vector3 vector = default;
			Quaternion quaternion = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((Slate.ActionClip)(this)).length > 1913848805) ? 10 : 3);
					break;
				case 1:
					if (matchScale)
					{
						num = 9;
						break;
					}
					return;
				case 0:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (lastPos), (vector), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					goto IL_0179;
				case 8:
					quaternion = (((Transform)(targetObject)).rotation) * (Quaternion.Euler((rotationOffset)));
					num = ((!(((Slate.ActionClip)(this)).length > 1913848805)) ? 11 : 7);
					break;
				case 10:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (lastScale), ((((Transform)(targetObject)).localScale) + (scaleOffset)), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					return;
				case 7:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (lastRot), (quaternion), (((Slate.ActionClip)(this)).GetClipWeight((time)))));
					goto IL_00c7;
				case 6:
					vector = ((Transform)(((UnityEngine.Component)(targetObject)).transform)).TransformPoint((positionOffset));
					num = ((!(((Slate.ActionClip)(this)).length > 1913848805)) ? 4 : 0);
					break;
				default:
					if (matchPosition)
					{
						num = 6;
						break;
					}
					goto IL_0179;
				case 11:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (quaternion);
					goto IL_00c7;
				case 2:
					if (matchRotation)
					{
						num = 8;
						break;
					}
					goto IL_00c7;
				case 4:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					goto IL_0179;
				case 3:
					{
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = ((((Transform)(targetObject)).localScale) + (scaleOffset));
						return;
					}
					IL_0179:
					num = 2;
					break;
					IL_00c7:
					num = 1;
					break;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (lastPos);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (lastRot);
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (lastScale);
		}
	}
}
