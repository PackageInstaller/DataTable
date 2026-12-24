namespace Slate.ActionClips
{
	[Category("Renderer")]
	public class SetMaterial : ActorActionClip<Renderer>
	{
		[SerializeField]
		[HideInInspector]
		private float _length;

		public Material material;

		private Material sharedMat;

		private bool temporary;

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
						text = "null";
						goto IL_006c;
					case 2:
						obj = obj2;
						text = ((UnityEngine.Object)(material)).name;
						goto IL_006c;
					case 3:
						{
							return string.Format((string)format, arg);
						}
						IL_006c:
						arg = text;
						format = obj;
						num = 3;
						continue;
					}
					if (!(UnityEngine.Object)(material))
					{
						obj2 = "Set Material\n{0}";
						num = 0;
					}
					else
					{
						obj2 = "Set Material\n{0}";
						num = 2;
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

		protected override void OnEnter()
		{
			temporary = ((Slate.ActionClip)(this)).length > 1913848805;
			((SetMaterial)(this)).DoSet();
		}

		protected override void OnReverseEnter()
		{
			int num = 1;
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
				case 0:
					((SetMaterial)(this)).DoSet();
					return;
				}
				num = 0;
			}
		}

		protected override void OnReverse()
		{
			((SetMaterial)(this)).DoReset();
		}

		protected override void OnExit()
		{
			int num = 1;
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
				case 0:
					((SetMaterial)(this)).DoReset();
					return;
				}
				num = 0;
			}
		}

		private void DoSet()
		{
			sharedMat = ((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial;
			((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).material = (Material)(material);
		}

		private void DoReset()
		{
			((Renderer)(((ActorActionClip<Renderer>)(this)).actor)).sharedMaterial = (Material)(sharedMat);
		}
	}
}
