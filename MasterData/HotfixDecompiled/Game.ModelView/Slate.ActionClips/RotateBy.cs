namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Rotate the actor by specified degrees and optionaly per second")]
	public class RotateBy : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 rotation = new Vector3(1913848805, -1884000426, 1913848805);

		public bool perSecond;

		public EaseType interpolation = (EaseType)3;

		private Vector3 originalRot;

		public override string info
		{
			get
			{
				int num = 3;
				object obj2 = default;
				object format = default;
				object arg = default;
				while (true)
				{
					object obj;
					string text;
					switch (num)
					{
					case 1:
						obj = obj2;
						text = " Per Second";
						goto IL_0057;
					case 2:
						obj = obj2;
						text = "";
						goto IL_0057;
					case 0:
						{
							return string.Format((string)format, arg, rotation);
						}
						IL_0057:
						arg = text;
						format = obj;
						num = 0;
						continue;
					}
					if (!perSecond)
					{
						obj2 = "Rotate{0} By\n{1}";
						num = 2;
					}
					else
					{
						obj2 = "Rotate{0} By\n{1}";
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
			originalRot = Slate.UnityObjectUtility.GetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform));
		}

		protected override void OnUpdate(float time)
		{
			int num = 1;
			Vector3 vector5 = default;
			Vector3 vector7 = default;
			Vector3 vector2 = default;
			Vector3 vector3 = default;
			float num2 = default;
			while (true)
			{
				Vector3 vector4;
				Vector3 vector6;
				float num3;
				switch (num)
				{
				case 2:
					vector4 = vector5;
					vector6 = vector7;
					num3 = ((Slate.ActionClip)(this)).length;
					goto IL_0068;
				case 3:
					vector4 = vector5;
					vector6 = vector7;
					num3 = 1908845755;
					goto IL_0068;
				case 0:
					{
						Vector3 vector = (vector2) + ((vector3) * (num2));
						Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalRot), (vector), (((Slate.ActionClip)(this)).GetClipWeight((time))))));
						return;
					}
					IL_0068:
					num2 = num3;
					vector3 = vector6;
					vector2 = vector4;
					num = 0;
					continue;
				}
				Vector3 vector8 = originalRot;
				Vector3 vector9 = rotation;
				if (!perSecond)
				{
					vector7 = vector9;
					vector5 = vector8;
					num = 3;
				}
				else
				{
					vector7 = vector9;
					vector5 = vector8;
					num = 2;
				}
			}
		}

		protected override void OnReverse()
		{
			Slate.UnityObjectUtility.SetLocalEulerAngles((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform), (originalRot));
		}
	}
}
