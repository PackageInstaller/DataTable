namespace Slate.ActionClips
{
	[Category("Transform")]
	[Description("Instantely set the transforms of the actor.")]
	public class SetTransformValues : ActorActionClip
	{
		[HelpBox("Transform Space affects both Position and Rotation, but not Scale")]
		public MiniTransformSpace space;

		public bool setPosition = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		public Vector3 position;

		public bool setRotation;

		public Vector3 rotation;

		public bool setScale;

		public Vector3 scale = Vector3.one;

		private TransformSnapshot undo;

		protected override void OnEnter()
		{
						goto __obf_state_507_default;
			__obf_state_507_0:
				if (setScale)
				{
					goto __obf_state_507_2;
				}
				return;
			__obf_state_507_default:
				undo = new TransformSnapshot(((Slate.ActionClip)(this)).actor, (TransformSnapshot.StoreMode)ExprUtility.Xor((-2097817526), (-2097817525)));
				if (setPosition)
				{
					goto __obf_state_507_4;
				}
				goto IL_00ef;
			__obf_state_507_4:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).position = (((Slate.ActionClip)(this)).TransformPosition((position), (Slate.TransformSpace)((int)space)));
				goto IL_00ef;
			__obf_state_507_2:
				((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).localScale = (scale);
				return;
			__obf_state_507_3:
				if (setRotation)
				{
					goto __obf_state_507_5;
				}
				goto IL_0026;
			__obf_state_507_5:
				{
					((Transform)(((GameObject)(((Slate.ActionClip)(this)).actor)).transform)).rotation = (((Slate.ActionClip)(this)).TransformRotation((rotation), (Slate.TransformSpace)((int)space)));
					goto IL_0026;
				}
			IL_00ef:
				goto __obf_state_507_3;
			IL_0026:
				goto __obf_state_507_0;


		}

		protected override void OnReverse()
		{
			((TransformSnapshot)(undo)).Restore();
		}
	}
}
