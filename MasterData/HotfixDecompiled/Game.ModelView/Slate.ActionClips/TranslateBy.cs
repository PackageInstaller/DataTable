namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Translate the actor by specified value and optionaly per second")]
	public class TranslateBy : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 translation = new Vector3(1913848805, 1913848805, -1492999995);

		public bool perSecond;

		public EaseType interpolation = (EaseType)3;

		private Vector3 originalPos;

		private CharacterPerformMaster rootMotionControlMaster;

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
						text = "";
						goto IL_0057;
					case 1:
						obj = obj2;
						text = " Per Second";
						goto IL_0057;
					case 3:
						{
							return string.Format((string)format, arg, translation);
						}
						IL_0057:
						arg = text;
						format = obj;
						num = 3;
						continue;
					}
					if (!perSecond)
					{
						obj2 = "Translate{0} By\n{1}";
						num = 0;
					}
					else
					{
						obj2 = "Translate{0} By\n{1}";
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

		public override float blendIn => ((Slate.ActionClip)(this)).length;

		protected override void OnEnter()
		{
			originalPos = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition;
			rootMotionControlMaster = ((GameObject)(((Slate.ActionClip)(this)).actor)).GetComponent<CharacterPerformMaster>();
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 6;
			Vector3 vector = default;
			Vector3 vector3 = default;
			Vector3 vector5 = default;
			Vector3 vector6 = default;
			Vector3 vector7 = default;
			float num3 = default;
			while (true)
			{
				Vector3 vector2;
				Vector3 vector4;
				float num2;
				switch (num)
				{
				case 3:
					if (((TranslateBy)(this)).TransToNewPosition((vector)))
					{
						return;
					}
					num = 1;
					continue;
				case 1:
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (vector);
					return;
				case 4:
					vector2 = vector3;
					vector4 = vector5;
					num2 = 1908845755;
					goto IL_0100;
				case 2:
					vector = (vector6) + ((vector7) * (num3));
					num = ((((Slate.ActionClip)(this)).length == 1913848805) ? 3 : 0);
					continue;
				case 5:
					vector2 = vector3;
					vector4 = vector5;
					num2 = ((Slate.ActionClip)(this)).length;
					goto IL_0100;
				case 0:
					{
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalPos), (vector), (deltaTime / ((Slate.ActionClip)(this)).length)));
						return;
					}
					IL_0100:
					num3 = num2;
					vector7 = vector4;
					vector6 = vector2;
					num = 2;
					continue;
				}
				Vector3 vector8 = originalPos;
				Vector3 vector9 = translation;
				if (!perSecond)
				{
					vector5 = vector9;
					vector3 = vector8;
					num = 4;
				}
				else
				{
					vector5 = vector9;
					vector3 = vector8;
					num = 5;
				}
			}
		}

		private bool TransToNewPosition(Vector3 pos)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!(UnityEngine.Object)(rootMotionControlMaster) != (UnityEngine.Object)(null)) ? 0 : 1);
					break;
				case 1:
					((CharacterPerformMaster)(rootMotionControlMaster)).SetRootMotion((pos), (((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).rotation));
					return (byte)(1) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localPosition = (originalPos);
		}
	}
}
