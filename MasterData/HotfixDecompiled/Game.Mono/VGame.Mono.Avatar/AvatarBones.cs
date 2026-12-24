namespace VGame.Mono.Avatar
{
	[ExecuteInEditMode]
	public class AvatarBones : MonoBehaviour
	{
		public List<Transform> bones = new List<Transform>();

		private void Start()
		{
			int num = 1;
			SkinnedMeshRenderer skinnedMeshRenderer = default;
			while (true)
			{
				switch (num)
				{
				default:
					skinnedMeshRenderer = ((UnityEngine.Component)(this)).GetComponent<SkinnedMeshRenderer>();
					if ((UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						return;
					}
					break;
				case 0:
					bones.Clear();
					bones.AddRange(((SkinnedMeshRenderer)(skinnedMeshRenderer)).bones);
					return;
				}
				num = 0;
			}
		}
	}
}
