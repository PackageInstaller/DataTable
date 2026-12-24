namespace Slate
{
	[Description("直接使用所属 Cutscene 的 StoryScene 作为 Actor，无需手动绑定。")]
	public class SceneObject : ActorGroup
	{
		public override GameObject actor
		{
			get
			{
				int num = 0;
				Cutscene cutscene = default;
				while (true)
				{
					switch (num)
					{
					default:
						cutscene = ((CutsceneGroup)(this)).parentCutscene as Cutscene;
						if (!(UnityEngine.Object)(cutscene) != (UnityEngine.Object)(null))
						{
							return null;
						}
						break;
					case 1:
						return cutscene.StoryScene;
					}
					num = 1;
				}
			}
			set
			{
			}
		}

		public override string name
		{
			get
			{
				int num = 0;
				object result = default;
				while (true)
				{
					string text;
					switch (num)
					{
					case 1:
						text = "SceneObject";
						goto IL_0044;
					default:
						text = ((Slate.ActorGroup)(this)).name;
						if (text == null)
						{
							result = text;
							num = 1;
							break;
						}
						goto IL_0044;
					case 2:
						{
							return (string)result;
						}
						IL_0044:
						result = text;
						num = 2;
						break;
					}
				}
			}
			set
			{
				((Slate.ActorGroup)(this)).name = (string)(value);
			}
		}

		public override ActorReferenceMode referenceMode
		{
			get
			{
				return (ActorReferenceMode)ExprUtility.Multiply((-1691519837), (0));
			}
			set
			{
			}
		}

		public override ActorInitialTransformation initialTransformation
		{
			get
			{
				return (ActorInitialTransformation)(0);
			}
			set
			{
			}
		}
	}
}
