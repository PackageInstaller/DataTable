namespace VGame.ModelView
{
	public class StoryMetaData
	{
		[fsSerializeAs("isEnabled")]
		[HideInInspector]
		public bool isEnableMeta;

		[fsSerializeAs("metaModuleName")]
		[HideInInspector]
		public string metaModuleName;

		private IEnumerable _AnimEnumerable;

		private IEnumerable _AvatarEnumerable;

		[HideInInspector]
		public int storyID;

		[HideInInspector]
		public int dialogueID;

		[HideInInspector]
		public int rangeID;

		[HideInInspector]
		public int startFrame;

		[HideInInspector]
		public int endFrame;

		[fsSerializeAs("actorType")]
		[HideInInspector]
		public ActorType actorType;

		public bool isLoop;

		[fsSerializeAs("isRootMotion")]
		[HideInInspector]
		public bool isRootMotion;

		[fsSerializeAs("avatarID")]
		[HideInInspector]
		public string avatarID;

		[fsSerializeAs("animation")]
		[HideInInspector]
		public string animation;

		[fsSerializeAs("attachTargetID")]
		[HideInInspector]
		public int attachTargetID;

		[fsSerializeAs("attach")]
		[HideInInspector]
		public AttachType attach;

		[fsSerializeAs("fov")]
		[HideInInspector]
		public float fov;

		[HideInInspector]
		public string sceneName;

		[fsSerializeAs("textContent")]
		[HideInInspector]
		public string textContent;

		[fsSerializeAs("position")]
		[HideInInspector]
		public Vector3 position;

		[fsSerializeAs("rotation")]
		[HideInInspector]
		public Quaternion rotation;

		private bool ShouldHide()
		{
						goto __obf_state_1021_default;
			__obf_state_1021_default:
				if (actorType != (ActorType)ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_1021_2;
				}
				goto IL_0063;
			__obf_state_1021_2:
				if (actorType != (ActorType)2)
				{
					goto __obf_state_1021_3;
				}
				goto IL_0063;
			__obf_state_1021_3:
				return actorType == (ActorType)6;
			__obf_state_1021_1:
				{
					return (byte)(1) != 0;
				}
			IL_0063:
				goto __obf_state_1021_1;


		}

		private void OnActorTypeChanged()
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 7:
					_AvatarEnumerable = DataConfig.PropList;
					avatarID = "";
					goto IL_0038;
				default:
				{
					_AnimEnumerable = null;
					_AvatarEnumerable = null;
					ActorType actorType = this.actorType;
					switch (actorType - ExprUtility.Xor((-2097817526), (-2097817525)))
					{
					case ActorType.Text:
						num = 5;
						goto end_IL_0007;
					case ActorType.None:
						num = 1;
						goto end_IL_0007;
					case ActorType.Camera:
						num = 6;
						goto end_IL_0007;
					case ActorType.Character:
						num = 7;
						goto end_IL_0007;
					case ActorType.Prop:
						num = 2;
						goto end_IL_0007;
					case ActorType.Audio:
						num = 0;
						goto end_IL_0007;
					}
					goto IL_0038;
				}
				case 0:
					avatarID = "";
					textContent = "";
					goto IL_0038;
				case 6:
					_AnimEnumerable = DataConfig.EmoteAnimationList;
					_AvatarEnumerable = DataConfig.CharacterConfig();
					avatarID = "";
					goto IL_0038;
				case 5:
					_AnimEnumerable = DataConfig.EmoteAnimationList;
					_AvatarEnumerable = DataConfig.PropList;
					avatarID = "";
					goto IL_0038;
				case 2:
					_AvatarEnumerable = DataConfig.AudioList;
					avatarID = "";
					goto IL_0038;
				case 1:
					_AnimEnumerable = DataConfig.CameraAnimList;
					avatarID = "Cam";
					goto IL_0038;
				case 3:
					{
						UnityEngine.Debug.Log((ZString.Format((string)("OnActorTypeChanged {0}"), (string)(this.actorType.ToString()))));
						return;
					}
					IL_0038:
					num = 3;
					break;
					end_IL_0007:
					break;
				}
			}
		}
	}
}
