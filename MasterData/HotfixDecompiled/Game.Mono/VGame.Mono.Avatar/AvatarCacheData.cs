namespace VGame.Mono.Avatar
{
	public class AvatarCacheData : ScriptableObject
	{
		public List<string> boneNames;

		public Matrix4x4[] bindPoses;

		public Rect[] uvs;

		public Vector3 faceEuler;

		public int GetBoneIndexByName(string name)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 2:
					num3 = num2;
					UnityEngine.Debug.LogError(("bone " + name + " not found!"));
					goto IL_005e;
				default:
					num3 = boneNames.IndexOf(name);
					if (num3 == -1)
					{
						num2 = num3;
						num = 2;
						break;
					}
					goto IL_005e;
				case 1:
					{
						return num2;
					}
					IL_005e:
					num2 = num3;
					num = 1;
					break;
				}
			}
		}

		public Matrix4x4 GetBindPose(string name)
		{
			int num2 = default;
						goto __obf_state_483_default;
			__obf_state_483_default:
				num2 = boneNames.IndexOf(name);
				if (num2 == -1)
				{
					goto __obf_state_483_1;
				}
				goto IL_005d;
			__obf_state_483_1:
				UnityEngine.Debug.LogError(("bone " + name + " not found!"));
				goto IL_005d;
			__obf_state_483_0:
				{
					return bindPoses[num2];
				}
			IL_005d:
				goto __obf_state_483_0;


		}
	}
}
