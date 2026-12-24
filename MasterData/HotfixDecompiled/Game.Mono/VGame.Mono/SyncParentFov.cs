namespace VGame.Mono
{
	public class SyncParentFov : MonoBehaviour
	{
		private Camera parent;

		private Camera me;

		private void Start()
		{
			int num = 4;
			SyncParentFov syncParentFov3 = default;
			Transform transform = default;
			SyncParentFov syncParentFov = default;
			object obj = default;
			while (true)
			{
				SyncParentFov syncParentFov2;
				object obj2;
				switch (num)
				{
				case 0:
					UnityEngine.Debug.LogError(("No Camera on me or my parent"));
					UnityEngine.Object.Destroy((UnityEngine.Object)(this));
					return;
				case 3:
					if ((UnityEngine.Object)(parent) == (UnityEngine.Object)(null))
					{
						goto IL_006e;
					}
					return;
				case 5:
					syncParentFov2 = syncParentFov3;
					obj2 = null;
					goto IL_00ef;
				case 1:
					syncParentFov2 = syncParentFov3;
					obj2 = ((UnityEngine.Component)(transform)).GetComponent<Camera>();
					goto IL_00ef;
				case 2:
					{
						syncParentFov.parent = (Camera)obj;
						if (!(UnityEngine.Object)(me) == (UnityEngine.Object)(null))
						{
							num = 3;
							continue;
						}
						goto IL_006e;
					}
					IL_006e:
					num = 0;
					continue;
					IL_00ef:
					obj = obj2;
					syncParentFov = syncParentFov2;
					num = 2;
					continue;
				}
				me = ((UnityEngine.Component)(this)).GetComponent<Camera>();
				Transform transform2 = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
				if ((object)transform2 == null)
				{
					transform = transform2;
					syncParentFov3 = this;
					num = 5;
				}
				else
				{
					transform = transform2;
					syncParentFov3 = this;
					num = 1;
				}
			}
		}

		private void LateUpdate()
		{
			((Camera)(me)).fieldOfView = (((Camera)(parent)).fieldOfView);
		}
	}
}
