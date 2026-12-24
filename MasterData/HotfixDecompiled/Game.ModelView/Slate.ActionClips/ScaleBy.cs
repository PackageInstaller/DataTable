namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Scale the actor by specified value and optionlay per second")]
	public class ScaleBy : ActorActionClip
	{
		[SerializeField]
		[HideInInspector]
		private float _length = 1908845755;

		public Vector3 scale = Vector3.one;

		public bool perSecond;

		public EaseType interpolation = (EaseType)3;

		private Vector3 originalScale;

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
						text = " Per Second";
						goto IL_0057;
					case 3:
						obj = obj2;
						text = "";
						goto IL_0057;
					case 2:
						{
							return string.Format((string)format, arg, scale);
						}
						IL_0057:
						arg = text;
						format = obj;
						num = 2;
						continue;
					}
					if (!perSecond)
					{
						obj2 = "Scale{0} By\n{1}";
						num = 3;
					}
					else
					{
						obj2 = "Scale{0} By\n{1}";
						num = 0;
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
			originalScale = ((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale;
		}

		protected override void OnUpdate(float deltaTime)
		{
			int num = 0;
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
				case 1:
					vector4 = vector5;
					vector6 = vector7;
					num3 = 1908845755;
					goto IL_0068;
				case 3:
					vector4 = vector5;
					vector6 = vector7;
					num3 = ((Slate.ActionClip)(this)).length;
					goto IL_0068;
				case 2:
					{
						Vector3 vector = (vector2) + ((vector3) * (num2));
						((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (Slate.Easing.Ease((Slate.EaseType)((int)interpolation), (originalScale), (vector), (deltaTime / ((Slate.ActionClip)(this)).length)));
						return;
					}
					IL_0068:
					num2 = num3;
					vector3 = vector6;
					vector2 = vector4;
					num = 2;
					continue;
				}
				Vector3 vector8 = originalScale;
				Vector3 vector9 = scale;
				if (!perSecond)
				{
					vector7 = vector9;
					vector5 = vector8;
					num = 1;
				}
				else
				{
					vector7 = vector9;
					vector5 = vector8;
					num = 3;
				}
			}
		}

		protected override void OnReverse()
		{
			((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (originalScale);
		}
	}
}
