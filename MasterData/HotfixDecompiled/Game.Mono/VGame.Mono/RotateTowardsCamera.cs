namespace VGame.Mono
{
	public class RotateTowardsCamera : MonoBehaviour
	{
		private Transform camTransform;

		private void Start()
		{
			int num = 0;
			Camera camera = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					camTransform = ((UnityEngine.Component)(camera)).transform;
					return;
				}
				camera = Camera.main;
				if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void Update()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(camTransform))
					{
						break;
					}
					return;
				case 0:
					((Transform)(((UnityEngine.Component)(this)).transform)).forward = (((Transform)(camTransform)).forward);
					return;
				}
				num = 0;
			}
		}
	}
}
