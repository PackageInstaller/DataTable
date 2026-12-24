namespace VGame.Mono.VFX
{
	[ExecuteInEditMode]
	public class FollowCameraComponent : MonoBehaviour
	{
		public Camera followCamera;

		public void Update()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					((Transform)(((UnityEngine.Component)(this)).transform)).position = (((Transform)(((UnityEngine.Component)(followCamera)).transform)).position);
					((Transform)(((UnityEngine.Component)(this)).transform)).rotation = (((Transform)(((UnityEngine.Component)(followCamera)).transform)).rotation);
					((Transform)(((UnityEngine.Component)(this)).transform)).localScale = (((Transform)(((UnityEngine.Component)(followCamera)).transform)).localScale);
					return;
				}
				if ((UnityEngine.Object)(followCamera) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}
	}
}
