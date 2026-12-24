namespace VGame.Mono.Avatar
{
	[ExecuteInEditMode]
	public class AvatarPartDataRestore : MonoBehaviour
	{
		public bool make;

		public bool restore;

		public string rootname = "rootmotion";

		private void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					restore = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					((AvatarPartDataRestore)(this)).Restore();
					return;
				}
				if (restore)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Make()
		{
		}

		private void Restore()
		{
			int num = 0;
			int num2 = default;
			Transform[] bones = default;
			AvatarPartData avatarPartData = default;
			int num3 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_002e;
				case 3:
					((UnityEngine.Component)(((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).Find((string)(rootname)))).GetComponentsInChildren<Transform>();
					bones = avatarPartData.bones;
					num2 = 0;
					num3 = bones.Length;
					goto IL_002e;
				case 1:
					num = ((num2 >= num3) ? 2 : 4);
					continue;
				case 2:
					{
						((SkinnedMeshRenderer)(((UnityEngine.Component)(this)).GetComponent<SkinnedMeshRenderer>())).bones = (bones);
						return;
					}
					IL_002e:
					num = 1;
					continue;
				}
				avatarPartData = ((UnityEngine.Component)(this)).GetComponent<AvatarPartData>();
				if (!(UnityEngine.Object)(avatarPartData) == (UnityEngine.Object)(null))
				{
					num = 3;
					continue;
				}
				return;
			}
		}
	}
}
